namespace ArcaPdf.Model;

/// <summary>
/// Comprobante ya autorizado por ARCA, with its CAE.
/// </summary>
public sealed record Invoice
{
    public required InvoiceType Type { get; init; }

    public required int PointOfSale { get; init; }

    public required long Number { get; init; }

    public required DateOnly IssueDate { get; init; }

    public required Issuer Issuer { get; init; }

    public required Recipient Recipient { get; init; }

    public required InvoiceConcept Concept { get; init; }

    /// <summary>Required when <see cref="Concept"/> includes services.</summary>
    public ServicePeriod? ServicePeriod { get; init; }

    /// <summary>Condición de venta, as printed (for example "Contado").</summary>
    public required string PaymentTerms { get; init; }

    public required IReadOnlyList<LineItem> Items { get; init; }

    public IReadOnlyList<VatRate> VatRates { get; init; } = [];

    /// <summary>Importe neto (gravado).</summary>
    public required decimal NetAmount { get; init; }

    /// <summary>Total de IVA.</summary>
    public required decimal VatAmount { get; init; }

    /// <summary>Total de otros tributos.</summary>
    public decimal OtherTaxesAmount { get; init; }

    /// <summary>
    /// Otros Impuestos Nacionales Indirectos que inciden en el precio (impuestos internos, for example),
    /// printed in the Transparencia Fiscal block of a Factura B (RG 5614/2024). Zero when there are none.
    /// </summary>
    public decimal OtherNationalIndirectTaxesAmount { get; init; }

    public required decimal TotalAmount { get; init; }

    /// <summary>CAE as 14 digits.</summary>
    public required string Cae { get; init; }

    public required DateOnly CaeDueDate { get; init; }
}
