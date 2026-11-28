namespace ArcaPdf.Model;

/// <summary>
/// IVA discriminado para una alícuota.
/// </summary>
public sealed record VatRate
{
    /// <summary>Alícuota as a percentage, for example 21 or 10.5.</summary>
    public required decimal Percentage { get; init; }

    /// <summary>Neto gravado at this rate.</summary>
    public required decimal TaxableAmount { get; init; }

    public required decimal VatAmount { get; init; }
}
