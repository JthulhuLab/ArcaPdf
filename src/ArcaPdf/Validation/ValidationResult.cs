namespace ArcaPdf.Validation;

/// <summary>
/// Outcome of validating an invoice: errors block PDF generation, warnings do not.
/// </summary>
public sealed class ValidationResult
{
    internal ValidationResult(IEnumerable<ValidationIssue> issues)
    {
        var all = issues.ToList();
        Errors = all.Where(i => i.Severity == ValidationSeverity.Error).ToList();
        Warnings = all.Where(i => i.Severity == ValidationSeverity.Warning).ToList();
    }

    public IReadOnlyList<ValidationIssue> Errors { get; }

    public IReadOnlyList<ValidationIssue> Warnings { get; }

    public bool IsValid => Errors.Count == 0;
}
