using System.Text.Json;

namespace Bachs.Models.Payments;

/// <summary>
/// A paginated list of items returned by the Bachs API.
/// </summary>
/// <typeparam name="T">The type of each item in the page.</typeparam>
public sealed record BachsPagedResponse<T>
{
    /// <summary>Gets the items in the current page.</summary>
    public IReadOnlyList<T> Items { get; init; } = [];

    /// <summary>Gets the pagination metadata for this page.</summary>
    public required BachsPagination Pagination { get; init; }
}

/// <summary>
/// Pagination metadata for a list response.
/// </summary>
public sealed record BachsPagination
{
    /// <summary>Gets the cursor for the next page, or <c>null</c> if there is none.</summary>
    public string? NextCursor { get; init; }

    /// <summary>Gets the cursor for the previous page, or <c>null</c> if there is none.</summary>
    public string? PrevCursor { get; init; }

    /// <summary>Gets whether more items are available after this page.</summary>
    public bool HasMore { get; init; }

    /// <summary>Gets the maximum number of items requested per page.</summary>
    public int Limit { get; init; }

    /// <summary>Gets the number of items skipped.</summary>
    public int Offset { get; init; }

    /// <summary>Gets the number of items returned in this page.</summary>
    public int Returned { get; init; }

    /// <summary>Gets the total number of items matching the query.</summary>
    public int Total { get; init; }
}

/// <summary>
/// A charge (payment attempt) made through the Bachs API.
/// </summary>
public sealed record BachsCharge
{
    /// <summary>Gets the unique charge identifier (e.g. <c>ch_...</c>).</summary>
    public required string Id { get; init; }

    /// <summary>Gets the merchant's reference for the charge, if one was supplied.</summary>
    public string? Reference { get; init; }

    /// <summary>Gets the charge status (e.g. <c>incomplete</c>, <c>succeeded</c>).</summary>
    public required string Status { get; init; }

    /// <summary>Gets additional detail about the status, if any.</summary>
    public string? Substatus { get; init; }

    /// <summary>Gets the failure message when the charge failed.</summary>
    public string? FailureMessage { get; init; }

    /// <summary>Gets whether the charge can currently be refunded.</summary>
    public bool IsRefundable { get; init; }

    /// <summary>Gets the amount requested, in <see cref="Currency"/>.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the amount paid so far.</summary>
    public decimal AmountPaid { get; init; }

    /// <summary>Gets the amount still outstanding.</summary>
    public decimal AmountRemaining { get; init; }

    /// <summary>Gets the amount settled to the merchant, in <see cref="SettlementCurrency"/>.</summary>
    public decimal? SettlementAmount { get; init; }

    /// <summary>Gets the fee charged.</summary>
    public decimal? Fee { get; init; }

    /// <summary>Gets the VAT charged on the fee.</summary>
    public decimal? Vat { get; init; }

    /// <summary>Gets the platform fee, if applicable.</summary>
    public decimal? PlatformFee { get; init; }

    /// <summary>Gets the amount sent to the destination, if applicable.</summary>
    public decimal? DestinationAmount { get; init; }

    /// <summary>Gets the ISO currency code the customer pays in.</summary>
    public required string Currency { get; init; }

    /// <summary>Gets the ISO currency code used for settlement.</summary>
    public string? SettlementCurrency { get; init; }

    /// <summary>Gets who bears the fee (e.g. <c>merchant</c>), if specified.</summary>
    public string? FeePaidBy { get; init; }

    /// <summary>Gets the customer's name.</summary>
    public string? CustomerName { get; init; }

    /// <summary>Gets the customer's email address.</summary>
    public string? CustomerEmail { get; init; }

    /// <summary>Gets the merchant-supplied metadata.</summary>
    public JsonElement? Meta { get; init; }

    /// <summary>Gets the free-text description of the charge.</summary>
    public string? Description { get; init; }

    /// <summary>Gets when the charge was created.</summary>
    public DateTimeOffset TransactionDate { get; init; }

    /// <summary>Gets when the charge completed, or <c>null</c> if it has not.</summary>
    public DateTimeOffset? CompletedAt { get; init; }

    /// <summary>Gets the payment method used, or <c>null</c> if none was selected yet.</summary>
    public BachsPaymentMethod? PaymentMethod { get; init; }

    /// <summary>Gets where the charge originated.</summary>
    public BachsChargeSource? Source { get; init; }

    /// <summary>Gets the payment outcome summary.</summary>
    public BachsChargeOutcome? Outcome { get; init; }
}

/// <summary>
/// The payment method used for a charge.
/// </summary>
public sealed record BachsPaymentMethod
{
    /// <summary>Gets the method type (e.g. <c>ngn_card</c>, <c>ngn_bank_transfer</c>).</summary>
    public required string Type { get; init; }

    /// <summary>Gets the card brand (e.g. <c>mastercard</c>); <c>null</c> for non-card methods.</summary>
    public string? Brand { get; init; }

    /// <summary>Gets the last four card digits; <c>null</c> for non-card methods.</summary>
    public string? Last4 { get; init; }
}

/// <summary>
/// Describes where a charge originated.
/// </summary>
public sealed record BachsChargeSource
{
    /// <summary>Gets the source type (e.g. <c>api</c>).</summary>
    public required string Type { get; init; }

    /// <summary>Gets the checkout session identifier (e.g. <c>chk_...</c>).</summary>
    public string? CheckoutId { get; init; }

    /// <summary>Gets the merchant reference associated with the source.</summary>
    public string? Reference { get; init; }
}

/// <summary>
/// Summarizes the monetary outcome of a charge.
/// </summary>
public sealed record BachsChargeOutcome
{
    /// <summary>Gets the amount paid.</summary>
    public decimal AmountPaid { get; init; }

    /// <summary>Gets the amount still outstanding.</summary>
    public decimal AmountRemaining { get; init; }

    /// <summary>Gets the amount refunded so far.</summary>
    public decimal RefundedAmount { get; init; }

    /// <summary>Gets whether the charge can currently be refunded.</summary>
    public bool IsRefundable { get; init; }
}
