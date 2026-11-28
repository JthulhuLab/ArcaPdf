using ArcaPdf.Model;
using ArcaPdf.Validation;

namespace ArcaPdf.Tests.Validation;

public class InvoiceTypeRuleTests
{
    [Theory]
    [InlineData(VatCondition.ResponsableInscripto, VatCondition.ResponsableInscripto, InvoiceType.FacturaA)]
    [InlineData(VatCondition.ResponsableInscripto, VatCondition.Monotributo, InvoiceType.FacturaA)]
    [InlineData(VatCondition.ResponsableInscripto, VatCondition.ConsumidorFinal, InvoiceType.FacturaB)]
    [InlineData(VatCondition.ResponsableInscripto, VatCondition.Exento, InvoiceType.FacturaB)]
    [InlineData(VatCondition.Monotributo, VatCondition.ResponsableInscripto, InvoiceType.FacturaC)]
    [InlineData(VatCondition.Monotributo, VatCondition.ConsumidorFinal, InvoiceType.FacturaC)]
    [InlineData(VatCondition.Exento, VatCondition.ResponsableInscripto, InvoiceType.FacturaC)]
    public void MatchingLetterPasses(VatCondition issuer, VatCondition recipient, InvoiceType type)
    {
        Invoice invoice = TestInvoices.ValidFacturaA().WithVatConditions(issuer, recipient) with { Type = type };

        Assert.Empty(new InvoiceTypeRule().Check(invoice));
    }

    [Theory]
    [InlineData(VatCondition.ResponsableInscripto, VatCondition.ResponsableInscripto, InvoiceType.FacturaB)]
    [InlineData(VatCondition.ResponsableInscripto, VatCondition.Monotributo, InvoiceType.FacturaB)]
    [InlineData(VatCondition.ResponsableInscripto, VatCondition.ConsumidorFinal, InvoiceType.FacturaA)]
    [InlineData(VatCondition.ResponsableInscripto, VatCondition.Exento, InvoiceType.FacturaC)]
    [InlineData(VatCondition.Monotributo, VatCondition.ResponsableInscripto, InvoiceType.FacturaA)]
    [InlineData(VatCondition.Exento, VatCondition.ConsumidorFinal, InvoiceType.FacturaB)]
    public void MismatchedLetterFails(VatCondition issuer, VatCondition recipient, InvoiceType type)
    {
        Invoice invoice = TestInvoices.ValidFacturaA().WithVatConditions(issuer, recipient) with { Type = type };

        ValidationIssue issue = Assert.Single(new InvoiceTypeRule().Check(invoice));
        Assert.Equal(ValidationCodes.InvoiceTypeMismatch, issue.Code);
        Assert.Equal(ValidationSeverity.Error, issue.Severity);
    }

    [Fact]
    public void ConsumidorFinalIssuerFails()
    {
        Invoice invoice = TestInvoices.ValidFacturaA()
            .WithVatConditions(VatCondition.ConsumidorFinal, VatCondition.ResponsableInscripto);

        ValidationIssue issue = Assert.Single(new InvoiceTypeRule().Check(invoice));
        Assert.Equal(ValidationCodes.IssuerCannotInvoice, issue.Code);
    }
}
