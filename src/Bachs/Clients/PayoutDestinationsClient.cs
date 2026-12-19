using Bachs.Common;
using Bachs.Models.Payouts;

namespace Bachs.Clients;

/// <summary>
/// Client implementation for managing payout destinations.
/// </summary>
public sealed class PayoutDestinationsClient(IBachsClient bachsClient)
    : BaseClient(bachsClient),
        IPayoutDestinationsClient
{
    public Task<BachsResponse<PayoutDestination>> CreateAsync(
        CreatePayoutDestinationRequest request,
        BachsRequestOptions requestOptions,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(request);
        return BachsClient.PostAsync<CreatePayoutDestinationRequest, PayoutDestination>(
            "v1/payouts/destinations",
            request,
            requestOptions,
            cancellationToken
        );
    }

    public Task<BachsResponse<PayoutDestination>> GetAsync(
        string destinationId,
        BachsRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(destinationId);
        return BachsClient.GetAsync<PayoutDestination>(
            $"v1/payouts/destinations/{Uri.EscapeDataString(destinationId)}",
            requestOptions,
            cancellationToken
        );
    }

    public Task<BachsResponse<BachsList<PayoutDestination>>> ListAsync(
        BachsListRequestOptions? options = null,
        BachsRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        var path = BachsQueryBuilder.BuildUrl(
            "v1/payouts/destinations",
            options?.ToQueryParameters()
        );
        return BachsClient.GetAsync<BachsList<PayoutDestination>>(
            path,
            requestOptions ?? options,
            cancellationToken
        );
    }

    public Task<BachsResponse<PayoutDestination>> UpdateAsync(
        string destinationId,
        UpdatePayoutDestinationRequest request,
        BachsRequestOptions requestOptions,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(destinationId);
        ArgumentNullException.ThrowIfNull(request);
        return BachsClient.PatchAsync<UpdatePayoutDestinationRequest, PayoutDestination>(
            $"v1/payouts/destinations/{Uri.EscapeDataString(destinationId)}",
            request,
            requestOptions,
            cancellationToken
        );
    }

    public Task<BachsResponse<object?>> DeleteAsync(
        string destinationId,
        BachsRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(destinationId);
        return BachsClient.DeleteAsync(
            $"v1/payouts/destinations/{Uri.EscapeDataString(destinationId)}",
            requestOptions,
            cancellationToken
        );
    }
}
