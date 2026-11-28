using ArcaPdf.Model;

namespace ArcaPdf.Legends;

/// <summary>
/// Every legend the library knows. When ARCA adds one, it gets its own class and goes in this list.
/// </summary>
internal static class LegendRegistry
{
    public static IReadOnlyList<ILegend> All { get; } =
    [
        new ConsumidorFinalLegend(),
        new MonotributoRecipientLegend(),
        new TransparenciaFiscalLegend(),
    ];

    /// <summary>The texts of the legends that apply to the invoice and go in <paramref name="placement"/>.</summary>
    public static IReadOnlyList<string> For(Invoice invoice, LegendPlacement placement) =>
        All.Where(l => l.Placement == placement && l.AppliesTo(invoice)).Select(l => l.GetText(invoice)).ToList();
}
