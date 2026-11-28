using ArcaPdf.Legends;
using ArcaPdf.Model;
using ArcaPdf.Tests.Validation;

namespace ArcaPdf.Tests.Legends;

public class LegendTests
{
    private static Invoice FacturaA(VatCondition recipient) =>
        TestInvoices.ValidFacturaA().WithVatConditions(VatCondition.ResponsableInscripto, recipient);

    private static Invoice FacturaB(VatCondition recipient) =>
        FacturaA(recipient) with { Type = InvoiceType.FacturaB };

    private static Invoice FacturaC(VatCondition recipient) =>
        TestInvoices.ValidFacturaA().WithVatConditions(VatCondition.Monotributo, recipient) with
        {
            Type = InvoiceType.FacturaC,
        };

    [Fact]
    public void TransparenciaFiscalAppliesToFacturaBFromResponsableInscripto()
    {
        var legend = new TransparenciaFiscalLegend();

        Assert.True(legend.AppliesTo(FacturaB(VatCondition.ConsumidorFinal)));
        Assert.True(legend.AppliesTo(FacturaB(VatCondition.Exento)));
    }

    [Fact]
    public void TransparenciaFiscalDoesNotApplyToFacturaAOrC()
    {
        var legend = new TransparenciaFiscalLegend();

        Assert.False(legend.AppliesTo(FacturaA(VatCondition.ResponsableInscripto)));
        Assert.False(legend.AppliesTo(FacturaA(VatCondition.Monotributo)));
        Assert.False(legend.AppliesTo(FacturaC(VatCondition.ConsumidorFinal)));
    }

    [Fact]
    public void TransparenciaFiscalShowsVatAndOtherIndirectTaxes()
    {
        Invoice invoice = FacturaB(VatCondition.ConsumidorFinal) with
        {
            VatAmount = 17_664.12m,
            OtherNationalIndirectTaxesAmount = 1_250.5m,
        };

        string text = new TransparenciaFiscalLegend().GetText(invoice);

        Assert.Equal(
            "Régimen de Transparencia Fiscal al Consumidor (Ley 27.743)\n"
            + "IVA Contenido: $ 17.664,12\n"
            + "Otros Impuestos Nacionales Indirectos: $ 1.250,50",
            text);
    }

    [Fact]
    public void MonotributoLegendAppliesToFacturaAToMonotributista()
    {
        var legend = new MonotributoRecipientLegend();

        Assert.True(legend.AppliesTo(FacturaA(VatCondition.Monotributo)));
        Assert.StartsWith("El crédito fiscal discriminado en el presente comprobante", legend.GetText(FacturaA(VatCondition.Monotributo)), StringComparison.Ordinal);
    }

    [Fact]
    public void MonotributoLegendDoesNotApplyToOtherRecipientsOrLetters()
    {
        var legend = new MonotributoRecipientLegend();

        Assert.False(legend.AppliesTo(FacturaA(VatCondition.ResponsableInscripto)));
        Assert.False(legend.AppliesTo(FacturaC(VatCondition.Monotributo)));
    }

    [Fact]
    public void ConsumidorFinalLegendAppliesToFacturaBToConsumidorFinal()
    {
        var legend = new ConsumidorFinalLegend();

        Assert.True(legend.AppliesTo(FacturaB(VatCondition.ConsumidorFinal)));
        Assert.Equal("A CONSUMIDOR FINAL", legend.GetText(FacturaB(VatCondition.ConsumidorFinal)));
    }

    [Fact]
    public void ConsumidorFinalLegendDoesNotApplyToOtherRecipientsOrLetters()
    {
        var legend = new ConsumidorFinalLegend();

        Assert.False(legend.AppliesTo(FacturaB(VatCondition.Exento)));
        Assert.False(legend.AppliesTo(FacturaC(VatCondition.ConsumidorFinal)));
    }

    [Fact]
    public void RegistryReturnsOnlyTheLegendsOfTheRequestedPlacement()
    {
        Invoice invoice = FacturaB(VatCondition.ConsumidorFinal);

        Assert.Equal(["A CONSUMIDOR FINAL"], LegendRegistry.For(invoice, LegendPlacement.Recipient));
        Assert.Single(LegendRegistry.For(invoice, LegendPlacement.BottomLeft));
        Assert.Empty(LegendRegistry.For(invoice, LegendPlacement.Body));
    }

    [Fact]
    public void FacturaAToResponsableInscriptoHasNoLegends()
    {
        Invoice invoice = FacturaA(VatCondition.ResponsableInscripto);

        Assert.All(Enum.GetValues<LegendPlacement>(), p => Assert.Empty(LegendRegistry.For(invoice, p)));
    }
}
