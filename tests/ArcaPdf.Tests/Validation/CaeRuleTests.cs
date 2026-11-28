using ArcaPdf.Model;
using ArcaPdf.Validation;

namespace ArcaPdf.Tests.Validation;

public class CaeRuleTests
{
    [Theory]
    [InlineData("74123456789012")]
    [InlineData("00000000000000")]
    public void FourteenDigitCaePasses(string cae)
    {
        Invoice invoice = TestInvoices.ValidFacturaA() with { Cae = cae };

        Assert.Empty(new CaeRule().Check(invoice));
    }

    [Theory]
    [InlineData("")]
    [InlineData("7412345678901")]
    [InlineData("741234567890123")]
    [InlineData("7412345678901A")]
    [InlineData("74123456 89012")]
    public void MalformedCaeFails(string cae)
    {
        Invoice invoice = TestInvoices.ValidFacturaA() with { Cae = cae };

        ValidationIssue issue = Assert.Single(new CaeRule().Check(invoice));
        Assert.Equal(ValidationCodes.InvalidCae, issue.Code);
    }
}
