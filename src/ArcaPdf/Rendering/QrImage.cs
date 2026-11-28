using QRCoder;

namespace ArcaPdf.Rendering;

/// <summary>
/// Draws the QR of RG 4892/2020 as an SVG, so it stays sharp when the PDF is printed.
/// </summary>
internal static class QrImage
{
    public static string CreateSvg(string url)
    {
        using var generator = new QRCodeGenerator();
        using QRCodeData data = generator.CreateQrCode(url, QRCodeGenerator.ECCLevel.M);
        using var svg = new SvgQRCode(data);

        return svg.GetGraphic(4);
    }
}
