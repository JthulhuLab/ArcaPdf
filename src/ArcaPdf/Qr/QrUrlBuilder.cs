using System.Globalization;
using System.Text;
using System.Text.Json;
using ArcaPdf.Model;

namespace ArcaPdf.Qr;

/// <summary>
/// Builds the URL encoded in the invoice QR (RG 4892/2020), following ARCA's specification; see docs/QR.md.
/// </summary>
internal static class QrUrlBuilder
{
    /// <summary>{URL} as defined by the specification. www.afip.gob.ar/fe/qr/ redirects to the same service.</summary>
    public const string BaseUrl = "https://www.arca.gob.ar/fe/qr/";

    private const int FormatVersion = 1;
    private const string Pesos = "PES";
    private const string CaeAuthorization = "E";

    public static string Build(Invoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);

        return Build(BaseUrl, FromInvoice(invoice));
    }

    public static string Build(string baseUrl, QrData data)
    {
        string json = Serialize(data);
        string payload = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));

        return $"{baseUrl}?p={payload}";
    }

    public static string Serialize(QrData data) => JsonSerializer.Serialize(data);

    public static QrData FromInvoice(Invoice invoice) => new()
    {
        Version = FormatVersion,
        IssueDate = invoice.IssueDate,
        IssuerCuit = ParseDigits(invoice.Issuer.Cuit, "issuer CUIT"),
        PointOfSale = invoice.PointOfSale,
        InvoiceType = (int)invoice.Type,
        InvoiceNumber = invoice.Number,
        TotalAmount = Math.Round(invoice.TotalAmount, 2, MidpointRounding.AwayFromZero),
        Currency = Pesos,
        ExchangeRate = 1m,
        RecipientDocumentType = (int)invoice.Recipient.DocumentType,
        RecipientDocumentNumber = ParseDigits(invoice.Recipient.DocumentNumber, "recipient document number"),
        AuthorizationType = CaeAuthorization,
        AuthorizationCode = ParseDigits(invoice.Cae, "CAE"),
    };

    // The QR carries these values as JSON numbers, so anything that is not plain digits cannot be encoded.
    private static long ParseDigits(string? value, string description)
    {
        if (string.IsNullOrEmpty(value)
            || !value.All(char.IsAsciiDigit)
            || !long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out long number))
        {
            throw new ArgumentException(
                $"The {description} must contain only digits to be encoded in the QR, but was '{value}'.",
                "invoice");
        }

        return number;
    }
}
