using System.Text;
using System.Text.Json;
using ArcaPdf.Model;
using ArcaPdf.Qr;
using ArcaPdf.Tests.Validation;

namespace ArcaPdf.Tests.Qr;

public class QrUrlBuilderTests
{
    [Fact]
    public void OfficialExampleMatchesSpecification()
    {
        // Example from ARCA's QRespecificaciones.pdf (docs/QR.md), including its base URL.
        const string expectedJson =
            """{"ver":1,"fecha":"2020-10-13","cuit":30000000007,"ptoVta":10,"tipoCmp":1,"nroCmp":94,"importe":12100,"moneda":"DOL","ctz":65,"tipoDocRec":80,"nroDocRec":20000000001,"tipoCodAut":"E","codAut":70417054367476}""";
        const string expectedUrl =
            "https://www.afip.gob.ar/fe/qr/?p=eyJ2ZXIiOjEsImZlY2hhIjoiMjAyMC0xMC0xMyIsImN1aXQiOjMwMDAwMDAwMDA3LCJwdG9WdGEiOjEwLCJ0aXBvQ21wIjoxLCJucm9DbXAiOjk0LCJpbXBvcnRlIjoxMjEwMCwibW9uZWRhIjoiRE9MIiwiY3R6Ijo2NSwidGlwb0RvY1JlYyI6ODAsIm5yb0RvY1JlYyI6MjAwMDAwMDAwMDEsInRpcG9Db2RBdXQiOiJFIiwiY29kQXV0Ijo3MDQxNzA1NDM2NzQ3Nn0=";

        var data = new QrData
        {
            Version = 1,
            IssueDate = new DateOnly(2020, 10, 13),
            IssuerCuit = 30000000007,
            PointOfSale = 10,
            InvoiceType = 1,
            InvoiceNumber = 94,
            TotalAmount = 12100m,
            Currency = "DOL",
            ExchangeRate = 65m,
            RecipientDocumentType = 80,
            RecipientDocumentNumber = 20000000001,
            AuthorizationType = "E",
            AuthorizationCode = 70417054367476,
        };

        Assert.Equal(expectedJson, QrUrlBuilder.Serialize(data));
        Assert.Equal(expectedUrl, QrUrlBuilder.Build("https://www.afip.gob.ar/fe/qr/", data));
    }

    [Fact]
    public void InvoiceFieldsAreMappedToArcaJson()
    {
        string url = ArcaInvoice.BuildQrUrl(TestInvoices.ValidFacturaA());

        Assert.StartsWith("https://www.arca.gob.ar/fe/qr/?p=", url);
        Assert.Equal(
            """{"ver":1,"fecha":"2026-11-02","cuit":30712345671,"ptoVta":1,"tipoCmp":1,"nroCmp":123,"importe":1210,"moneda":"PES","ctz":1,"tipoDocRec":80,"nroDocRec":20409378472,"tipoCodAut":"E","codAut":74123456789012}""",
            DecodePayload(url));
    }

    [Theory]
    [InlineData(InvoiceType.FacturaA, 1)]
    [InlineData(InvoiceType.FacturaB, 6)]
    [InlineData(InvoiceType.FacturaC, 11)]
    public void InvoiceTypeUsesArcaCode(InvoiceType type, int expectedCode)
    {
        Invoice invoice = TestInvoices.ValidFacturaA() with { Type = type };

        Assert.Equal(expectedCode, ReadPayload(invoice).GetProperty("tipoCmp").GetInt32());
    }

    [Theory]
    [InlineData("1210.50", "1210.5")]
    [InlineData("1210.00", "1210")]
    [InlineData("1210.125", "1210.13")]
    [InlineData("0.5", "0.5")]
    public void TotalIsWrittenWithAtMostTwoDecimals(string total, string expected)
    {
        Invoice invoice = TestInvoices.ValidFacturaA() with
        {
            TotalAmount = decimal.Parse(total, System.Globalization.CultureInfo.InvariantCulture),
        };

        Assert.Contains($"\"importe\":{expected},", DecodePayload(ArcaInvoice.BuildQrUrl(invoice)));
    }

    [Fact]
    public void UnidentifiedRecipientIsStillReported()
    {
        Invoice valid = TestInvoices.ValidFacturaA();
        Invoice invoice = valid with
        {
            Recipient = valid.Recipient with { DocumentType = DocumentType.Other, DocumentNumber = "0" },
        };

        JsonElement payload = ReadPayload(invoice);

        Assert.Equal(99, payload.GetProperty("tipoDocRec").GetInt32());
        Assert.Equal(0, payload.GetProperty("nroDocRec").GetInt64());
    }

    [Theory]
    [InlineData("30-71234567-1", null, null)]
    [InlineData(null, "DNI 40937847", null)]
    [InlineData(null, null, "7412345678901A")]
    [InlineData(null, null, "")]
    public void NonNumericValuesThrow(string? cuit, string? documentNumber, string? cae)
    {
        Invoice valid = TestInvoices.ValidFacturaA();
        Invoice invoice = valid with
        {
            Issuer = valid.Issuer with { Cuit = cuit ?? valid.Issuer.Cuit },
            Recipient = valid.Recipient with { DocumentNumber = documentNumber ?? valid.Recipient.DocumentNumber },
            Cae = cae ?? valid.Cae,
        };

        Assert.Throws<ArgumentException>(() => ArcaInvoice.BuildQrUrl(invoice));
    }

    [Fact(Skip = "Pending: needs the QR URL of a real invoice (stage 2 of docs/PLAN.md).")]
    public void RealInvoiceMatchesItsQr()
    {
        // TODO: decode the real URL, build the matching Invoice and compare the decoded JSON.
    }

    private static string DecodePayload(string url)
    {
        string payload = url[(url.IndexOf("?p=", StringComparison.Ordinal) + 3)..];
        return Encoding.UTF8.GetString(Convert.FromBase64String(payload));
    }

    private static JsonElement ReadPayload(Invoice invoice) =>
        JsonDocument.Parse(DecodePayload(ArcaInvoice.BuildQrUrl(invoice))).RootElement;
}
