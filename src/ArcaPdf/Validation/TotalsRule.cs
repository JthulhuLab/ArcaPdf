using ArcaPdf.Model;

namespace ArcaPdf.Validation;

/// <summary>
/// Net amount + VAT + other taxes must equal the total, within $0.01.
/// </summary>
internal sealed class TotalsRule : IValidationRule
{
    private const decimal Tolerance = 0.01m;

    // TODO: the plan does not say whether the line items must add up to NetAmount,
    // or the VatRates to VatAmount. Neither is checked yet.
    public IEnumerable<ValidationIssue> Check(Invoice invoice)
    {
        decimal expected = invoice.NetAmount + invoice.VatAmount + invoice.OtherTaxesAmount;

        if (Math.Abs(expected - invoice.TotalAmount) > Tolerance)
        {
            yield return new ValidationIssue(
                ValidationCodes.TotalsMismatch,
                $"Net amount ({invoice.NetAmount}) + VAT ({invoice.VatAmount}) + other taxes ({invoice.OtherTaxesAmount}) "
                + $"= {expected}, but the total is {invoice.TotalAmount}.",
                ValidationSeverity.Error);
        }
    }
}
