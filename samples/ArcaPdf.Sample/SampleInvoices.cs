using ArcaPdf.Model;

namespace ArcaPdf.Sample;

/// <summary>
/// Fictitious invoices, one per letter plus a long one. Names, CUITs, addresses and CAEs are made up;
/// the CUITs only have a valid check digit.
/// </summary>
internal static class SampleInvoices
{
    private static readonly Issuer ResponsableInscripto = new()
    {
        LegalName = "Distribuidora Andina SRL",
        Cuit = "30691234580",
        Address = "Av. San Martín 2450, Godoy Cruz, Mendoza",
        VatCondition = VatCondition.ResponsableInscripto,
        Iibb = "0691234580",
        ActivityStartDate = new DateOnly(2009, 4, 1),
    };

    private static readonly Issuer Monotributista = new()
    {
        LegalName = "Lucía Fernández",
        Cuit = "27314567825",
        Address = "Gorriti 4870, Piso 2 Dpto. B, CABA",
        VatCondition = VatCondition.Monotributo,
        Iibb = "27314567825",
        ActivityStartDate = new DateOnly(2019, 8, 1),
    };

    /// <summary>Factura A of products between two Responsables Inscriptos, with two alícuotas.</summary>
    public static Invoice FacturaA()
    {
        LineItem[] items =
        [
            new() { Quantity = 12, Description = "Aceite de oliva extra virgen 500 ml", UnitPrice = 6_850m },
            new() { Quantity = 24, Description = "Yerba mate 1 kg", UnitPrice = 3_420m },
            new() { Quantity = 6, Description = "Café molido 250 g", UnitPrice = 4_990m },
            new() { Quantity = 10, Description = "Bolsa reutilizable de tela con logo", UnitPrice = 1_250m },
            new() { Quantity = 2, Description = "Exhibidor de cartón para góndola", UnitPrice = 18_500m },
        ];

        // Food goes at 10,5%, the rest at 21%.
        return WithVatTotals(
            new Invoice
            {
                Type = InvoiceType.FacturaA,
                PointOfSale = 3,
                Number = 1_482,
                IssueDate = new DateOnly(2026, 11, 20),
                Issuer = ResponsableInscripto,
                Recipient = new Recipient
                {
                    Name = "Almacén Natural del Oeste SA",
                    DocumentType = DocumentType.Cuit,
                    DocumentNumber = "30716482304",
                    Address = "Belgrano 1120, San Luis",
                    VatCondition = VatCondition.ResponsableInscripto,
                },
                Concept = InvoiceConcept.Products,
                PaymentTerms = "Cuenta Corriente",
                Items = items,
                NetAmount = 0,
                VatAmount = 0,
                TotalAmount = 0,
                Cae = "76451238904512",
                CaeDueDate = new DateOnly(2026, 11, 30),
            },
            (10.5m, items[..3]),
            (21m, items[3..]));
    }

    /// <summary>Factura B of products to a consumidor final identified by DNI. Prices include IVA.</summary>
    public static Invoice FacturaB()
    {
        LineItem[] items =
        [
            new() { Quantity = 1, Description = "Pava eléctrica de acero inoxidable 1,7 l", UnitPrice = 42_999m },
            new() { Quantity = 2, Description = "Juego de 6 vasos de vidrio templado", UnitPrice = 15_490m },
            new() { Quantity = 1, Description = "Sartén antiadherente 28 cm", UnitPrice = 27_800m },
        ];

        decimal total = items.Sum(i => i.Subtotal);
        decimal net = Math.Round(total / 1.21m, 2, MidpointRounding.AwayFromZero);
        decimal vat = total - net;

        return new Invoice
        {
            Type = InvoiceType.FacturaB,
            PointOfSale = 3,
            Number = 9_317,
            IssueDate = new DateOnly(2026, 11, 21),
            Issuer = ResponsableInscripto,
            Recipient = new Recipient
            {
                Name = "Martín Gómez",
                DocumentType = DocumentType.Dni,
                DocumentNumber = "31456782",
                Address = "Mitre 455, Luján de Cuyo, Mendoza",
                VatCondition = VatCondition.ConsumidorFinal,
            },
            Concept = InvoiceConcept.Products,
            PaymentTerms = "Tarjeta de Débito",
            Items = items,
            VatRates = [new VatRate { Percentage = 21m, TaxableAmount = net, VatAmount = vat }],
            NetAmount = net,
            VatAmount = vat,
            TotalAmount = total,
            Cae = "76461002837465",
            CaeDueDate = new DateOnly(2026, 12, 1),
        };
    }

    /// <summary>Factura C of services from a monotributista, with the período facturado.</summary>
    public static Invoice FacturaC()
    {
        LineItem[] items =
        [
            new() { Quantity = 1, Description = "Diseño de identidad visual: logo, paleta y tipografías", UnitPrice = 380_000m },
            new() { Quantity = 12, Description = "Piezas para redes sociales (noviembre)", UnitPrice = 18_000m },
            new() { Quantity = 4.5m, Description = "Horas de reunión y ajustes", UnitPrice = 22_000m },
        ];

        decimal total = items.Sum(i => i.Subtotal);

        return new Invoice
        {
            Type = InvoiceType.FacturaC,
            PointOfSale = 1,
            Number = 57,
            IssueDate = new DateOnly(2026, 11, 30),
            Issuer = Monotributista,
            Recipient = new Recipient
            {
                Name = "Cervecería Patagonia Austral SRL",
                DocumentType = DocumentType.Cuit,
                DocumentNumber = "30711223343",
                Address = "Av. Bustillo km 11,5, San Carlos de Bariloche, Río Negro",
                VatCondition = VatCondition.ResponsableInscripto,
            },
            Concept = InvoiceConcept.Services,
            ServicePeriod = new ServicePeriod
            {
                From = new DateOnly(2026, 11, 1),
                To = new DateOnly(2026, 11, 30),
                PaymentDueDate = new DateOnly(2026, 12, 15),
            },
            PaymentTerms = "Transferencia Bancaria",
            Items = items,
            NetAmount = total,
            VatAmount = 0,
            TotalAmount = total,
            Cae = "76482219038476",
            CaeDueDate = new DateOnly(2026, 12, 10),
        };
    }

    /// <summary>
    /// Factura A with 60 items to a monotributista, to check that it paginates, repeats the header and carries the
    /// Ley 27.618 legend.
    /// </summary>
    public static Invoice LongFacturaA()
    {
        (string Name, decimal Price)[] products =
        [
            ("Tornillo autoperforante 8x1\" (caja x100)", 4_350m), ("Tarugo de nylon 8 mm (caja x100)", 3_890m),
            ("Cinta métrica 5 m", 6_700m), ("Martillo galponero 27 mm", 14_900m), ("Destornillador Phillips PH2", 5_250m),
            ("Llave ajustable 10\"", 18_400m), ("Pinza universal 8\"", 12_300m), ("Guantes de trabajo talle L", 3_100m),
            ("Lija al agua grano 220", 650m), ("Pincel virola 2\"", 2_480m), ("Rodillo de lana 22 cm", 7_900m),
            ("Látex interior blanco 20 l", 98_500m), ("Cinta de enmascarar 24 mm", 1_850m),
            ("Silicona transparente 280 ml", 4_600m), ("Mecha para concreto 8 mm", 2_950m), ("Disco de corte 115 mm", 1_420m),
            ("Nivel de aluminio 60 cm", 16_800m), ("Escuadra de acero 30 cm", 8_750m), ("Caño PVC 110 mm x 4 m", 21_300m),
            ("Codo PVC 110 mm a 90°", 2_700m),
        ];
        string[] lines = ["", " - línea profesional", " - pack x3"];
        decimal[] priceFactors = [1m, 1.35m, 2.8m];

        var random = new Random(27);
        LineItem[] items = Enumerable.Range(0, 60)
            .Select(i => new LineItem
            {
                Quantity = random.Next(1, 25),
                Description = products[i % products.Length].Name + lines[i / products.Length],
                UnitPrice = Math.Round(products[i % products.Length].Price * priceFactors[i / products.Length] / 10m) * 10m,
            })
            .ToArray();

        return WithVatTotals(
            FacturaA() with
            {
                Number = 1_483,
                Recipient = new Recipient
                {
                    Name = "Ricardo Sosa",
                    DocumentType = DocumentType.Cuit,
                    DocumentNumber = "20389012344",
                    Address = "Ruta Provincial 82 km 4, Luján de Cuyo, Mendoza",
                    VatCondition = VatCondition.Monotributo,
                },
                Items = items,
                Cae = "76451238904598",
            },
            (21m, items));
    }

    // Computes the neto gravado, the IVA by alícuota and the total from the items, as a Factura A shows them.
    private static Invoice WithVatTotals(Invoice invoice, params (decimal Percentage, LineItem[] Items)[] groups)
    {
        VatRate[] rates = groups
            .Select(g =>
            {
                decimal taxable = g.Items.Sum(i => i.Subtotal);
                return new VatRate
                {
                    Percentage = g.Percentage,
                    TaxableAmount = taxable,
                    VatAmount = Math.Round(taxable * g.Percentage / 100m, 2, MidpointRounding.AwayFromZero),
                };
            })
            .ToArray();

        decimal net = rates.Sum(r => r.TaxableAmount);
        decimal vat = rates.Sum(r => r.VatAmount);

        return invoice with
        {
            VatRates = rates,
            NetAmount = net,
            VatAmount = vat,
            TotalAmount = net + vat,
        };
    }
}
