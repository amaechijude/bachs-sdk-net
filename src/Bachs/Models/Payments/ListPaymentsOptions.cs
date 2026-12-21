using Bachs.Common;

namespace Bachs.Models.Payments;

/// <summary>
/// Options for listing payments.
/// </summary>
public sealed class ListPaymentsOptions : BachsListRequestOptions
{
    /// <summary>
    /// Filter by customer ID.
    /// </summary>
    public string? CustomerId { get; set; }

    /// <summary>
    /// Filter by payment status.
    /// </summary>
    public string? Status { get; set; }

    public override IDictionary<string, string> ToQueryParameters()
    {
        var parameters = base.ToQueryParameters();
        if (!string.IsNullOrWhiteSpace(CustomerId))
        {
            parameters["customer_id"] = CustomerId;
        }
        if (!string.IsNullOrWhiteSpace(Status))
        {
            parameters["status"] = Status;
        }
        return parameters;
    }
}
