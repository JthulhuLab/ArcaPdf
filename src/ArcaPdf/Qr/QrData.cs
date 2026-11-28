using System.Text.Json.Serialization;

namespace ArcaPdf.Qr;

/// <summary>
/// Datos del comprobante que codifica el QR, version 1 of ARCA's format (RG 4892/2020).
/// JSON names follow ARCA's specification; see docs/QR.md. Declaration order is the serialization order.
/// </summary>
internal sealed record QrData
{
    [JsonPropertyName("ver")]
    public required int Version { get; init; }

    [JsonPropertyName("fecha")]
    [JsonConverter(typeof(QrDateConverter))]
    public required DateOnly IssueDate { get; init; }

    [JsonPropertyName("cuit")]
    public required long IssuerCuit { get; init; }

    [JsonPropertyName("ptoVta")]
    public required int PointOfSale { get; init; }

    [JsonPropertyName("tipoCmp")]
    public required int InvoiceType { get; init; }

    [JsonPropertyName("nroCmp")]
    public required long InvoiceNumber { get; init; }

    [JsonPropertyName("importe")]
    [JsonConverter(typeof(QrDecimalConverter))]
    public required decimal TotalAmount { get; init; }

    [JsonPropertyName("moneda")]
    public required string Currency { get; init; }

    [JsonPropertyName("ctz")]
    [JsonConverter(typeof(QrDecimalConverter))]
    public required decimal ExchangeRate { get; init; }

    /// <summary>"De corresponder": when null, ARCA omits the field, as in real export invoices.</summary>
    [JsonPropertyName("tipoDocRec")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? RecipientDocumentType { get; init; }

    /// <summary>"De corresponder": omitted together with <see cref="RecipientDocumentType"/>.</summary>
    [JsonPropertyName("nroDocRec")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? RecipientDocumentNumber { get; init; }

    [JsonPropertyName("tipoCodAut")]
    public required string AuthorizationType { get; init; }

    [JsonPropertyName("codAut")]
    public required long AuthorizationCode { get; init; }
}
