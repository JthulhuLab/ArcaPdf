using System.Text;
using System.Text.RegularExpressions;
using ArcaPdf.Model;
using ArcaPdf.Tests.Validation;
using ArcaPdf.Validation;

namespace ArcaPdf.Tests.Rendering;

public partial class GenerateTests
{
    [Fact]
    public void ValidInvoiceProducesASinglePagePdf()
    {
        byte[] pdf = ArcaInvoice.Generate(TestInvoices.ValidFacturaA());

        Assert.Equal("%PDF-", Encoding.ASCII.GetString(pdf, 0, 5));
        Assert.Equal(1, PageCount(pdf));
    }

    [Fact]
    public void InvalidInvoiceThrowsWithTheValidationErrors()
    {
        Invoice invoice = TestInvoices.ValidFacturaA() with { TotalAmount = 1 };

        var exception = Assert.Throws<InvoiceValidationException>(() => ArcaInvoice.Generate(invoice));

        ValidationIssue error = Assert.Single(exception.Result.Errors);
        Assert.Equal(ValidationCodes.TotalsMismatch, error.Code);
        Assert.Contains(ValidationCodes.TotalsMismatch, exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void SixtyItemsSpanSeveralPages()
    {
        Invoice valid = TestInvoices.ValidFacturaA();
        LineItem[] items = Enumerable.Range(1, 60)
            .Select(i => new LineItem { Quantity = 1, Description = $"Ítem {i}", UnitPrice = 100m })
            .ToArray();
        Invoice invoice = valid with
        {
            Items = items,
            VatRates = [new VatRate { Percentage = 21m, TaxableAmount = 6_000m, VatAmount = 1_260m }],
            NetAmount = 6_000m,
            VatAmount = 1_260m,
            TotalAmount = 7_260m,
        };

        byte[] pdf = ArcaInvoice.Generate(invoice);

        Assert.True(PageCount(pdf) > 1);
    }

    [Theory]
    [InlineData(InvoiceType.FacturaB, VatCondition.ResponsableInscripto, VatCondition.ConsumidorFinal)]
    [InlineData(InvoiceType.FacturaC, VatCondition.Monotributo, VatCondition.ResponsableInscripto)]
    public void EveryLetterRenders(InvoiceType type, VatCondition issuer, VatCondition recipient)
    {
        Invoice invoice = TestInvoices.ValidFacturaA().WithVatConditions(issuer, recipient) with { Type = type };

        byte[] pdf = ArcaInvoice.Generate(invoice);

        Assert.Equal(1, PageCount(pdf));
    }

    // The page tree root of a QuestPDF document carries the total number of pages.
    private static int PageCount(byte[] pdf)
    {
        Match match = PageCountPattern().Match(Encoding.Latin1.GetString(pdf));
        Assert.True(match.Success, "The PDF has no page count.");
        return int.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
    }

    [GeneratedRegex(@"/Count (\d+)")]
    private static partial Regex PageCountPattern();
}
