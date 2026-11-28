using ArcaPdf.Model;

namespace ArcaPdf.Legends;

/// <summary>
/// "A CONSUMIDOR FINAL" in the recipient data of a Factura B. The wording comes from RG 3561/2013, Anexo II, Capítulo B,
/// punto 1.1.2, Sector B, ítem 3, as replaced by RG 5003/2021 (art. 22): in a 'Factura B', "La leyenda 'A CONSUMIDOR
/// FINAL', de tratarse de un consumidor final."
/// </summary>
/// <remarks>
/// RG 3561 regulates controladores fiscales; it is applied here to the electronic Factura B as docs/PLAN.md asks.
/// See docs/open-items.md.
/// </remarks>
internal sealed class ConsumidorFinalLegend : ILegend
{
    public const string Text = "A CONSUMIDOR FINAL";

    public LegendPlacement Placement => LegendPlacement.Recipient;

    public bool AppliesTo(Invoice invoice) =>
        invoice.Type == InvoiceType.FacturaB && invoice.Recipient.VatCondition == VatCondition.ConsumidorFinal;

    public string GetText(Invoice invoice) => Text;
}
