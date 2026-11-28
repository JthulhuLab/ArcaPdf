namespace ArcaPdf.Model;

/// <summary>
/// Receptor del comprobante.
/// </summary>
public sealed record Recipient
{
    public required string Name { get; init; }

    public required DocumentType DocumentType { get; init; }

    /// <summary>Document number as digits only. A CUIT goes without dashes.</summary>
    public required string DocumentNumber { get; init; }

    public required string Address { get; init; }

    public required VatCondition VatCondition { get; init; }
}
