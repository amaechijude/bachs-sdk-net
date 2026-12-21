using System.Text.Json;
using System.Text.Json.Serialization;
using Bachs.Models.Common;

namespace Bachs.Serialization;

public sealed class BachsCurrencyJsonConverter : JsonConverter<BachsCurrency>
{
    public override BachsCurrency Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            return new BachsCurrency(reader.GetString());
        }

        reader.Skip();
        return BachsCurrency.Unknown;
    }

    public override void Write(
        Utf8JsonWriter writer,
        BachsCurrency value,
        JsonSerializerOptions options
    ) => writer.WriteStringValue(value.Code);

    public override BachsCurrency ReadAsPropertyName(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    ) => new(reader.GetString());

    public override void WriteAsPropertyName(
        Utf8JsonWriter writer,
        BachsCurrency value,
        JsonSerializerOptions options
    ) => writer.WritePropertyName(value.Code);
}
