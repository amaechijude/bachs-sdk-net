using Bachs.Common;
using Bachs.Exceptions;
using Bachs.Models.Common;
using Bachs.Models.Misc;

namespace Bachs.Clients;

/// <summary>
/// Client for reference endpoints (banks, currencies, rails, bank account resolution).
/// </summary>
public interface IMiscClient
{
    /// <summary>
    /// Lists supported payout and collection currencies.
    /// </summary>
    /// <exception cref="BachsTimeoutException">Thrown when the request exceeds the configured per-attempt or total timeout.</exception>
    /// <exception cref="BachsServiceUnavailableException">Thrown when the resilience circuit breaker is open.</exception>
    /// <exception cref="BachsNetworkException">Thrown when the underlying HTTP request fails (connection, DNS, or socket error).</exception>
    /// <exception cref="BachsSerializationException">Thrown when the response body cannot be deserialized.</exception>
    public Task<BachsResponse<BachsSupportedCurrencies>> GetSupportedCurrenciesAsync(
        BachsRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Lists banks available for payout destinations.
    /// </summary>
    /// <exception cref="BachsTimeoutException">Thrown when the request exceeds the configured per-attempt or total timeout.</exception>
    /// <exception cref="BachsServiceUnavailableException">Thrown when the resilience circuit breaker is open.</exception>
    /// <exception cref="BachsNetworkException">Thrown when the underlying HTTP request fails (connection, DNS, or socket error).</exception>
    /// <exception cref="BachsSerializationException">Thrown when the response body cannot be deserialized.</exception>
    public Task<BachsResponse<BachsBankInfo>> GetBanksAsync(
        BachsCountry country = BachsCountry.NG,
        BachsRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Resolves and verifies bank account details for a destination.
    /// </summary>
    /// <exception cref="ArgumentNullException">Thrown when the request body is <see langword="null"/>.</exception>
    /// <exception cref="BachsTimeoutException">Thrown when the request exceeds the configured per-attempt or total timeout.</exception>
    /// <exception cref="BachsServiceUnavailableException">Thrown when the resilience circuit breaker is open.</exception>
    /// <exception cref="BachsNetworkException">Thrown when the underlying HTTP request fails (connection, DNS, or socket error).</exception>
    /// <exception cref="BachsSerializationException">Thrown when the response body cannot be deserialized.</exception>
    public Task<BachsResponse<ResolveBankAccountResponse>> ResolveBankAccountAsync(
        ResolveBankAccountRequest request,
        BachsRequestOptions requestOptions,
        CancellationToken cancellationToken = default
    );
}
