using System.Net;
using Bachs.Clients;
using Bachs.Common;
using Bachs.WebHooks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Polly;

namespace Bachs.Extensions;

/// <summary>
/// Provides extension methods for registering the Bachs client and configuration in an <see cref="IServiceCollection"/>.
/// </summary>
public static class BachsServiceExtensions
{
    /// <param name="services">The <see cref="IServiceCollection"/> to add the client to.</param>
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers the Bachs API client and sub-clients in the dependency injection container.
        /// </summary>
        /// <remarks>
        /// Both <see cref="BachsClientOptions.ApiKey"/> and <see cref="BachsClientOptions.WebhookSecret"/>
        /// are required. Options are validated with <see cref="BachsClientOptions.Validate"/> at startup
        /// via <c>ValidateOnStart()</c> or when first resolved, throwing <see cref="OptionsValidationException"/>
        /// if either is missing or invalid.
        /// The registered client uses a standard HTTP resilience pipeline configured from
        /// <see cref="BachsClientOptions"/>. Its retries replace the standalone client's retry loop.
        /// </remarks>
        /// <param name="configureOptions">Delegate to configure <see cref="BachsClientOptions"/>. Must set non-empty <see cref="BachsClientOptions.ApiKey"/> and <see cref="BachsClientOptions.WebhookSecret"/> values.</param>
        /// <returns>The service collection for further service registration.</returns>
        public IServiceCollection AddBachsClient(Action<BachsClientOptions> configureOptions)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configureOptions);

            services.AddOptions<BachsClientOptions>().Configure(configureOptions).ValidateOnStart();

            return RegisterClientCore(services);
        }

        /// <summary>
        /// Registers the Bachs API client and sub-clients in the dependency injection container with the specified API key and webhook secret.
        /// </summary>
        /// <param name="apiKey">The required Bachs secret API key (starts with <c>sk_sandbox_</c> or <c>sk_live_</c>). Must not be null, empty, or whitespace.</param>
        /// <param name="webhookSecret">The required Bachs webhook signing secret (starts with <c>whsec_</c>). Must not be null, empty, or whitespace.</param>
        /// <returns>The service collection for further service registration.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="apiKey"/> or <paramref name="webhookSecret"/> is null, empty, or whitespace.</exception>
        public IServiceCollection AddBachsClient(string apiKey, string webhookSecret)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(apiKey);
            ArgumentException.ThrowIfNullOrWhiteSpace(webhookSecret);
            return services.AddBachsClient(options =>
            {
                options.ApiKey = apiKey;
                options.WebhookSecret = webhookSecret;
            });
        }

        /// <summary>
        /// Registers the Bachs API client and sub-clients in the dependency injection container using configuration from an <see cref="IConfiguration"/> instance.
        /// </summary>
        /// <remarks>
        /// Binds options from <paramref name="sectionName"/> when specified. When <paramref name="sectionName"/>
        /// is <see langword="null"/>, binds the <c>BachsClientOptions</c> section if <paramref name="configuration"/>
        /// is a root configuration (or a section containing a nested <c>BachsClientOptions</c> section); otherwise
        /// binds the passed <see cref="IConfigurationSection"/> directly.
        /// Both <see cref="BachsClientOptions.ApiKey"/> and <see cref="BachsClientOptions.WebhookSecret"/>
        /// are required. Options are validated with <see cref="BachsClientOptions.Validate"/> at startup
        /// via <c>ValidateOnStart()</c> or when first resolved, throwing <see cref="OptionsValidationException"/>
        /// if required values are missing or invalid.
        /// </remarks>
        /// <param name="configuration">The root <see cref="IConfiguration"/> or a pre-scoped <see cref="IConfigurationSection"/>.</param>
        /// <param name="sectionName">Optional section name to bind within <paramref name="configuration"/>. When omitted, defaults to <c>BachsClientOptions</c> for root configurations or binds the section directly.</param>
        /// <returns>The service collection for further service registration.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="services"/> or <paramref name="configuration"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Thrown when <paramref name="sectionName"/> is empty or whitespace.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the resolved configuration section does not exist.</exception>
        public IServiceCollection AddBachsClient(
            IConfiguration configuration,
            string? sectionName = null
        )
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configuration);

            var section = ResolveOptionsSection(configuration, sectionName);

            services.AddOptions<BachsClientOptions>().Bind(section).ValidateOnStart();

            return RegisterClientCore(services);
        }
    }

    private static IConfigurationSection ResolveOptionsSection(
        IConfiguration configuration,
        string? sectionName
    )
    {
        if (sectionName is not null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(sectionName);
            return configuration.GetRequiredSection(sectionName);
        }

        if (configuration is IConfigurationSection section)
        {
            var nested = section.GetSection(BachsClientOptions.SectionName);
            if (nested.Exists())
            {
                return nested;
            }

            return section.Exists()
                ? section
                : throw new InvalidOperationException(
                    $"Configuration section '{section.Path}' does not exist."
                );
        }

        return configuration.GetRequiredSection(BachsClientOptions.SectionName);
    }

    private static IServiceCollection RegisterClientCore(IServiceCollection services)
    {
        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<
                IValidateOptions<BachsClientOptions>,
                BachsClientOptionsValidator
            >()
        );

        services.TryAddSingleton<IWebhookEventValidator>(sp => new WebhookEventValidator(
            sp.GetRequiredService<IOptions<BachsClientOptions>>().Value
        ));

        services
            .AddHttpClient<IBachsClient, BachsClient>(
                (sp, httpClient) =>
                {
                    var bachs = sp.GetRequiredService<IOptions<BachsClientOptions>>().Value;
                    httpClient.BaseAddress = bachs.GetEffectiveBaseUrl();

                    // Timeouts are owned by the resilience pipeline.
                    httpClient.Timeout = Timeout.InfiniteTimeSpan;
                }
            )
            .AddStandardResilienceHandler()
            .Configure(
                (options, sp) =>
                {
                    var bachs = sp.GetRequiredService<IOptions<BachsClientOptions>>().Value;

                    // Timeouts
                    options.TotalRequestTimeout.Timeout = bachs.TotalRequestTimeout;
                    options.AttemptTimeout.Timeout = bachs.AttemptTimeout;

                    // Retries. Polly requires MaxRetryAttempts >= 1, so "no retries" is
                    // expressed through ShouldHandle below rather than by setting 0.
                    options.Retry.MaxRetryAttempts = Math.Max(1, bachs.MaxRetries);
                    options.Retry.BackoffType = DelayBackoffType.Exponential;
                    options.Retry.Delay = bachs.RetryDelay;
                    options.Retry.MaxDelay = bachs.MaxRetryDelay;
                    options.Retry.UseJitter = true;
                    options.Retry.ShouldRetryAfterHeader = true;
                    options.Retry.ShouldHandle = args =>
                        ValueTask.FromResult(ShouldRetry(bachs, args.Outcome));

                    // Circuit breaker
                    options.CircuitBreaker.FailureRatio = bachs.CircuitBreakerFailureRatio;
                    options.CircuitBreaker.MinimumThroughput =
                        bachs.CircuitBreakerMinimumThroughput;
                    options.CircuitBreaker.SamplingDuration = bachs.CircuitBreakerSamplingDuration;
                    options.CircuitBreaker.BreakDuration = bachs.CircuitBreakerBreakDuration;
                    options.CircuitBreaker.ShouldHandle = args =>
                        ValueTask.FromResult(
                            bachs.EnableCircuitBreaker
                                && HttpClientResiliencePredicates.IsTransient(args.Outcome)
                        );
                }
            );

        // Register typed sub-clients for granular constructor injection
        services.TryAddTransient(sp => sp.GetRequiredService<IBachsClient>().CheckoutSessions);
        services.TryAddTransient(sp => sp.GetRequiredService<IBachsClient>().Products);
        services.TryAddTransient(sp => sp.GetRequiredService<IBachsClient>().Customers);
        services.TryAddTransient(sp => sp.GetRequiredService<IBachsClient>().Subscriptions);
        services.TryAddTransient(sp => sp.GetRequiredService<IBachsClient>().Payments);
        services.TryAddTransient(sp => sp.GetRequiredService<IBachsClient>().Refunds);
        services.TryAddTransient(sp => sp.GetRequiredService<IBachsClient>().Payouts);
        services.TryAddTransient(sp => sp.GetRequiredService<IBachsClient>().PayoutDestinations);
        services.TryAddTransient(sp => sp.GetRequiredService<IBachsClient>().Balances);
        services.TryAddTransient(sp => sp.GetRequiredService<IBachsClient>().Conversions);
        services.TryAddTransient(sp => sp.GetRequiredService<IBachsClient>().Transfers);
        services.TryAddTransient(sp => sp.GetRequiredService<IBachsClient>().Disputes);
        services.TryAddTransient(sp => sp.GetRequiredService<IBachsClient>().Accounts);
        services.TryAddTransient(sp => sp.GetRequiredService<IBachsClient>().VirtualAccounts);
        services.TryAddTransient(sp => sp.GetRequiredService<IBachsClient>().Webhooks);
        services.TryAddTransient(sp => sp.GetRequiredService<IBachsClient>().Misc);

        return services;
    }

    /// <summary>
    /// Decides whether an outcome is a transient failure worth retrying.
    /// </summary>
    private static bool ShouldRetry(BachsClientOptions bachs, Outcome<HttpResponseMessage> outcome)
    {
        if (bachs.MaxRetries <= 0)
        {
            return false;
        }

        if (outcome.Exception is HttpRequestException or Polly.Timeout.TimeoutRejectedException)
        {
            return true;
        }

        if (
            outcome.Result is not { StatusCode: var status } response
            || status
                is not (
                    HttpStatusCode.TooManyRequests
                    or HttpStatusCode.RequestTimeout
                    or HttpStatusCode.InternalServerError
                    or HttpStatusCode.BadGateway
                    or HttpStatusCode.ServiceUnavailable
                    or HttpStatusCode.GatewayTimeout
                )
        )
        {
            return false;
        }

        // If the server asks us to wait longer than we are willing to, fail now
        // instead of burning the request budget.
        return GetRetryAfter(response) is not { } retryAfter || retryAfter <= bachs.MaxRetryDelay;
    }

    /// <summary>
    /// Reads the <c>Retry-After</c> header, which Bachs sends as a number of seconds on a 429.
    /// .NET parses that form into <see cref="System.Net.Http.Headers.RetryConditionHeaderValue.Delta"/>.
    /// </summary>
    private static TimeSpan? GetRetryAfter(HttpResponseMessage response) =>
        response.Headers.RetryAfter?.Delta is { } delta && delta >= TimeSpan.Zero ? delta : null;
}
