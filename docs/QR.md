# Código QR de la factura

Especificación de los datos que codifica el QR de las facturas electrónicas, exigido por la [RG 4892/2020](https://www.argentina.gob.ar/normativa/nacional/norma-345661/texto). La RG no define los campos: remite al micrositio de Factura Electrónica.

## Fuentes

- **Oficial:** [ARCA — Especificaciones del QR incluido en las facturas electrónicas (PDF)](https://www.afip.gob.ar/fe/qr/documentos/QRespecificaciones.pdf), versión 1 del formato. Consultado el 27/11/2026. La página `https://www.afip.gob.ar/fe/qr/especificaciones.asp`, que citan pyafipws y el plan, hoy devuelve 404; el PDF es el documento vigente.
- **Contraste:** [pyafipws, `pyqr.py`](https://github.com/PyAr/pyafipws/blob/main/pyqr.py), método `GenerarImagen`. Coincide con el PDF en nombres, orden y tipos.

## URL

```
{URL}?p={DATOS_CMPBASE64}
```

- `{URL}`: el PDF la define como `https://www.arca.gob.ar/fe/qr/`, aunque su propio ejemplo usa `https://www.afip.gob.ar/fe/qr/`. Las dos redirigen (302) a `https://serviciosweb.afip.gob.ar/genericos/comprobantes/cae.aspx?p=...` con el mismo parámetro. ArcaPdf usa la de ARCA, la que el texto define.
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

## Decisiones de formato

- **JSON compacto, en el orden de la tabla.** Así sale el ejemplo oficial. pyafipws usa `json.dumps`, que agrega espacios y escribe `12100.0`; ARCA lo decodifica igual, porque lee JSON y no compara bytes.
- **Importes sin ceros de más:** `12100`, `1210.5`. El importe se redondea a 2 decimales (lo máximo que admite el campo) con redondeo comercial.
- **Receptor sin identificar:** cuando el documento es tipo 99 ("Doc. (Otro)"), igual se informan `tipoDocRec` y `nroDocRec`. Ver pendiente abajo.

## Pendientes

Los pendientes del QR (test con una factura real, receptor sin identificar, dominio de la URL) están en [open-items.md](open-items.md).
