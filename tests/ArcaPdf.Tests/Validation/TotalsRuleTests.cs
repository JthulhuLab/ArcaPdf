using ArcaPdf.Model;
using ArcaPdf.Validation;

namespace ArcaPdf.Tests.Validation;

public class TotalsRuleTests
{
    [Theory]
    [InlineData("1000", "210", "0", "1210")]
    [InlineData("1000", "210", "35.50", "1245.50")]
    [InlineData("1000", "210", "0", "1210.01")]
    [InlineData("1000", "210", "0", "1209.99")]
    public void TotalsThatAddUpPass(string net, string vat, string otherTaxes, string total)
    {
        Invoice invoice = WithAmounts(net, vat, otherTaxes, total);

        Assert.Empty(new TotalsRule().Check(invoice));
    }

    [Theory]
    [InlineData("1000", "210", "0", "1210.02")]
    [InlineData("1000", "210", "35.50", "1210")]
    [InlineData("1000", "210", "0", "1000")]
    public void TotalsThatDoNotAddUpFail(string net, string vat, string otherTaxes, string total)
    {
        Invoice invoice = WithAmounts(net, vat, otherTaxes, total);

        ValidationIssue issue = Assert.Single(new TotalsRule().Check(invoice));
        Assert.Equal(ValidationCodes.TotalsMismatch, issue.Code);
    }

    // decimal is not a valid attribute argument, so amounts come in as invariant strings.
    private static Invoice WithAmounts(string net, string vat, string otherTaxes, string total) =>
        TestInvoices.ValidFacturaA() with
        {
            NetAmount = Parse(net),
            VatAmount = Parse(vat),
            OtherTaxesAmount = Parse(otherTaxes),
            TotalAmount = Parse(total),
        };

    private static decimal Parse(string value) => decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
}
