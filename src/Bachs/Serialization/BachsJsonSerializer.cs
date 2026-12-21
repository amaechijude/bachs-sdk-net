using System.Text.Json;
using System.Text.Json.Serialization;
using Bachs.Common;

namespace Bachs.Serialization;

/// <summary>
/// Provides shared JSON serializer settings used across the Bachs SDK.
/// </summary>
public static class BachsJsonSerializer
{
    private static readonly JsonSerializerOptions _defaultSerializerOptions =
        CreateDefaultOptions();

    /// <summary>
    /// Gets the shared default <see cref="JsonSerializerOptions"/> configured for the Bachs API.
    /// </summary>
    public static JsonSerializerOptions Options => _defaultSerializerOptions;

    /// <summary>
    /// Serializes an object to a JSON string using Bachs default conventions.
    /// </summary>
    public static string Serialize<T>(T message) =>
        JsonSerializer.Serialize(message, _defaultSerializerOptions);

    /// <summary>
    /// Deserializes a JSON string to the specified type using Bachs default conventions.
    /// </summary>
    public static T? Deserialize<T>(string message) =>
        JsonSerializer.Deserialize<T>(message, _defaultSerializerOptions);

    /// <summary>
    /// Deserializes a readonlySpan byte to the specified type using Bachs default conventions.
    /// </summary>
    public static T? Deserialize<T>(ReadOnlySpan<byte> message) =>
        JsonSerializer.Deserialize<T>(message, _defaultSerializerOptions);

    public static ValueTask<T?> DeserializeAsync<T>(
        Stream message,
        CancellationToken cancellationToken = default
    ) => JsonSerializer.DeserializeAsync<T>(message, _defaultSerializerOptions, cancellationToken);

    /// <summary>
    /// Gets the shared default <see cref="JsonSerializerOptions"/> configured for the Bachs API.
    /// </summary>
    /// <returns>The default <see cref="JsonSerializerOptions"/>.</returns>
    public static JsonSerializerOptions CreateDefaultOptions() =>
        new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNameCaseInsensitive = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString,
            Converters =
            {
                new BachsCurrencyEnumConverter(),
                new BachsErrorCodeJsonConverter(),
                new JsonStringEnumConverter(),
                new BachsPriceJsonConverter(),
            },
        };
}
