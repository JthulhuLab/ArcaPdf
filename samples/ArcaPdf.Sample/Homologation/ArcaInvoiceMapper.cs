using ArcaPdf.Model;
using ElRoso.ARCA.Billing;
using ElRoso.ARCA.Core;

namespace ArcaPdf.Sample.Homologation;

/// <summary>
/// Maps a CAE authorized by ElRoso.ARCA to an ArcaPdf <see cref="Invoice"/>. It lives in the sample on purpose:
/// the library knows nothing about ElRoso.ARCA or any other ARCA client.
/// </summary>
/// <remarks>
/// The response carries what ARCA decided (number, date, CAE and its due date, recipient document). Everything ARCA
/// does not echo back (items, amounts, the issuer's printed data) comes from the sale that was sent.
/// </remarks>
internal static class ArcaInvoiceMapper
{
    public static Invoice ToInvoice(BillingDocumentNumberingResponse response, TestSale sale, Issuer issuer)
    {
        if (!response.Result || string.IsNullOrEmpty(response.CAE) || response.BillingDocumentBookExpirationDate is null
            || response.Client is not { } client)
        {
            throw new InvalidOperationException("Only an approved response, with CAE, its due date and the recipient, can be mapped.");
        }

        return new Invoice
        {
            Type = ToInvoiceType(response.BillingDocumentType),
            PointOfSale = response.BillingDocumentBookPrefix,
            Number = response.BillingDocumentNumber,
            IssueDate = DateOnly.FromDateTime(response.BillingDocumentDate),
            Issuer = issuer,
            Recipient = new Recipient
            {
                Name = string.IsNullOrWhiteSpace(client.ClientName) ? sale.RecipientName : client.ClientName,
                DocumentType = ToDocumentType(client.DocumentType),
                DocumentNumber = client.DocumentNumber.ToString(System.Globalization.CultureInfo.InvariantCulture),
                Address = sale.RecipientAddress,
                VatCondition = ToVatCondition(client.Condition),
            },
            Concept = InvoiceConcept.Products,
            PaymentTerms = sale.PaymentTerms,
            Items = sale.Items,
            VatRates = [new VatRate { Percentage = TestSale.VatPercentage, TaxableAmount = sale.NetAmount, VatAmount = sale.VatAmount }],
            NetAmount = sale.NetAmount,
            VatAmount = sale.VatAmount,
            TotalAmount = sale.TotalAmount,
            Cae = response.CAE,
            CaeDueDate = DateOnly.FromDateTime(response.BillingDocumentBookExpirationDate.Value),
        };
    }

    public static InvoiceType ToInvoiceType(BillingDocumentTypeARCAEnum type) => type switch
    {
        BillingDocumentTypeARCAEnum.FA => InvoiceType.FacturaA,
        BillingDocumentTypeARCAEnum.FB => InvoiceType.FacturaB,
        BillingDocumentTypeARCAEnum.FC => InvoiceType.FacturaC,
        _ => throw new NotSupportedException($"ArcaPdf v0.1 does not print {type}."),
    };

    // Both enums use the official ARCA codes, but the mapping is spelled out so that a new value on either side fails loudly.
    public static DocumentType ToDocumentType(DocumentTypeARCAEnum type) => type switch
    {
        DocumentTypeARCAEnum.CUIT => DocumentType.Cuit,
        DocumentTypeARCAEnum.DNI => DocumentType.Dni,
        DocumentTypeARCAEnum.SIN_IDENTIFICAR => DocumentType.Other,
        _ => throw new NotSupportedException($"Unsupported recipient document type {type}."),
    };

    public static VatCondition ToVatCondition(VATConditionARCAEnum condition) => condition switch
    {
        VATConditionARCAEnum.RESPONSABLE_INSCRIPTO => VatCondition.ResponsableInscripto,
        VATConditionARCAEnum.IVA_SUJETO_EXENTO => VatCondition.Exento,
        VATConditionARCAEnum.CONSUMIDOR_FINAL => VatCondition.ConsumidorFinal,
        VATConditionARCAEnum.MONOTRIBUTO => VatCondition.Monotributo,
        _ => throw new NotSupportedException($"ArcaPdf v0.1 does not support the VAT condition {condition}."),
    };
}
