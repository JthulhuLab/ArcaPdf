using ArcaPdf.Model;

namespace ArcaPdf.Validation;

/// <summary>
/// Every CUIT on the invoice (the issuer's, and the recipient's when identified by CUIT)
/// must be 11 digits with a valid check digit.
/// </summary>
internal sealed class CuitRule : IValidationRule
{
    public IEnumerable<ValidationIssue> Check(Invoice invoice)
    {
        if (!CuitValidator.IsValid(invoice.Issuer.Cuit))
        {
            yield return new ValidationIssue(
                ValidationCodes.InvalidIssuerCuit,
                $"The issuer CUIT '{invoice.Issuer.Cuit}' is not 11 digits with a valid check digit.",
                ValidationSeverity.Error);
        }

        if (invoice.Recipient.DocumentType == DocumentType.Cuit && !CuitValidator.IsValid(invoice.Recipient.DocumentNumber))
        {
            yield return new ValidationIssue(
                ValidationCodes.InvalidRecipientCuit,
                $"The recipient CUIT '{invoice.Recipient.DocumentNumber}' is not 11 digits with a valid check digit.",
                ValidationSeverity.Error);
        }
    }
}
