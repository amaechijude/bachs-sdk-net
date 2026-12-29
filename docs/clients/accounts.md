# Connected Accounts (Bachs Connect) Client

The Accounts client manages multi-party marketplaces, platforms, and merchant onboarding via Bachs Connect. Create connected accounts, generate hosted onboarding links, query sub-account status, and inspect self-profile information.

- **Interface**: [`IAccountsClient`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Clients/IAccountsClient.cs)
- **Implementation**: [`AccountsClient`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Clients/AccountsClient.cs)
- **Property**: `client.Accounts`
- **DI Service**: `services.AddBachsClient(...)` registers `IAccountsClient` as a transient service.

> **Handling responses:** Every client method returns `BachsResponse<T>` and returns (rather than throws) on API errors (4xx/5xx). Always check `response.IsSuccessStatusCode` first: on **failure**, inspect `response.Error`/`response.StatusCode` and handle it (log it, retry, or surface it to the caller); on **success**, read the parsed payload from `response.Data`. Transport, timeout, circuit-breaker, and serialization failures still throw typed `Bachs.Exceptions` — see [Response Handling](../README.md#response-handling).

---

## Methods Overview

| Method | HTTP | Path | Description |
|---|---|---|---|
| [`CreateAsync`](#1-create-a-connected-account) | `POST` | `/v1/accounts` | Registers a new connected account (sub-account). |
| [`GetAsync`](#2-retrieve-a-connected-account) | `GET` | `/v1/accounts/{accountId}` | Retrieves account status and capabilities. |
| [`ListAsync`](#3-list-connected-accounts) | `GET` | `/v1/accounts` | Lists connected accounts with pagination. |
| [`UpdateAsync`](#4-update-a-connected-account) | `POST` | `/v1/accounts/{accountId}` | Modifies account contact or business details. |
| [`CreateAccountLinkAsync`](#5-generate-onboarding-link) | `POST` | `/v1/accounts/{accountId}/account-links` | Generates a hosted URL for merchant onboarding or identity verification. |
| [`GetMeAsync`](#6-retrieve-current-account-profile) | `GET` | `/v1/accounts/me` | Inspects the platform or current authenticated account profile. |

---

## Usage Examples

### 1. Create a Connected Account

Create a merchant account for your marketplace:

```csharp
using Bachs.Clients;
using Bachs.Common;
using Bachs.Models.Accounts;

var request = new CreateAccountRequest
{
    Type = "standard", // 'standard', 'custom', 'express'
    Country = "NG",
    Email = "vendor@shopmarketplace.com",
    BusinessName = "Lagos Artisan Roasters",
    Capabilities = new List<string> { "transfers", "payouts" }
};
var requestOptions = new BachsRequestOptions
{
    IdempotencyKey = "onboard_vendor_4819",
    ScopedApiKey = "sk_live_acount_create_key"
};

var response = await client.Accounts.CreateAsync(request, requestOptions);


if (!response.IsSuccessStatusCode)
{
    // Handle the error: log it and take the appropriate action (return, retry, or surface it).
    // e.g. logger.LogError("Connected account creation failed ({StatusCode}): {Detail}", (int)response.StatusCode, response.Error?.Detail);
    return;
}

var account = response.Data;

Console.WriteLine($"Connected Account ID: {account.Id}");
```

---

### 2. Generate Onboarding Link (Hosted KYC)

Redirect the merchant to Bachs's hosted onboarding flow to securely collect banking, tax, and KYC identity documents:

```csharp
using Bachs.Common;

var response = await client.Accounts.CreateAccountLinkAsync(account.Id, new CreateAccountLinkRequest
{
    Type = "onboarding",
    ReturnUrl = "https://marketplace.com/onboarding/complete",
    RefreshUrl = "https://marketplace.com/onboarding/refresh"
}, new BachsRequestOptions());
if (!response.IsSuccessStatusCode)
{
    // Handle the error: log it and take the appropriate action (return, retry, or surface it).
    // e.g. logger.LogError("Account onboarding link creation failed ({StatusCode}): {Detail}", (int)response.StatusCode, response.Error?.Detail);
    return;
}

var link = response.Data;

Console.WriteLine($"Direct merchant to: {link.Url}");
Console.WriteLine($"Link expires at: {link.ExpiresAt}");
```

---

### 3. Retrieve a Connected Account

```csharp
var response = await client.Accounts.GetAsync("acc_100200300");
if (!response.IsSuccessStatusCode)
{
    // Handle the error: log it and take the appropriate action (return, retry, or surface it).
    // e.g. logger.LogError("Connected account lookup failed ({StatusCode}): {Detail}", (int)response.StatusCode, response.Error?.Detail);
    return;
}

var details = response.Data;

Console.WriteLine($"Business: {details.BusinessName}");
Console.WriteLine($"Type: {details.Type}");
Console.WriteLine($"Country: {details.Country}");
```

---

### 4. Acting on Behalf of a Connected Account

Once onboarded, execute operations (such as creating checkout sessions or requesting payouts) on their behalf using `BachsRequestOptions.AccountId`:

```csharp
using Bachs.Common;
using Bachs.Models.Checkout;
using Bachs.Models.Common;

var response = await client.CheckoutSessions.CreateAsync(new CreateCheckoutSessionRequest
{
    Pricing = new CheckoutPricingRequest { Currency = BachsCurrency.USD, Amount = 100.00m }, // Currency defaults to BachsCurrency.USD
    SuccessUrl = "https://shop.com/success",
    CancelUrl = "https://shop.com/cancel"
}, new BachsRequestOptions
{
    AccountId = account.Id // Routes request to this sub-account
});
if (!response.IsSuccessStatusCode)
{
    // Handle the error: log it and take the appropriate action (return, retry, or surface it).
    // e.g. logger.LogError("Merchant checkout session creation failed ({StatusCode}): {Detail}", (int)response.StatusCode, response.Error?.Detail);
    return;
}

var merchantSession = response.Data;
```

---

### 5. Inspect Self / Platform Profile

```csharp
var response = await client.Accounts.GetMeAsync();
if (!response.IsSuccessStatusCode)
{
    // Handle the error: log it and take the appropriate action (return, retry, or surface it).
    // e.g. logger.LogError("Current account lookup failed ({StatusCode}): {Detail}", (int)response.StatusCode, response.Error?.Detail);
    return;
}

var me = response.Data;

Console.WriteLine($"Current platform account: {me.Id} ({me.BusinessName})");
```

---

## Models

### [`Account`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Models/Accounts/Account.cs)
- `Id` (`string`): Starts with `acc_`.
- `Type` (`string`): `standard`, `custom`, `express`.
- `Country` (`string`): Two-letter ISO country code.
- `Email` (`string?`): Merchant contact email.
- `BusinessName` (`string?`): Commercial or legal name.
- `CreatedAt` (`DateTimeOffset`): Timestamp of creation.

### [`AccountLink`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Models/Accounts/Account.cs)
- `Url` (`string`): Hosted Bachs onboarding / identity verification web page.
- `ExpiresAt` (`DateTimeOffset`): Expiration of the one-time link.
