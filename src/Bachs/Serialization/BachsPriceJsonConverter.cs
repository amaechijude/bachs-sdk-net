using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Bachs.Models.Common;

namespace Bachs.Serialization;

public sealed class BachsPriceJsonConverter : JsonConverter<BachsPrice>
{
    public override BachsPrice Read(
        ref Utf8JsonReader reader,
        Type type,
        JsonSerializerOptions options
    )
    {
        if (reader.TokenType == JsonTokenType.Number)
        {
            return new BachsPrice(reader.GetDecimal());
        }

        if (reader.TokenType != JsonTokenType.String)
        {
            reader.Skip();
            return BachsPrice.Zero;
        }

        return (
            decimal.TryParse(
                reader.GetString(),
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out var value
            )
        )
            ? new BachsPrice(value)
            : BachsPrice.Zero;
    }

    public override void Write(
        Utf8JsonWriter writer,
        BachsPrice value,
        JsonSerializerOptions options
    ) => writer.WriteStringValue(value.ToApiString());
}
