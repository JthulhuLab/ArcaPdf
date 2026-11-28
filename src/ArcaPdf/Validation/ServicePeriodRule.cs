using ArcaPdf.Model;

namespace ArcaPdf.Validation;

/// <summary>
/// Invoices that include services must state the service period and payment due date (RG 1415).
/// </summary>
internal sealed class ServicePeriodRule : IValidationRule
{
    public IEnumerable<ValidationIssue> Check(Invoice invoice)
    {
        bool includesServices = invoice.Concept is InvoiceConcept.Services or InvoiceConcept.ProductsAndServices;

        if (includesServices && invoice.ServicePeriod is null)
        {
            yield return new ValidationIssue(
                ValidationCodes.ServicePeriodRequired,
                $"Invoices with concept {invoice.Concept} require a service period and payment due date.",
                ValidationSeverity.Error);
        }
    }
}
