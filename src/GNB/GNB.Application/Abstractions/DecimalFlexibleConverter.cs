using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>
/// Allows decimal values to be read from JSON numbers (e.g. 0.89)
/// or strings with dot ("0.89") or comma ("0,89") decimal separators.
/// </summary>
public sealed class DecimalFlexibleConverter : JsonConverter<decimal>
{
    public override decimal Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        // 1) If the JSON token is a NUMBER (e.g., 0.89), read it directly.
        if (reader.TokenType == JsonTokenType.Number)
            return reader.GetDecimal();

        // 2) If the JSON token is a STRING (e.g., "0.89" or "0,89"), try to parse it.
        if (reader.TokenType == JsonTokenType.String)
        {
            var s = reader.GetString() ?? string.Empty;

            // Try invariant culture first (expects dot as decimal separator).
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var d))
                return d;

            // Fallback: Spanish culture (comma decimal separator).
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.GetCultureInfo("es-ES"), out d))
                return d;

            throw new JsonException($"Cannot parse decimal from '{s}'.");
        }

        // 3) Any other token type is invalid for a decimal.
        throw new JsonException($"Unexpected token {reader.TokenType} when parsing decimal.");
    }

    public override void Write(Utf8JsonWriter writer, decimal value, JsonSerializerOptions options)
        => writer.WriteNumberValue(value); // Always writes as a JSON number (no quotes).
}
