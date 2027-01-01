# Bachs.Sdk API Documentation

Welcome to the comprehensive reference documentation for the **Bachs .NET SDK** (`Bachs.Sdk`).

This guide details all 16 specialized sub-clients available through [`IBachsClient`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Clients/IBachsClient.cs), enabling seamless integration with Bachs payment infrastructure, hosted checkout, product catalog, customer management, subscriptions, payouts, Connect accounts, and webhooks.

## Disclaimer

This project is independently developed and maintained by Amaechi Ugwu. It is not an official Bachs product and is not supported by the Bachs team.

Issues related to the SDK should be reported in this repository, not to Bachs support.

---

## Architecture Overview

`Bachs.Sdk` organizes operations into domain-specific clients. You can interact with these clients either:
1. **Directly via the root client instance**:
   ```csharp
   using Bachs.Clients;
   using Bachs.Common;

   // The two-string overload requires both the API key and webhook secret.
   var client = new BachsClient("sk_sandbox_...", "whsec_...");

   // For API-only use
   var apiOnlyClient = new BachsClient(new BachsClientOptions { ApiKey = "sk_sandbox_...", WebhookSecret = "whsec_..."});
   var response = await apiOnlyClient.CheckoutSessions.CreateAsync(request, new BachsRequestOptions());

   if (!response.IsSuccessStatusCode)
   {
       // Handle the error: log it and take the appropriate action (return, retry, or surface it).
       // e.g. logger.LogError("Checkout session creation failed ({StatusCode}): {Detail}", (int)response.StatusCode, response.Error?.Detail);
       return;
   }

   var session = response.Data;
   ```
2. **Via Granular ASP.NET Core Dependency Injection**:
   ```csharp
   // In Program.cs
   builder.Services.AddBachsClient(options =>
   {
       options.ApiKey = "sk_sandbox_...";
       options.WebhookSecret = "whsec_",
       options.TotalRequestTimeout = TimeSpan.FromSeconds(30);
       options.AttemptTimeout = TimeSpan.FromSeconds(10);
       options.MaxRetries = 3;
       options.CircuitBreakerFailureRatio = 0.1;
       options.CircuitBreakerMinimumThroughput = 100;
       options.CircuitBreakerSamplingDuration = TimeSpan.FromSeconds(30);
       options.CircuitBreakerBreakDuration = TimeSpan.FromSeconds(5);
   });

   // In your endpoint or service
   app.MapPost("/checkout", async (ICheckoutSessionsClient checkoutClient) => { ... });
   ```

Both `AddBachsClient` delegate/credentials overloads and the `IConfiguration`
overload require a non-empty API key and webhook secret:

- `AddBachsClient(services, apiKey, webhookSecret)` throws `ArgumentException`
  if either argument is null, empty, or whitespace.
- `AddBachsClient(services, options => ...)` validates both `ApiKey` and
  `WebhookSecret` via `BachsClientOptions.Validate()` at startup
  (`ValidateOnStart()`) or when options are first resolved, throwing
  `OptionsValidationException` if either is missing or invalid.
- `AddBachsClient(services, configuration, sectionName?)` binds
  `sectionName` when specified. When omitted, it binds the
  `BachsClientOptions` section on a root `IConfiguration` (or nested inside a
  passed `IConfigurationSection`), or binds the passed section directly. It
  throws `InvalidOperationException` at registration time if the resolved
  section does not exist, and validates the bound options via
  `BachsClientOptions.Validate()` at startup (`ValidateOnStart()`) or when
  first resolved.

#### Configuring with `appsettings.json` per environment

Pass the root `IConfiguration`, a custom section name, or a pre-scoped
`IConfigurationSection`:

```csharp
builder.Services.AddBachsClient(builder.Configuration);                       // binds "BachsClientOptions"
builder.Services.AddBachsClient(builder.Configuration, "Bachs");              // binds "Bachs"
builder.Services.AddBachsClient(builder.Configuration.GetSection("Bachs"));   // binds the section directly
```

ASP.NET Core loads `appsettings.json`, overlays
`appsettings.{Environment}.json`, and then applies environment variables and
user secrets:

```jsonc
// appsettings.json — shared non-secret defaults
{
  "BachsClientOptions": {
    "TotalRequestTimeout": "00:00:30",
    "AttemptTimeout": "00:00:10",
    "MaxRetries": 3,
    "RetryDelay": "00:00:00.500",
    "MaxRetryDelay": "00:00:05",
    "EnableCircuitBreaker": true,
    "CircuitBreakerFailureRatio": 0.5,
    "CircuitBreakerMinimumThroughput": 20,
    "CircuitBreakerSamplingDuration": "00:00:30",
    "CircuitBreakerBreakDuration": "00:00:15"
  }
}
```

```jsonc
// appsettings.Development.json — sandbox (or store keys in dotnet user-secrets)
{
  "BachsClientOptions": {
    "Environment": "Sandbox",
    "ApiKey": "sk_sandbox_...",
    "WebhookSecret": "whsec_..."
  }
}
```

```jsonc
// appsettings.Production.json — live (supply secrets via env vars or secret manager)
{
  "BachsClientOptions": {
    "Environment": "Live"
  }
}
```

```jsonc
// Custom proxy or mock server
{
  "BachsClientOptions": {
    "Environment": "Custom",
    "BaseUrl": "https://mock.internal.example",
    "ApiKey": "sk_sandbox_...",
    "WebhookSecret": "whsec_..."
  }
}
```

- `TimeSpan` properties bind from `"hh:mm:ss"` (or `"hh:mm:ss.fff"`) strings.
- `Environment` accepts `"Sandbox"`, `"Live"`, or `"Custom"`. When omitted,
  it is inferred from `BaseUrl` or the `ApiKey` prefix, defaulting to `Sandbox`.
- For production or CI, provide required secrets with environment variables
  (`BachsClientOptions__ApiKey` and `BachsClientOptions__WebhookSecret`) or a
  secret manager rather than committing them to `appsettings.json`.
- For local development with user secrets:
  ```bash
  dotnet user-secrets set "BachsClientOptions:ApiKey" "sk_sandbox_..."
  dotnet user-secrets set "BachsClientOptions:WebhookSecret" "whsec_..."
  ```

The package is named `Bachs.Sdk`; the outbound HTTP header currently identifies
the SDK as `User-Agent: Bachs.Net/<version>`.

All sub-clients inherit from [`BaseClient`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Clients/BaseClient.cs), execute resilient HTTP requests with built-in retries, exponential backoff, and a configurable circuit breaker when registered through dependency injection, and deserialize responses directly into strongly-typed C# models.

---

## API Clients Directory

| Client | Interface | Access Property | Description | Guide |
|---|---|---|---|---|
| **Hosted Checkout** | `ICheckoutSessionsClient` | `client.CheckoutSessions` | Create and inspect hosted checkout sessions with hosted URLs | [Checkout Sessions](clients/checkout-sessions.md) |
| **Products & Catalog** | `IProductsClient` | `client.Products` | Manage product catalog items, prices, billing cycles, and archiving | [Products](clients/products.md) |
| **Customers & Portal** | `ICustomersClient` | `client.Customers` | Create, retrieve, update customers and create billing portal sessions | [Customers](clients/customers.md) |
| **Subscriptions** | `ISubscriptionsClient` | `client.Subscriptions` | Inspect, update billing tiers, and cancel customer subscriptions | [Subscriptions](clients/subscriptions.md) |
| **Payments** | `IPaymentsClient` | `client.Payments` | Retrieve and query payment transactions, charges, and settlement fees | [Payments](clients/payments.md) |
| **Refunds** | `IRefundsClient` | `client.Refunds` | Issue full and partial refunds against captured charges | [Refunds](clients/refunds.md) |
| **Payouts & Quotes** | `IPayoutsClient` | `client.Payouts` | Initiate withdrawals, calculate cross-currency FX quotes, and list payouts | [Payouts & Quotes](clients/payouts.md#payouts-client) |
| **Payout Destinations** | `IPayoutDestinationsClient` | `client.PayoutDestinations` | Register and manage bank accounts, mobile money, and crypto wallets | [Payout Destinations](clients/payout-destinations.md) |
| **Balances & Settings** | `IBalancesClient` | `client.Balances` | Check ledger balances across currencies and configure payout schedules | [Balances](clients/balances.md) |
| **Currency Conversions** | `IConversionsClient` | `client.Conversions` | Request FX conversion quotes and execute balance conversions | [Conversions](clients/conversions.md) |
| **Internal Transfers** | `ITransfersClient` | `client.Transfers` | Transfer balances between platform and connected accounts | [Transfers](clients/transfers.md) |
| **Disputes & Chargebacks**| `IDisputesClient` | `client.Disputes` | Manage disputed payments, attach evidence documents, and submit claims | [Disputes](clients/disputes.md) |
| **Connected Accounts** | `IAccountsClient` | `client.Accounts` | Onboard and manage Connect accounts, persons, and onboarding links | [Connected Accounts](clients/accounts.md) |
| **Virtual Bank Accounts** | `IVirtualAccountsClient` | `client.VirtualAccounts` | Generate dedicated virtual bank accounts for automated deposit collections | [Virtual Accounts](clients/virtual-accounts.md) |
| **Webhook Endpoints** | `IWebhooksClient` | `client.Webhooks` | Manage destination URLs, rotate signing secrets, and inspect event deliveries | [Webhooks](clients/webhooks.md) |
| **Reference & Utilities** | `IMiscClient` | `client.Misc` | Query supported currencies, Nigerian bank codes, and resolve account names | [Misc & Utilities](clients/misc.md) |

---

## Common Features Across All Clients

### 1. Per-Request Options ([`BachsRequestOptions`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Common/BachsRequestOptions.cs))
Methods that send a request body require a `BachsRequestOptions` argument; read
methods accept it optionally. Delete operations, including
`ISubscriptionsClient.CancelAsync`, also accept request options optionally. Pass
`new BachsRequestOptions()` when no overrides are needed. When using
`IBachsClient` directly, provide a non-null options instance to its `PostAsync`,
`PatchAsync`, and `PutAsync` methods for compatibility with the interface signatures:
```csharp
var options = new BachsRequestOptions
{
    IdempotencyKey = "order_tx_9841284", // Prevents double-charging or duplicate resource creation
    AccountId = "acc_connected_12345"    // Execute on behalf of a Bachs Connect account
}.WithHeader("X-Correlation-ID", Guid.NewGuid().ToString());

var response = await client.Payments.GetAsync("ch_123", options);
if (!response.IsSuccessStatusCode)
{
    // Handle the error: log it (response.Error has the parsed details) and take the appropriate action.
    return;
}

var payment = response.Data;
```

For write requests that omit an explicit idempotency key, `BachsClient` generates
a GUID in `N` format for `POST`, `PATCH`, and `PUT`. It does not add this header
to `GET` or `DELETE` requests.

### 2. Client Configuration Options ([`BachsClientOptions`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Common/BachsClientOptions.cs))
The options object exposes the following settable properties and computed convenience property:

| Property | Type | Default / behavior |
|---|---|---|
| `ApiKey` | `string` | Required; use an `sk_sandbox_` or `sk_live_` key. |
| `Environment` | `BachsEnvironment?` | `null`; inferred from `BaseUrl` or the API key, with sandbox as the safe fallback. |
| `BaseUrl` | `string?` | `null`; required for `BachsEnvironment.Custom`, and must be an absolute URI. |
| `AccountId` | `string?` | `null`; default account sent in the `X-Account-Id` header. |
| `WebhookSecret` | `string` | Required; default secret for webhook verification. |
| `TotalRequestTimeout` | `TimeSpan` | 30 seconds. |
| `AttemptTimeout` | `TimeSpan` | 10 seconds. |
| `MaxRetries` | `int` | 3 retries after the initial attempt. |
| `RetryDelay` | `TimeSpan` | 500 milliseconds; initial retry delay. |
| `MaxRetryDelay` | `TimeSpan` | 5 seconds; cap for retry and `Retry-After` delays. |
| `EnableCircuitBreaker` | `bool` | `true`. |
| `CircuitBreakerFailureRatio` | `double` | `0.5`. |
| `CircuitBreakerMinimumThroughput` | `int` | 20 requests. |
| `CircuitBreakerSamplingDuration` | `TimeSpan` | 30 seconds. |
| `CircuitBreakerBreakDuration` | `TimeSpan` | 15 seconds. |
| `EnableRetries` | `bool` (computed) | `true` when `MaxRetries > 0`; otherwise `false`. |

### 3. Pagination Options ([`BachsListRequestOptions`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Common/BachsListRequestOptions.cs))
All list operations accept specialized options derived from `BachsListRequestOptions`:
```csharp
var listOptions = new ListPaymentsOptions
{
    Limit = 50,              // 1 to 100
    Cursor = "cur_next_abc", // Cursor-based pagination
    Offset = 0               // Offset-based pagination
};

var pageResponse = await client.Payments.ListAsync(listOptions);
if (!pageResponse.IsSuccessStatusCode)
{
    // Handle the error: log it (pageResponse.Error has the parsed details) and take the appropriate action.
    return;
}

var page = pageResponse.Data;
Console.WriteLine($"Retrieved {page.Items.Count} items. HasMore: {page.Pagination?.HasMore}");
```

### 4. Error Handling
API errors (4xx/5xx) are returned in `BachsResponse<T>.Error`; check `IsSuccessStatusCode` before using `.Data`. When you prefer exception-style handling, the SDK also provides typed exceptions inheriting from [`BachsApiException`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Exceptions/BachsApiException.cs) (produced via `BachsApiException.Create(...)`):
- [`BachsValidationException`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Exceptions/BachsValidationException.cs) — HTTP 400 / 422 with `ValidationErrors` list.
- [`BachsAuthenticationException`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Exceptions/BachsAuthenticationException.cs) — HTTP 401 Unauthorized.
- [`BachsForbiddenException`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Exceptions/BachsForbiddenException.cs) — HTTP 403 Forbidden.
- [`BachsNotFoundException`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Exceptions/BachsNotFoundException.cs) — HTTP 404 Not Found.
- [`BachsConflictException`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Exceptions/BachsConflictException.cs) — HTTP 409 Conflict.
- [`BachsRateLimitException`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Exceptions/BachsRateLimitException.cs) — HTTP 429 Too Many Requests with `RetryAfter` parsed from header.

---

## Response Handling

Every public method returns a `BachsResponse<T>` and, on API errors (4xx/5xx), **returns instead of throwing**. Always branch on the result before touching the payload:

```csharp
var response = await client.Payments.GetAsync("ch_123456789");

if (!response.IsSuccessStatusCode)
{
    // Failure — response.Error holds the parsed BachsError (error code, detail, field errors).
    // Log it and take the appropriate action (return, retry, or surface it to the caller).
    logger.LogError(
        "Payment lookup failed ({StatusCode}): {Detail}",
        (int)response.StatusCode,
        response.Error?.Detail);
    return;
}

// Success — use the strongly-typed payload.
var payment = response.Data;
Console.WriteLine($"Payment {payment.Id} is {payment.Status}");
```

| Member | Meaning |
|---|---|
| `IsSuccessStatusCode` | `true` for 2xx responses — the fast check to branch on. |
| `Data` | The deserialized payload (`T`); valid on success. |
| `Error` | The parsed [`BachsError`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Common/BachsError.cs) (error code, message, and field-level errors); populated on failure. |
| `StatusCode` | The raw `System.Net.HttpStatusCode`. |

> **Do not ignore the result.** Skipping the `IsSuccessStatusCode` check silently discards failed operations and leaves `response.Data` unusable.

### Exceptions still thrown

Transport and configuration failures are the only things that throw (every exception derives from `BachsException`):

| Exception | When |
|---|---|
| `BachsNetworkException` | The underlying HTTP call failed (DNS, socket, or connection reset). |
| `BachsTimeoutException` | The request exceeded the per-attempt or total timeout. |
| `BachsServiceUnavailableException` | The resilience circuit breaker is open. |
| `BachsSerializationException` | The response body could not be deserialized. |
| `BachsInvalidOperationException` | Invalid configuration or builder usage (e.g. no webhook secret configured). |
| `BachsArgumentNullException` | A required constructor argument was `null`. |
| `ArgumentNullException` / `ArgumentException` | A required method argument (request body or identifier) was `null`, empty, or whitespace. |

If you prefer exception-style handling for API failures, convert an unsuccessful response with `BachsApiException.Create(...)` — see [Error Handling](#4-error-handling).
