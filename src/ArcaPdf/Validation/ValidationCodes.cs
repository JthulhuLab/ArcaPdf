namespace ArcaPdf.Validation;

/// <summary>
/// Stable identifiers for each validation finding.
/// </summary>
public static class ValidationCodes
{
    public const string InvoiceTypeMismatch = nameof(InvoiceTypeMismatch);
    public const string IssuerCannotInvoice = nameof(IssuerCannotInvoice);
    public const string TotalsMismatch = nameof(TotalsMismatch);
    public const string ServicePeriodRequired = nameof(ServicePeriodRequired);
    public const string InvalidCae = nameof(InvalidCae);
    public const string InvalidIssuerCuit = nameof(InvalidIssuerCuit);
    public const string InvalidRecipientCuit = nameof(InvalidRecipientCuit);
}
