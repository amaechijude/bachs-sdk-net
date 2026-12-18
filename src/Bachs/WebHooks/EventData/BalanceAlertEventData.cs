using System.Text.Json.Serialization;
using Bachs.Models.Common;

namespace Bachs.WebHooks.EventData;

/// <summary>
/// Event data for a <c>balance_alert.triggered</c> webhook.
/// </summary>
public sealed record BalanceAlertEventData
{
    /// <summary>
    /// Currency whose available balance crossed below its configured threshold.
    /// </summary>
    [JsonPropertyName("currency")]
    public BachsCurrency Currency { get; init; } = BachsCurrency.USD;

    /// <summary>
    /// Available balance when the alert was triggered.
    /// </summary>
    [JsonPropertyName("available_balance")]
    public BachsPrice AvailableBalance { get; init; }

    /// <summary>
    /// Configured low-balance threshold.
    /// </summary>
    [JsonPropertyName("threshold")]
    public BachsPrice Threshold { get; init; }
}
