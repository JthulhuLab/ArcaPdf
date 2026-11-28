using ArcaPdf.Model;

namespace ArcaPdf.Tests.Validation;

internal static class TestInvoices
{
    // Both CUITs have a valid check digit.
    public const string IssuerCuit = "30712345671";
    public const string RecipientCuit = "20409378472";

    /// <summary>
    /// A Factura A of products from a Responsable Inscripto to a Responsable Inscripto that passes every rule.
    /// </summary>
    public static Invoice ValidFacturaA() => new()
    {
        Type = InvoiceType.FacturaA,
        PointOfSale = 1,
        Number = 123,
        IssueDate = new DateOnly(2026, 11, 2),
        Issuer = new Issuer
        {
            LegalName = "Ferretería El Tornillo SRL",
            Cuit = IssuerCuit,
            Address = "Av. Corrientes 1234, CABA",
            VatCondition = VatCondition.ResponsableInscripto,
            Iibb = "901-123456-7",
            ActivityStartDate = new DateOnly(2015, 3, 1),
        },
        Recipient = new Recipient
        {
            Name = "Construcciones del Sur SA",
            DocumentType = DocumentType.Cuit,
            DocumentNumber = RecipientCuit,
            Address = "Calle 50 123, La Plata",
            VatCondition = VatCondition.ResponsableInscripto,
        },
        Concept = InvoiceConcept.Products,
        PaymentTerms = "Contado",
        Items =
        [
            new LineItem { Quantity = 10, Description = "Tornillo 6x40", UnitPrice = 100m },
        ],
        VatRates =
        [
            new VatRate { Percentage = 21m, TaxableAmount = 1000m, VatAmount = 210m },
        ],
        NetAmount = 1000m,
        VatAmount = 210m,
        TotalAmount = 1210m,
        Cae = "74123456789012",
        CaeDueDate = new DateOnly(2026, 11, 12),
    };

    public static Invoice WithVatConditions(this Invoice invoice, VatCondition issuer, VatCondition recipient) => invoice with
    {
        Issuer = invoice.Issuer with { VatCondition = issuer },
        Recipient = invoice.Recipient with { VatCondition = recipient },
    };
}
