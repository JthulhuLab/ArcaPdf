using ArcaPdf.Model;

namespace ArcaPdf.Legends;

/// <summary>
/// A legend that the regulations require on some invoices. Each implementation cites its RG.
/// </summary>
internal interface ILegend
{
    /// <summary>Where the renderer prints the legend.</summary>
    LegendPlacement Placement { get; }

    bool AppliesTo(Invoice invoice);

    /// <summary>The printed text, in Spanish. Lines are separated by '\n'; the first one is the title when there are several.</summary>
    string GetText(Invoice invoice);
}
