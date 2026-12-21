# Balances & Payout Schedule Settings Client

The Balances client allows you to inspect account funds across all supported currencies, checking available, pending, and reserve balances, as well as configuring automated payout schedule preferences.

- **Interface**: [`IBalancesClient`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Clients/IBalancesClient.cs)
- **Implementation**: [`BalancesClient`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Clients/BalancesClient.cs)
- **Property**: `client.Balances`
- **DI Service**: `services.AddBachsClient(...)` registers `IBalancesClient` as a transient service.

> **Handling responses:** Every client method returns `BachsResponse<T>` and returns (rather than throws) on API errors (4xx/5xx). Always check `response.IsSuccessStatusCode` first: on **failure**, inspect `response.Error`/`response.StatusCode` and handle it (log it, retry, or surface it to the caller); on **success**, read the parsed payload from `response.Data`. Transport, timeout, circuit-breaker, and serialization failures still throw typed `Bachs.Exceptions` — see [Response Handling](../README.md#response-handling).

---

## Methods Overview

| Method | HTTP | Path | Description |
|---|---|---|---|
| [`GetBalancesAsync`](#1-retrieve-account-balances) | `GET` | `/v1/balances` | Retrieves multi-currency ledger balances (available, pending, reserve) and reserve releases. |
| [`GetSettingsAsync`](#2-retrieve-balance-settings) | `GET` | `/v1/balance_settings` | Retrieves automatic payout schedule settings per currency. |
| [`UpdateSettingsAsync`](#3-update-balance-settings) | `POST` | `/v1/balance_settings` | Updates automatic payout schedule settings per currency. |

---

## Usage Examples

### 1. Retrieve Account Balances

```csharp
using Bachs.Clients;

var response = await client.Balances.GetBalancesAsync();
if (!response.IsSuccessStatusCode)
{
    // Handle the error: log it and take the appropriate action (return, retry, or surface it).
    // e.g. logger.LogError("Balance lookup failed ({StatusCode}): {Detail}", (int)response.StatusCode, response.Error?.Detail);
    return;
}

var balance = response.Data;

Console.WriteLine($"Account: {balance.AccountId}");
Console.WriteLine($"Total Consolidated (USD): ${balance.TotalBalanceUsd}");

foreach (var entry in balance.Balances)
{
    Console.WriteLine($"[{entry.Currency}]");
    Console.WriteLine($"  Available: {entry.AvailableBalance}");
    Console.WriteLine($"  Pending:   {entry.PendingBalance}");
    Console.WriteLine($"  Reserve:   {entry.ReserveBalance}");
}
```

#### Querying for a Connect Account:
```csharp
using Bachs.Common;

// Check balance of a connected merchant
var response = await client.Balances.GetBalancesAsync(new BachsRequestOptions
{
    AccountId = "acc_merchant_456"
});
if (!response.IsSuccessStatusCode)
{
    // Handle the error: log it and take the appropriate action (return, retry, or surface it).
    // e.g. logger.LogError("Merchant balance lookup failed ({StatusCode}): {Detail}", (int)response.StatusCode, response.Error?.Detail);
    return;
}

var merchantBalance = response.Data;
```

---

### 2. Retrieve Balance Settings

```csharp
var response = await client.Balances.GetSettingsAsync();
if (!response.IsSuccessStatusCode)
{
    // Handle the error: log it and take the appropriate action (return, retry, or surface it).
    // e.g. logger.LogError("Balance settings lookup failed ({StatusCode}): {Detail}", (int)response.StatusCode, response.Error?.Detail);
    return;
}

var settings = response.Data;

foreach (var (currency, schedule) in settings.ScheduleByCurrency)
{
    Console.WriteLine($"[{currency}] Interval: {schedule.Interval}, Payout Currency: {schedule.PayoutCurrency}");
    Console.WriteLine($"  Next Run: {schedule.NextRunAt}");
}
```

---

### 3. Update Balance Settings

```csharp
using Bachs.Common;
using Bachs.Models.Balances;
using Bachs.Models.Common;

var response = await client.Balances.UpdateSettingsAsync(new BalanceSettings
{
    ScheduleByCurrency = new Dictionary<BachsCurrency, PayoutSchedule>
    {
        [BachsCurrency.NGN] = new PayoutSchedule
        {
            Currency = BachsCurrency.NGN,
            PayoutCurrency = BachsCurrency.NGN,
            Interval = "daily",
            MinimumAmount = 50000.00m
        }
    }
}, new BachsRequestOptions());
if (!response.IsSuccessStatusCode)
{
    // Handle the error: log it and take the appropriate action (return, retry, or surface it).
    // e.g. logger.LogError("Balance settings update failed ({StatusCode}): {Detail}", (int)response.StatusCode, response.Error?.Detail);
    return;
}

var updated = response.Data;

Console.WriteLine($"Updated schedules: {updated.ScheduleByCurrency.Count}");
```

> **Note:** Low-balance alerts can also emit the `balance_alert.triggered` webhook event — see [Webhooks](webhooks.md) for handling `BalanceAlertTriggeredEvent` / `BalanceAlertEventData`.

---

## Models

### [`Balance`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Models/Balances/Balance.cs)
- `AccountId` (`string`): Identifier of the account holding these balances.
- `Balances` (`IReadOnlyList<CurrencyBalance>`): Per-currency balance breakdowns.
- `TotalBalanceUsd` (`BachsPrice`): Consolidated balance converted to USD.
- `PendingSettlementsByDay` (`JsonElement?`): Raw pending settlement breakdown by day, if returned.
- `ReserveReleaseByDay` (`IReadOnlyList<ReserveReleaseByDay>`): Scheduled reserve releases by day.

### [`CurrencyBalance`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Models/Balances/Balance.cs)
- `Currency` (`BachsCurrency`): Currency code (e.g. `BachsCurrency.USD`, `BachsCurrency.NGN`).
- `AvailableBalance` (`BachsPrice`): Liquid funds available immediately for payouts or conversions.
- `PendingBalance` (`BachsPrice`): In-transit settlements from recent customer charges.
- `ReserveBalance` (`BachsPrice`): Funds held in reserve (defaults to `BachsPrice.Zero`).

### [`ReserveReleaseByDay`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Models/Balances/Balance.cs)
- `Date` (`DateTimeOffset`): Scheduled release date.
- `Currency` (`BachsCurrency`): Currency code.
- `Total` (`BachsPrice`): Total amount releasing on `Date`.

### [`BalanceSettings`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Models/Balances/Balance.cs)
- `ScheduleByCurrency` (`IReadOnlyDictionary<BachsCurrency, PayoutSchedule>`): Automatic payout schedules keyed by currency.

### [`PayoutSchedule`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Models/Balances/Balance.cs)
- `Currency` (`BachsCurrency`): Source balance currency.
- `PayoutCurrency` (`BachsCurrency`): Target payout currency.
- `Interval` (`string`): Automation cadence (e.g. `manual`, `daily`, `weekly`, `monthly`).
- `WeeklyPayoutDays` (`IReadOnlyList<string>?`): Days of the week for weekly schedules.
- `MonthlyPayoutDays` (`IReadOnlyList<int>?`): Days of the month for monthly schedules.
- `AnchorHourUtc` (`int?`): UTC hour when scheduled payouts run.
- `MinimumAmount` (`BachsPrice?`): Minimum balance required to trigger a payout.
- `NextRunAt` (`DateTimeOffset?`): Next scheduled payout timestamp.
- `LastRunAt` (`DateTimeOffset?`): Most recent payout execution timestamp.
- `LastWithdrawalId` (`string?`): Identifier of the most recent withdrawal.
- `DisabledReason` (`string?`): Reason the schedule is disabled, if applicable.
