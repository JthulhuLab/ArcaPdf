using ArcaPdf.Model;

namespace ArcaPdf.Validation;

internal static class InvoiceValidator
{
    private static readonly IValidationRule[] Rules =
    [
        new InvoiceTypeRule(),
        new TotalsRule(),
        new ServicePeriodRule(),
        new CaeRule(),
        new CuitRule(),
    ];

    public static ValidationResult Validate(Invoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);

        return new ValidationResult(Rules.SelectMany(rule => rule.Check(invoice)));
    }
}
