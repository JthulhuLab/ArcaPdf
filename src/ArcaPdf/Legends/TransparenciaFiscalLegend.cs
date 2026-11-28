using ArcaPdf.Model;
using ArcaPdf.Rendering;

namespace ArcaPdf.Legends;

/// <summary>
/// Régimen de Transparencia Fiscal al Consumidor (Ley 27.743, art. 99), regulated by RG 5614/2024, which replaced
/// RG 1415/2003, Anexo II, Apartado B, inciso g): "En el espacio inferior izquierdo: 1. Título 'Régimen de Transparencia
/// Fiscal al Consumidor (Ley 27.743)'. Debajo del mismo se mostrará el dato 'IVA Contenido' [...] y debajo el dato
/// 'Otros Impuestos Nacionales Indirectos', cada uno con su correspondiente valor."
/// </summary>
/// <remarks>
/// The "IVA Contenido" is the one of Apartado A, Título IV, inciso a), punto 2: a Responsable Inscripto invoicing an
/// exento, no alcanzado or consumidor final, which is what a Factura B is. See docs/open-items.md about the Factura C.
/// </remarks>
internal sealed class TransparenciaFiscalLegend : ILegend
{
    public const string Title = "Régimen de Transparencia Fiscal al Consumidor (Ley 27.743)";

    public LegendPlacement Placement => LegendPlacement.BottomLeft;

    public bool AppliesTo(Invoice invoice) =>
        invoice.Type == InvoiceType.FacturaB && invoice.Issuer.VatCondition == VatCondition.ResponsableInscripto;

    public string GetText(Invoice invoice) =>
        $"{Title}\n"
        + $"IVA Contenido: {PrintFormat.Money(invoice.VatAmount)}\n"
        + $"Otros Impuestos Nacionales Indirectos: {PrintFormat.Money(invoice.OtherNationalIndirectTaxesAmount)}";
}
