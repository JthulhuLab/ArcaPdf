# ArcaPdf.NET — plan de versión chica

Nov 27, 2026 · @Jay

## Objetivo y alcance

La v0.1 es una librería .NET open source que recibe los datos de una factura **ya aprobada por ARCA** (con su CAE) y devuelve el PDF legal, con el QR y las leyendas obligatorias. No habla con ARCA: eso lo sigue haciendo ElRoso.ARCA, Afip.Net o el código propio de cada uno.

El valor no es dibujar un PDF, que es fácil: es que el PDF **cumpla la normativa vigente** sin que el dev tenga que saber qué leyenda va en cada caso.

**Entra en la v0.1**

- Facturas A, B y C, de productos, servicios o ambos.
- Pesos argentinos.
- Una o varias páginas, con el encabezado repetido.
- Validación previa: letra coherente con las condiciones de emisor y receptor, y totales que cierran.
- Leyendas automáticas: Transparencia Fiscal, receptor monotributista y "A consumidor final".

**Queda afuera (por ahora)**

- Pedir el CAE o cualquier llamada a ARCA.
- Notas de crédito y débito, factura M, factura E (exportación) y Factura de Crédito MiPyME.
- Moneda extranjera, percepciones y retenciones.
- Plantillas personalizables, logo y colores (candidato a la parte paga, si algún día hay tracción).

**Esfuerzo estimado:** 6 o 7 sesiones de 2 a 4 horas. Es un proyecto para avanzar de a poco, no un sprint.

**Criterio de corte:** 4 semanas después de publicar, si no hay 20 estrellas, un issue de alguien desconocido o 200 descargas, queda como portfolio y no se invierte más.

## Glosario mínimo

| Término | Qué es |
| --- | --- |
| ARCA (ex AFIP) | El organismo nacional que cobra impuestos y aprueba las facturas electrónicas. |
| CUIT | Número de 11 dígitos que identifica a una persona o empresa ante ARCA. |
| CAE | Código que ARCA le asigna a una factura al aprobarla, con fecha de vencimiento. Sin CAE la factura no vale. |
| Emisor / receptor | El que vende y emite la factura / el cliente que la recibe. |
| Responsable Inscripto (RI) | Contribuyente que paga IVA en el régimen general. |
| Monotributista | Pequeño contribuyente con una cuota fija mensual que incluye el IVA. |
| Consumidor final | Persona que compra para sí, sin actividad fiscal. |
| Factura A / B / C | A: RI a RI o a monotributista, con IVA discriminado. B: RI a consumidor final o exento, con IVA incluido. C: la emite un monotributista o un exento, sin IVA. |
| Punto de venta | Número (hasta 5 dígitos) que identifica desde dónde se factura. Va antes del número de factura (00001-00000123). |
| Ingresos Brutos (IIBB) | Impuesto provincial. Su número de inscripción va en el encabezado. |
| Alícuota | Porcentaje de IVA: 21%, 10,5%, 27%, 0%. |
| Homologación | El entorno de prueba de ARCA, el sandbox. |
| RG | Resolución General: una norma de ARCA. |

## Checklist de datos obligatorios

La base es el [Anexo II de la RG 1415/2003](https://www.afip.gob.ar/fe/emision-autorizacion/datos-comprobantes.asp). Sobre esa base se sumaron el QR ([RG 4892/2020](https://www.boletinoficial.gob.ar/pdf/aviso/primera/239173/20230109)) y las leyendas de [Transparencia Fiscal (RG 5614/2024)](https://www.argentina.gob.ar/normativa/nacional/norma-407183/texto). Esta tabla es la especificación de la librería: cada fila termina siendo un campo del modelo o una regla.

| Dato | Dónde va | Aplica a | Fuente |
| --- | --- | --- | --- |
| Letra (A/B/C) en un recuadro, con el código del tipo de comprobante | Arriba al centro | Todas | RG 1415 |
| "ORIGINAL" / "DUPLICADO" | Encabezado | Todas | RG 1415 |
| Tipo, punto de venta + número, fecha de emisión | Encabezado derecho | Todas | RG 1415 |
| Emisor: razón social, domicilio, CUIT, condición IVA, IIBB, inicio de actividades | Encabezado | Todas | RG 1415 |
| Receptor: nombre, domicilio, CUIT o DNI, condición IVA, condición de venta | Bajo el encabezado | Todas | RG 1415 y RG 5616 |
| Período facturado y vencimiento de pago | Bajo el receptor | Servicios | RG 1415 |
| Ítems: cantidad, descripción, precio unitario, subtotal | Cuerpo | Todas | RG 1415 |
| IVA discriminado por alícuota y neto gravado | Totales | A | RG 1415 |
| Total | Totales | Todas | RG 1415 |
| CAE y su vencimiento | Pie | Todas | RG 4291 |
| Código QR | Pie | Todas | RG 4892 |
| "Régimen de Transparencia Fiscal al Consumidor (Ley 27.743)", con "IVA Contenido" y "Otros Impuestos Nacionales Indirectos" | Inferior izquierdo | B emitida por RI | [RG 5614](https://www.iprofesional.com/impuestos/425337-iva-en-facturas-las-claves-del-regimen-que-entra-en-plena-vigencia-el-proximo-martes) |
| Leyenda de crédito fiscal computable solo para el régimen de la Ley 27.618 | Cuerpo o pie | A emitida a monotributista | [Consejo Salta](https://www.consejosalta.org.ar/wp-content/uploads/Facturacion.-IVA.-Discriminacion.pdf) |
| "A CONSUMIDOR FINAL" | Receptor | B a consumidor final | [Contablix](https://contablix.ar/blog/factura-b-argentina) |

**El QR por dentro.** Es una URL de ARCA (`https://www.afip.gob.ar/fe/qr/?p=`) seguida de un JSON en base64 con: versión, fecha, CUIT del emisor, punto de venta, tipo, número, importe, moneda, cotización, tipo y número de documento del receptor, tipo de código de autorización (`E` = CAE) y el CAE. Los nombres y tipos exactos, confirmados con la especificación oficial de ARCA, están en [docs/QR.md](QR.md).

## Diseño técnico

Una librería sin dependencias de ARCA, con un pipeline de cuatro pasos: validar, aplicar reglas de leyendas, armar el QR y renderizar.

**Convención de nombres.** El código, los archivos y la API pública van en inglés, siguiendo las convenciones de .NET. Los términos argentinos sin traducción quedan tal cual: `Cuit`, `Cae`, `FacturaA`, `ResponsableInscripto`, `Monotributo`, `ConsumidorFinal`. Los textos que van impresos en el PDF siguen en español.

| Concepto | En el código |
| --- | --- |
| Comprobante | `Invoice` |
| Emisor / receptor | `Issuer` / `Recipient` |
| Ítem | `LineItem` |
| Condición frente al IVA | `VatCondition` |
| Tipo de comprobante | `InvoiceType` |
| Punto de venta | `PointOfSale` |
| Concepto (productos/servicios) | `InvoiceConcept` |
| Condición de venta | `PaymentTerms` |
| Leyenda obligatoria | `ILegend` |
| Resultado de validación | `ValidationResult` |

**Estructura de la solución**

```
ArcaPdf/
├─ src/
│  └─ ArcaPdf/                 # la librería (NuGet)
│     ├─ Model/                # Invoice, Issuer, Recipient, LineItem...
│     ├─ Validation/           # reglas de coherencia y totales
│     ├─ Legends/              # una clase por leyenda obligatoria
│     ├─ Qr/                   # armado de la URL del QR
│     └─ Rendering/            # layout con QuestPDF
├─ tests/
│  └─ ArcaPdf.Tests/           # xUnit
├─ samples/
│  └─ ArcaPdf.Sample/          # consola que genera PDFs de ejemplo
├─ docs/
│  └─ PLAN.md                  # este plan
├─ CLAUDE.md
└─ .github/workflows/ci.yml
```

**Modelo (records inmutables)**

- `Invoice`: tipo, punto de venta, número, fecha, emisor, receptor, concepto (productos, servicios o ambos), período de servicio opcional, condición de venta, ítems, alícuotas de IVA, otros tributos, totales, CAE y vencimiento.
- `Issuer`: razón social, CUIT, domicilio, condición IVA, IIBB, inicio de actividades.
- `Recipient`: nombre, tipo y número de documento, domicilio, condición IVA.
- Enums con los **códigos oficiales de ARCA** como valor: `InvoiceType.FacturaA = 1`, `FacturaB = 6`, `FacturaC = 11`; `VatCondition.ResponsableInscripto = 1`, `ConsumidorFinal = 5`, `Monotributo = 6`.

**API pública**

```csharp
ValidationResult result = ArcaInvoice.Validate(invoice);   // errores y advertencias
byte[] pdf              = ArcaInvoice.Generate(invoice);   // valida y lanza si hay errores
string qrUrl            = ArcaInvoice.BuildQrUrl(invoice); // útil por separado
```

La clase de entrada se llama `ArcaInvoice` y no `ArcaPdf`: si se llamara igual que el namespace `ArcaPdf`, el compilador resolvería `ArcaPdf.Validate` contra el namespace y el código de quien usa la librería no compilaría (CS0234).

**Leyendas como reglas.** Cada leyenda es una clase que implementa `ILegend` con `AppliesTo(Invoice)` y `GetText(Invoice)`, y cita la RG en su comentario XML. Cuando ARCA cambie algo, se agrega o se modifica una clase: ese es el "cumplimiento como código" que diferencia a la librería.

**Dependencias**

- [QuestPDF](https://questpdf.com/license/) para el layout. Es gratis para empresas con menos de USD 1M de facturación anual y para quien la usa como dependencia transitiva, que es el caso de quien instala ArcaPdf. Si en algún momento molesta, PDFsharp es MIT puro.
- QRCoder para dibujar el QR.
- Targets: `net8.0` y `net10.0`, los dos LTS.

## Plan por etapas

Siete etapas cortas, en orden. Cada una deja algo que funciona y se puede commitear, así que se puede cortar en cualquier punto sin dejar el repo roto.

**Etapa 0 — Setup (1 a 2 horas)**

- [x] Repo público en GitHub con licencia MIT, `.gitignore` de .NET y README esqueleto
- [x] Solución con los tres proyectos (src, tests, samples) multitarget `net8.0;net10.0`
- [x] GitHub Actions que compila y corre los tests en cada push

Terminado cuando: el CI está en verde con un test trivial.

**Etapa 1 — Modelo y validación (1 sesión)**

- [x] Records del modelo (Invoice, Issuer, Recipient, LineItem) y enums con los códigos oficiales
- [x] Regla de letra: A solo si el emisor es RI y el receptor es RI o monotributista; B si el emisor es RI y el receptor es consumidor final, exento u otro; C si el emisor es monotributista o exento
- [x] Regla de totales: neto + IVA + otros tributos = total (tolerancia de $0,01)
- [x] Reglas de campos obligatorios: período de servicio si el concepto incluye servicios, CAE de 14 dígitos, CUIT con dígito verificador válido

Terminado cuando: hay un test por regla, con un caso que pasa y uno que falla.

**Etapa 2 — QR (1 sesión)**

- [x] Confirmar los nombres exactos de los campos del JSON (ver [docs/QR.md](QR.md))
- [x] `BuildQrUrl`: serializar, codificar en base64 y armar la URL
- [x] Test de referencia: tomar un QR real (de una factura que hayas recibido) y verificar que el armado da la misma URL (hecho con una Factura B real desde `Invoice` y una Factura E desde `QrData`, anonimizadas; ver [docs/QR.md](QR.md))

Terminado cuando: la URL generada abre la página de ARCA con los datos correctos.

**Etapa 3 — Layout del PDF (2 sesiones)**

- [x] Encabezado partido en dos con el recuadro de la letra al centro
- [x] Bloque del receptor, tabla de ítems y totales (con IVA discriminado solo en la A)
- [x] Pie con CAE, vencimiento y QR
- [x] Multipágina: encabezado repetido y "Página X de Y"
- [x] La app de ejemplo genera un PDF de cada letra en una carpeta

Terminado cuando: los tres PDFs se ven bien al abrirlos, y uno con 60 ítems pagina correctamente.

**Etapa 4 — Leyendas (1 sesión)**

- [x] `ILegend` y las tres reglas: Transparencia Fiscal, receptor monotributista y "A consumidor final"
- [x] Zona de leyendas en el layout (inferior izquierda para Transparencia Fiscal)

Terminado cuando: cada regla tiene tests de cuándo aplica y cuándo no, y se ve en el PDF que corresponde.

**Etapa 5 — Prueba de punta a punta (1 sesión)**

- [ ] Certificado de homologación de ARCA (el de prueba, más fácil de sacar que el de producción)
- [ ] Emitir una factura B en homologación con ElRoso.ARCA, pasar la respuesta a ArcaPdf y generar el PDF
- [ ] Escanear el QR con el celular

Terminado cuando: el QR del PDF lleva a la página de ARCA de esa factura.

**Etapa 6 — Publicar (1 sesión)**

- [ ] README con capturas de los tres PDFs, ejemplo de uso de 10 líneas y aviso legal ("no reemplaza el asesoramiento contable")
- [ ] Paquete NuGet `ArcaPdf` versión 0.1.0 y README en inglés con una sección en español
- [ ] Posts de lanzamiento (ver Publicación)

Terminado cuando: `dotnet add package ArcaPdf` funciona en un proyecto nuevo.

## Prompts para Claude Code

Uno por etapa, para pegar tal cual. Están en español, pero piden código en inglés según la convención de nombres. Antes de la etapa 0, dejá este doc exportado como `docs/PLAN.md` y un `CLAUDE.md` en la raíz, así cada sesión arranca con el contexto:

```markdown
# ArcaPdf
Librería .NET que genera el PDF legal de facturas de ARCA.
El plan, el alcance y la checklist están en docs/PLAN.md: leelo antes de cada tarea.
Código, archivos y API en inglés según las convenciones de .NET; los términos
argentinos sin traducción (Cuit, Cae, FacturaA, ResponsableInscripto) quedan tal cual.
Los textos impresos en el PDF van en español. Las conversaciones conmigo, en español.
Trabajá una etapa por vez y no agregues features fuera del plan.
```

**Etapa 0**

```text
Leé CLAUDE.md y docs/PLAN.md. Creá la solución ArcaPdf según "Diseño técnico": src/ArcaPdf, tests/ArcaPdf.Tests (xUnit) y samples/ArcaPdf.Sample (consola), multitarget net8.0;net10.0, nullable habilitado y warnings como errores. Agregá LICENSE MIT, .gitignore de .NET, un .editorconfig con las convenciones estándar de C#, un README esqueleto en inglés y .github/workflows/ci.yml que compile y corra los tests. Un test trivial para validar el CI. No implementes nada del dominio todavía.
```

**Etapa 1**

```text
Implementá la etapa 1 de docs/PLAN.md: records del modelo en src/ArcaPdf/Model (Invoice, Issuer, Recipient, LineItem) y los enums InvoiceType y VatCondition con los códigos oficiales de ARCA como valor, usando los nombres de la tabla "Convención de nombres". Después ArcaInvoice.Validate(invoice), que devuelve un ValidationResult con errores y advertencias, con las reglas de letra, totales y campos obligatorios descritas. Los mensajes de error en inglés. Un test por regla con un caso válido y uno inválido. No agregues reglas que no estén en el plan; si alguna te parece ambigua, dejala como TODO y avisame.
```

**Etapa 2**

```text
Implementá ArcaInvoice.BuildQrUrl(invoice) según la etapa 2 de docs/PLAN.md, en src/ArcaPdf/Qr. Antes de codear, confirmá los nombres y tipos exactos de los campos del JSON del QR de ARCA en una fuente confiable (pyafipws o docs de Afip SDK) y anotalos en docs/QR.md con el link. Los nombres del JSON quedan como los define ARCA aunque estén en español; las propiedades C# que los mapean, en inglés. Agregá un test de referencia con la URL que te paso: [pegá acá la URL del QR de una factura real].
```

**Etapa 3**

```text
Implementá el layout de la etapa 3 de docs/PLAN.md en src/ArcaPdf/Rendering con QuestPDF (LicenseType.Community) y QRCoder, siguiendo la checklist de datos obligatorios. Los textos impresos van en español. ArcaInvoice.Generate(invoice) tiene que validar primero y lanzar si hay errores. En el sample, generá output/invoice-a.pdf, invoice-b.pdf, invoice-c.pdf e invoice-long.pdf (60 ítems) con datos ficticios realistas. Layout sobrio en blanco y negro, A4.
```

**Etapa 4**

```text
Implementá la etapa 4 de docs/PLAN.md en src/ArcaPdf/Legends: la interfaz ILegend (AppliesTo y GetText) y una clase por leyenda (por ejemplo TransparenciaFiscalLegend, MonotributoRecipientLegend, ConsumidorFinalLegend), cada una con su RG en un comentario XML, registradas en una lista que el renderer recorre. El texto de cada leyenda, en español y tal como lo pide la norma. Tests de cuándo aplica y cuándo no. Regenerá los PDFs del sample y decime en cuáles aparece cada leyenda.
```

**Etapa 5**

```text
En samples/ArcaPdf.Sample agregá un modo "homologation" que use ElRoso.ARCA para emitir una factura B de prueba, mapee la respuesta a nuestro Invoice y genere el PDF. La ruta del certificado y el CUIT salen de variables de entorno o user-secrets, nunca del código. El mapeo va en el sample, no en la librería.
```

## Publicación y criterio de corte

Se publica en un solo día y se mide a las 4 semanas. Alcanza con cumplir una de las señales para seguir invirtiendo.

**Dónde publicar**

- r/dotnet y r/csharp: post en inglés, enfocado en "invoice PDF compliant with Argentina's tax authority".
- r/programacion y r/argentina: post en español con capturas.
- Comunidad de Afip SDK y grupos de devs argentinos: como complemento, no como competencia.
- Un issue o una discusión en el repo de ElRoso.ARCA ofreciendo el adaptador, si el autor está abierto.

**Señales a las 4 semanas**

| Señal | Umbral para seguir |
| --- | --- |
| Estrellas en GitHub | 20 o más |
| Descargas en NuGet | 200 o más |
| Issues o PRs de desconocidos | 1 o más |

Si se cumple alguna, los próximos pasos son notas de crédito y débito, plantillas con logo y el adaptador para ElRoso.ARCA. Si no se cumple ninguna, el repo queda como portfolio y se cierra el tema.

## Pendientes a confirmar

- [x] Nombres y tipos exactos de los campos del JSON del QR: confirmados con el [PDF de especificaciones de ARCA](https://www.afip.gob.ar/fe/qr/documentos/QRespecificaciones.pdf) y [pyqr.py de pyafipws](https://www.github.com/PyAr/pyafipws/blob/main/pyqr.py); ver [docs/QR.md](QR.md).
- [x] Que un RI le emite factura **A** (no B) a un monotributista, con la leyenda de la Ley 27.618: confirmado en el art. 15, inc. a) de la RG 1415, según el texto de la [RG 5003/2021](https://www.boletinoficial.gob.ar/detalleAviso/primera/245186/20210602) (art. 20).
- [ ] Si el bloque de Transparencia Fiscal aplica también a facturas A, o solo a B. Lo que dice la RG 5614: el "IVA Contenido" es el del receptor exento, no alcanzado o consumidor final, o sea la B; ver [docs/open-items.md](open-items.md).
- [ ] Desde qué monto la factura B a consumidor final exige identificar al cliente con DNI.
- [x] Texto exacto de cada leyenda, copiado de la norma y no de notas periodísticas: RG 5614/2024, RG 5003/2021 y RG 3561/2013; cada clase de `src/ArcaPdf/Legends` cita el inciso.

Vale la pena una consulta corta con un contador para las cuatro últimas antes de publicar.

Las dudas y decisiones que van surgiendo al implementar cada etapa se anotan en [docs/open-items.md](open-items.md).

## Fuentes

- [ARCA — Datos que deben contener los comprobantes](https://www.afip.gob.ar/fe/emision-autorizacion/datos-comprobantes.asp)
- [RG 4892/2020 — Código QR](https://www.boletinoficial.gob.ar/pdf/aviso/primera/239173/20230109)
- [RG 5614/2024 — Transparencia Fiscal](https://www.argentina.gob.ar/normativa/nacional/norma-407183/texto)
- [iProfesional — Claves del régimen de Transparencia Fiscal](https://www.iprofesional.com/impuestos/425337-iva-en-facturas-las-claves-del-regimen-que-entra-en-plena-vigencia-el-proximo-martes)
- [Consejo Salta — Discriminación de IVA a monotributistas](https://www.consejosalta.org.ar/wp-content/uploads/Facturacion.-IVA.-Discriminacion.pdf)
- [Contablix — Factura B](https://contablix.ar/blog/factura-b-argentina)
- [ElRoso.ARCA en NuGet](https://www.nuget.org/packages/ElRoso.ARCA)
- [arca-factura-pdf en PyPI](https://pypi.org/project/arca-factura-pdf/)
- [Licencia de QuestPDF](https://questpdf.com/license/)
