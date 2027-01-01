using System.Text.Json.Serialization;

namespace Bachs.Models.Webhooks;

/// <summary>
/// Represents a list of webhook events returned from the Bachs API.
/// </summary>
public sealed record BachsListWebhookEvents
{
    [JsonPropertyName("total")]
    public int Total { get; init; }

    [JsonPropertyName("limit")]
    public int Limit { get; init; }

    [JsonPropertyName("offset")]
    public int Offset { get; init; }

    public IReadOnlyList<WebhookItem> Items { get; init; } = [];
}

/// <summary>
/// Represents a single webhook event item in the list of webhook events.
/// </summary>
public sealed record WebhookItem
{
    [JsonPropertyName("event_id")]
    public string EventId { get; init; } = string.Empty;

    [JsonPropertyName("event_type")]
    public string EventType { get; init; } = string.Empty;

    [JsonPropertyName("entity_type")]
    public string? EntityType { get; init; }

    [JsonPropertyName("entity_id")]
    public string? EntityId { get; init; }

    [JsonPropertyName("created_at")]
    public string? CreatedAtString { get; init; }

    [JsonIgnore]
    public DateTimeOffset? CreatedAt =>
        DateTimeOffset.TryParse(CreatedAtString, out var result) ? result : null;

    [JsonPropertyName("account")]
    public string? Account { get; init; }

    [JsonPropertyName("attempts")]
    public int Attempts { get; init; }

    [JsonPropertyName("success")]
    public int Success { get; init; }

    [JsonPropertyName("failed")]
    public int Failed { get; init; }

    [JsonPropertyName("last_attempt_status")]
    public string? LastAttemptStatus { get; init; }

    [JsonPropertyName("last_attempt_http_status")]
    public int? LastAttemptHttpStatus { get; init; }

    [JsonPropertyName("last_attempt_error")]
    public string? LastAttemptError { get; init; }

    [JsonPropertyName("last_attempt_at")]
    public string? LastAttemptedAtString { get; init; }

    [JsonIgnore]
    public DateTimeOffset? LastAttemptedAt =>
        DateTimeOffset.TryParse(LastAttemptedAtString, out var result) ? result : null;
}
