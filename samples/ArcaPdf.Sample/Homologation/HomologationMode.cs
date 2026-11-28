using System.Globalization;
using System.Text;
using System.Text.Json;
using ArcaPdf.Model;
using ElRoso.ARCA;
using ElRoso.ARCA.Billing;
using ElRoso.ARCA.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace ArcaPdf.Sample.Homologation;

/// <summary>
/// Stage 5 of docs/PLAN.md: issues a Factura B in ARCA's homologation environment with ElRoso.ARCA,
/// maps the response to an <see cref="Invoice"/> and writes its PDF.
/// </summary>
internal static class HomologationMode
{
    public const string FileName = "invoice-homologation.pdf";

    public static async Task<int> RunAsync(string outputDirectory)
    {
        (HomologationSettings? settings, IReadOnlyList<string> problems) = HomologationSettings.FromEnvironment();
        if (settings is null)
        {
            Console.Error.WriteLine("Cannot run the homologation mode:");
            foreach (string problem in problems)
            {
                Console.Error.WriteLine($"  - {problem}");
            }

            Console.Error.WriteLine($"Optional: {HomologationSettings.CertificatePasswordVariable} (certificate password) "
                + $"and {HomologationSettings.PointOfSaleVariable} (defaults to 1).");
            return 2;
        }

        await using ServiceProvider services = BuildServices(settings);
        var billing = services.GetRequiredService<IBillingDocumentNumberingService>();

        var sale = new TestSale();
        BillingDocumentNumberingRequest request = BuildRequest(settings, sale);

        Console.WriteLine($"Requesting a CAE in homologation for a Factura B of {sale.TotalAmount.ToString("N2", CultureInfo.InvariantCulture)} "
            + $"(CUIT {settings.Cuit}, point of sale {settings.PointOfSale})...");

        BillingDocumentNumberingResponse response;
        try
        {
            response = await billing.AuthorizeAsync(request, CancellationToken.None);
        }
        catch (ARCAValidationException ex)
        {
            Console.Error.WriteLine($"ElRoso.ARCA rejected the request before sending it: {string.Join("; ", ex.Errors)}");
            return 1;
        }
        catch (ARCAAuthException ex)
        {
            Console.Error.WriteLine($"WSAA authentication failed (certificate, password or CUIT): {ex.Message}");
            return 1;
        }
        catch (ARCAServiceException ex)
        {
            Console.Error.WriteLine($"ARCA returned an error: {ex.ErrorCode} {ex.Message}");
            return 1;
        }

        if (!response.Result)
        {
            Console.Error.WriteLine("ARCA did not approve the invoice:");
            foreach (string error in response.Errors)
            {
                Console.Error.WriteLine($"  - {error}");
            }

            return 1;
        }

        Console.WriteLine($"Approved: B {response.BillingDocumentBookPrefix:00000}-{response.BillingDocumentNumber:00000000}, "
            + $"CAE {response.CAE}, due {response.BillingDocumentBookExpirationDate:dd/MM/yyyy}.");

        Invoice invoice = ArcaInvoiceMapper.ToInvoice(response, sale, BuildIssuer(settings));

        string path = Path.Combine(outputDirectory, FileName);
        await File.WriteAllBytesAsync(path, ArcaInvoice.Generate(invoice));
        Console.WriteLine($"PDF: {path}");

        CompareQrPayloads(ArcaInvoice.BuildQrUrl(invoice), response.QRCode());
        Console.WriteLine("Next: scan the QR of the PDF with a phone; it must open ARCA's page for this invoice.");
        return 0;
    }

    private static ServiceProvider BuildServices(HomologationSettings settings)
    {
        var services = new ServiceCollection();

        // ElRoso.ARCA only depends on the logging abstractions; a console sample has no logging set up.
        services.TryAddSingleton<ILoggerFactory>(NullLoggerFactory.Instance);
        services.TryAdd(ServiceDescriptor.Singleton(typeof(ILogger<>), typeof(NullLogger<>)));

        services.AddARCAClient(options =>
        {
            options.IsProduction = false;
            options.CertificatePath = settings.CertificatePath;
            options.CertificatePassword = settings.CertificatePassword;

            // The recipient is an unidentified consumidor final, so the Padrón A5 is not needed; this also avoids
            // depending on ws_sr_constancia_inscripcion being enabled for the CUIT.
            options.ResolveReceiverFromPadron = false;
        });

        return services.BuildServiceProvider();
    }

    private static BillingDocumentNumberingRequest BuildRequest(HomologationSettings settings, TestSale sale) => new()
    {
        BillingDocumentType = BillingDocumentTypeARCAEnum.FB,
        BillingDocumentBookPrefix = settings.PointOfSale,
        BillingDocumentDate = DateTime.Today,
        Currency = "Pesos",
        ExchangeRate = 1,
        ConceptType = ConceptTypeARCAEnum.Products,

        // WSFEv1 asks for the neto gravado and the IVA by alícuota even on a Factura B.
        AmountTax = (double)sale.NetAmount,
        BillingDocumentNumberingTaxes =
        [
            new()
            {
                PercentageTax = TestSale.VatPercentage.ToString("0.00", CultureInfo.InvariantCulture),
                BaseAmount = (double)sale.NetAmount,
                Amount = (double)sale.VatAmount,
            },
        ],
        IssuingCompany = new()
        {
            DocumentType = DocumentTypeARCAEnum.CUIT,
            DocumentNumber = settings.Cuit,
            VATCondition = VATConditionARCAEnum.RESPONSABLE_INSCRIPTO,
        },
        Client = new() { DocumentType = DocumentTypeARCAEnum.SIN_IDENTIFICAR, DocumentNumber = 0 },
    };

    // ARCA does not return the issuer's printed data, so the test invoice uses placeholders next to the real CUIT.
    private static Issuer BuildIssuer(HomologationSettings settings) => new()
    {
        LegalName = "Emisor de prueba (homologación)",
        Cuit = settings.Cuit.ToString(CultureInfo.InvariantCulture),
        Address = "Domicilio de prueba",
        VatCondition = VatCondition.ResponsableInscripto,
        Iibb = settings.Cuit.ToString(CultureInfo.InvariantCulture),
        ActivityStartDate = new DateOnly(2020, 1, 1),
    };

    // A cross-check, not a test: both libraries build the QR on their own, so a difference points at a bug in one of them.
    private static void CompareQrPayloads(string ours, string? theirs)
    {
        Console.WriteLine($"QR: {ours}");
        if (string.IsNullOrEmpty(theirs))
        {
            Console.WriteLine("ElRoso.ARCA did not build a QR, so there is nothing to compare.");
            return;
        }

        // Numbers are normalized so that 13400 and 13400.0 count as the same value; strings are compared as written.
        static Dictionary<string, string> Decode(string url)
        {
            string payload = url[(url.IndexOf("?p=", StringComparison.Ordinal) + 3)..];
            using JsonDocument json = JsonDocument.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(payload)));
            return json.RootElement.EnumerateObject().ToDictionary(
                p => p.Name,
                p => p.Value.ValueKind == JsonValueKind.Number
                    ? p.Value.GetDecimal().ToString("0.##########", CultureInfo.InvariantCulture)
                    : p.Value.ToString());
        }

        Dictionary<string, string> a = Decode(ours);
        Dictionary<string, string> b = Decode(theirs);
        var differences = a.Keys.Union(b.Keys)
            .Where(k => !a.TryGetValue(k, out string? x) || !b.TryGetValue(k, out string? y) || x != y)
            .Select(k => $"{k}: ArcaPdf={a.GetValueOrDefault(k, "(missing)")}, ElRoso.ARCA={b.GetValueOrDefault(k, "(missing)")}")
            .ToList();

        Console.WriteLine(differences.Count == 0
            ? "The QR payload matches the one ElRoso.ARCA builds."
            : "The QR payload differs from ElRoso.ARCA's:" + Environment.NewLine + string.Join(Environment.NewLine, differences.Select(d => "  - " + d)));
    }
}
