using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ArcaPdf.Qr;

/// <summary>
/// Writes a decimal as a JSON number without trailing zeros (12100, 1210.5), like ARCA's official example.
/// </summary>
internal sealed class QrDecimalConverter : JsonConverter<decimal>
{
    public override decimal Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.GetDecimal();

    public override void Write(Utf8JsonWriter writer, decimal value, JsonSerializerOptions options) =>
        writer.WriteRawValue(value.ToString("0.############################", CultureInfo.InvariantCulture));
}

/// <summary>
/// Writes a date as RFC 3339 full-date (yyyy-MM-dd).
/// </summary>
internal sealed class QrDateConverter : JsonConverter<DateOnly>
{
    private const string Format = "yyyy-MM-dd";

    public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        DateOnly.ParseExact(reader.GetString()!, Format, CultureInfo.InvariantCulture);

    public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.ToString(Format, CultureInfo.InvariantCulture));
}
