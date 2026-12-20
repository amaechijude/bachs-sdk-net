using System.Text.Json.Serialization;
using Bachs.Models.Common;

namespace Bachs.Models.Misc;

/// <summary>
/// The banks supported for a country, as returned by the Bachs API.
/// </summary>
public sealed record BachsBankInfo
{
    /// <summary>Gets the ISO 3166-1 alpha-2 country code the banks belong to (e.g. <c>NG</c>).</summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>Gets the banks and payment institutions available in <see cref="Country"/>.</summary>
    public IReadOnlyList<BachsBank> Banks { get; init; } = [];
}

/// <summary>
/// A bank or payment institution.
/// </summary>
public sealed record BachsBank
{
    /// <summary>Gets the institution's display name.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>Gets the institution's bank code (e.g. <c>044</c>).</summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }
}
