using System.Text.Json.Serialization;
using Bachs.Models.Common;

namespace Bachs.Models.Misc;

public sealed record BachsSupportedCurrencies
{
    [JsonPropertyName("fiat")]
    public required IReadOnlyList<BachsCurrency> Fiat { get; init; }

    [JsonPropertyName("crypto")]
    public required IReadOnlyList<BachsCurrency> Crypto { get; init; }
}
