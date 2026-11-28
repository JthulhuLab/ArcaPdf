using ArcaPdf;
using ArcaPdf.Model;
using ArcaPdf.Sample;
using ArcaPdf.Sample.Homologation;

// Usage:
//   ArcaPdf.Sample [output-folder]                 writes the fictitious sample invoices
//   ArcaPdf.Sample homologation [output-folder]    issues a Factura B in ARCA homologation and writes its PDF
// The output folder defaults to ./output.
bool homologation = args.Length > 0 && args[0] == "homologation";
string[] rest = homologation ? args[1..] : args;

string outputDirectory = Path.GetFullPath(rest.Length > 0 ? rest[0] : "output");
Directory.CreateDirectory(outputDirectory);

if (homologation)
{
    return await HomologationMode.RunAsync(outputDirectory);
}

(string FileName, Invoice Invoice)[] samples =
[
    ("invoice-a.pdf", SampleInvoices.FacturaA()),
    ("invoice-b.pdf", SampleInvoices.FacturaB()),
    ("invoice-c.pdf", SampleInvoices.FacturaC()),
    ("invoice-long.pdf", SampleInvoices.LongFacturaA()),
];

foreach ((string fileName, Invoice invoice) in samples)
{
    string path = Path.Combine(outputDirectory, fileName);
    File.WriteAllBytes(path, ArcaInvoice.Generate(invoice));
    Console.WriteLine($"{path} ({invoice.Items.Count} items)");
}

return 0;
