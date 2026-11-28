namespace ArcaPdf.Validation;

/// <summary>
/// A single validation finding. <see cref="Code"/> is one of <see cref="ValidationCodes"/>.
/// </summary>
public sealed record ValidationIssue(string Code, string Message, ValidationSeverity Severity);
