using System.Text.Json;
using System.Text.Json.Serialization;
using Bachs.Common;
using Bachs.Models.Common;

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

/// <summary>
/// Represents a payment or charge collected in Bachs.
/// </summary>
public sealed record Payment
{
    /// <summary>
    /// Current status of the payment (e.g. <c>succeeded</c>).
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; init; } = string.Empty;

    /// <summary>
    /// Total amount of the payment, as a decimal string in <see cref="Currency"/> (e.g. <c>10.00</c>).
    /// </summary>
    [JsonPropertyName("amount")]
    public BachsPrice Amount { get; init; }

    /// <summary>
    /// Full name of the customer who made the payment.
    /// </summary>
    [JsonPropertyName("customer_name")]
    public string CustomerName { get; init; } = string.Empty;

    /// <summary>
    /// Email address of the customer who made the payment.
    /// </summary>
    [JsonPropertyName("customer_email")]
    public string CustomerEmail { get; init; } = string.Empty;

    /// <summary>
    /// ISO 4217 currency code of the payment (e.g. <c>USD</c>) <see cref="BachsCurrency"/>.
    /// </summary>
    [JsonPropertyName("currency")]
    public BachsCurrency Currency { get; init; } = BachsCurrency.USD;

    /// <summary>
    /// Merchant-supplied reference for the payment, typically an order number (e.g. <c>order_9876</c>).
    /// </summary>
    [JsonPropertyName("reference")]
    public string? Reference { get; init; }

    /// <summary>
    /// Unique identifier of the payment (e.g. <c>chrg_1a2b3c4d5e</c>).
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// Why the payment failed, in words you can show your customer. Null unless status is failed.
    /// </summary>
    [JsonPropertyName("failure_message")]
    public string? FailureMessage { get; init; }

    /// <summary>
    /// Indicates whether the payment can currently be refunded.
    /// </summary>
    [JsonPropertyName("is_refundable")]
    public bool? IsRefundable { get; init; }

    /// <summary>
    /// Amount that has been paid so far, as a decimal string in <see cref="BachsPrice"/>.
    /// </summary>
    [JsonPropertyName("amount_paid")]
    public BachsPrice? AmountPaid { get; init; }

    /// <summary>
    /// Amount still outstanding, as a decimal string in <see cref="BachsPrice"/>.
    /// </summary>
    [JsonPropertyName("amount_remaining")]
    public BachsPrice? AmountRemaining { get; init; }

    /// <summary>
    /// Amount that will be settled to the merchant, as a decimal string in <see cref="SettlementCurrency"/>.
    /// </summary>
    [JsonPropertyName("settlement_amount")]
    public BachsPrice? SettlementAmount { get; init; }

    /// <summary>
    /// ISO 4217 currency code in which the payment is settled (e.g. <c>USD</c>).
    /// </summary>
    [JsonPropertyName("settlement_currency")]
    public BachsCurrency SettlementCurrency { get; init; } = BachsCurrency.USD;

    /// <summary>
    /// Processing fee charged for the payment, as a decimal string.
    /// </summary>
    [JsonPropertyName("fee")]
    public BachsPrice Fee { get; init; }

    /// <summary>
    /// VAT applied to the fee, as a decimal string, or <c>null</c> if not applicable.
    /// </summary>
    [JsonPropertyName("vat")]
    public string? Vat { get; init; }

    /// <summary>
    /// Optional custom metadata attached to the payment, or <c>null</c> if none was provided.
    /// </summary>
    [JsonPropertyName("meta")]
    public JsonElement? Meta { get; init; }

    /// <summary>
    /// Date and time (UTC) when the payment transaction was created.
    /// </summary>
    [JsonPropertyName("transaction_date")]
    public DateTimeOffset? TransactionDate { get; init; }

    /// <summary>
    /// Date and time (UTC) when the payment was completed, or <c>null</c> if it has not completed.
    /// </summary>
    [JsonPropertyName("completed_at")]
    public DateTimeOffset? CompletedAt { get; init; }

    /// <summary>
    /// The fee charged by the platform for processing the payment.
    /// </summary>
    [JsonPropertyName("platform_fee")]
    public BachsPrice? PlatformFee { get; init; }

    /// <summary>
    /// On a destination charge stated share-first, the amount the connected account receives, as a decimal string. Null on every other payment, including one whose split was stated fee-first.
    /// </summary>
    [JsonPropertyName("destination_amount")]
    public BachsPrice? DestinationAmount { get; init; }

    /// <summary>
    /// How the payment was made. null when not recorded.
    /// </summary>
    [JsonPropertyName("payment_method")]
    public PaymentMethod? PaymentMethod { get; init; }

    /// <summary>
    /// Where the payment came from. null when there is no channel, checkout or reference, as on a virtual account deposit
    /// </summary>
    [JsonPropertyName("source")]
    public PaymentSource? Source { get; init; }

    /// <summary>
    /// The payment narration, when there is one. For a bank transfer this is the sender's description, which is often blank.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Who Bachs's processing fee came from on this charge. merchant means it came out of the charge itself. platform means the platform's own balance covered it. Null until the charge settles, because the outcome is not decided before then.
    ///Available options: merchant, platform
    /// </summary>
    [JsonPropertyName("fee_paid_by")]
    public string? FeePaidBy { get; init; }
}

public sealed record PaymentMethod
{
    /// <summary>
    /// The payment rail, lowercased. A virtual account deposit or a checkout bank transfer in naira is ngn_bank_transfer
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    /// <summary>
    /// The brand of the payment method, lowercased. For example, a Visa card will have brand visa. A Mastercard will have brand mastercard.
    /// </summary>
    [JsonPropertyName("brand")]
    public string? Brand { get; init; }

    /// <summary>
    /// Last four digits of the payment method, if applicable (e.g., for card payments).
    /// </summary>
    [JsonPropertyName("last4")]
    public string? Last4 { get; init; }
}

public sealed record PaymentSource
{
    /// <summary>
    /// The channel the payment came through.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    /// <summary>
    /// The checkout that created the payment. Absent or null for a virtual account deposit.
    /// </summary>
    [JsonPropertyName("checkout_id")]
    public string? CheckoutId { get; init; }

    /// <summary>
    /// Your checkout reference, when one was supplied.
    /// </summary>
    [JsonPropertyName("reference")]
    public string? Reference { get; init; }
}
