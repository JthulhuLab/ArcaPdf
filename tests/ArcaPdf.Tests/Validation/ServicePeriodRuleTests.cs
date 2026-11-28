using ArcaPdf.Model;
using ArcaPdf.Validation;

namespace ArcaPdf.Tests.Validation;

public class ServicePeriodRuleTests
{
    private static readonly ServicePeriod November = new()
    {
        From = new DateOnly(2026, 11, 1),
        To = new DateOnly(2026, 11, 30),
        PaymentDueDate = new DateOnly(2026, 12, 10),
    };

    [Fact]
    public void ProductsWithoutServicePeriodPass()
    {
        Invoice invoice = TestInvoices.ValidFacturaA() with { Concept = InvoiceConcept.Products, ServicePeriod = null };

        Assert.Empty(new ServicePeriodRule().Check(invoice));
    }

    [Theory]
    [InlineData(InvoiceConcept.Services)]
    [InlineData(InvoiceConcept.ProductsAndServices)]
    public void ServicesWithServicePeriodPass(InvoiceConcept concept)
    {
        Invoice invoice = TestInvoices.ValidFacturaA() with { Concept = concept, ServicePeriod = November };

        Assert.Empty(new ServicePeriodRule().Check(invoice));
    }

    [Theory]
    [InlineData(InvoiceConcept.Services)]
    [InlineData(InvoiceConcept.ProductsAndServices)]
    public void ServicesWithoutServicePeriodFail(InvoiceConcept concept)
    {
        Invoice invoice = TestInvoices.ValidFacturaA() with { Concept = concept, ServicePeriod = null };

        ValidationIssue issue = Assert.Single(new ServicePeriodRule().Check(invoice));
        Assert.Equal(ValidationCodes.ServicePeriodRequired, issue.Code);
    }
}
