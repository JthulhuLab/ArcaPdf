using ArcaPdf.Model;

namespace ArcaPdf.Validation;

internal interface IValidationRule
{
    IEnumerable<ValidationIssue> Check(Invoice invoice);
}
