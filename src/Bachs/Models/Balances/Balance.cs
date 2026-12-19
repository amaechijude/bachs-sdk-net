using System.Text.Json;
using System.Text.Json.Serialization;
using Bachs.Models.Common;

namespace Bachs.Models.Balances;

public sealed record Balance
{
    [JsonPropertyName("account_id")]
    public string AccountId { get; init; } = string.Empty;

    [JsonPropertyName("balances")]
    public IReadOnlyList<CurrencyBalance> Balances { get; init; } = [];

    [JsonPropertyName("total_balance_usd")]
    public BachsPrice TotalBalanceUsd { get; init; }

    [JsonPropertyName("pending_settlements_by_day")]
    public JsonElement? PendingSettlementsByDay { get; init; }

    [JsonPropertyName("reserve_releases_by_day")]
    public IReadOnlyList<ReserveReleaseByDay> ReserveReleaseByDay { get; init; } = [];
}

public sealed record CurrencyBalance
{
    [JsonPropertyName("currency")]
    public BachsCurrency Currency { get; init; }

    [JsonPropertyName("available_balance")]
    public BachsPrice AvailableBalance { get; init; }

    [JsonPropertyName("pending_balance")]
    public BachsPrice PendingBalance { get; init; }

    [JsonPropertyName("reserve_balance")]
    public BachsPrice ReserveBalance { get; init; } = new BachsPrice(0);
}

public sealed record ReserveReleaseByDay
{
    [JsonPropertyName("date")]
    public DateTimeOffset Date { get; init; }

    [JsonPropertyName("currency")]
    public BachsCurrency Currency { get; init; }

    [JsonPropertyName("total")]
    public BachsPrice Total { get; init; }
}

/// <summary>
/// Automatic payout schedule settings.
/// </summary>
public sealed record BalanceSettings
{
    [JsonPropertyName("schedule_by_currency")]
    public IReadOnlyDictionary<BachsCurrency, PayoutSchedule> ScheduleByCurrency { get; init; } =
        new Dictionary<BachsCurrency, PayoutSchedule>();
}

public sealed record PayoutSchedule
{
    [JsonPropertyName("currency")]
    public BachsCurrency Currency { get; init; }

    [JsonPropertyName("payout_currency")]
    public BachsCurrency PayoutCurrency { get; init; }

    [JsonPropertyName("interval")]
    public string Interval { get; init; } = string.Empty;

    [JsonPropertyName("weekly_payout_days")]
    public IReadOnlyList<string>? WeeklyPayoutDays { get; init; }

    [JsonPropertyName("monthly_payout_days")]
    public IReadOnlyList<int>? MonthlyPayoutDays { get; init; }

    [JsonPropertyName("anchor_hour_utc")]
    public int? AnchorHourUtc { get; init; }

    [JsonPropertyName("minimum_amount")]
    public BachsPrice? MinimumAmount { get; init; }

    [JsonPropertyName("next_run_at")]
    public DateTimeOffset? NextRunAt { get; init; }

    [JsonPropertyName("last_run_at")]
    public DateTimeOffset? LastRunAt { get; init; }

    [JsonPropertyName("last_withdrawal_id")]
    public string? LastWithdrawalId { get; init; }

    [JsonPropertyName("disabled_reason")]
    public string? DisabledReason { get; init; }
}
