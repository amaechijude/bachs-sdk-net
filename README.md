# Bachs SDK for .NET (`Bachs.Sdk`)

> Modern, developer-first C# / .NET 10 & .NET 11 SDK for the [Bachs (bachs.io)](https://docs.bachs.io/) payments and billing API — hosted checkout, subscriptions, payouts, refunds, virtual accounts, multi-currency (fiat & stablecoins), webhooks, ASP.NET Core DI, and built-in HTTP resilience.

[![NuGet](https://img.shields.io/nuget/v/Bachs.Sdk.svg)](https://www.nuget.org/packages/Bachs.Sdk)
[![NuGet Downloads](https://img.shields.io/nuget/dt/Bachs.Sdk.svg)](https://www.nuget.org/packages/Bachs.Sdk)
[![.NET](https://img.shields.io/badge/.NET-10%20%7C%2011-512BD4.svg)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://opensource.org/licenses/MIT)

## Version 3.0.1

Version 3.0.1 targets .NET 10 and .NET 11 (the .NET 8 and .NET 9 targets were dropped in 2.0.0). This release builds on 3.0.0, which updated the `Payment`, `Balance`, and `MiscClient` APIs to match the Bachs API, added `BachsPrice.Zero` with null-safe `BachsPrice` deserialization, converted `BachsCurrency` to a string-backed `readonly record struct` that preserves unknown currency strings verbatim (including dictionary keys), added `BachsCountry`, added the `balance_alert.triggered` webhook event, and fixed empty-body `DELETE` responses. See the [changelog](https://github.com/amaechijude/bachs-sdk-net/blob/main/CHANGELOG.md) for all breaking changes and details.

## Disclaimer

This project is independently developed and maintained by Amaechi Ugwu. It is not an official Bachs product and is not supported by the Bachs team.

Issues related to the SDK should be reported in this repository, not to Bachs support.

---

## Table of Contents

- [Features](#features)
- [Installation](#installation)
- [Getting Started](#getting-started)
- [Request Flow](#request-flow)
- [Result Pattern & Error Handling](#result-pattern--error-handling)
- [Sub API Clients & Documentation](#sub-api-clients--documentation)
- [Usage Examples](#usage-examples)
- [License](#license)

## Features

- ⚡ **Full API Coverage**: Checkout sessions, products, customers, subscriptions, payments, refunds, payouts, balances, conversions, transfers, disputes, connected accounts (Connect), and virtual accounts.
- 🔒 **Production & Sandbox Ready**: Automatically selects Sandbox (`https://sandbox-api.bachs.io`) for `sk_sandbox_` keys and Production (`https://api.bachs.io`) for `sk_live_` keys.
- 💉 **First-Class ASP.NET Core DI Support**: Easily configure with `services.AddBachsClient(...)` using typed HTTP client factories and modular service injection.
- 🔁 **Resilience & Rate Limiting**: Built-in retries with exponential backoff and jitter plus a configurable circuit breaker for transient errors (429, 5xx, network failures).
- 🛡️ **Webhook Verification**: Built-in verification for `X-Bachs-Signature` and `X-Bachs-Signature-V2` with zero-downtime secret rotation support and anti-replay tolerance checks.
- 💰 **Monetary Precision**: Transparent decimal-string handling (`"29.00"`) compliant with the Bachs API precision standard.
- 🔑 **Idempotency & Connect Support**: Effortlessly pass `Idempotency-Key` and `X-Account-Id` per request.

---

## Installation

Install the package via NuGet CLI:

```bash
dotnet add package Bachs.Sdk --version 3.0.1
```

Or via Package Manager Console in Visual Studio:

```powershell
Install-Package Bachs.Sdk -Version 3.0.1
```

Omit the version flag to install the latest published release.

---

## Getting Started

### 1. Standalone Client Usage

```csharp
using Bachs.Clients;
using Bachs.Common;

// The two-string constructor requires both the API key and webhook secret.
var client = new BachsClient("sk_sandbox_your_secret_key", "whsec_your_webhook_secret");

// For API-only usage, configure the required API key and a webhook secret:
var optionsClient = new BachsClient(new BachsClientOptions
{
    ApiKey = "sk_sandbox_your_secret_key",
    WebhookSecret = "whsec_your_webhook_secret"
});
```

Standalone clients use a shared `HttpClient`. To apply the configurable timeout,
retry, and circuit-breaker pipeline, register the client with `AddBachsClient`.
The DI-registered `IWebhookEventValidator` uses the configured webhook secret
as the default secret during verification.

---

### 2. ASP.NET Core Dependency Injection

In `Program.cs`:

```csharp
using Bachs.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Register Bachs Client from configuration or delegate
builder.Services.AddBachsClient(options =>
{
    options.ApiKey = builder.Configuration["Bachs:ApiKey"]!;
    options.WebhookSecret = builder.Configuration["Bachs:WebhookSecret"]!;
});

var app = builder.Build();
```

You can also bind directly from `IConfiguration` using the required
`BachsClientOptions` section:

```csharp
// In Program.cs
builder.Services.AddBachsClient(builder.Configuration);

// Or bind a pre-scoped IConfigurationSection directly
// (if it contains a nested "BachsClientOptions" section, that nested section is bound)
IConfigurationSection section = builder.Configuration.GetSection("Bachs");
builder.Services.AddBachsClient(section);
```

In `appsettings.json` (shared defaults across environments; leave secrets out of
committed files and supply them via user secrets, environment variables, or a
secret manager):

```json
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

Override environment-specific values in `appsettings.{Environment}.json`:

- `appsettings.Development.json` (Sandbox; pair with `dotnet user-secrets` for keys):
  ```json
  {
    "BachsClientOptions": {
      "Environment": "Sandbox",
      "ApiKey": "sk_sandbox_your_secret_key",
      "WebhookSecret": "whsec_your_webhook_secret"
    }
  }
  ```
- `appsettings.Production.json` (Live; provide `ApiKey` and `WebhookSecret` via
  environment variables `BachsClientOptions__ApiKey` and
  `BachsClientOptions__WebhookSecret` or a secret manager):
  ```json
  {
    "BachsClientOptions": {
      "Environment": "Live"
    }
  }
  ```
- For a mock server or proxy, set `"Environment": "Custom"` and provide an
  absolute `"BaseUrl"`.

> **Note:** `AddBachsClient(builder.Configuration)` looks up the
> `BachsClientOptions` section on a root `IConfiguration`. You can also pass a
> custom section name (`AddBachsClient(builder.Configuration, "Bachs")`) or a
> pre-scoped section (`AddBachsClient(builder.Configuration.GetSection("Bachs"))`).
> An `InvalidOperationException` is thrown at registration time if the resolved
> section does not exist. Both `ApiKey` and `WebhookSecret` are required and
> validated on startup (`ValidateOnStart()`).

You can now inject either the root `IBachsClient` or specific sub-clients into your endpoints and services:

```csharp
using Bachs.Clients;
using Bachs.Common;
using Bachs.Models.Checkout;
using Bachs.Models.Common;

app.MapPost("/create-checkout", async (ICheckoutSessionsClient checkoutClient) =>
{
    var request = new CreateCheckoutSessionRequest
    {
        Pricing = new CheckoutPricingRequest
        {
            Currency = BachsCurrency.USD,
            Amount = 49.99m
        },
        Customer = new CheckoutCustomerRequest
        {
            Email = "jane.doe@example.com",
            Name = "Jane Doe"
        },
        SuccessUrl = "https://example.com/checkout/success",
        CancelUrl = "https://example.com/checkout/cancel"
    };

    var response = await checkoutClient.CreateAsync(
        request,
        new BachsRequestOptions().WithIdempotencyKey("idx_key")
    );
    if (!response.IsSuccessStatusCode)
    {
        // Handle the error: log it, then return an appropriate problem response to the caller.
        return Results.Problem($"Checkout session creation failed: {response.Error?.Detail ?? "Unknown error"}");
    }

    return Results.Ok(new { checkoutUrl = response.Data.CheckoutUrl });
});
```

---

### 3. Retry and Circuit Breaker Configuration

The dependency-injected client uses a standard HTTP resilience pipeline configured
through `BachsClientOptions`. By default, requests have a 30-second total timeout
and a 10-second per-attempt timeout, with up to 3 retries using exponential
backoff (500 ms base delay, capped at 5 seconds per delay, with jitter). The
circuit breaker uses a 50% failure ratio after at least 20 requests in a 30-second
sampling window and remains open for 15 seconds. Retries can be disabled with
`MaxRetries = 0`, and the circuit breaker with `EnableCircuitBreaker = false`.

```csharp
builder.Services.AddBachsClient(options =>
{
    options.ApiKey = builder.Configuration["Bachs:ApiKey"]!;
    options.WebhookSecret = builder.Configuration["Bachs:WebhookSecret"]!;

    options.TotalRequestTimeout = TimeSpan.FromSeconds(45);
    options.AttemptTimeout = TimeSpan.FromSeconds(12);

    options.MaxRetries = 2;
    options.RetryDelay = TimeSpan.FromSeconds(5); // Bachs official delay is 5 seconds

    options.EnableCircuitBreaker = true; // default is true. false disables it.
    options.CircuitBreakerFailureRatio = 0.2;
    options.CircuitBreakerMinimumThroughput = 20;
    options.CircuitBreakerSamplingDuration = TimeSpan.FromSeconds(30);
    options.CircuitBreakerBreakDuration = TimeSpan.FromSeconds(15);
});
```

Standalone clients created with `new BachsClient(...)` use a shared `HttpClient`
without this resilience pipeline. The timeout, retry, and circuit-breaker options
are applied to clients registered with `AddBachsClient`.

---

## Request Flow

```mermaid
flowchart TD
    A[Caller] --> B[Domain Client Method]
    B --> C[IBachsClient verb]
    C --> D[Build request URI]
    D --> E[Apply headers]
    E --> F{Transport mode}
    F -->|Standalone| G[Shared HttpClient]
    F -->|DI| H[Polly resilience pipeline]
    G --> I[HTTP response]
    H --> I
    I --> J{Status code}
    J -->|2xx| K[BachsResponse.Success]
    J -->|4xx/5xx| L[BachsResponse.Failure]
    J -->|transport failure| M[Throw BachsException subtype]
```

See [CODE_DESIGN.md](https://github.com/amaechijude/bachs-sdk-net/blob/main/CODE_DESIGN.md) for the detailed pipeline and resilience diagrams.

---

## Result Pattern & Error Handling

All public API methods return a `BachsResponse<T>` that exposes the parsed payload on `.Data`, the HTTP `StatusCode`, and — on failure — the parsed `BachsError` on `.Error` (with `IsSuccessStatusCode` as the fast success check). API errors are therefore data rather than exceptions, so you don't need a `try/catch` around every call.

```csharp
var response = await client.CheckoutSessions.CreateAsync(request, new BachsRequestOptions());
if (!response.IsSuccessStatusCode)
{
    // Handle the error: log it (response.Error has the parsed details) and take the appropriate action.
    return;
}

var session = response.Data;
```

API errors (4xx/5xx) are returned in `BachsResponse<T>.Error`; the HTTP status is on
`StatusCode` and the success check is `IsSuccessStatusCode`. Genuine transport and
serialization failures still throw typed exceptions from the `Bachs.Exceptions`
namespace — see [Error Handling](#error-handling) below.

## Sub API Clients & Documentation

`Bachs.Sdk` provides 16 domain-focused clients. Access them directly via `client.<Resource>` on `IBachsClient` or inject their interfaces individually using ASP.NET Core Dependency Injection:

| Client | Interface | Access Property | Capabilities | Guide |
|---|---|---|---|---|
| **Hosted Checkout** | `ICheckoutSessionsClient` | `client.CheckoutSessions` | Create checkout pages, pricing, cart items, customer details | [Documentation](https://github.com/amaechijude/bachs-sdk-net/blob/main/docs/clients/checkout-sessions.md) |
| **Products & Catalog** | `IProductsClient` | `client.Products` | Products, recurring pricing, intervals, trial periods, archiving | [Documentation](https://github.com/amaechijude/bachs-sdk-net/blob/main/docs/clients/products.md) |
| **Customers & Portal** | `ICustomersClient` | `client.Customers` | Customer profiles, contact details, hosted Customer Portal sessions | [Documentation](https://github.com/amaechijude/bachs-sdk-net/blob/main/docs/clients/customers.md) |
| **Subscriptions** | `ISubscriptionsClient` | `client.Subscriptions` | Recurring billing, plan switching/upgrades, cancellations | [Documentation](https://github.com/amaechijude/bachs-sdk-net/blob/main/docs/clients/subscriptions.md) |
| **Payments & Charges** | `IPaymentsClient` | `client.Payments` | Transaction lookups, payment statuses, platform fee audits | [Documentation](https://github.com/amaechijude/bachs-sdk-net/blob/main/docs/clients/payments.md) |
| **Refunds** | `IRefundsClient` | `client.Refunds` | Full and partial refunds, chargeback refunds | [Documentation](https://github.com/amaechijude/bachs-sdk-net/blob/main/docs/clients/refunds.md) |
| **Payouts & Quotes** | `IPayoutsClient` | `client.Payouts` | Withdrawals, cross-currency FX quotes, status tracking | [Documentation](https://github.com/amaechijude/bachs-sdk-net/blob/main/docs/clients/payouts.md#payouts-client) |
| **Payout Destinations** | `IPayoutDestinationsClient` | `client.PayoutDestinations` | Bank accounts, mobile money, crypto destination management | [Documentation](https://github.com/amaechijude/bachs-sdk-net/blob/main/docs/clients/payout-destinations.md) |
| **Balances & Settings** | `IBalancesClient` | `client.Balances` | Multi-currency ledger balances, sweep payout schedules | [Documentation](https://github.com/amaechijude/bachs-sdk-net/blob/main/docs/clients/balances.md) |
| **Currency Conversions**| `IConversionsClient` | `client.Conversions` | Real-time FX quotes and balance conversions | [Documentation](https://github.com/amaechijude/bachs-sdk-net/blob/main/docs/clients/conversions.md) |
| **Internal Transfers** | `ITransfersClient` | `client.Transfers` | Internal balance movements to connected accounts | [Documentation](https://github.com/amaechijude/bachs-sdk-net/blob/main/docs/clients/transfers.md) |
| **Disputes** | `IDisputesClient` | `client.Disputes` | Chargeback inquiries, evidence uploads, formal defense | [Documentation](https://github.com/amaechijude/bachs-sdk-net/blob/main/docs/clients/disputes.md) |
| **Connected Accounts** | `IAccountsClient` | `client.Accounts` | Bachs Connect marketplace onboarding, KYC account links | [Documentation](https://github.com/amaechijude/bachs-sdk-net/blob/main/docs/clients/accounts.md) |
| **Virtual Accounts** | `IVirtualAccountsClient` | `client.VirtualAccounts` | Permanent virtual bank accounts for deposit collections | [Documentation](https://github.com/amaechijude/bachs-sdk-net/blob/main/docs/clients/virtual-accounts.md) |
| **Webhook Endpoints** | `IWebhooksClient` | `client.Webhooks` | Endpoint registration, secret rotation, event history | [Documentation](https://github.com/amaechijude/bachs-sdk-net/blob/main/docs/clients/webhooks.md) |
| **Reference & Utilities**| `IMiscClient` | `client.Misc` | Supported currencies, bank codes, account lookup | [Documentation](https://github.com/amaechijude/bachs-sdk-net/blob/main/docs/clients/misc.md) |

> 📖 **Full Documentation Hub**: View the [Complete API Client Documentation Directory](https://github.com/amaechijude/bachs-sdk-net/blob/main/docs/README.md) for architecture, error handling, and request option patterns.

---

## Usage Examples

### Hosted Checkout Sessions

```csharp
using Bachs.Clients;
using Bachs.Common;
using Bachs.Models.Checkout;

// Create a checkout session with product catalog items using the builder
var request = CreateCheckoutSessionRequestBuilder
    .WithProductCart(new List<CheckoutCartItemRequest>
    {
        new() { ProductId = "prod_pro_plan", Quantity = 1 }
    })
    .WithCustomer(new CheckoutCustomerRequest
    {
        Email = "buyer@example.com",
        Name = "Alex Smith"
    })
    .WithSuccessUrl("https://myapp.com/success")
    .WithCancelUrl("https://myapp.com/cart")
    .Build();

var response = await client.CheckoutSessions.CreateAsync(
    request,
    // Required request options; specify an idempotency key
    new BachsRequestOptions("order-invoice-1002")
);

if (!response.IsSuccessStatusCode)
{
    // Handle the error: log it and take the appropriate action (return, retry, or surface it).
    // e.g. logger.LogError("Checkout session creation failed ({StatusCode}): {Detail}", (int)response.StatusCode, response.Error?.Detail);
    return;
}

var session = response.Data;

Console.WriteLine($"Redirect customer to: {session.CheckoutUrl}");
```

### Products and Recurring Pricing

```csharp
using Bachs.Models.Common;
using Bachs.Models.Products;

// Create a recurring subscription product (Pro Plan, $29/month, 14-day trial)
var request = new CreateProductRequest
{
    Name = "Pro Plan",
    Description = "Monthly access to Pro features",
    Price = new ProductPriceRequest
    {
        PriceType = "fixed",
        Amount = 29.00m,
        Currency = BachsCurrency.USD
    },
    BillingCycle = new ProductBillingCycleRequest
    {
        Interval = "month",
        Frequency = 1
    },
    TrialPeriod = new ProductTrialPeriodRequest
    {
        Interval = "day",
        Frequency = 14
    }
};

var response = await client.Products.CreateAsync(
    request,
    new BachsRequestOptions { IdempotencyKey = "idx_key" }
);

if (!response.IsSuccessStatusCode)
{
    // Handle the error: log it and take the appropriate action (return, retry, or surface it).
    // e.g. logger.LogError("Product creation failed ({StatusCode}): {Detail}", (int)response.StatusCode, response.Error?.Detail);
    return;
}

var product = response.Data;

Console.WriteLine($"Created product: {product.Id}");
```

### Handling and Verifying Webhooks

In your ASP.NET Core Web API:

```csharp
using Bachs.WebHooks;

app.MapPost("/api/webhooks/bachs", async (HttpRequest request, IWebhookEventValidator validator) =>
{
    // Prefer raw bytes so the signed body is never re-encoded.
    using var ms = new MemoryStream();
    await request.Body.CopyToAsync(ms);
    var payloadBytes = ms.ToArray();

    // Prefer X-Bachs-Signature-V2 header
    var signature = request.Headers.TryGetValue("X-Bachs-Signature-V2", out var v2)
        ? v2.ToString()
        : request.Headers["X-Bachs-Signature"].ToString();

    // X-Bachs-Timestamp is only needed for legacy V1 signatures; V2 carries its own timestamp.
    var timestamp = request.Headers["X-Bachs-Timestamp"].ToString();

    if (string.IsNullOrWhiteSpace(signature))
    {
        return Results.Problem(statusCode: 400);
    }

    // Validates the signature, enforces the 5-minute timestamp tolerance, and parses a typed event.
    // Uses the configured BachsClientOptions.WebhookSecret when secret is omitted.
    if (!validator.TryValidateTypedEvent(payloadBytes, signature, out var webhookEvent, timestampHeader: timestamp))
    {
        return Results.BadRequest(new { error = "Invalid webhook signature or payload." });
    }

    // Deduplicate by event id.
    if (!TryRegisterEvent(webhookEvent.Id))
    {
        return Results.Ok(); // Already processed.
    }


    switch (webhookEvent)
    {
        case CollectionSucceededEvent paymentEvent:
            var paymentData = paymentEvent.Data;
            // Fulfill order
            break;

        case CheckoutCompletedEvent checkoutEvent:
            // Handle checkout completed
            break;

        case SubscriptionCreatedEvent subscriptionEvent:
            // Activate customer subscription
            break;

        case UnknownBachsEvent unknownEvent:
            // Log or safely ignore unrecognized event types.
            Console.WriteLine($"Unhandled webhook event: {unknownEvent.Type}");
            break;
    }

    return Results.Ok();
});
```

`validator.TryValidateTypedEvent(payloadBytes, signature, out var webhookEvent, timestampHeader: timestamp)` returns `false` when validation fails and otherwise provides a `BachsTypedEvent` you can pattern-match on (`CollectionSucceededEvent`, `CheckoutCompletedEvent`, …, with `UnknownBachsEvent` as the forward-compatible fallback).

**Migrating:** if a handler only validates webhooks, change the injected `IWebhooksClient` to `IWebhookEventValidator` — the validation calls stay the same because `IWebhooksClient : IWebhookEventValidator`. The validator is a singleton that never makes HTTP calls, so this avoids creating an `HttpClient` and its resilience pipeline. Keep `IWebhooksClient` where you manage endpoints, rotate secrets, or inspect deliveries. You can also validate with a standalone `new WebhookEventValidator(secret)` or the static `BachsWebhook` class, reading the secret from `IConfiguration` (`config["Bachs:WebhookSecret"]`) and passing raw `byte[]` payloads. See [Webhooks documentation](https://github.com/amaechijude/bachs-sdk-net/blob/main/docs/clients/webhooks.md#migrating-from-iwebhooksclient-to-iwebhookeventvalidator) for the migration examples, secret resolution, tolerance windows, and both signature header formats.

### Error Handling

API failures (4xx/5xx) are returned, not thrown:

```csharp
var response = await client.Products.CreateAsync(
    new CreateProductRequest { /* ... */ },
    new BachsRequestOptions()
);
if (!response.IsSuccessStatusCode)
{
    // Handle the error: log the parsed details (or surface them to the caller).
    var error = response.Error;
    Console.WriteLine($"API Error [{error?.ErrorCode}] (HTTP {(int)response.StatusCode}): {error?.Detail}");
    foreach (var fieldError in error?.Errors ?? [])
    {
        Console.WriteLine($" - {fieldError.Field}: {fieldError.Message}");
    }
}
```

Transport and serialization failures throw typed exceptions instead. Every exception
derives from `BachsException` in the `Bachs.Exceptions` namespace:

```csharp
using Bachs.Exceptions;

try
{
    await client.Products.CreateAsync(
        new CreateProductRequest { /* ... */ },
        new BachsRequestOptions()
    );
}
catch (BachsTimeoutException)               // per-attempt / total timeout exceeded
{
}
catch (BachsServiceUnavailableException)    // circuit breaker open
{
}
catch (BachsNetworkException)               // DNS / socket / connection failure
{
}
catch (BachsSerializationException)         // malformed JSON
{
}
```

In ASP.NET Core, you can handle these exceptions centrally with `IExceptionHandler`.
This example preserves the HTTP status from API exceptions and maps transport
failures to appropriate gateway statuses:

```csharp
using Bachs.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Net;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddExceptionHandler<BachsExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();
app.UseExceptionHandler();

public sealed class BachsExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not BachsException bachsException)
        {
            return false; // Allow other exception handler catch it;
        }

        var (statusCode, title, detail) = bachsException switch
        {
            BachsValidationException apiException =>
                (apiException.StatusCode, "Bachs request validation failed", apiException.Detail),
            BachsApiException apiException =>
                (apiException.StatusCode, "Bachs API request failed", apiException.Detail),
            BachsTimeoutException =>
                (HttpStatusCode.GatewayTimeout, "Bachs request timed out", "The Bachs request timed out."),
            BachsServiceUnavailableException =>
                (HttpStatusCode.ServiceUnavailable, "Bachs is temporarily unavailable", "Please try again later."),
            BachsNetworkException =>
                (HttpStatusCode.BadGateway, "Could not reach Bachs", "The upstream request failed."),
            BachsSerializationException =>
                (HttpStatusCode.BadGateway, "Invalid response from Bachs", "The upstream response could not be read."),
            _ =>
                (HttpStatusCode.InternalServerError, "Bachs SDK error", "The request could not be completed.")
        };

        httpContext.Response.StatusCode = (int)statusCode;
        await httpContext.Response.WriteAsJsonAsync(
            new ProblemDetails
            {
                Status = (int)statusCode,
                Title = title,
                Detail = detail
            },
            cancellationToken);

        return true;
    }
}
```

This handles only thrown `BachsException` instances. API errors returned in
`BachsResponse<T>` still need to be checked and handled by your endpoint unless
you convert them to exceptions with `BachsApiException.Create(...)`.

See the [Exception reference](https://github.com/amaechijude/bachs-sdk-net/blob/main/docs/exceptions.md) for the full hierarchy and when each
exception is thrown.

The typed HTTP-error exceptions (`BachsValidationException`, `BachsNotFoundException`,
`BachsRateLimitException`, …) live in the same namespace and are produced by
`BachsApiException.Create(...)` when you want to convert an unsuccessful response into
a rich exception:

```csharp
var response = await client.Products.CreateAsync(
    new CreateProductRequest { /* ... */ },
    new BachsRequestOptions()
);
if (!response.IsSuccessStatusCode && response.Error is { } apiError)
{
    throw BachsApiException.Create(response.StatusCode, apiError, rateLimit: null, rawResponse: null);
}
```

---

## License

This project is licensed under the [MIT License](https://github.com/amaechijude/bachs-sdk-net/blob/main/LICENSE).
