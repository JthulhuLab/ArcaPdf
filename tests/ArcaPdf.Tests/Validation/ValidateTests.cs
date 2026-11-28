using ArcaPdf.Model;
using ArcaPdf.Validation;

namespace ArcaPdf.Tests.Validation;

public class ValidateTests
{
    [Fact]
    public void ValidInvoiceHasNoErrorsOrWarnings()
    {
        ValidationResult result = ArcaInvoice.Validate(TestInvoices.ValidFacturaA());

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    public void ErrorsFromEveryRuleAreCollected()
    {
        Invoice valid = TestInvoices.ValidFacturaA();
        Invoice invoice = valid with
        {
            Type = InvoiceType.FacturaB,
            TotalAmount = 1,
            Concept = InvoiceConcept.Services,
            Cae = "123",
            Issuer = valid.Issuer with { Cuit = "30712345672" },
        };

        ValidationResult result = ArcaInvoice.Validate(invoice);

        Assert.False(result.IsValid);
        Assert.Equal(
            [
                ValidationCodes.InvoiceTypeMismatch,
                ValidationCodes.TotalsMismatch,
                ValidationCodes.ServicePeriodRequired,
                ValidationCodes.InvalidCae,
                ValidationCodes.InvalidIssuerCuit,
            ],
            result.Errors.Select(e => e.Code));
    }

    [Fact]
    public void NullInvoiceThrows()
    {
        Assert.Throws<ArgumentNullException>(() => ArcaInvoice.Validate(null!));
    }
}
