using ArcaPdf.Model;
using ArcaPdf.Qr;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace ArcaPdf.Rendering;

/// <summary>
/// Renders an invoice to PDF with QuestPDF. It does not validate: <see cref="ArcaInvoice.Generate"/> does.
/// </summary>
internal static class InvoiceRenderer
{
    public static byte[] Render(Invoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);

        // QuestPDF is free under the Community license for this library and for those who use it as a
        // dependency (see docs/PLAN.md). An application that already picked a license keeps it.
        QuestPDF.Settings.License ??= LicenseType.Community;

        return new InvoiceDocument(invoice, QrUrlBuilder.Build(invoice)).GeneratePdf();
    }
}
