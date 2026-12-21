using Bachs.Common;
using Bachs.Models.Common;
using Bachs.Models.Misc;

namespace Bachs.Clients;

/// <summary>
/// Client implementation for reference data and bank account resolution.
/// </summary>
public sealed class MiscClient(IBachsClient bachsClient) : BaseClient(bachsClient), IMiscClient
{
    public Task<BachsResponse<BachsSupportedCurrencies>> GetSupportedCurrenciesAsync(
        BachsRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    ) =>
        BachsClient.GetAsync<BachsSupportedCurrencies>(
            "v1/currencies/supported",
            requestOptions,
            cancellationToken
        );

    public Task<BachsResponse<BachsBankInfo>> GetBanksAsync(
        BachsCountry country = BachsCountry.NG,
        BachsRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var path = BachsQueryBuilder.BuildUrl(
            "v1/reference/banks",
            new Dictionary<string, string> { ["country"] = country.ToString() }
        );

        return BachsClient.GetAsync<BachsBankInfo>(path, requestOptions, cancellationToken);
    }

    public Task<BachsResponse<ResolveBankAccountResponse>> ResolveBankAccountAsync(
        ResolveBankAccountRequest request,
        BachsRequestOptions requestOptions,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(request);
        return BachsClient.PostAsync<ResolveBankAccountRequest, ResolveBankAccountResponse>(
            "v1/misc/bank-accounts/resolve",
            request,
            requestOptions,
            cancellationToken
        );
    }
}
