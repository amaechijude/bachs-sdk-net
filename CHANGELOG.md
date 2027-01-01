# Changelog

Notable changes to Bachs.Sdk are recorded here.

## [3.0.1] - 2027-01-01

### Changed

- Bumped package version to `3.0.1` and updated `PackageProjectUrl` to `https://bachs-sdk-net-docs.vercel.app`.

### Documentation

- Updated `README.md` and `CHANGELOG.md` for `3.0.1`.

## [3.0.0] - 2026-12-21

### Breaking changes

- `IMiscClient.GetSupportedCurrenciesAsync(...)` now returns `Task<BachsResponse<BachsSupportedCurrencies>>` instead of `Task<BachsResponse<IReadOnlyList<string>>>`.
- `IMiscClient.GetBanksAsync(...)` now accepts `BachsCountry country = BachsCountry.NG` instead of `string country = "NG"` and returns `Task<BachsResponse<BachsBankInfo>>` instead of `Task<BachsResponse<IReadOnlyList<BankInfo>>>`.
- Removed `BankInfo` (replaced by `BachsBankInfo` and `BachsBank`).
- Updated `Payment` to match the API schema and removed `PaymentFees`: removed `ChargeId`, `CustomerId`, `CheckoutId`, `Fees`, `ProcessingFee`, `ProcessingFeeCurrency`, `FeeBearer`, `RefundedAmount`, `Metadata`, and `CreatedAt`; changed `PaymentMethod` (`string?` → `BachsPaymentMethod?` with nullable `Brand`/`Last4`), `SettlementAmount` (`BachsPrice?` → `BachsPrice`), `Reference` (`string?` → `string`), and default `Currency` (`BachsCurrency.USD` → `BachsCurrency.Unknown`); and added/replaced fields including `FeePaidBy`, `Meta`, `TransactionDate`/`TransactionDateOffset`, `CompletedAt`/`CompletedAtOffset`, `Source`, and `Outcome`.
- Updated `Balance` and `BalanceSettings` and removed `BalanceBucket` (replaced by `CurrencyBalance`, `Balance.Balances`, `Balance.TotalBalanceUsd`, and `BalanceSettings.ScheduleByCurrency`).
- Changed `BachsJsonSerializer.DeserializeAsync<T>` to return `ValueTask<T?>` instead of `Task<T?>`.
- Removed the unused generic type parameter on `BachsResponse<T>.Success<TResponse>(...)` (now `BachsResponse<T>.Success(...)`).
- Changed `BachsSerializationException` constructors from `(Exception)` to `(JsonException)` and `(string)`.
- Changed `BachsPagination.Total` from `int?` to `int`.
- Changed `BachsCurrency` from an `enum` to a string-backed `readonly record struct` (using `BachsCurrencyJsonConverter`), preserving unknown API currency strings verbatim while supporting case-insensitive equality and dictionary keys (`ReadAsPropertyName` / `WriteAsPropertyName`).
- Changed `IVirtualAccountsClient.GetAsync` / `VirtualAccountsClient.GetAsync` parameter `currency` from `BachsCurrency currency = BachsCurrency.NGN` to `BachsCurrency? currency = null` (still defaulting to `BachsCurrency.NGN` at runtime).
- `IWebhooksClient.ListEventsAsync(...)` now returns `Task<BachsResponse<BachsListWebhookEvents>>` instead of `Task<BachsResponse<IReadOnlyList<WebhookEventRecord>>>` (replaced `WebhookEventRecord` with `BachsWebhookEventRecord` and `BachsListWebhookEvents`).

### Added

- Added `BachsPrice.Zero` static property.
- Added the `balance_alert.triggered` webhook event (`BalanceAlertEventData` and `BalanceAlertTriggeredEvent`).
- Added `BachsCountry` enum and expanded `BachsCurrency` with additional fiat and crypto constants (preserving unknown currency strings verbatim; `BachsCurrency.Unknown` is used for `null`, empty, or non-string values).
- Added GitHub Actions workflow (`.github/workflows/release.yml`) to build, test, and publish to NuGet via Trusted Publishing on tag push.

### Changed

- Moved `ListPaymentsOptions` and `PayoutDestinationsClient` / `IPayoutDestinationsClient` into dedicated files.
- Added explicit `public` access modifiers to client interface methods.
- Updated `Microsoft.Extensions.Http.Resilience` to 11.1.0.

### Documentation

- Clarified the `AddBachsClient` overload requirements: both the explicit-credentials overload and options overload requires a non-empty API key and webhook secret.

### Fixed

- Fixed JSON deserialization errors when a `BachsPrice` value is `null`, non-string, or cannot be parsed by defaulting to `BachsPrice.Zero` in `BachsPriceJsonConverter` (commit `590b96f`).
- Fixed `MiscClient` response deserialization by returning `BachsSupportedCurrencies` and `BachsBankInfo` wrapper models (commit `65d03c9`).
- Fixed `BachsClient.DeleteAsync` failing with `BachsSerializationException` on empty (`204 No Content`) or JSON `null` success responses when `TResponse` is `object?`.
- Fixed `BachsPaymentMethod.Brand` and `BachsPaymentMethod.Last4` nullability (`string?`).
- Fixed `Payment.TransactionDateOffset` and `Payment.CompletedAtOffset` to parse using `CultureInfo.InvariantCulture`.
- Fixed `BalanceSettings.ScheduleByCurrency` serialization and deserialization by implementing `ReadAsPropertyName` / `WriteAsPropertyName` in `BachsCurrencyJsonConverter`.
- Fixed `BachsErrorCodeJsonConverter` to skip non-string tokens (`null`, numbers, `{}`, `[]`) and return `BachsErrorCode.UNKNOWN` instead of throwing `JsonException`.

## [2.0.1] - 2026-12-16

### Changed

- `AddBachsClient(...)` now registers `IWebhookEventValidator` as a singleton, standalone `WebhookEventValidator` instead of a transient that resolves through `IWebhooksClient`. Injecting the validator for signature validation no longer creates an `HttpClient` or its resilience pipeline. Handlers that only validate webhooks can change their injected type from `IWebhooksClient` to `IWebhookEventValidator` without changing any validation calls.
- The `IWebhookEventValidator` / `WebhookEventValidator` validation surface uses raw `byte[]` payloads and adds `ConstructEvent`, `ConstructTypedEvent`, and `TryConstructTypedEvent`; `IWebhooksClient` still implements the same interface.
- Verify V2 signatures in a single pass and emit the expected digest as lowercase hex for constant-time comparison. Deserialize webhook payloads directly from bytes without re-encoding the body.

### Documentation

- Documented the standalone validator, the static `BachsWebhook` helper, `IConfiguration`-sourced secrets, and the migration path away from `IWebhooksClient`. All examples use raw request-body bytes.

## [2.0.0] - 2026-11-13

### Breaking changes

- Dropped .NET 8 and .NET 9 targets. This release targets .NET 10 and .NET 11; consumers on .NET 8 or .NET 9 must remain on version 1.0.0 or migrate to a supported target framework.

### Added

- Added request-scoped API key environment resolution, routing live and sandbox scoped keys to their corresponding API base URLs.

### Changed

- Target .NET 10 and .NET 11.
- Improved response-processing performance with asynchronous stream-based JSON deserialization, including cancellation support.
- Added automatic idempotency keys for write requests when the caller does not provide one. Explicit keys continue to be honored.
- Validate configured client options at application startup and require a non-empty webhook secret when registering with explicit credentials.
- Use `Microsoft.Extensions.Http.Resilience` 11.0.0.
- Updated test dependencies and kept test-only package assets private to the test project.

### Fixed

- Improved handling of invalid scoped API keys and ensured request content is disposed if request URI construction fails.
