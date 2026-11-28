using ArcaPdf.Model;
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
}
