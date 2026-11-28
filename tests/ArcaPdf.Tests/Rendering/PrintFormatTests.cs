using ArcaPdf.Model;
using ArcaPdf.Rendering;

namespace ArcaPdf.Tests.Rendering;

public class PrintFormatTests
{
    [Theory]
    [InlineData("1234567.5", "1.234.567,50")]
    [InlineData("0", "0,00")]
    [InlineData("-210.005", "-210,01")]
    public void AmountsUseArgentineSeparators(string value, string expected) =>
        Assert.Equal(expected, PrintFormat.Amount(decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture)));

    [Fact]
    public void QuantityDropsTrailingZeros()
    {
        Assert.Equal("4,5", PrintFormat.Quantity(4.50m));
        Assert.Equal("1.200", PrintFormat.Quantity(1200m));
    }

    [Fact]
    public void CuitIsPrintedWithDashes() => Assert.Equal("30-71234567-1", PrintFormat.Cuit("30712345671"));

    [Fact]
    public void PointOfSaleAndNumberArePadded()
    {
        Assert.Equal("00003", PrintFormat.PointOfSale(3));
        Assert.Equal("00001482", PrintFormat.InvoiceNumber(1482));
    }

    [Theory]
    [InlineData(InvoiceType.FacturaA, "A", "COD. 01")]
    [InlineData(InvoiceType.FacturaB, "B", "COD. 06")]
    [InlineData(InvoiceType.FacturaC, "C", "COD. 11")]
    public void LetterBoxShowsLetterAndCode(InvoiceType type, string letter, string code)
    {
        Assert.Equal(letter, PrintFormat.Letter(type));
        Assert.Equal(code, PrintFormat.TypeCode(type));
    }
}
