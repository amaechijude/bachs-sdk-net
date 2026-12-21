using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Bachs.Models.Common;

namespace Bachs.Models.Payments;

/// <summary>
/// Represents a payment or charge collected in Bachs.
/// </summary>
public sealed record Payment
{
    /// <summary>Gets the merchant's reference for the charge, if one was supplied.</summary>
    [JsonPropertyName("reference")]
    public string Reference { get; init; } = string.Empty;

    /// <summary>Gets the unique charge identifier (e.g. <c>ch_...</c>).</summary>
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    /// <summary>Gets the charge status (e.g. <c>incomplete</c>, <c>succeeded</c>).</summary>
    [JsonPropertyName("status")]
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets additional detail about the status, if any.</summary>
    [JsonPropertyName("substatus")]
    public string? Substatus { get; init; }

    /// <summary>Gets the failure message when the charge failed.</summary>
    [JsonPropertyName("failure_message")]
    public string? FailureMessage { get; init; }

    /// <summary>Gets whether the charge can currently be refunded.</summary>
    [JsonPropertyName("is_refundable")]
    public bool IsRefundable { get; init; } = false;

    /// <summary>Gets the amount requested, in <see cref="Currency"/>.</summary>
    [JsonPropertyName("amount")]
    public BachsPrice Amount { get; init; }

    /// <summary>Gets the customer's name.</summary>
    [JsonPropertyName("customer_name")]
    public string? CustomerName { get; init; }

    /// <summary>Gets the customer's email address.</summary>
    [JsonPropertyName("customer_email")]
    public string? CustomerEmail { get; init; }

    /// <summary>Gets the amount paid so far.</summary>
    [JsonPropertyName("amount_paid")]
    public BachsPrice AmountPaid { get; init; }

    /// <summary>Gets the amount still outstanding.</summary>
    [JsonPropertyName("amount_remaining")]
    public BachsPrice AmountRemaining { get; init; }

    /// <summary>Gets the amount settled to the merchant, in <see cref="SettlementCurrency"/>.</summary>
    [JsonPropertyName("settlement_amount")]
    public BachsPrice SettlementAmount { get; init; }

    /// <summary>Gets the fee charged.</summary>
    [JsonPropertyName("fee")]
    public BachsPrice Fee { get; init; }

    /// <summary>Gets the VAT charged on the fee.</summary>
    [JsonPropertyName("vat")]
    public BachsPrice Vat { get; init; }

    /// <summary>Gets the ISO currency code the customer pays in.</summary>
    [JsonPropertyName("currency")]
    public BachsCurrency Currency { get; init; }

    /// <summary>Gets the ISO currency code used for settlement.</summary>
    [JsonPropertyName("settlement_currency")]
    public BachsCurrency? SettlementCurrency { get; init; }

    /// <summary>Gets the platform fee, if applicable.</summary>
    [JsonPropertyName("platform_fee")]
    public BachsPrice PlatformFee { get; init; }

    /// <summary>Gets the amount sent to the destination, if applicable.</summary>
    [JsonPropertyName("destination_amount")]
    public BachsPrice DestinationAmount { get; init; }

    /// <summary>Gets who bears the fee (e.g. <c>merchant</c>), if specified.</summary>
    [JsonPropertyName("fee_paid_by")]
    public string? FeePaidBy { get; init; }

    /// <summary>Gets the merchant-supplied metadata.</summary>
    [JsonPropertyName("meta")]
    public JsonElement? Meta { get; init; }

    /// <summary>Gets string date when the charge was created.</summary>
    [JsonPropertyName("transaction_date")]
    public string TransactionDate { get; init; } = string.Empty;

    [JsonIgnore]
    public DateTimeOffset? TransactionDateOffset =>
        DateTimeOffset.TryParse(
            TransactionDate,
            CultureInfo.InvariantCulture,
            DateTimeStyles.RoundtripKind | DateTimeStyles.AssumeUniversal,
            out var result
        )
            ? result
            : null;

    /// <summary>Gets when the charge completed, or <c>null</c> if it has not.</summary>
    [JsonPropertyName("completed_at")]
    public string? CompletedAt { get; init; }

    [JsonIgnore]
    public DateTimeOffset? CompletedAtOffset =>
        DateTimeOffset.TryParse(
            CompletedAt,
            CultureInfo.InvariantCulture,
            DateTimeStyles.RoundtripKind | DateTimeStyles.AssumeUniversal,
            out var result
        )
            ? result
            : null;

    /// <summary>Gets the payment method used, or <c>null</c> if none was selected yet.</summary>
    [JsonPropertyName("payment_method")]
    public BachsPaymentMethod? PaymentMethod { get; init; }

    /// <summary>
    /// The payment narration, when there is one. For a bank transfer this is the sender's description, which is often blank.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>Gets where the charge originated.</summary>
    [JsonPropertyName("source")]
    public BachsChargeSource? Source { get; init; }

    /// <summary>Gets the payment outcome summary.</summary>
    [JsonPropertyName("outcome")]
    public BachsChargeOutcome? Outcome { get; init; }
}

/// <summary>
/// The payment method used for a charge.
/// </summary>
public sealed record BachsPaymentMethod
{
    /// <summary>Gets the method type (e.g. <c>ngn_card</c>, <c>ngn_bank_transfer</c>).</summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets the card brand (e.g. <c>mastercard</c>); <c>null</c> for non-card methods.</summary>
    [JsonPropertyName("brand")]
    public string? Brand { get; init; }

    /// <summary>Gets the last four card digits; <c>null</c> for non-card methods.</summary>
    [JsonPropertyName("last4")]
    public string? Last4 { get; init; }
}

/// <summary>
/// Describes where a charge originated.
/// </summary>
public sealed record BachsChargeSource
{
    /// <summary>Gets the source type (e.g. <c>api</c>).</summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets the checkout session identifier (e.g. <c>chk_...</c>).</summary>
    [JsonPropertyName("checkout_id")]
    public string CheckoutId { get; init; } = string.Empty;

    /// <summary>Gets the merchant reference associated with the source.</summary>
    [JsonPropertyName("reference")]
    public string Reference { get; init; } = string.Empty;
}

/// <summary>
/// Summarizes the monetary outcome of a charge.
/// </summary>
public sealed record BachsChargeOutcome
{
    /// <summary>Gets the amount paid.</summary>
    [JsonPropertyName("amount_paid")]
    public BachsPrice AmountPaid { get; init; }

    /// <summary>Gets the amount still outstanding.</summary>
    [JsonPropertyName("amount_remaining")]
    public BachsPrice AmountRemaining { get; init; }

    /// <summary>Gets the amount refunded so far.</summary>
    [JsonPropertyName("refunded_amount")]
    public BachsPrice RefundedAmount { get; init; }

    /// <summary>Gets whether the charge can currently be refunded.</summary>
    [JsonPropertyName("is_refundable")]
    public bool IsRefundable { get; init; }
}
