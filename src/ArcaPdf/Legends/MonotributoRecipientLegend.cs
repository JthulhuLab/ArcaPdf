using ArcaPdf.Model;

namespace ArcaPdf.Legends;

/// <summary>
/// RG 1415/2003, artículo 15, inciso a), as replaced by RG 5003/2021 (art. 20): "Los comprobantes emitidos a sujetos
/// monotributistas deberán contener la leyenda: [...]". It goes on the Factura A that a Responsable Inscripto issues to a
/// monotributista, whose IVA is discriminated since Ley 27.618.
/// </summary>
internal sealed class MonotributoRecipientLegend : ILegend
{
    public const string Text =
        "El crédito fiscal discriminado en el presente comprobante, sólo podrá ser computado a efectos del Régimen de "
        + "Sostenimiento e Inclusión Fiscal para Pequeños Contribuyentes de la Ley Nº 27.618";

    public LegendPlacement Placement => LegendPlacement.Body;

    public bool AppliesTo(Invoice invoice) =>
        invoice.Type == InvoiceType.FacturaA && invoice.Recipient.VatCondition == VatCondition.Monotributo;

    public string GetText(Invoice invoice) => Text;
}
