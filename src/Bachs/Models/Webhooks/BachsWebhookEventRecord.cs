using System.Text.Json;
using System.Text.Json.Serialization;

namespace Bachs.Models.Webhooks;

/// <summary>
/// Represents a single webhook event record returned from the Bachs API.
/// </summary>
public sealed record BachsWebhookeventRecord
{
    [JsonPropertyName("event_id")]
    public string EventId { get; init; } = string.Empty;

    [JsonPropertyName("event_type")]
    public string EventType { get; init; } = string.Empty;

    [JsonPropertyName("entity_type")]
    public string EntityType { get; init; } = string.Empty;

    [JsonPropertyName("entity_id")]
    public string EntityId { get; init; } = string.Empty;

    [JsonPropertyName("created_at")]
    public string CreatedAtString { get; init; } = string.Empty;

    [JsonIgnore]
    public DateTimeOffset? CreatedAt =>
        DateTimeOffset.TryParse(CreatedAtString, out var result) ? result : null;

    [JsonPropertyName("payload")]
    public BachsWebhookPayload Payload { get; init; } = new();

    [JsonPropertyName("attempts")]
    public List<BachsWebhookAttempt> Attempts { get; init; } = [];
}

public sealed record BachsWebhookPayload
{
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    [JsonPropertyName("created_at")]
    public string CreatedAtString { get; init; } = string.Empty;

    [JsonIgnore]
    public DateTimeOffset? CreatedAt =>
        DateTimeOffset.TryParse(CreatedAtString, out var result) ? result : null;

    [JsonPropertyName("organization_id")]
    public string OrganizationId { get; init; } = string.Empty;

    [JsonPropertyName("data")]
    public BachsWebhookCustomerData Data { get; init; } = new();
}

/// <summary>
/// Represents the customer data associated with a webhook event payload.
/// </summary>
public sealed record BachsWebhookCustomerData
{
    [JsonPropertyName("customer_id")]
    public string CustomerId { get; init; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; init; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("phone_number")]
    public string? PhoneNumber { get; init; }

    [JsonPropertyName("metadata")]
    public JsonElement? Metadata { get; init; }

    [JsonPropertyName("billing_address")]
    public BachsBillingAddress? BillingAddress { get; init; }

    [JsonPropertyName("created_at")]
    public string CreatedAtString { get; init; } = string.Empty;

    [JsonIgnore]
    public DateTimeOffset? CreatedAt =>
        DateTimeOffset.TryParse(CreatedAtString, out var result) ? result : null;

    [JsonPropertyName("updated_at")]
    public string UpdatedAtString { get; init; } = string.Empty;

    [JsonIgnore]
    public DateTimeOffset? UpdatedAt =>
        DateTimeOffset.TryParse(UpdatedAtString, out var result) ? result : null;
}

/// <summary>
/// Represents the billing address associated with a webhook event payload.
/// </summary>
public sealed record BachsBillingAddress
{
    [JsonPropertyName("line1")]
    public string? Line1 { get; init; }

    [JsonPropertyName("line2")]
    public string? Line2 { get; init; }

    [JsonPropertyName("city")]
    public string? City { get; init; }

    [JsonPropertyName("state")]
    public string? State { get; init; }

    [JsonPropertyName("postal_code")]
    public string? PostalCode { get; init; }

    [JsonPropertyName("country")]
    public string? Country { get; init; }
}

/// <summary>
/// Represents a single webhook attempt associated with a webhook event.
/// </summary>
public sealed record BachsWebhookAttempt
{
    [JsonPropertyName("attempt_id")]
    public string AttemptId { get; init; } = string.Empty;

    [JsonPropertyName("attempt_no")]
    public int AttemptNo { get; init; }

    [JsonPropertyName("status")]
    public string Status { get; init; } = string.Empty;

    [JsonPropertyName("callback_url")]
    public string? CallbackUrl { get; init; }

    [JsonPropertyName("http_status")]
    public int? HttpStatus { get; init; }

    [JsonPropertyName("response_snippet")]
    public string? ResponseSnippet { get; init; }

    [JsonPropertyName("last_error")]
    public string? LastError { get; init; }

    [JsonPropertyName("created_at")]
    public string CreatedAtString { get; init; } = string.Empty;

    [JsonIgnore]
    public DateTimeOffset? CreatedAt =>
        DateTimeOffset.TryParse(CreatedAtString, out var result) ? result : null;

    [JsonPropertyName("updated_at")]
    public string UpdatedAtString { get; init; } = string.Empty;

    [JsonIgnore]
    public DateTimeOffset? UpdatedAt =>
        DateTimeOffset.TryParse(UpdatedAtString, out var result) ? result : null;
}
