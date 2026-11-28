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
- [ ] **Totales de la B y la C.** Muestran "Subtotal" (neto + IVA), "Importe Otros Tributos" y "Importe Total"; en la B el IVA queda incluido en los precios. El IVA contenido de la B va en el bloque de Transparencia Fiscal (etapa 4). `src/ArcaPdf/Rendering/InvoiceDocument.cs` (`ComposeTotals`).
- [ ] **"Importe Otros Tributos" se muestra siempre**, aunque sea $ 0,00, igual que en las facturas de ARCA. `src/ArcaPdf/Rendering/InvoiceDocument.cs`.
- [ ] **Receptor sin identificar.** Se imprime tal cual llega: "Doc. (Otro): 0". Falta decidir si se oculta el documento cuando es tipo 99 con número 0. `src/ArcaPdf/Rendering/InvoiceDocument.cs` (`ComposeRecipient`).
- [ ] **Tamaño del QR.** 85 pt (unos 3 cm) con corrección de errores M, en SVG para que no pierda nitidez al imprimir. No encontré un tamaño mínimo en la RG 4892; verificarlo en la etapa 5 escaneándolo con el celular. Los QR de los cuatro PDFs del sample se decodificaron bien con OpenCV. `src/ArcaPdf/Rendering/QrImage.cs` e `InvoiceDocument.cs` (`QrSize`).
- [ ] **Licencia de QuestPDF.** La librería pone `LicenseType.Community` solo si la aplicación no eligió una antes (`Settings.License ??= ...`), para no pisar la licencia de quien la usa. `src/ArcaPdf/Rendering/InvoiceRenderer.cs`.
- [ ] **Fuente.** Lato, que viene con QuestPDF, para que el PDF salga igual en Windows, Linux y contenedores sin fuentes instaladas. `src/ArcaPdf/Rendering/InvoiceDocument.cs`.
- [ ] **Excepción de `Generate`.** Lanza `InvoiceValidationException`, con el `ValidationResult` completo en `Result` y los errores en el mensaje. Las advertencias no bloquean. `src/ArcaPdf/Validation/InvoiceValidationException.cs`.
- [ ] **Columnas de la tabla de ítems.** Cantidad, descripción, precio unitario y subtotal, que es lo que pide la checklist. No hay código de producto, unidad de medida ni bonificación porque el modelo no los tiene.

## Etapa 4 — Leyendas

Fuentes: [RG 5614/2024](https://www.argentina.gob.ar/normativa/nacional/norma-407183/texto) (Transparencia Fiscal) y [RG 5003/2021](https://www.boletinoficial.gob.ar/detalleAviso/primera/245186/20210602) (art. 20 para la leyenda de monotributo, art. 22 para "A CONSUMIDOR FINAL"). Los textos están copiados de la norma.

- [ ] **Transparencia Fiscal en la Factura C.** El art. 99 de la Ley 27.743 alcanza a "todos aquellos sujetos que realicen ventas [...] a consumidores finales", lo que incluiría a un monotributista que factura C. La RG 5614, en cambio, arma el "IVA Contenido" a partir del caso del emisor RI. **Hoy:** solo en la B emitida por un RI, como dice el plan. Consultar con el contador. `src/ArcaPdf/Legends/TransparenciaFiscalLegend.cs`.
- [ ] **Transparencia Fiscal en la A.** No se agrega. La RG 5614 toma el "IVA Contenido" del Título IV, inciso a), punto 2 (receptor exento, no alcanzado o consumidor final), que es la B. En la A el IVA ya va discriminado.
- [ ] **Transparencia Fiscal en la B a un exento.** Se agrega, porque el punto 2 incluye a los exentos. El título habla de "Consumidor", así que conviene confirmarlo.
- [ ] **Nuevo campo `Invoice.OtherNationalIndirectTaxesAmount`.** El bloque pide "Otros Impuestos Nacionales Indirectos" con su valor, y `OtherTaxesAmount` puede incluir tributos provinciales o municipales, que no van ahí. Es opcional y vale 0 si no se informa. No se valida contra `OtherTaxesAmount`, porque los impuestos internos pueden estar dentro del precio. `src/ArcaPdf/Model/Invoice.cs`.
- [ ] **"A CONSUMIDOR FINAL" sale de la RG 3561**, que regula los controladores fiscales y no la factura electrónica (RG 4291). Se aplica a la B a consumidor final, como pide el plan. La misma norma también la pide en la **C** a consumidor final; hoy no se agrega en la C. `src/ArcaPdf/Legends/ConsumidorFinalLegend.cs`.
- [ ] **Ubicación de la leyenda de monotributo.** La norma no dice dónde va. Se imprime en un recuadro debajo de los totales, después del último ítem. `src/ArcaPdf/Rendering/InvoiceDocument.cs` (`ComposeContent`).
- [ ] **`ILegend` es `internal`.** El plan no pide que quien usa la librería pueda agregar leyendas propias. Se puede hacer pública más adelante. `ILegend` también tiene `Placement` además de `AppliesTo` y `GetText`, para que el renderer sepa en qué zona va cada una. `src/ArcaPdf/Legends/ILegend.cs`.
- [ ] **El sample `invoice-long.pdf` ahora es una A a un monotributista**, para que se vea la leyenda de la Ley 27.618 sin agregar otro PDF.

## Etapa 5 — Prueba de punta a punta

El modo `homologation` del sample está listo. Falta correrlo con un certificado real de homologación y escanear el QR. Ninguno de los tres ítems de la etapa en PLAN.md está marcado todavía, porque dependen de eso.

**Cómo correrlo**

```powershell
$env:ARCAPDF_CERT_PATH = "C:\ruta\al\certificado-homologacion.pfx"
$env:ARCAPDF_CERT_PASSWORD = "..."   # si el .pfx tiene contraseña
$env:ARCAPDF_CUIT = "20123456789"    # el CUIT del certificado, sin guiones
$env:ARCAPDF_POINT_OF_SALE = "1"     # opcional; un punto de venta web service de ese CUIT
dotnet run --project samples/ArcaPdf.Sample -- homologation
```

Emite una Factura B de productos a consumidor final sin identificar, por $ 13.400 con IVA incluido. Escribe `output/invoice-homologation.pdf` y compara el QR de ArcaPdf con el que arma ElRoso.ARCA.

**Decisiones y hallazgos**

- [ ] **ElRoso.ARCA escribe `"moneda":"Pesos"` en el QR**, cuando la especificación de ARCA pide el código de moneda (`"PES"`). También escribe `13400.0` y `1.0`, que son números equivalentes. Lo encontré con una respuesta armada a mano; la comparación del modo `homologation` lo va a mostrar con una factura real. Si el escaneo confirma que ARCA espera `"PES"`, se puede avisar en un issue de ElRoso.ARCA, en línea con la idea del adaptador de "Publicación".
- [ ] **El sample pasó a `net10.0` solo**, porque ElRoso.ARCA no soporta net8.0. La librería y los tests siguen en `net8.0;net10.0`. `samples/ArcaPdf.Sample/ArcaPdf.Sample.csproj`.
- [ ] **Configuración solo por variables de entorno.** El plan permite también user-secrets, pero eso suma `Microsoft.Extensions.Configuration.UserSecrets`. Con las variables alcanza. `samples/ArcaPdf.Sample/Homologation/HomologationSettings.cs`.
- [ ] **Contenedor de DI.** ElRoso.ARCA se registra con `AddARCAClient`, así que el sample suma `Microsoft.Extensions.DependencyInjection` para tener un `ServiceProvider`. Los logs van a `NullLogger`.
- [ ] **`ResolveReceiverFromPadron = false`.** El receptor no tiene CUIT, así que el Padrón no hace falta. Además, así no depende de que el CUIT tenga adherido `ws_sr_constancia_inscripcion`.
- [ ] **Datos del emisor en el PDF de prueba.** ARCA no devuelve razón social, domicilio, IIBB ni inicio de actividades, así que el PDF usa datos de prueba junto al CUIT real. `HomologationMode.BuildIssuer`.
- [ ] **Qué sale de la respuesta y qué de la venta.** De la respuesta: letra, punto de venta, número, fecha, CAE y vencimiento (`BillingDocumentBookExpirationDate`), documento y condición IVA del receptor. De la venta enviada: ítems e importes, que ARCA no devuelve. `samples/ArcaPdf.Sample/Homologation/ArcaInvoiceMapper.cs`.
- [ ] **Receptor sin identificar en el QR (ver Etapa 2).** Esta factura sirve para resolverlo: tipo 99 y número 0, y el QR los informa. Si al escanearlo ARCA muestra bien la factura, informarlos funciona. Para saber si ARCA *prefiere* omitirlos, sigue haciendo falta un QR real de otro emisor.
- [ ] **Certificados fuera del repo.** `.gitignore` ignora `*.pfx`, `*.p12`, `*.key`, `*.csr` y `*.crt`.

### Pasos de validación (pendientes)

Lo que falta para cerrar la etapa 5. Los pasos 1 a 4 se hacen una sola vez; el certificado de homologación dura unos dos años. Calculá una hora la primera vez.

**Antes de empezar**

- **CUIT y clave fiscal de nivel 3.** ARCA exige nivel 3 para el servicio de certificados de homologación. Si tu clave es de nivel 2, subila en un banco (cajero o home banking, según el banco) o con la app Mi ARCA (validación con DNI y selfie).
- **OpenSSL.** Viene con Git para Windows: abrí **Git Bash** y corré `openssl version`. Si responde con una versión, ya está.
- **Una carpeta fuera del repo** para el certificado, por ejemplo `C:\certs\arca-homo\`. La clave privada no se commitea nunca; igual, el `.gitignore` ya ignora esas extensiones.

**Paso 1 — Adherir el servicio de certificados de homologación (en la web de ARCA)**

1. Entrá a [arca.gob.ar](https://www.arca.gob.ar) → "Ingresar con Clave Fiscal", con tu CUIT.
2. Abrí **"Administrador de Relaciones de Clave Fiscal"**. Si no aparece en "Mis servicios", buscalo con el buscador.
3. Elegí tu CUIT como contribuyente representado → **"Adherir Servicio"** → **ARCA** (puede figurar como AFIP) → **"Servicios Interactivos"** → **"WSASS - Autogestión Certificados Homologación"** → Confirmar.
4. Salí y volvé a entrar a ARCA: el servicio nuevo aparece recién después de reingresar.

**Paso 2 — Generar la clave privada y el pedido de certificado (CSR) en tu máquina**

En Git Bash, reemplazando `20123456789` por tu CUIT y `Tu Nombre` por tu nombre o razón social:

```bash
mkdir -p /c/certs/arca-homo && cd /c/certs/arca-homo

# Clave privada RSA de 2048 bits. Es el secreto: no sale de esta carpeta.
openssl genrsa -out arcapdf-homo.key 2048

# Pedido de certificado (CSR). CN es un alias libre; serialNumber lleva "CUIT " y tu CUIT, con el espacio.
openssl req -new -key arcapdf-homo.key \
  -subj "/C=AR/O=Tu Nombre/CN=arcapdf-homo/serialNumber=CUIT 20123456789" \
  -out arcapdf-homo.csr

# Mostrá el CSR para copiarlo en el paso siguiente.
cat arcapdf-homo.csr
```

Si Git Bash cambia la ruta del `-subj` (pasa a veces en Windows y da un error raro de "subject name"), repetí el comando con `MSYS_NO_PATHCONV=1 ` adelante.

**Paso 3 — Obtener el certificado firmado (en WSASS)**

1. En ARCA abrí **"WSASS - Autogestión Certificados Homologación"**.
2. Menú **"Nuevo Certificado"**:
   - **Nombre simbólico del DN:** `arcapdf-homo` (el mismo CN del paso 2).
   - **Solicitud de certificado en formato PKCS#10:** pegá todo el contenido del `.csr`, incluidas las líneas `-----BEGIN CERTIFICATE REQUEST-----` y `-----END CERTIFICATE REQUEST-----`.
   - Botón **"Crear DN y obtener certificado"**.
3. WSASS muestra el certificado en un recuadro, desde `-----BEGIN CERTIFICATE-----` hasta `-----END CERTIFICATE-----`. Copialo entero en un archivo nuevo `C:\certs\arca-homo\arcapdf-homo.crt`.

**Paso 4 — Autorizar al certificado a usar factura electrónica (en WSASS)**

Sin este paso el certificado autentica, pero ARCA rechaza la factura con un error de autorización ("no tiene permisos" o "no autorizado").

1. En WSASS, menú **"Crear autorización a servicio"**.
2. Completá:
   - **Nombre simbólico del DN a autorizar:** `arcapdf-homo`.
   - **CUIT representado:** tu CUIT.
   - **Servicio al que desea acceder:** **`wsfe - Facturación Electrónica`**.
3. **"Crear autorización de acceso"**.

**Paso 5 — Juntar clave y certificado en un .pfx**

```bash
cd /c/certs/arca-homo
openssl pkcs12 -export -in arcapdf-homo.crt -inkey arcapdf-homo.key -out arcapdf-homo.pfx
```

Te pide una contraseña de exportación dos veces. Elegí una y guardala: es la de `ARCAPDF_CERT_PASSWORD`. Si OpenSSL dice que la clave no corresponde al certificado, el `.crt` no salió del `.csr` de esa clave: repetí desde el paso 2.

**Paso 6 — Correr el modo homologation**

En PowerShell, desde la raíz del repo:

```powershell
$env:ARCAPDF_CERT_PATH = "C:\certs\arca-homo\arcapdf-homo.pfx"
$env:ARCAPDF_CERT_PASSWORD = "la-contraseña-del-paso-5"
$env:ARCAPDF_CUIT = "20123456789"
dotnet run --project samples/ArcaPdf.Sample -- homologation
```

En homologación el punto de venta no hace falta darlo de alta: se usa el 1. Si ARCA lo rechaza, probá con otro número usando `$env:ARCAPDF_POINT_OF_SALE = "2"`.

Si sale bien, la salida tiene esta forma:

```
Requesting a CAE in homologation for a Factura B of 13,400.00 (CUIT ..., point of sale 1)...
Approved: B 00001-000000NN, CAE 7..., due dd/mm/aaaa.
PDF: ...\output\invoice-homologation.pdf
QR: https://www.arca.gob.ar/fe/qr/?p=...
The QR payload differs from ElRoso.ARCA's:
  - moneda: ArcaPdf=PES, ElRoso.ARCA=Pesos
```

La última línea es esperable (ver el hallazgo de `moneda` arriba). Cualquier otra diferencia en el QR hay que mirarla.

Errores frecuentes:

| Mensaje | Qué significa | Qué hacer |
| --- | --- | --- |
| `WSAA authentication failed ... PKCS#7` | No pudo leer o firmar con el `.pfx` | Revisá la ruta y la contraseña; repetí el paso 5 |
| `WSAA authentication failed` con texto de ARCA sobre el certificado o el DN | El certificado no es de homologación, o el CUIT no coincide | Usá el CUIT del `serialNumber` del paso 2; revisá el paso 3 |
| Error de autorización, "no autorizado" o "no tiene permisos" | Falta el paso 4 | Creá la autorización a `wsfe` |
| `El CEE ya posee un TA valido para el acceso al WSN solicitado` | Pediste un ticket hace menos de 10 minutos y ARCA no da otro | Esperá 10 minutos, o borrá la caché de tokens de ElRoso.ARCA en la carpeta temporal del sistema |
| ARCA rechaza la factura por la condición del emisor | Tu CUIT no figura como Responsable Inscripto | Anotá el mensaje exacto; lo resolvemos en la próxima sesión |

**Paso 7 — Escanear el QR**

1. Abrí `output/invoice-homologation.pdf` y revisá que el número, la fecha, el CAE y el vencimiento coincidan con la línea `Approved` de la consola.
2. Escaneá el QR con la cámara del celular: tiene que abrir `arca.gob.ar/fe/qr/...` con los datos de la factura (CUIT, tipo 6, punto de venta, número, importe 13.400 y CAE).
3. Es esperable que ARCA diga que el comprobante no está registrado, o no permita constatarlo: el CAE es de homologación y la constatación consulta producción. Lo que se valida es que el QR abre la página de ARCA y que los datos son los correctos.

**Qué traer a la próxima sesión**

- La salida de la consola, sin la contraseña.
- Una captura de la página que abre el QR.
- Si algo falló, el mensaje exacto y en qué paso.

Con eso se marcan los tres ítems de la etapa 5 en PLAN.md, se cierra el ítem de `moneda` (y si corresponde, el issue en ElRoso.ARCA) y el del receptor tipo 99 del QR.
