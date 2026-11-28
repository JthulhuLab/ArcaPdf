using ArcaPdf.Model;

namespace ArcaPdf.Validation;

/// <summary>
/// The letter must match the VAT conditions of issuer and recipient (RG 1415):
/// A when a Responsable Inscripto invoices a Responsable Inscripto or a monotributista,
/// B when a Responsable Inscripto invoices anyone else,
/// C when the issuer is a monotributista or exento.
/// </summary>
internal sealed class InvoiceTypeRule : IValidationRule
{
    public IEnumerable<ValidationIssue> Check(Invoice invoice)
    {
        InvoiceType? expected = ExpectedType(invoice.Issuer.VatCondition, invoice.Recipient.VatCondition);

        if (expected is null)
        {
            yield return new ValidationIssue(
                ValidationCodes.IssuerCannotInvoice,
                $"An issuer with VAT condition {invoice.Issuer.VatCondition} cannot issue invoices.",
                ValidationSeverity.Error);
        }
        else if (invoice.Type != expected)
        {
            yield return new ValidationIssue(
                ValidationCodes.InvoiceTypeMismatch,
                $"An issuer with VAT condition {invoice.Issuer.VatCondition} invoicing a recipient with VAT condition "
                + $"{invoice.Recipient.VatCondition} must issue {expected}, not {invoice.Type}.",
                ValidationSeverity.Error);
        }
    }

    // RI to monotributista is FacturaA as the plan states; it is still under "Pendientes a confirmar".
    private static InvoiceType? ExpectedType(VatCondition issuer, VatCondition recipient) => issuer switch
    {
        VatCondition.ResponsableInscripto => recipient is VatCondition.ResponsableInscripto or VatCondition.Monotributo
            ? InvoiceType.FacturaA
            : InvoiceType.FacturaB,
        VatCondition.Monotributo or VatCondition.Exento => InvoiceType.FacturaC,
        _ => null,
    };
}
