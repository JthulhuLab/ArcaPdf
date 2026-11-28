namespace ArcaPdf.Legends;

/// <summary>
/// Zones of the layout where a legend can go, following the "Checklist de datos obligatorios" in docs/PLAN.md.
/// </summary>
internal enum LegendPlacement
{
    /// <summary>Inside the recipient block.</summary>
    Recipient,

    /// <summary>After the items, next to the totals.</summary>
    Body,

    /// <summary>Lower left corner, to the left of the totals.</summary>
    BottomLeft,
}
