using ArcaPdf;
using ArcaPdf.Model;
using ArcaPdf.Sample;

// Writes one PDF per sample invoice to ./output, or to the folder given as the first argument.
string outputDirectory = Path.GetFullPath(args.Length > 0 ? args[0] : "output");
Directory.CreateDirectory(outputDirectory);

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
