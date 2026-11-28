using ArcaPdf.Model;

namespace ArcaPdf.Sample.Homologation;

/// <summary>
/// The test sale sent to homologation: a Factura B of products to an unidentified consumidor final.
/// Prices include IVA, as on any Factura B.
/// </summary>
internal sealed record TestSale
{
    public const decimal VatPercentage = 21m;

    public string RecipientName { get; init; } = "Consumidor Final";

    public string RecipientAddress { get; init; } = "-";

    public string PaymentTerms { get; init; } = "Contado";

    public IReadOnlyList<LineItem> Items { get; init; } =
    [
        new() { Quantity = 2, Description = "Café molido 250 g", UnitPrice = 4_990m },
        new() { Quantity = 1, Description = "Yerba mate 1 kg", UnitPrice = 3_420m },
    ];

    public decimal TotalAmount => Items.Sum(i => i.Subtotal);

    public decimal NetAmount => Math.Round(TotalAmount / (1 + (VatPercentage / 100m)), 2, MidpointRounding.AwayFromZero);

    public decimal VatAmount => TotalAmount - NetAmount;
}
