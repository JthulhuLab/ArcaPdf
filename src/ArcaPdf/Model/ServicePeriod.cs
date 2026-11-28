namespace ArcaPdf.Model;

/// <summary>
/// Período facturado y vencimiento de pago, required when the invoice includes services.
/// </summary>
public sealed record ServicePeriod
{
    public required DateOnly From { get; init; }

    public required DateOnly To { get; init; }

    public required DateOnly PaymentDueDate { get; init; }
}
