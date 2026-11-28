namespace ArcaPdf.Validation;

/// <summary>
/// Thrown by <see cref="ArcaInvoice.Generate"/> when the invoice has validation errors.
/// </summary>
public sealed class InvoiceValidationException : Exception
{
    public InvoiceValidationException(ValidationResult result)
        : base(BuildMessage(result))
    {
        Result = result;
    }

    /// <summary>The full validation outcome, errors and warnings included.</summary>
    public ValidationResult Result { get; }

    private static string BuildMessage(ValidationResult result)
    {
        ArgumentNullException.ThrowIfNull(result);

        IEnumerable<string> lines = result.Errors.Select(e => $"- {e.Code}: {e.Message}");
        return "The invoice is not valid, so no PDF was generated:" + Environment.NewLine
            + string.Join(Environment.NewLine, lines);
    }
}
