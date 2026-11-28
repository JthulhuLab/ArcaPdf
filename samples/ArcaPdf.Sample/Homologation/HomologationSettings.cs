using System.Globalization;

namespace ArcaPdf.Sample.Homologation;

/// <summary>
/// Settings of the homologation mode. They come from environment variables, never from the code:
/// the certificate and the CUIT belong to whoever runs the sample.
/// </summary>
internal sealed record HomologationSettings
{
    public const string CertificatePathVariable = "ARCAPDF_CERT_PATH";
    public const string CertificatePasswordVariable = "ARCAPDF_CERT_PASSWORD";
    public const string CuitVariable = "ARCAPDF_CUIT";
    public const string PointOfSaleVariable = "ARCAPDF_POINT_OF_SALE";

    /// <summary>Path to the homologation .pfx/.p12 (certificate plus private key).</summary>
    public required string CertificatePath { get; init; }

    public string? CertificatePassword { get; init; }

    /// <summary>CUIT the certificate was issued for. It is the issuer of the test invoice.</summary>
    public required long Cuit { get; init; }

    /// <summary>A web-service point of sale of that CUIT. Defaults to 1.</summary>
    public required int PointOfSale { get; init; }

    /// <summary>Reads the settings, or returns the list of what is missing or wrong.</summary>
    public static (HomologationSettings? Settings, IReadOnlyList<string> Problems) FromEnvironment()
    {
        var problems = new List<string>();

        string? certificatePath = Environment.GetEnvironmentVariable(CertificatePathVariable);
        if (string.IsNullOrWhiteSpace(certificatePath))
        {
            problems.Add($"{CertificatePathVariable} is not set: path to the homologation .pfx.");
        }
        else if (!File.Exists(certificatePath))
        {
            problems.Add($"{CertificatePathVariable} points to '{certificatePath}', which does not exist.");
        }

        string? cuitText = Environment.GetEnvironmentVariable(CuitVariable);
        long cuit = 0;
        if (string.IsNullOrWhiteSpace(cuitText))
        {
            problems.Add($"{CuitVariable} is not set: the CUIT of the certificate, 11 digits without dashes.");
        }
        else if (cuitText.Length != 11 || !long.TryParse(cuitText, NumberStyles.None, CultureInfo.InvariantCulture, out cuit))
        {
            problems.Add($"{CuitVariable} must be 11 digits without dashes.");
        }

        string? pointOfSaleText = Environment.GetEnvironmentVariable(PointOfSaleVariable);
        int pointOfSale = 1;
        if (!string.IsNullOrWhiteSpace(pointOfSaleText)
            && (!int.TryParse(pointOfSaleText, NumberStyles.None, CultureInfo.InvariantCulture, out pointOfSale) || pointOfSale is < 1 or > 99_999))
        {
            problems.Add($"{PointOfSaleVariable} must be a number between 1 and 99999.");
        }

        if (problems.Count > 0)
        {
            return (null, problems);
        }

        return (
            new HomologationSettings
            {
                CertificatePath = certificatePath!,
                CertificatePassword = Environment.GetEnvironmentVariable(CertificatePasswordVariable),
                Cuit = cuit,
                PointOfSale = pointOfSale,
            },
            []);
    }
}
