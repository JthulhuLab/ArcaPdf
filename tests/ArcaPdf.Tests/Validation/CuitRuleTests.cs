using ArcaPdf.Model;
using ArcaPdf.Validation;

namespace ArcaPdf.Tests.Validation;

public class CuitRuleTests
{
    [Theory]
    [InlineData("30712345671")]
    [InlineData("20409378472")]
    [InlineData("20123456786")]
    public void ValidIssuerCuitPasses(string cuit)
    {
        Invoice invoice = WithIssuerCuit(cuit);

        Assert.Empty(new CuitRule().Check(invoice));
    }

    [Theory]
    [InlineData("30712345672")] // wrong check digit
    [InlineData("3071234567")] // 10 digits
    [InlineData("307123456711")] // 12 digits
    [InlineData("30-71234567-1")] // dashes
    [InlineData("")]
    public void InvalidIssuerCuitFails(string cuit)
    {
        Invoice invoice = WithIssuerCuit(cuit);

        ValidationIssue issue = Assert.Single(new CuitRule().Check(invoice));
        Assert.Equal(ValidationCodes.InvalidIssuerCuit, issue.Code);
    }

    [Fact]
    public void ValidRecipientCuitPasses()
    {
        Invoice invoice = WithRecipientDocument(DocumentType.Cuit, TestInvoices.RecipientCuit);

        Assert.Empty(new CuitRule().Check(invoice));
    }

    [Fact]
    public void InvalidRecipientCuitFails()
    {
        Invoice invoice = WithRecipientDocument(DocumentType.Cuit, "20409378473");

        ValidationIssue issue = Assert.Single(new CuitRule().Check(invoice));
        Assert.Equal(ValidationCodes.InvalidRecipientCuit, issue.Code);
    }

    [Fact]
    public void RecipientDniIsNotCheckedAsCuit()
    {
        Invoice invoice = WithRecipientDocument(DocumentType.Dni, "40937847");

        Assert.Empty(new CuitRule().Check(invoice));
    }

    private static Invoice WithIssuerCuit(string cuit)
    {
        Invoice invoice = TestInvoices.ValidFacturaA();
        return invoice with { Issuer = invoice.Issuer with { Cuit = cuit } };
    }

    private static Invoice WithRecipientDocument(DocumentType type, string number)
    {
        Invoice invoice = TestInvoices.ValidFacturaA();
        return invoice with { Recipient = invoice.Recipient with { DocumentType = type, DocumentNumber = number } };
    }
}
