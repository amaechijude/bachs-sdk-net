# Payout Destinations Client

The Payout Destinations client registers and manages payout recipients such as bank accounts, mobile money wallets, and crypto addresses.

- **Interface**: [`IPayoutDestinationsClient`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Clients/IPayoutDestinationsClient.cs)
- **Implementation**: [`PayoutDestinationsClient`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Clients/PayoutDestinationsClient.cs)
- **Property**: `client.PayoutDestinations`
- **DI Service**: `services.AddBachsClient(...)` registers `IPayoutDestinationsClient` as a transient service.

> **Handling responses:** Every client method returns `BachsResponse<T>` and returns (rather than throws) on API errors (4xx/5xx). Always check `response.IsSuccessStatusCode` first: on **failure**, inspect `response.Error`/`response.StatusCode` and handle it; on **success**, read the parsed payload from `response.Data`. Transport, timeout, circuit-breaker, and serialization failures still throw typed `Bachs.Exceptions` — see [Response Handling](../README.md#response-handling).

## Methods Overview

| Method | HTTP | Path | Description |
|---|---|---|---|
| [`CreateAsync`](#1-register-a-payout-destination) | `POST` | `/v1/payouts/destinations` | Registers a new payout destination. |
| [`GetAsync`](#2-retrieve-a-destination) | `GET` | `/v1/payouts/destinations/{destinationId}` | Retrieves destination configuration by ID. |
| [`ListAsync`](#3-list-destinations) | `GET` | `/v1/payouts/destinations` | Lists registered payout destinations with pagination. |
| [`UpdateAsync`](#4-update-a-destination) | `PATCH` | `/v1/payouts/destinations/{destinationId}` | Updates destination details. |
| [`DeleteAsync`](#5-delete-a-destination) | `DELETE` | `/v1/payouts/destinations/{destinationId}` | Deletes or deactivates a payout destination. |

## Usage Examples

### 1. Register a Payout Destination

```csharp
using Bachs.Clients;
using Bachs.Common;
using Bachs.Models.Common;
using Bachs.Models.Payouts;

var response = await client.PayoutDestinations.CreateAsync(new CreatePayoutDestinationRequest
{
    Type = "bank_account",
    Currency = BachsCurrency.NGN,
    Details = new Dictionary<string, object?>
    {
        ["account_number"] = "0123456789",
        ["bank_code"] = "058",
        ["account_name"] = "Acme Technologies Ltd"
    }
}, new BachsRequestOptions());

if (!response.IsSuccessStatusCode)
{
    // Log and handle the API error before using response.Data.
    return;
}

var destination = response.Data;
Console.WriteLine($"Destination registered: {destination.Id}");
```

### 2. Retrieve a Destination

```csharp
var response = await client.PayoutDestinations.GetAsync("dest_bank_998877");
if (!response.IsSuccessStatusCode)
{
    return;
}

var destination = response.Data;
Console.WriteLine($"{destination.Type}: {destination.Currency}, usable: {destination.IsUsable}");
```

### 3. List Destinations

```csharp
var response = await client.PayoutDestinations.ListAsync(new BachsListRequestOptions
{
    Limit = 20
});
if (!response.IsSuccessStatusCode)
{
    return;
}

foreach (var destination in response.Data.Items)
{
    Console.WriteLine($"{destination.Id}: {destination.Type} ({destination.Currency})");
}
```

### 4. Update a Destination

```csharp
using Bachs.Common;

var response = await client.PayoutDestinations.UpdateAsync(
    "dest_bank_998877",
    new UpdatePayoutDestinationRequest
    {
        Details = new Dictionary<string, object?>
        {
            ["account_name"] = "Acme Technologies"
        }
    },
    new BachsRequestOptions());
if (!response.IsSuccessStatusCode)
{
    return;
}

var updated = response.Data;
```

### 5. Delete a Destination

```csharp
var response = await client.PayoutDestinations.DeleteAsync("dest_bank_998877");
if (!response.IsSuccessStatusCode)
{
    return;
}
```

## Models

### [`CreatePayoutDestinationRequest`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Models/Payouts/Payout.cs)
- `Type` (`string`): Destination category, such as `bank_account`, `mobile_money`, or `crypto`.
- `Currency` (`BachsCurrency`): Settlement currency; defaults to `BachsCurrency.USD`.
- `Details` (`IDictionary<string, object?>`): Provider-specific destination attributes.

### [`UpdatePayoutDestinationRequest`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Models/Payouts/Payout.cs)
- `Details` (`IDictionary<string, object?>`): Updated provider-specific destination attributes.

### [`PayoutDestination`](https://github.com/amaechijude/bachs-sdk-net/blob/main/src/Bachs/Models/Payouts/Payout.cs)
- `Id` (`string`): Destination identifier.
- `Type` (`string`): Destination category.
- `Currency` (`BachsCurrency`): Settlement currency; defaults to `BachsCurrency.USD`.
- `IsUsable` (`bool`): Whether the destination can be used for payouts.
- `Details` (`JsonElement?`): Provider-specific destination attributes.
- `CreatedAt` (`DateTimeOffset`): Creation timestamp.

For payout creation, quote requests, and withdrawal history, see the [Payouts guide](payouts.md).
