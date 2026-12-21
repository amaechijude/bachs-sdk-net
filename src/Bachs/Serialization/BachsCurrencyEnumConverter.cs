using System.Text.Json;
using System.Text.Json.Serialization;
using Bachs.Models.Common;

namespace Bachs.Serialization;

public sealed class BachsCurrencyEnumConverter : JsonConverter<BachsCurrency>
{
    public override BachsCurrency Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        if (
            reader.TokenType == JsonTokenType.String
            && Enum.TryParse<BachsCurrency>(reader.GetString(), ignoreCase: true, out var value)
        )
        {
            return value;
        }

        return BachsCurrency.Unknown;
    }

    public override void Write(
        Utf8JsonWriter writer,
        BachsCurrency value,
        JsonSerializerOptions options
    ) => writer.WriteStringValue(value.ToString());
}
