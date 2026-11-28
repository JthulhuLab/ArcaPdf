namespace ArcaPdf.Model;

/// <summary>
/// Ítem del comprobante.
/// </summary>
public sealed record LineItem
{
    public required decimal Quantity { get; init; }

    public required string Description { get; init; }

    public required decimal UnitPrice { get; init; }

    public decimal Subtotal => Quantity * UnitPrice;
}
