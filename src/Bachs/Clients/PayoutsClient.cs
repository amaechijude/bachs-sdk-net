using Bachs.Common;
using Bachs.Models.Payouts;

namespace Bachs.Clients;

/// <summary>
/// Client implementation for managing payouts and quotes.
/// </summary>
public sealed class PayoutsClient(IBachsClient bachsClient)
    : BaseClient(bachsClient),
        IPayoutsClient
{
    public Task<BachsResponse<Payout>> CreateAsync(
        CreatePayoutRequest request,
        BachsRequestOptions requestOptions,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(request);
        return BachsClient.PostAsync<CreatePayoutRequest, Payout>(
            "v1/payouts",
            request,
            requestOptions,
            cancellationToken
        );
    }

    public Task<BachsResponse<PayoutQuote>> CreateQuoteAsync(
        CreatePayoutQuoteRequest request,
        BachsRequestOptions requestOptions,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(request);
        return BachsClient.PostAsync<CreatePayoutQuoteRequest, PayoutQuote>(
            "v1/payouts/quotes",
            request,
            requestOptions,
            cancellationToken
        );
    }

    public Task<BachsResponse<Payout>> GetAsync(
        string withdrawalId,
        BachsRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(withdrawalId);
        return BachsClient.GetAsync<Payout>(
            $"v1/payouts/{Uri.EscapeDataString(withdrawalId)}",
            requestOptions,
            cancellationToken
        );
    }

    public Task<BachsResponse<BachsList<Payout>>> ListAsync(
        ListPayoutsOptions? options = null,
        BachsRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var path = BachsQueryBuilder.BuildUrl("v1/payouts", options?.ToQueryParameters());
        return BachsClient.GetAsync<BachsList<Payout>>(
            path,
            requestOptions ?? options,
            cancellationToken
        );
    }
}
