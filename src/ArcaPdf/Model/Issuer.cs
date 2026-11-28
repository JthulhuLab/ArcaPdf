namespace ArcaPdf.Model;

/// <summary>
/// Emisor del comprobante.
/// </summary>
public sealed record Issuer
{
    /// <summary>Razón social.</summary>
    public required string LegalName { get; init; }

    /// <summary>CUIT as 11 digits, without dashes.</summary>
    public required string Cuit { get; init; }

    public required string Address { get; init; }

    public required VatCondition VatCondition { get; init; }

    /// <summary>Número de inscripción en Ingresos Brutos.</summary>
    public required string Iibb { get; init; }

    /// <summary>Fecha de inicio de actividades.</summary>
    public required DateOnly ActivityStartDate { get; init; }
}
