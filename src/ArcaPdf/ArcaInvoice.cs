using ArcaPdf.Model;
using ArcaPdf.Qr;
using ArcaPdf.Rendering;
using ArcaPdf.Validation;

namespace ArcaPdf;

/// <summary>
/// Entry point of the library.
/// </summary>
public static class ArcaInvoice
{
    /// <summary>
    /// Checks the invoice letter, totals and required fields, as described in docs/PLAN.md.
    /// </summary>
    public static ValidationResult Validate(Invoice invoice) => InvoiceValidator.Validate(invoice);

    /// <summary>
    /// Validates the invoice and renders its PDF on A4, with the QR and the CAE.
    /// </summary>
    /// <returns>The PDF file contents.</returns>
    /// <exception cref="InvoiceValidationException"><see cref="Validate"/> found errors; warnings do not block generation.</exception>
    public static byte[] Generate(Invoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);

        ValidationResult result = Validate(invoice);
        if (!result.IsValid)
        {
            throw new InvoiceValidationException(result);
        }

        return InvoiceRenderer.Render(invoice);
    }

    /// <summary>
    /// Builds the URL that the invoice QR must encode (RG 4892/2020). It does not run <see cref="Validate"/>.
    /// </summary>
    /// <exception cref="ArgumentException">The issuer CUIT, recipient document number or CAE is not made of digits.</exception>
    public static string BuildQrUrl(Invoice invoice) => QrUrlBuilder.Build(invoice);
}
