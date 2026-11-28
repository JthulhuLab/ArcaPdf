using ArcaPdf.Legends;
using ArcaPdf.Model;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ArcaPdf.Rendering;

/// <summary>
/// A4 layout of the invoice, following the "Checklist de datos obligatorios" in docs/PLAN.md (RG 1415/2003 Anexo II).
/// The header, the recipient block and the footer with CAE and QR repeat on every page; the totals go after the last item.
/// </summary>
internal sealed class InvoiceDocument(Invoice invoice, string qrUrl) : IDocument
{
    private const string FontFamily = "Lato";
    private const float BorderWidth = 0.75f;
    private const float LetterBoxWidth = 56;
    private const float QrSize = 85;

    // RG 1415 asks for "ORIGINAL" / "DUPLICADO" in the header. Only the original is generated for now; see docs/open-items.md.
    private const string CopyLabel = "ORIGINAL";

    private readonly string _qrSvg = QrImage.CreateSvg(qrUrl);

    public DocumentMetadata GetMetadata() => new()
    {
        Title = $"Factura {PrintFormat.Letter(invoice.Type)} {PrintFormat.PointOfSale(invoice.PointOfSale)}-{PrintFormat.InvoiceNumber(invoice.Number)}",
        Author = invoice.Issuer.LegalName,
        Creator = "ArcaPdf",
        Producer = "ArcaPdf",
    };

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(1, Unit.Centimetre);
            page.PageColor(Colors.White);
            page.DefaultTextStyle(style => style.FontFamily(FontFamily).FontSize(9).FontColor(Colors.Black));

            page.Header().Element(ComposeHeader);
            page.Content().PaddingVertical(8).Element(ComposeContent);
            page.Footer().Element(ComposeFooter);
        });
    }

    private void ComposeHeader(IContainer container)
    {
        container.Column(column =>
        {
            column.Item().Border(BorderWidth).PaddingVertical(3).AlignCenter()
                .Text(CopyLabel).Bold().FontSize(11).LetterSpacing(0.1f);

            column.Item().Border(BorderWidth).BorderTop(0).Row(row =>
            {
                row.RelativeItem().Padding(8).Element(ComposeIssuer);
                row.ConstantItem(LetterBoxWidth).Element(ComposeLetterBox);
                row.RelativeItem().Padding(8).PaddingLeft(14).Element(ComposeInvoiceData);
            });

            if (invoice.ServicePeriod is { } period)
            {
                column.Item().Border(BorderWidth).BorderTop(0).PaddingVertical(4).PaddingHorizontal(8).Row(row =>
                {
                    row.Spacing(30);
                    row.AutoItem().Element(c => Field(c, "Período Facturado Desde:", PrintFormat.Date(period.From)));
                    row.AutoItem().Element(c => Field(c, "Hasta:", PrintFormat.Date(period.To)));
                    row.AutoItem().Element(c => Field(c, "Fecha de Vto. para el pago:", PrintFormat.Date(period.PaymentDueDate)));
                });
            }

            column.Item().PaddingTop(4).Border(BorderWidth).Padding(8).Element(ComposeRecipient);
        });
    }

    private void ComposeIssuer(IContainer container)
    {
        Issuer issuer = invoice.Issuer;

        container.Column(column =>
        {
            column.Spacing(3);
            column.Item().PaddingBottom(4).Text(issuer.LegalName).Bold().FontSize(14);
            column.Item().Element(c => Field(c, "Razón Social:", issuer.LegalName));
            column.Item().Element(c => Field(c, "Domicilio Comercial:", issuer.Address));
            column.Item().Element(c => Field(c, "Condición frente al IVA:", PrintFormat.VatCondition(issuer.VatCondition)));
        });
    }

    private void ComposeLetterBox(IContainer container)
    {
        // The box hangs from the top border and splits the header in two, as on ARCA's own invoices.
        container.AlignCenter().Width(LetterBoxWidth).BorderLeft(BorderWidth).BorderRight(BorderWidth).BorderBottom(BorderWidth)
            .PaddingVertical(4).Column(column =>
            {
                column.Item().AlignCenter().Text(PrintFormat.Letter(invoice.Type)).Bold().FontSize(30);
                column.Item().AlignCenter().Text(PrintFormat.TypeCode(invoice.Type)).Bold().FontSize(7);
            });
    }

    private void ComposeInvoiceData(IContainer container)
    {
        Issuer issuer = invoice.Issuer;

        container.Column(column =>
        {
            column.Spacing(3);
            column.Item().PaddingBottom(4).Text("FACTURA").Bold().FontSize(14);
            column.Item().Row(row =>
            {
                row.RelativeItem().Element(c => Field(c, "Punto de Venta:", PrintFormat.PointOfSale(invoice.PointOfSale)));
                row.RelativeItem().Element(c => Field(c, "Comp. Nro:", PrintFormat.InvoiceNumber(invoice.Number)));
            });
            column.Item().Element(c => Field(c, "Fecha de Emisión:", PrintFormat.Date(invoice.IssueDate)));
            column.Item().Element(c => Field(c, "CUIT:", PrintFormat.Cuit(issuer.Cuit)));
            column.Item().Element(c => Field(c, "Ingresos Brutos:", issuer.Iibb));
            column.Item().Element(c => Field(c, "Fecha de Inicio de Actividades:", PrintFormat.Date(issuer.ActivityStartDate)));
        });
    }

    private void ComposeRecipient(IContainer container)
    {
        Recipient recipient = invoice.Recipient;

        container.Column(column =>
        {
            column.Spacing(3);
            column.Item().Row(row =>
            {
                row.RelativeItem().Element(c => Field(
                    c,
                    $"{PrintFormat.DocumentType(recipient.DocumentType)}:",
                    PrintFormat.DocumentNumber(recipient.DocumentType, recipient.DocumentNumber)));
                row.RelativeItem(1.4f).Element(c => Field(c, "Apellido y Nombre / Razón Social:", recipient.Name));
            });
            column.Item().Row(row =>
            {
                row.RelativeItem().Element(c => Field(c, "Condición frente al IVA:", PrintFormat.VatCondition(recipient.VatCondition)));
                row.RelativeItem(1.4f).Element(c => Field(c, "Domicilio:", recipient.Address));
            });
            column.Item().Element(c => Field(c, "Condición de venta:", invoice.PaymentTerms));

            foreach (string legend in LegendRegistry.For(invoice, LegendPlacement.Recipient))
            {
                column.Item().PaddingTop(2).Text(legend).Bold();
            }
        });
    }

    private void ComposeContent(IContainer container)
    {
        container.Column(column =>
        {
            column.Item().Element(ComposeItems);

            // The bottom-left legends (Transparencia Fiscal, RG 5614) sit next to the totals, after the last item.
            column.Item().PaddingTop(10).ShowEntire().Row(row =>
            {
                row.RelativeItem().PaddingRight(12).AlignBottom().Column(legends =>
                {
                    legends.Spacing(6);
                    foreach (string legend in LegendRegistry.For(invoice, LegendPlacement.BottomLeft))
                    {
                        legends.Item().Element(c => LegendBlock(c, legend));
                    }
                });
                row.ConstantItem(260).Element(ComposeTotals);
            });

            foreach (string legend in LegendRegistry.For(invoice, LegendPlacement.Body))
            {
                column.Item().PaddingTop(8).ShowEntire().Border(BorderWidth).Padding(6).Text(legend).Italic();
            }
        });
    }

    // The first line is the title of the block; the rest are "label: value" lines.
    private static void LegendBlock(IContainer container, string legend)
    {
        string[] lines = legend.Split('\n');

        container.Border(BorderWidth).Padding(6).Column(column =>
        {
            column.Spacing(2);
            column.Item().Text(lines[0]).Bold();
            foreach (string line in lines.Skip(1))
            {
                column.Item().Text(line);
            }
        });
    }

    private void ComposeItems(IContainer container)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.ConstantColumn(60);
                columns.RelativeColumn();
                columns.ConstantColumn(85);
                columns.ConstantColumn(85);
            });

            // QuestPDF repeats the table header on every page the table spans.
            table.Header(header =>
            {
                header.Cell().Element(HeaderCell).AlignRight().Text("Cantidad");
                header.Cell().Element(HeaderCell).Text("Producto / Servicio");
                header.Cell().Element(HeaderCell).AlignRight().Text("Precio Unit.");
                header.Cell().Element(HeaderCell).AlignRight().Text("Subtotal");
            });

            foreach (LineItem item in invoice.Items)
            {
                table.Cell().Element(BodyCell).AlignRight().Text(PrintFormat.Quantity(item.Quantity));
                table.Cell().Element(BodyCell).Text(item.Description);
                table.Cell().Element(BodyCell).AlignRight().Text(PrintFormat.Amount(item.UnitPrice));
                table.Cell().Element(BodyCell).AlignRight().Text(PrintFormat.Amount(item.Subtotal));
            }
        });

        static IContainer HeaderCell(IContainer cell) =>
            cell.BorderTop(BorderWidth).BorderBottom(BorderWidth)
                .PaddingVertical(4).PaddingHorizontal(4).DefaultTextStyle(style => style.Bold());

        static IContainer BodyCell(IContainer cell) =>
            cell.BorderBottom(0.25f).BorderColor(Colors.Grey.Medium).PaddingVertical(3).PaddingHorizontal(4);
    }

    private void ComposeTotals(IContainer container)
    {
        container.Border(BorderWidth).Padding(8).Column(column =>
        {
            column.Spacing(3);

            // RG 1415: only the A shows the neto gravado and the IVA by alícuota. In the B the prices already include IVA,
            // and the C has none.
            if (invoice.Type == InvoiceType.FacturaA)
            {
                column.Item().Element(c => TotalLine(c, "Importe Neto Gravado:", invoice.NetAmount));

                foreach (VatRate rate in invoice.VatRates.OrderByDescending(r => r.Percentage))
                {
                    column.Item().Element(c => TotalLine(c, $"IVA {PrintFormat.Percentage(rate.Percentage)}:", rate.VatAmount));
                }
            }
            else
            {
                column.Item().Element(c => TotalLine(c, "Subtotal:", invoice.NetAmount + invoice.VatAmount));
            }

            column.Item().Element(c => TotalLine(c, "Importe Otros Tributos:", invoice.OtherTaxesAmount));
            column.Item().PaddingTop(3).BorderTop(BorderWidth).PaddingTop(4).DefaultTextStyle(style => style.Bold().FontSize(11))
                .Element(c => TotalLine(c, "Importe Total:", invoice.TotalAmount));
        });
    }

    private void ComposeFooter(IContainer container)
    {
        container.Column(column =>
        {
            column.Item().Border(BorderWidth).Padding(8).Row(row =>
            {
                row.ConstantItem(QrSize).Height(QrSize).Svg(_qrSvg).FitArea();

                row.RelativeItem().PaddingLeft(12).AlignMiddle().Column(text =>
                {
                    text.Item().Text("Comprobante Autorizado").Bold().Italic().FontSize(11);
                });

                row.ConstantItem(170).AlignMiddle().AlignRight().Column(cae =>
                {
                    cae.Spacing(3);
                    cae.Item().AlignRight().Element(c => Field(c, "CAE N°:", invoice.Cae));
                    cae.Item().AlignRight().Element(c => Field(c, "Fecha de Vto. de CAE:", PrintFormat.Date(invoice.CaeDueDate)));
                });
            });

            column.Item().PaddingTop(4).AlignCenter().Text(text =>
            {
                text.Span("Página ");
                text.CurrentPageNumber();
                text.Span(" de ");
                text.TotalPages();
            });
        });
    }

    private static void Field(IContainer container, string label, string value)
    {
        container.Text(text =>
        {
            text.Span(label).Bold();
            text.Span(" ");
            text.Span(value);
        });
    }

    private static void TotalLine(IContainer container, string label, decimal amount)
    {
        container.Row(row =>
        {
            row.RelativeItem().AlignRight().Text(label).Bold();
            row.ConstantItem(100).AlignRight().Text(PrintFormat.Money(amount));
        });
    }
}
