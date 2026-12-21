using Bachs.Common;
using Bachs.Exceptions;

namespace Bachs.Clients;

/// <summary>
/// Primary client for interacting with the Bachs Fintech API.
/// Provides access to specialized resource clients and low-level HTTP communication.
/// </summary>
public interface IBachsClient
{
    /// <summary>
    /// Gets the client configuration options.
    /// </summary>
    public BachsClientOptions Options { get; }

    /// <summary>
    /// Gets the underlying <see cref="System.Net.Http.HttpClient"/>.
    /// </summary>
    public HttpClient HttpClient { get; }

    /// <summary>
    /// Client for hosted checkout sessions.
    /// </summary>
    public ICheckoutSessionsClient CheckoutSessions { get; }

    /// <summary>
    /// Client for products and billing catalog.
    /// </summary>
    public IProductsClient Products { get; }

    /// <summary>
    /// Client for customer records and portal sessions.
    /// </summary>
    public ICustomersClient Customers { get; }

    /// <summary>
    /// Client for recurring subscriptions.
    /// </summary>
    public ISubscriptionsClient Subscriptions { get; }

    /// <summary>
    /// Client for payments and charges.
    /// </summary>
    public IPaymentsClient Payments { get; }

    /// <summary>
    /// Client for payment refunds.
    /// </summary>
    public IRefundsClient Refunds { get; }

    /// <summary>
    /// Client for payout withdrawals and quotes.
    /// </summary>
    public IPayoutsClient Payouts { get; }

    /// <summary>
    /// Client for payout destinations.
    /// </summary>
    public IPayoutDestinationsClient PayoutDestinations { get; }

    /// <summary>
    /// Client for balances and payout schedules.
    /// </summary>
    public IBalancesClient Balances { get; }

    /// <summary>
    /// Client for currency conversions.
    /// </summary>
    public IConversionsClient Conversions { get; }

    /// <summary>
    /// Client for internal balance transfers.
    /// </summary>
    public ITransfersClient Transfers { get; }

    /// <summary>
    /// Client for payment disputes and chargebacks.
    /// </summary>
    public IDisputesClient Disputes { get; }

    /// <summary>
    /// Client for connected accounts (Connect).
    /// </summary>
    public IAccountsClient Accounts { get; }

    /// <summary>
    /// Client for fixed virtual bank accounts.
    /// </summary>
    public IVirtualAccountsClient VirtualAccounts { get; }

    /// <summary>
    /// Client for webhook destinations and events.
    /// </summary>
    public IWebhooksClient Webhooks { get; }

    /// <summary>
    /// Client for reference utilities (currencies, banks, account resolution).
    /// </summary>
    public IMiscClient Misc { get; }

    /// <summary>
    /// Sends a GET request and returns the parsed body and HTTP response metadata.
    /// </summary>
    /// <exception cref="BachsTimeoutException">Thrown when the request exceeds the configured per-attempt or total timeout.</exception>
    /// <exception cref="BachsServiceUnavailableException">Thrown when the resilience circuit breaker is open.</exception>
    /// <exception cref="BachsNetworkException">Thrown when the underlying HTTP request fails (connection, DNS, or socket error).</exception>
    /// <exception cref="BachsSerializationException">Thrown when the response body cannot be deserialized.</exception>
    public Task<BachsResponse<TResponse>> GetAsync<TResponse>(
        string path,
        BachsRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sends a POST request with a JSON body and returns the parsed body and HTTP response metadata.
    /// </summary>
    /// <exception cref="BachsTimeoutException">Thrown when the request exceeds the configured per-attempt or total timeout.</exception>
    /// <exception cref="BachsServiceUnavailableException">Thrown when the resilience circuit breaker is open.</exception>
    /// <exception cref="BachsNetworkException">Thrown when the underlying HTTP request fails (connection, DNS, or socket error).</exception>
    /// <exception cref="BachsSerializationException">Thrown when the response body cannot be deserialized.</exception>
    public Task<BachsResponse<TResponse>> PostAsync<TRequest, TResponse>(
        string path,
        TRequest body,
        BachsRequestOptions requestOptions,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sends an empty POST request and returns the parsed body and HTTP response metadata.
    /// </summary>
    /// <exception cref="BachsTimeoutException">Thrown when the request exceeds the configured per-attempt or total timeout.</exception>
    /// <exception cref="BachsServiceUnavailableException">Thrown when the resilience circuit breaker is open.</exception>
    /// <exception cref="BachsNetworkException">Thrown when the underlying HTTP request fails (connection, DNS, or socket error).</exception>
    /// <exception cref="BachsSerializationException">Thrown when the response body cannot be deserialized.</exception>
    public Task<BachsResponse<TResponse>> PostAsync<TResponse>(
        string path,
        BachsRequestOptions requestOptions,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sends a PATCH request with a JSON body and returns the parsed body and HTTP response metadata.
    /// </summary>
    /// <exception cref="BachsTimeoutException">Thrown when the request exceeds the configured per-attempt or total timeout.</exception>
    /// <exception cref="BachsServiceUnavailableException">Thrown when the resilience circuit breaker is open.</exception>
    /// <exception cref="BachsNetworkException">Thrown when the underlying HTTP request fails (connection, DNS, or socket error).</exception>
    /// <exception cref="BachsSerializationException">Thrown when the response body cannot be deserialized.</exception>
    public Task<BachsResponse<TResponse>> PatchAsync<TRequest, TResponse>(
        string path,
        TRequest body,
        BachsRequestOptions requestOptions,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sends a PUT request with a JSON body and returns the parsed body and HTTP response metadata.
    /// </summary>
    /// <exception cref="BachsTimeoutException">Thrown when the request exceeds the configured per-attempt or total timeout.</exception>
    /// <exception cref="BachsServiceUnavailableException">Thrown when the resilience circuit breaker is open.</exception>
    /// <exception cref="BachsNetworkException">Thrown when the underlying HTTP request fails (connection, DNS, or socket error).</exception>
    /// <exception cref="BachsSerializationException">Thrown when the response body cannot be deserialized.</exception>
    public Task<BachsResponse<TResponse>> PutAsync<TRequest, TResponse>(
        string path,
        TRequest body,
        BachsRequestOptions requestOptions,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sends a DELETE request and returns the parsed body and HTTP response metadata.
    /// </summary>
    /// <exception cref="BachsTimeoutException">Thrown when the request exceeds the configured per-attempt or total timeout.</exception>
    /// <exception cref="BachsServiceUnavailableException">Thrown when the resilience circuit breaker is open.</exception>
    /// <exception cref="BachsNetworkException">Thrown when the underlying HTTP request fails (connection, DNS, or socket error).</exception>
    /// <exception cref="BachsSerializationException">Thrown when the response body cannot be deserialized.</exception>
    public Task<BachsResponse<TResponse>> DeleteAsync<TResponse>(
        string path,
        BachsRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sends a DELETE request without expecting a response body and returns HTTP response metadata.
    /// </summary>
    /// <exception cref="BachsTimeoutException">Thrown when the request exceeds the configured per-attempt or total timeout.</exception>
    /// <exception cref="BachsServiceUnavailableException">Thrown when the resilience circuit breaker is open.</exception>
    /// <exception cref="BachsNetworkException">Thrown when the underlying HTTP request fails (connection, DNS, or socket error).</exception>
    /// <exception cref="BachsSerializationException">Thrown when the response body cannot be deserialized.</exception>
    public Task<BachsResponse<object?>> DeleteAsync(
        string path,
        BachsRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );
}
