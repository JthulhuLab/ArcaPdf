using System.Globalization;
using ArcaPdf.Model;

namespace ArcaPdf.Rendering;

/// <summary>
/// Turns model values into the Spanish text printed on the PDF (Argentine number and date formats).
/// </summary>
internal static class PrintFormat
{
    // Built by hand instead of CultureInfo("es-AR") so the output does not depend on the ICU data
    // installed on the machine (or on InvariantGlobalization being enabled).
    private static readonly NumberFormatInfo Numbers = new()
    {
        NumberDecimalSeparator = ",",
        NumberGroupSeparator = ".",
        NegativeSign = "-",
    };

    public static string Amount(decimal value) => value.ToString("#,##0.00", Numbers);

    public static string Money(decimal value) => $"$ {Amount(value)}";

    public static string Quantity(decimal value) => value.ToString("#,##0.##", Numbers);

    public static string Percentage(decimal value) => $"{value.ToString("0.##", Numbers)}%";

    public static string Date(DateOnly value) => value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    public static string PointOfSale(int value) => value.ToString("00000", CultureInfo.InvariantCulture);

    public static string InvoiceNumber(long value) => value.ToString("00000000", CultureInfo.InvariantCulture);

    /// <summary>30712345671 → 30-71234567-1. Anything that is not 11 digits is printed as given.</summary>
    public static string Cuit(string value) =>
        value.Length == 11 && value.All(char.IsAsciiDigit)
            ? $"{value[..2]}-{value[2..10]}-{value[10..]}"
            : value;

    public static string Letter(InvoiceType type) => type switch
    {
        InvoiceType.FacturaA => "A",
        InvoiceType.FacturaB => "B",
        InvoiceType.FacturaC => "C",
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unsupported invoice type."),
    };

    /// <summary>Código del tipo de comprobante as printed under the letter, for example "COD. 01".</summary>
    public static string TypeCode(InvoiceType type) =>
        $"COD. {((int)type).ToString("00", CultureInfo.InvariantCulture)}";

    public static string VatCondition(VatCondition value) => value switch
    {
        Model.VatCondition.ResponsableInscripto => "IVA Responsable Inscripto",
        Model.VatCondition.Exento => "IVA Sujeto Exento",
        Model.VatCondition.ConsumidorFinal => "Consumidor Final",
        Model.VatCondition.Monotributo => "Responsable Monotributo",
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, "Unsupported VAT condition."),
    };

    public static string DocumentType(DocumentType value) => value switch
    {
        Model.DocumentType.Cuit => "CUIT",
        Model.DocumentType.Cuil => "CUIL",
        Model.DocumentType.Dni => "DNI",
        Model.DocumentType.Other => "Doc. (Otro)",
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, "Unsupported document type."),
    };

    public static string DocumentNumber(DocumentType type, string number) =>
        type is Model.DocumentType.Cuit or Model.DocumentType.Cuil ? Cuit(number) : number;
}
