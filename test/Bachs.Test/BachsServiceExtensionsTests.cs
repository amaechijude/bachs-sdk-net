using Bachs.Clients;
using Bachs.Extensions;
using Bachs.WebHooks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Bachs.Test;

public sealed class BachsServiceExtensionsTests
{
    [Fact]
    public void AddBachsClient_Registers_Client_And_SubClients()
    {
        var services = new ServiceCollection();
        services.AddBachsClient("sk_sandbox_testkey123", "whsecret");

        var serviceProvider = services.BuildServiceProvider();

        var client = serviceProvider.GetService<IBachsClient>();
        Assert.NotNull(client);
        Assert.Equal("sk_sandbox_testkey123", client.Options.ApiKey);

        // Verify sub-clients are resolvable
        Assert.NotNull(serviceProvider.GetService<ICheckoutSessionsClient>());
        Assert.NotNull(serviceProvider.GetService<IProductsClient>());
        Assert.NotNull(serviceProvider.GetService<ICustomersClient>());
        Assert.NotNull(serviceProvider.GetService<ISubscriptionsClient>());
        Assert.NotNull(serviceProvider.GetService<IPaymentsClient>());
        Assert.NotNull(serviceProvider.GetService<IRefundsClient>());
        Assert.NotNull(serviceProvider.GetService<IPayoutsClient>());
        Assert.NotNull(serviceProvider.GetService<IPayoutDestinationsClient>());
        Assert.NotNull(serviceProvider.GetService<IBalancesClient>());
        Assert.NotNull(serviceProvider.GetService<IConversionsClient>());
        Assert.NotNull(serviceProvider.GetService<ITransfersClient>());
        Assert.NotNull(serviceProvider.GetService<IDisputesClient>());
        Assert.NotNull(serviceProvider.GetService<IAccountsClient>());
        Assert.NotNull(serviceProvider.GetService<IVirtualAccountsClient>());
        Assert.NotNull(serviceProvider.GetService<IWebhooksClient>());
        Assert.NotNull(serviceProvider.GetService<IWebhookEventValidator>());
        Assert.NotNull(serviceProvider.GetService<IMiscClient>());
    }

    [Fact]
    public void AddBachsClient_Returns_ServiceCollection_And_Registers_Client()
    {
        var services = new ServiceCollection();
        var result = services.AddBachsClient(options =>
        {
            options.ApiKey = "sk_sandbox_testkey123";
            options.WebhookSecret = "whsec_test123";
            options.CircuitBreakerFailureRatio = 0.3;
        });

        Assert.Same(services, result);

        var serviceProvider = services.BuildServiceProvider();
        var client = serviceProvider.GetService<IBachsClient>();
        Assert.NotNull(client);
        Assert.Equal("sk_sandbox_testkey123", client.Options.ApiKey);
        Assert.Equal(0.3, client.Options.CircuitBreakerFailureRatio);
        Assert.NotNull(serviceProvider.GetService<ICheckoutSessionsClient>());
    }

    [Fact]
    public void AddBachsClient_Binds_Default_BachsClientOptions_Section()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["BachsClientOptions:ApiKey"] = "sk_sandbox_config123",
                    ["BachsClientOptions:WebhookSecret"] = "whsec_config123",
                    ["BachsClientOptions:MaxRetries"] = "5",
                }
            )
            .Build();

        var services = new ServiceCollection();
        services.AddBachsClient(configuration);

        using var serviceProvider = services.BuildServiceProvider();
        var client = serviceProvider.GetRequiredService<IBachsClient>();
        Assert.Equal("sk_sandbox_config123", client.Options.ApiKey);
        Assert.Equal("whsec_config123", client.Options.WebhookSecret);
        Assert.Equal(5, client.Options.MaxRetries);
    }

    [Fact]
    public void AddBachsClient_Binds_Custom_Section_Name()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["Bachs:ApiKey"] = "sk_live_custom123",
                    ["Bachs:WebhookSecret"] = "whsec_custom123",
                }
            )
            .Build();

        var services = new ServiceCollection();
        services.AddBachsClient(configuration, "Bachs");

        using var serviceProvider = services.BuildServiceProvider();
        var client = serviceProvider.GetRequiredService<IBachsClient>();
        Assert.Equal("sk_live_custom123", client.Options.ApiKey);
        Assert.Equal("whsec_custom123", client.Options.WebhookSecret);
    }

    [Fact]
    public void AddBachsClient_Binds_PreScoped_ConfigurationSection_Directly()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["Bachs:ApiKey"] = "sk_sandbox_section123",
                    ["Bachs:WebhookSecret"] = "whsec_section123",
                }
            )
            .Build();

        var services = new ServiceCollection();
        services.AddBachsClient(configuration.GetSection("Bachs"));

        using var serviceProvider = services.BuildServiceProvider();
        var client = serviceProvider.GetRequiredService<IBachsClient>();
        Assert.Equal("sk_sandbox_section123", client.Options.ApiKey);
        Assert.Equal("whsec_section123", client.Options.WebhookSecret);
    }

    [Fact]
    public void AddBachsClient_Binds_Nested_BachsClientOptions_In_ConfigurationSection()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["MyApp:BachsClientOptions:ApiKey"] = "sk_sandbox_nested123",
                    ["MyApp:BachsClientOptions:WebhookSecret"] = "whsec_nested123",
                }
            )
            .Build();

        var services = new ServiceCollection();
        services.AddBachsClient(configuration.GetSection("MyApp"));

        using var serviceProvider = services.BuildServiceProvider();
        var client = serviceProvider.GetRequiredService<IBachsClient>();
        Assert.Equal("sk_sandbox_nested123", client.Options.ApiKey);
        Assert.Equal("whsec_nested123", client.Options.WebhookSecret);
    }

    [Fact]
    public void AddBachsClient_Throws_When_Configuration_Section_Missing()
    {
        var configuration = new ConfigurationBuilder().Build();
        var services = new ServiceCollection();

        Assert.Throws<InvalidOperationException>(() => services.AddBachsClient(configuration));
        Assert.Throws<InvalidOperationException>(() =>
            services.AddBachsClient(configuration.GetSection("Missing"))
        );
        Assert.Throws<InvalidOperationException>(() =>
            services.AddBachsClient(configuration, "Missing")
        );
    }

    [Fact]
    public void AddBachsClient_Reports_Single_Specific_Validation_Failure()
    {
        var services = new ServiceCollection();
        services.AddBachsClient(options =>
        {
            options.ApiKey = "sk_sandbox_testkey123";
        });

        using var serviceProvider = services.BuildServiceProvider();
        var ex = Assert.Throws<OptionsValidationException>(() =>
            serviceProvider.GetRequiredService<IBachsClient>()
        );

        var failure = Assert.Single(ex.Failures);
        Assert.Contains("webhook secret", failure, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void AddBachsClient_Registers_WebhookEventValidator_Idempotently()
    {
        var services = new ServiceCollection();
        services.AddBachsClient("sk_sandbox_testkey123", "whsec_test123");
        services.AddBachsClient("sk_sandbox_testkey123", "whsec_test123");

        var validatorRegistrations = services.Where(d =>
            d.ServiceType == typeof(IWebhookEventValidator)
        );
        Assert.Single(validatorRegistrations);
    }
}
