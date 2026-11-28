# Open items

Dudas y decisiones tomadas al implementar que hay que revisar. Cada ítem dice qué se hizo por ahora y dónde está en el código, para poder cambiarlo sin buscar.

Las dudas normativas de fondo (las que conviene consultar con un contador) siguen en "Pendientes a confirmar" de [PLAN.md](PLAN.md).

Cuando un ítem se resuelve, se marca `[x]` y se anota la decisión.

## Bloqueantes

- [ ] **Test de referencia con un QR real** (etapa 2). Hace falta la URL del QR de una factura recibida. El test está en Skip en `tests/ArcaPdf.Tests/Qr/QrUrlBuilderTests.cs` (`RealInvoiceMatchesItsQr`). Mientras tanto, la referencia es el ejemplo del PDF oficial de ARCA (`OfficialExampleMatchesSpecification`).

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

- [ ] **Dominio de la URL.** El PDF de ARCA define `https://www.arca.gob.ar/fe/qr/`, pero su propio ejemplo usa `https://www.afip.gob.ar/fe/qr/`. Las dos redirigen al mismo servicio (probado el 27/11/2026). Se usa la de ARCA. `src/ArcaPdf/Qr/QrUrlBuilder.cs` (`BaseUrl`).
- [ ] **Receptor sin identificar en el QR.** `tipoDocRec` y `nroDocRec` son "de corresponder". Para un consumidor final sin identificar (tipo 99, número 0), hoy se informan igual. Falta confirmar si se omiten. `src/ArcaPdf/Qr/QrUrlBuilder.cs`.
- [ ] **Redondeo del importe.** Se redondea a 2 decimales (lo máximo que admite el campo) con redondeo comercial y se escribe sin ceros de más (`1210.5`). `src/ArcaPdf/Qr/QrUrlBuilder.cs`.
- [ ] **`BuildQrUrl` no valida.** No corre `Validate`; solo lanza `ArgumentException` si el CUIT, el documento del receptor o el CAE no son dígitos. `Generate` sí valida, según el plan. `src/ArcaPdf/ArcaInvoice.cs`.
