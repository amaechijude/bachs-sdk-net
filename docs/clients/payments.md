# Payments & Charges Client

The Payments client provides access to captured transactions, settled charges, customer payment methods, and processing fees across all rails supported by Bachs.

- **Interface**: [`IPaymentsClient`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Clients/IPaymentsClient.cs)
- **Implementation**: [`PaymentsClient`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Clients/PaymentsClient.cs)
- **Property**: `client.Payments`
- **DI Service**: `services.AddBachsClient(...)` registers `IPaymentsClient` as a transient service.

> **Handling responses:** Every client method returns `BachsResponse<T>` and returns (rather than throws) on API errors (4xx/5xx). Always check `response.IsSuccessStatusCode` first: on **failure**, inspect `response.Error`/`response.StatusCode` and handle it (log it, retry, or surface it to the caller); on **success**, read the parsed payload from `response.Data`. Transport, timeout, circuit-breaker, and serialization failures still throw typed `Bachs.Exceptions` — see [Response Handling](../README.md#response-handling).

---

## Methods Overview

| Method | HTTP | Path | Description |
|---|---|---|---|
| [`GetAsync`](#1-retrieve-a-payment) | `GET` | `/v1/payments/{paymentId}` | Retrieves a payment record by its charge ID. |
| [`ListAsync`](#2-list-payments) | `GET` | `/v1/payments` | Lists payments with filtering by status and customer with pagination. |

---

## Usage Examples

### 1. Retrieve a Payment

```csharp
using Bachs.Clients;

var response = await client.Payments.GetAsync("ch_100200300");
if (!response.IsSuccessStatusCode)
{
    // Handle the error: log it and take the appropriate action (return, retry, or surface it).
    // e.g. logger.LogError("Payment lookup failed ({StatusCode}): {Detail}", (int)response.StatusCode, response.Error?.Detail);
    return;
}

var payment = response.Data;

Console.WriteLine($"Payment ID: {payment.Id}");
Console.WriteLine($"Status: {payment.Status}");                   // 'incomplete', 'succeeded', etc.
Console.WriteLine($"Amount: {payment.Amount} {payment.Currency}");
Console.WriteLine($"Payment Method: {payment.PaymentMethod?.Type}");
Console.WriteLine($"Fee: {payment.Fee} (VAT: {payment.Vat})");
Console.WriteLine($"Settlement Amount: {payment.SettlementAmount}");
```

---

### 2. List Payments with Filtering

```csharp
using Bachs.Models.Payments;

var response = await client.Payments.ListAsync(new ListPaymentsOptions
{
    Status = "succeeded",
    CustomerId = "cus_123456789",
    Limit = 25
});
if (!response.IsSuccessStatusCode)
{
    // Handle the error: log it and take the appropriate action (return, retry, or surface it).
    // e.g. logger.LogError("Payment list request failed ({StatusCode}): {Detail}", (int)response.StatusCode, response.Error?.Detail);
    return;
}

var payments = response.Data;

foreach (var tx in payments.Items)
{
    Console.WriteLine($"Charge {tx.Id}: {tx.Amount} {tx.Currency} ({tx.Status}) at {tx.TransactionDateOffset:g}");
}
```

---

## Models

### [`Payment`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Models/Payments/Payment.cs)
- `Id` (`string`): Unique charge identifier (e.g. `ch_...`).
- `Reference` (`string`): Merchant's reference for the charge, if supplied.
- `Status` (`string`): Charge status (e.g. `incomplete`, `succeeded`).
- `Substatus` (`string?`): Additional status detail, if any.
- `FailureMessage` (`string?`): Failure message when the charge failed.
- `IsRefundable` (`bool`): Whether the charge can currently be refunded.
- `Amount` (`BachsPrice`): Amount requested, in `Currency` (defaults to `BachsPrice.Zero` on `null`).
- `Currency` (`BachsCurrency`): Charge currency code (e.g. `BachsCurrency.USD`, `BachsCurrency.NGN`).
- `CustomerName` (`string?`): Customer's name.
- `CustomerEmail` (`string?`): Customer's email address.
- `AmountPaid` (`BachsPrice`): Amount paid so far.
- `AmountRemaining` (`BachsPrice`): Amount still outstanding.
- `SettlementAmount` (`BachsPrice`): Settlement amount.
- `SettlementCurrency` (`BachsCurrency?`): Settlement currency code.
- `Fee` (`BachsPrice`): Processing fee.
- `Vat` (`BachsPrice`): VAT on the fee.
- `PlatformFee` (`BachsPrice`): Platform fee, if applicable.
- `DestinationAmount` (`BachsPrice`): Amount sent to the destination, if applicable.
- `FeePaidBy` (`string?`): Who bears the fee (e.g. `merchant`), if specified.
- `Meta` (`JsonElement?`): Merchant-supplied metadata.
- `TransactionDate` (`string`) / `TransactionDateOffset` (`DateTimeOffset?`): Charge creation date string and parsed UTC/invariant offset.
- `CompletedAt` (`string?`) / `CompletedAtOffset` (`DateTimeOffset?`): Charge completion date string and parsed UTC/invariant offset.
- `PaymentMethod` (`BachsPaymentMethod?`): Payment method used, or `null` if none was selected yet.
- `Description` (`string?`): Payment narration, when present.
- `Source` (`BachsChargeSource?`): Origin of the charge.
- `Outcome` (`BachsChargeOutcome?`): Summary of the charge's monetary outcome.

### [`BachsPaymentMethod`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Models/Payments/Payment.cs)
- `Type` (`string`): Method type (e.g. `ngn_card`, `ngn_bank_transfer`).
- `Brand` (`string?`): Card brand (e.g. `mastercard`); `null` for non-card methods.
- `Last4` (`string?`): Last four card digits; `null` for non-card methods.

### [`BachsChargeSource`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Models/Payments/Payment.cs)
- `Type` (`string`): Source type (e.g. `api`).
- `CheckoutId` (`string`): Checkout session identifier (e.g. `chk_...`).
- `Reference` (`string`): Merchant reference associated with the source.

### [`BachsChargeOutcome`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Models/Payments/Payment.cs)
- `AmountPaid` (`BachsPrice`): Amount paid.
- `AmountRemaining` (`BachsPrice`): Amount still outstanding.
- `RefundedAmount` (`BachsPrice`): Amount refunded so far.
- `IsRefundable` (`bool`): Whether the charge can currently be refunded.

### [`ListPaymentsOptions`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Models/Payments/ListPaymentsOptions.cs)
- `CustomerId` (`string?`): Filter by customer ID.
- `Status` (`string?`): Filter by payment status.
- Inherits pagination properties (`Limit`, `Offset`) from `BachsListRequestOptions`.

---

## Associated Webhooks

- `collection.succeeded`: Fired when a payment is captured and cleared.
- `collection.failed`: Fired when an attempted payment charge fails or declines.
