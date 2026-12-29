# Reference & Utility Client (Misc)

The Misc client provides reference and lookup utilities, such as listing supported currencies, querying financial institution / bank codes, and resolving recipient bank account names before initiating payouts.

- **Interface**: [`IMiscClient`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Clients/IMiscClient.cs)
- **Implementation**: [`MiscClient`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Clients/MiscClient.cs)
- **Property**: `client.Misc`
- **DI Service**: `services.AddBachsClient(...)` registers `IMiscClient` as a transient service.

> **Handling responses:** Every client method returns `BachsResponse<T>` and returns (rather than throws) on API errors (4xx/5xx). Always check `response.IsSuccessStatusCode` first: on **failure**, inspect `response.Error`/`response.StatusCode` and handle it (log it, retry, or surface it to the caller); on **success**, read the parsed payload from `response.Data`. Transport, timeout, circuit-breaker, and serialization failures still throw typed `Bachs.Exceptions` — see [Response Handling](../README.md#response-handling).

---

## Methods Overview

| Method | HTTP | Path | Description |
|---|---|---|---|
| [`GetSupportedCurrenciesAsync`](#1-list-supported-currencies) | `GET` | `/v1/currencies/supported` | Returns fiat and crypto currencies supported for processing and payouts. |
| [`GetBanksAsync`](#2-query-financial-institutions) | `GET` | `/v1/reference/banks?country={country}` | Retrieves financial institutions and central bank routing codes for a country. |
| [`ResolveBankAccountAsync`](#3-resolve-bank-account-name) | `POST` | `/v1/misc/bank-accounts/resolve` | Validates a bank account number and resolves the account holder's legal name. |

---

## Usage Examples

### 1. List Supported Currencies

```csharp
using Bachs.Clients;

var response = await client.Misc.GetSupportedCurrenciesAsync();
if (!response.IsSuccessStatusCode)
{
    // Handle the error: log it and take the appropriate action (return, retry, or surface it).
    // e.g. logger.LogError("Currency lookup failed ({StatusCode}): {Detail}", (int)response.StatusCode, response.Error?.Detail);
    return;
}

var currencies = response.Data;

Console.WriteLine("Supported Fiat Currencies:");
foreach (var cur in currencies.Fiat)
{
    Console.WriteLine($" - {cur}"); // e.g. USD, EUR, NGN, GBP
}

Console.WriteLine("Supported Crypto Currencies:");
foreach (var cur in currencies.Crypto)
{
    Console.WriteLine($" - {cur}"); // e.g. USDC_BASE, USDT_TRC20
}
```

---

### 2. Query Financial Institutions / Banks

Look up bank routing codes using `BachsCountry` (default is `BachsCountry.NG`):

```csharp
using Bachs.Models.Common;

var response = await client.Misc.GetBanksAsync(BachsCountry.NG);
if (!response.IsSuccessStatusCode)
{
    // Handle the error: log it and take the appropriate action (return, retry, or surface it).
    // e.g. logger.LogError("Bank lookup failed ({StatusCode}): {Detail}", (int)response.StatusCode, response.Error?.Detail);
    return;
}

var bankInfo = response.Data;

Console.WriteLine($"Country: {bankInfo.Country}");
foreach (var bank in bankInfo.Banks)
{
    Console.WriteLine($"Bank: {bank.Name} (Code: {bank.Code})");
}
```

---

### 3. Resolve Bank Account Name (Account Validation)

Validate that an account number belongs to the expected recipient before initiating a payout or saving a destination:

```csharp
using Bachs.Common;
using Bachs.Models.Misc;

var response = await client.Misc.ResolveBankAccountAsync(new ResolveBankAccountRequest
{
    AccountNumber = "0123456789",
    BankCode = "058" // GTBank
}, new BachsRequestOptions());
if (!response.IsSuccessStatusCode)
{
    // Handle the error: log it and take the appropriate action (return, retry, or surface it).
    // e.g. logger.LogError("Bank account resolution failed ({StatusCode}): {Detail}", (int)response.StatusCode, response.Error?.Detail);
    return;
}

var resolution = response.Data;

Console.WriteLine($"Account Number: {resolution.AccountNumber}");
Console.WriteLine($"Account Holder: {resolution.AccountName}");
Console.WriteLine($"Bank Code:      {resolution.BankCode}");
```

---

## Models

### [`BachsSupportedCurrencies`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Models/Misc/BachsSupportedCurrencies.cs)
- `Fiat` (`IReadOnlyList<BachsCurrency>`): Supported fiat currencies.
- `Crypto` (`IReadOnlyList<BachsCurrency>`): Supported cryptocurrency/network pairs.

### [`BachsBankInfo`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Models/Misc/BachsBankInfo.cs)
- `Country` (`string`): ISO 3166-1 alpha-2 country code (e.g. `NG`).
- `Banks` (`IReadOnlyList<BachsBank>`): Available banks and payment institutions.

### [`BachsBank`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Models/Misc/BachsBankInfo.cs)
- `Code` (`string`): Institutional sorting/routing code (e.g. `044`).
- `Name` (`string`): Commercial bank or financial institution name.

### [`ResolveBankAccountRequest`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Models/Misc/MiscModels.cs)
- `AccountNumber` (`string`): Account number to resolve.
- `BankCode` (`string`): Target bank's clearing code.

### [`ResolveBankAccountResponse`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Models/Misc/MiscModels.cs)
- `AccountNumber` (`string`): Account number verified.
- `AccountName` (`string`): Legal name registered to the account.
- `BankCode` (`string`): Bank code.
