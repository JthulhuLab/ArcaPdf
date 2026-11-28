# Open items

Dudas y decisiones tomadas al implementar que hay que revisar. Cada ítem dice qué se hizo por ahora y dónde está en el código, para poder cambiarlo sin buscar.

Las dudas normativas de fondo (las que conviene consultar con un contador) siguen en "Pendientes a confirmar" de [PLAN.md](PLAN.md).

Cuando un ítem se resuelve, se marca `[x]` y se anota la decisión.

## Etapa 1 — Modelo y validación

### TODOs en el código

- [ ] **Otros códigos de condición IVA.** ARCA también define 7 (Sujeto No Categorizado), 8 y 9 (exterior), 10 (IVA Liberado), 13 (Monotributista Social), 15 (IVA No Alcanzado) y 16 (Monotributo Trabajador Independiente Promovido). No están en el enum porque no está claro qué letra recibe cada uno; sobre todo 13 y 16, que podrían ir como monotributo (A). `src/ArcaPdf/Model/VatCondition.cs`.
- [ ] **Totales contra el detalle.** Hoy solo se valida neto + IVA + otros tributos = total. No se valida que los ítems sumen `NetAmount` ni que `VatRates` sume `VatAmount`. Hay que tener en cuenta que en la B el precio de los ítems incluye IVA. `src/ArcaPdf/Validation/TotalsRule.cs`.

### Interpretaciones a confirmar

- [ ] **Qué CUIT se valida.** El del emisor y el del receptor cuando su documento es CUIT (80). El CUIL (86) usa el mismo algoritmo, pero no se valida. `src/ArcaPdf/Validation/CuitRule.cs`.
- [ ] **Dígito verificador 10.** Cuando el cálculo da 10, se toma como 9, igual que pyafipws. `src/ArcaPdf/Validation/CuitValidator.cs`.
- [ ] **Emisor consumidor final.** Da el error `IssuerCannotInvoice`, porque ninguna letra le corresponde. `src/ArcaPdf/Validation/InvoiceTypeRule.cs`.
- [ ] **Advertencias.** `ValidationResult.Warnings` existe, pero ninguna regla del plan genera advertencias, así que hoy siempre está vacía.

### Modelo

- [ ] **`PaymentTerms` es un `string`** con el texto tal como se imprime ("Contado"). Pasaría a enum si se confirman los códigos oficiales de condición de venta (RG 5616). `src/ArcaPdf/Model/Invoice.cs`.
- [ ] **`LineItem.Subtotal` se calcula** como cantidad × precio unitario, sin redondeo y sin bonificaciones. `src/ArcaPdf/Model/LineItem.cs`.
- [ ] **Nombre `Issuer.Iibb`** para el número de Ingresos Brutos, tratado como término argentino igual que `Cuit` y `Cae`. La alternativa es `GrossIncomeTaxNumber`. `src/ArcaPdf/Model/Issuer.cs`.

## Etapa 2 — QR

Detalle de los campos y de las fuentes en [QR.md](QR.md).

- [x] **Dominio de la URL.** El PDF de ARCA define `https://www.arca.gob.ar/fe/qr/`, pero su propio ejemplo usa `https://www.afip.gob.ar/fe/qr/`. Las dos redirigen al mismo servicio (probado el 27/11/2026). **Decisión:** `arca.gob.ar`, que es lo que ARCA imprime en una factura real de julio de 2026 (28/11/2026). `src/ArcaPdf/Qr/QrUrlBuilder.cs` (`BaseUrl`).
- [x] **Test de referencia con un QR real** (etapa 2). **Hecho** con el QR de una Factura E real (28/11/2026), que se reproduce byte a byte desde `QrData`. En el repo queda anonimizado, con la misma estructura y datos ficticios (`RealExportInvoiceQrLayoutIsReproduced`). No se pudo armar desde un `Invoice` porque la E y los dólares quedan fuera de la v0.1.
- [x] **QR real de una A, B o C armado desde un `Invoice`.** **Hecho** con una Factura B real a consumidor final con DNI (28/11/2026). Todos los campos coinciden salvo `importe`, que ese emisor escribe como string (ver el ítem siguiente). En el repo queda anonimizado (`RealFacturaBQrMatchesInvoice`).
- [x] **`importe` como número o string.** La Factura B real lo trae como string (`"96800"`). **Decisión:** se mantiene el número, que es lo que pide la especificación (Decimal) y lo que imprime ARCA. Revisar solo si en la etapa 5 el escaneo muestra algún problema. `src/ArcaPdf/Qr/QrJsonConverters.cs`.
- [ ] **Receptor sin identificar (tipo 99) en el QR.** `tipoDocRec` y `nroDocRec` son "de corresponder". Los QR reales muestran que se omiten cuando no corresponden (Factura E a un cliente del exterior) y que se informan cuando el receptor tiene DNI (Factura B). Falta el caso del consumidor final sin identificar: documento tipo 99 ("Doc. (Otro)"), número 0.
  - **Hoy:** se informan (`"tipoDocRec":99,"nroDocRec":0`).
  - **Qué hace falta:** el QR de una Factura B a consumidor final en la que no se haya dado DNI, por ejemplo el ticket de un comercio o de una compra chica. Se decodifica y se mira si trae esos dos campos.
  - **Si los omite:** cambiar `FromInvoice` para que deje `RecipientDocumentType` y `RecipientDocumentNumber` en `null` cuando el tipo es 99 (`QrData` ya los omite si son `null`), y ajustar el test `UnidentifiedRecipientIsStillReported`. `src/ArcaPdf/Qr/QrUrlBuilder.cs`.
- [ ] **Redondeo del importe.** Se redondea a 2 decimales (lo máximo que admite el campo) con redondeo comercial y se escribe sin ceros de más (`1210.5`). `src/ArcaPdf/Qr/QrUrlBuilder.cs`.
- [ ] **`BuildQrUrl` no valida.** No corre `Validate`; solo lanza `ArgumentException` si el CUIT, el documento del receptor o el CAE no son dígitos. `Generate` sí valida, según el plan. `src/ArcaPdf/ArcaInvoice.cs`.

## Etapa 3 — Layout del PDF

- [ ] **Solo se genera el "ORIGINAL".** RG 1415 pide "ORIGINAL" / "DUPLICADO" en el encabezado, pero `Generate` devuelve una sola copia. Si hace falta el duplicado, la opción más simple es repetir las páginas con la otra leyenda en el mismo PDF, como hace ARCA. `src/ArcaPdf/Rendering/InvoiceDocument.cs` (`CopyLabel`).
- [ ] **Qué se repite en cada página.** El encabezado, el período facturado, el receptor y el pie con CAE y QR van en todas las páginas; los totales, solo después del último ítem. Es lo que hace el PDF de "Comprobantes en línea" de ARCA. `src/ArcaPdf/Rendering/InvoiceDocument.cs`.
- [ ] **Totales de la B y la C.** Muestran "Subtotal" (neto + IVA), "Importe Otros Tributos" y "Importe Total"; en la B el IVA queda incluido en los precios. El detalle del IVA contenido de la B lo agrega la etapa 4 (Transparencia Fiscal). `src/ArcaPdf/Rendering/InvoiceDocument.cs` (`ComposeTotals`).
- [ ] **"Importe Otros Tributos" se muestra siempre**, aunque sea $ 0,00, igual que en las facturas de ARCA. `src/ArcaPdf/Rendering/InvoiceDocument.cs`.
- [ ] **Receptor sin identificar.** Se imprime tal cual llega: "Doc. (Otro): 0". Falta decidir si se oculta el documento cuando es tipo 99 con número 0. `src/ArcaPdf/Rendering/InvoiceDocument.cs` (`ComposeRecipient`).
- [ ] **Tamaño del QR.** 85 pt (unos 3 cm) con corrección de errores M, en SVG para que no pierda nitidez al imprimir. No encontré un tamaño mínimo en la RG 4892; verificarlo en la etapa 5 escaneándolo con el celular. Los QR de los cuatro PDFs del sample se decodificaron bien con OpenCV. `src/ArcaPdf/Rendering/QrImage.cs` e `InvoiceDocument.cs` (`QrSize`).
- [ ] **Licencia de QuestPDF.** La librería pone `LicenseType.Community` solo si la aplicación no eligió una antes (`Settings.License ??= ...`), para no pisar la licencia de quien la usa. `src/ArcaPdf/Rendering/InvoiceRenderer.cs`.
- [ ] **Fuente.** Lato, que viene con QuestPDF, para que el PDF salga igual en Windows, Linux y contenedores sin fuentes instaladas. `src/ArcaPdf/Rendering/InvoiceDocument.cs`.
- [ ] **Excepción de `Generate`.** Lanza `InvoiceValidationException`, con el `ValidationResult` completo en `Result` y los errores en el mensaje. Las advertencias no bloquean. `src/ArcaPdf/Validation/InvoiceValidationException.cs`.
- [ ] **Columnas de la tabla de ítems.** Cantidad, descripción, precio unitario y subtotal, que es lo que pide la checklist. No hay código de producto, unidad de medida ni bonificación porque el modelo no los tiene.
