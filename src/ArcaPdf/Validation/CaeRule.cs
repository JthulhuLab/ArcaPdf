using ArcaPdf.Model;

namespace ArcaPdf.Validation;

/// <summary>
/// The CAE must be exactly 14 digits.
/// </summary>
internal sealed class CaeRule : IValidationRule
{
    private const int CaeLength = 14;

    public IEnumerable<ValidationIssue> Check(Invoice invoice)
    {
        string? cae = invoice.Cae;

        if (cae is null || cae.Length != CaeLength || !cae.All(char.IsAsciiDigit))
        {
            yield return new ValidationIssue(
                ValidationCodes.InvalidCae,
                $"The CAE must be exactly {CaeLength} digits, but was '{cae}'.",
                ValidationSeverity.Error);
        }
    }
}
