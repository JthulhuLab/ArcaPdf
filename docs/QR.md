# Código QR de la factura

Especificación de los datos que codifica el QR de las facturas electrónicas, exigido por la [RG 4892/2020](https://www.argentina.gob.ar/normativa/nacional/norma-345661/texto). La RG no define los campos: remite al micrositio de Factura Electrónica.

## Fuentes

- **Oficial:** [ARCA — Especificaciones del QR incluido en las facturas electrónicas (PDF)](https://www.afip.gob.ar/fe/qr/documentos/QRespecificaciones.pdf), versión 1 del formato. Consultado el 27/11/2026. La página `https://www.afip.gob.ar/fe/qr/especificaciones.asp`, que citan pyafipws y el plan, hoy devuelve 404; el PDF es el documento vigente.
- **Contraste:** [pyafipws, `pyqr.py`](https://github.com/PyAr/pyafipws/blob/main/pyqr.py), método `GenerarImagen`. Coincide con el PDF en nombres, orden y tipos.

## URL

```
{URL}?p={DATOS_CMPBASE64}
```

- `{URL}`: el PDF la define como `https://www.arca.gob.ar/fe/qr/`, aunque su propio ejemplo usa `https://www.afip.gob.ar/fe/qr/`. Las dos redirigen (302) a `https://serviciosweb.afip.gob.ar/genericos/comprobantes/cae.aspx?p=...` con el mismo parámetro. ArcaPdf usa la de ARCA: es la que define el texto y la que ARCA imprime hoy en sus propias facturas. En la calle se ven las dos: la Factura B real de más abajo, emitida con el sistema propio de una empresa, usa `afip.gob.ar` (ver "QR de facturas reales").
- `{DATOS_CMPBASE64}`: el JSON del comprobante codificado en Base64 estándar (no la variante URL-safe), con relleno `=`. Ni el PDF ni pyafipws lo escapan para la URL, y ArcaPdf tampoco.

## Campos del JSON (versión 1)

Los nombres quedan como los define ARCA. La columna "En el código" es la propiedad de `ArcaPdf.Qr.QrData` y de dónde sale el valor.

| Campo | Tipo según ARCA | Obligatorio | Descripción | En el código |
| --- | --- | --- | --- | --- |
| `ver` | Numérico, 1 dígito | Sí | Versión del formato | `Version` = 1 |
| `fecha` | full-date (RFC 3339), string | Sí | Fecha de emisión, `"2020-10-13"` | `IssueDate` ← `Invoice.IssueDate` |
| `cuit` | Numérico, 11 dígitos | Sí | CUIT del emisor | `IssuerCuit` ← `Issuer.Cuit` |
| `ptoVta` | Numérico, hasta 5 dígitos | Sí | Punto de venta | `PointOfSale` ← `Invoice.PointOfSale` |
| `tipoCmp` | Numérico, hasta 3 dígitos | Sí | Tipo de comprobante (tablas del sistema) | `InvoiceType` ← `Invoice.Type` (1, 6, 11) |
| `nroCmp` | Numérico, hasta 8 dígitos | Sí | Número del comprobante | `InvoiceNumber` ← `Invoice.Number` |
| `importe` | Decimal, hasta 13 enteros y 2 decimales | Sí | Importe total, en la moneda de emisión | `TotalAmount` ← `Invoice.TotalAmount` |
| `moneda` | 3 caracteres | Sí | Moneda (tablas del sistema) | `Currency` = `"PES"` (la v0.1 solo emite en pesos) |
| `ctz` | Decimal, hasta 13 enteros y 6 decimales | Sí | Cotización en pesos; 1 para pesos | `ExchangeRate` = 1 |
| `tipoDocRec` | Numérico, hasta 2 dígitos | De corresponder | Tipo de documento del receptor | `RecipientDocumentType` ← `Recipient.DocumentType` |
| `nroDocRec` | Numérico, hasta 20 dígitos | De corresponder | Número de documento del receptor | `RecipientDocumentNumber` ← `Recipient.DocumentNumber` |
| `tipoCodAut` | string | Sí | `"E"` si se autorizó por CAE, `"A"` si fue por CAEA | `AuthorizationType` = `"E"` (el modelo solo tiene CAE) |
| `codAut` | Numérico, 14 dígitos | Sí | Código de autorización (CAE) | `AuthorizationCode` ← `Invoice.Cae` |

Los campos numéricos van como números JSON, no como strings: `cuit`, `nroDocRec` y `codAut` se guardan como string en el modelo y se convierten al armar el QR.

## Ejemplo oficial

Tomado del PDF; es el test `QrUrlBuilderTests.OfficialExampleMatchesSpecification`.

```json
{"ver":1,"fecha":"2020-10-13","cuit":30000000007,"ptoVta":10,"tipoCmp":1,"nroCmp":94,"importe":12100,"moneda":"DOL","ctz":65,"tipoDocRec":80,"nroDocRec":20000000001,"tipoCodAut":"E","codAut":70417054367476}
```

```
https://www.afip.gob.ar/fe/qr/?p=eyJ2ZXIiOjEsImZlY2hhIjoiMjAyMC0xMC0xMyIsImN1aXQiOjMwMDAwMDAwMDA3LCJwdG9WdGEiOjEwLCJ0aXBvQ21wIjoxLCJucm9DbXAiOjk0LCJpbXBvcnRlIjoxMjEwMCwibW9uZWRhIjoiRE9MIiwiY3R6Ijo2NSwidGlwb0RvY1JlYyI6ODAsIm5yb0RvY1JlYyI6MjAwMDAwMDAwMDEsInRpcG9Db2RBdXQiOiJFIiwiY29kQXV0Ijo3MDQxNzA1NDM2NzQ3Nn0=
```

## QR de facturas reales

Como el repo es público, los tests usan la misma estructura que cada QR real, pero con datos ficticios: el CUIT del ejemplo de la especificación y documento, CAE, número, fecha y montos inventados. La comparación con la URL real se hizo antes de anonimizar.

### Factura E (exportación)

QR impreso por ARCA en una Factura E real, de julio de 2026. El 28/11/2026 se verificó que `QrUrlBuilder` reproduce esa URL byte a byte. Test: `QrUrlBuilderTests.RealExportInvoiceQrLayoutIsReproduced`. Confirma:

- La URL base es `https://www.arca.gob.ar/fe/qr/`.
- El JSON va compacto, en el orden de la tabla, con importes enteros sin decimales (`"importe":2500`, `"ctz":1450` en el test).
- Con un receptor del exterior sin documento, `tipoDocRec` y `nroDocRec` no aparecen.

Como la Factura E y la moneda extranjera quedan fuera de la v0.1, el test arma el QR desde `QrData` y no desde un `Invoice`.

### Factura B a consumidor final

QR de una Factura B real en pesos, de diciembre de 2026, emitida por una empresa con su propio sistema a un consumidor final identificado con DNI. El 28/11/2026 se armó el `Invoice` equivalente y `ArcaInvoice.BuildQrUrl` dio el mismo JSON: los mismos campos, en el mismo orden y con los mismos valores, salvo una diferencia:

- **`importe` como string.** Ese emisor escribe `"importe":"96800"`, entre comillas. La especificación lo tipa como Decimal, y tanto su ejemplo como el QR de la Factura E impreso por ARCA lo escriben como número, así que ArcaPdf mantiene el número. El servicio de ARCA acepta las dos formas.

Test: `QrUrlBuilderTests.RealFacturaBQrMatchesInvoice`. Arma el `Invoice`, compara campo por campo y el importe por valor. Además confirma `tipoDocRec` 96 (DNI), con el número sin ceros a la izquierda.

## Decisiones de formato

- **JSON compacto, en el orden de la tabla.** Así sale el ejemplo oficial. pyafipws usa `json.dumps`, que agrega espacios y escribe `12100.0`; ARCA lo decodifica igual, porque lee JSON y no compara bytes.
- **Importes sin ceros de más:** `12100`, `1210.5`. El importe se redondea a 2 decimales (lo máximo que admite el campo) con redondeo comercial.
- **Campos "de corresponder":** cuando no corresponden, ARCA los **omite** del JSON; no los manda en `null` ni en 0 (ver "QR de facturas reales"). `QrData` los omite cuando son `null`, pero `ArcaInvoice.BuildQrUrl` siempre los informa, porque el modelo siempre tiene un documento del receptor. Para el consumidor final sin identificar (tipo 99) se informan igual; ver [open-items.md](open-items.md).

## Pendientes

Los pendientes del QR (test con una factura real, receptor sin identificar, dominio de la URL) están en [open-items.md](open-items.md).
