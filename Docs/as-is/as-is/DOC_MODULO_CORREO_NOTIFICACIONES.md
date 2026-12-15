# Módulo transversal: correo y notificaciones (legacy API + migración SGH 2.x)

## Alcance y fuentes

Este documento inventaría **todas las notificaciones por correo** identificadas en el stack legacy **API .NET (`NestorCarvacho/SGH_OLD_RESPALDO`)** y contrasta qué está **ya migrado** en **NewRest_PORT** (`SGH.Web` monolito MVC + Mid).

- **No incluye** el proceso que **despacha** los registros de la cola `dbo.Email_Create` (no aparece en el repositorio de respaldo; suele ser un job/SQL Agent u otro servicio en el servidor).
- **No replica** contraseñas ni direcciones productivas del `appsettings.json` de ejemplo del repo (solo estructura de configuración).
- Fecha de revisión de código: diciembre 2025.

Documentos relacionados:

- Flujo solicitud (campo contacto): [`solicitud-alojamiento-flujo-legacy.md`](../solicitud-alojamiento-flujo-legacy.md)
- Correo en NewRest: [`Docs/prompt-proyecto/servicios-transversales.md`](../../prompt-proyecto/servicios-transversales.md), [`configuracion-secretos.md`](../../prompt-proyecto/configuracion-secretos.md)
- Email del maestro campamento en BD: `SGH.Infrastructure/EstructuraFisica/Persistence/001_sp_campamento_admin.sql` (`Campamentos.Email`)

---

## Arquitectura: dos canales de envío (legacy)

```mermaid
flowchart LR
  subgraph api [API legacy]
    C[Controladores]
    MS[MailService SMTP]
    ER[EmailRepository]
  end
  C -->|HTML Razor + Send*| MS
  C -->|Email entity| ER
  ER -->|EXEC dbo.Email_Create| DB[(HOTELDB cola Email)]
  MS -->|System.Net.Mail| SMTP[(SMTP Office365 u otro)]
  DB -.->|proceso externo no en repo| SMTP
```

| Canal | Clase / SP | Cuándo se usa | Remitente SMTP real |
|-------|------------|---------------|---------------------|
| **SMTP directo** | `MailService` | Reservas, solicitudes, ESS sugerencia, reservas públicas, instalaciones | `MailSettings:MailFromAddress` (credencial SMTP) |
| **Cola en BD** | `EmailRepository.EmailCreateAsync` → `dbo.Email_Create` | ESS desviación, ESS mantención (estado R), respuesta observación ESS | Lo define el **consumidor** de la cola; el API solo guarda `DisplayFrom` (nombre visible) |

### Interruptor global

- `MailSettings:Enabled` (modelo `MailSettings`, default `true`). Si es `false`, `MailService` **no** abre SMTP: registra warning y retorna (la operación HTTP puede seguir siendo exitosa).

### Plantillas legacy

Directorio configurado en `MailSettings:TemplatesDirectory` (en servidor; fallback `Templates` junto al binario). RazorLight compila archivos `.cshtml` bajo `API/sgh-hotel-api_net2.1/Services/Templates/`.

---

## Casillas y direcciones: de dónde salen

### 1. Configuración fija (servidor / appsettings)

| Concepto | Clave / ubicación | Rol |
|----------|-------------------|-----|
| **Cuenta SMTP (remitente técnico)** | `MailSettings:MailFromAddress` + `MailPassword` | Autenticación SMTP; aparece en `From` de todos los correos SMTP directos |
| **Servidor SMTP** | `MailSettings:Host`, `Port` | Ejemplo en repo: `outlook.office365.com`, `587`, SSL |
| **Ruta plantillas** | `MailSettings:TemplatesDirectory` | Debe existir en el servidor API legacy |
| **Logo en correos públicos** | `PublicAssets:BaseUrl` + `/images/email/logo-sgh-mail.png` | Si falta `BaseUrl`, fallback código: `https://hotel-movil.iteralab.cl` |
| **Copia corporativa solicitudes** | Hardcode en código | **`newrest@acgp.cl`** en CC cuando `SendEmailSolicitudes` recibe `emailCampamento` no vacío |
| **NewRest (migrado)** | Sección `CorreoSolicitudes` | `Habilitado`, `Host`, `Puerto`, `Ssl`, `Remitente`, `Usuario`, `Contrasena` — ver `secrets.example.json` |

**Cómo rescatar valores productivos (legacy API):**

1. En el servidor donde corre `HotelApiServer`, abrir `appsettings.json`, `appsettings.Production.json` o variables de entorno equivalentes (`MailSettings__MailFromAddress`, etc.).
2. Copiar **Host**, **Port**, **MailFromAddress** y **TemplatesDirectory** a un gestor de secretos (no al repo).
3. Confirmar si existe `MailSettings:Enabled` en producción (si no está, queda `true` por defecto del modelo).
4. Verificar en Office 365 / proveedor que la cuenta `MailFromAddress` tenga permiso de envío SMTP autenticado.

**Cómo rescatar valores productivos (NewRest):**

1. `SGH.Web/secrets.json` o User Secrets / variables `CorreoSolicitudes__*`.
2. Misma cuenta SMTP que legacy **solo si** operaciones lo definen; hoy NewRest usa sección independiente `CorreoSolicitudes`, no `MailSettings`.

### 2. Nombre visible del remitente (display name), no la casilla

| Contexto | Display name en `From` |
|----------|-------------------------|
| Correo genérico (`SendEmail`) | `Recepción Hotelera SGH` |
| Solicitudes alojamiento / empresa, rechazo, ESS sugerencia | `Recepción Campamento {nombreCampamento}.` |
| Cola `Email_Create` | Campo **`DisplayFrom`** (ej. `Notificación {sistema}`, `Respuesta Comentario {campamento}`) — el SMTP del job debe mapearlo |

La casilla real del envío SMTP sigue siendo **`MailFromAddress`** salvo que el consumidor de cola use otra configuración.

### 3. Direcciones dinámicas (datos de negocio / BD)

| Origen | Campo / DTO | Uso típico |
|--------|-------------|------------|
| **Maestro campamento** | `Campamentos.Email` | Recepción del campamento; en flujo público: `PublicCampamentoConfiguracionDto.Email` vía `GetConfiguracionCampamentoAsync` |
| **Solicitud de alojamiento** | `EmailContactoCampamento` (obligatorio al guardar solicitud) | **TO** en notificaciones de reservas generadas / rechazo / aceptación empresa; en legacy también CC interno campamento + `newrest@acgp.cl` |
| **Solicitud (referencia)** | `CampamentoEmail` | Email del campamento asociado a la solicitud (informativo en plantillas; en legacy puede usarse como `emailCampamento` en CC) |
| **Pasajero** | `Pasajero.Email` | Asignación de reserva (estado P→A), confirmación reserva pública |
| **Usuario interno** | `Usuario.Email` | Reserva de instalación |
| **ESS comentario** | `ESSComentario.UserEmail` | Sugerencia ESS → **TO** |
| **ESS / informante** | `EmailInformante` | Desviación y mantención → **TO** en cola |
| **ESS observación** | `Observacion.Email` (elegido en UI) | Respuesta observación → **TO** en cola |
| **Cualquier destinatario** | `Email.To`, `Email.CC` en entidad cola | Strings pasados a `Email_Create` |

**Consulta útil en HOTELDB (rescatar casillas por campamento):**

```sql
SELECT Id, Nombre, Email, IsActive
FROM dbo.Campamentos
WHERE IsActive = 1
ORDER BY Nombre;
```

---

## Perfiles SMTP (configuración a documentar en informe)

Completar la columna **Valor productivo** en el servidor / secretos; no commitear contraseñas en git.

| Perfil | Aplicación | Parámetros (clave de configuración) | Ejemplo en repo (solo referencia) | Quién ejecuta el envío |
|--------|------------|--------------------------------------|-------------------------------------|-------------------------|
| **SMTP-Legacy** | API `HotelApiServer` | `MailSettings:Enabled`, `Host`, `Port`, `MailFromAddress`, `MailPassword`, `TemplatesDirectory`; opcional env `MailSettings__*` | `outlook.office365.com`, `587`, `MailFromAddress` placeholder | `MailService` (`System.Net.Mail`, SSL) en el mismo proceso API |
| **SMTP-NewRest** | `SGH.Web` | `CorreoSolicitudes:Habilitado`, `Host`, `Puerto`, `Ssl`, `Remitente`, `Usuario`, `Contrasena`; env `CorreoSolicitudes__Contrasena` | Ver `secrets.example.json` | `IEnviadorCorreo` / `EnviadorCorreoSmtp` |
| **SMTP-ColaESS** | Fuera del repo de respaldo | Definir en el **job/servicio** que lee la cola tras `Email_Create` (Host, cuenta, relay) | *Rescatar de infraestructura* | Proceso batch / SQL Agent / integración ESS (no está en `SGH_OLD_RESPALDO`) |

Otros ajustes legacy relacionados: `PublicAssets:BaseUrl` (logo en HTML público); interruptor `MailSettings:Enabled=false` → no hay SMTP pero la API puede seguir respondiendo OK.

---

## Tabla de configuración por uso (legacy + NewRest)

Columnas pensadas para **informe operativo**: uso de negocio, módulo, destinatario, emisor, momento del disparo, perfil SMTP y **qué hace la base de datos** (solo lectura, escritura en cola, o ambos).

**Leyenda SMTP:** `SMTP-Legacy` | `SMTP-NewRest` | `BD-COLA` (solo encola; el SMTP real es `SMTP-ColaESS`).

**Leyenda uso BD:** *Lectura* = consulta datos para armar el correo; *Escritura cola* = `EXEC dbo.Email_Create`; *Escritura negocio* = guarda transacción que dispara el mail (sin tabla Email).

| # | Uso (informe) | Módulo / componente | Cuándo se usa | Destinatario | Emisor (nombre visible / cuenta SMTP) | SMTP (perfil) | Uso en BD |
|---|---------------|---------------------|---------------|--------------|----------------------------------------|---------------|-----------|
| 1 | Notificar desviación ESS al informante | ESS — `RegistroDesviacionController` | Al crear registro de desviación (POST API) | **TO:** `EmailInformante` | **Visible:** `DisplayFrom` (ej. notificación ESS). **Cuenta real:** la del job `SMTP-ColaESS` | **BD-COLA** | *Escritura cola:* `Email_Create` con HTML en `@Body`. *Lectura:* datos de desviación / informante en SP del flujo ESS |
| 2 | Notificar mantención ESS en estado R | ESS — `MantencionesController` | Al registrar mantención con estado **R** | **TO:** `EmailInformante` | Igual fila 1 | **BD-COLA** | *Escritura cola:* `Email_Create`. Plantilla `EssMantencionEmail.cshtml` (HTML en cola) |
| 3 | Responder observación ESS por correo | ESS — `ESSObservacionController` | POST dedicado a envío de email de observación | **TO:** `Observacion.Email` (elegido en pantalla) | **Visible:** `DisplayFrom` tipo “Respuesta comentario {campamento}”. **Cuenta:** job cola | **BD-COLA** | *Escritura cola:* `Email_Create`. *Lectura:* observación, comentario (exige `UserEmail` en contexto) |
| 4 | Acuse de sugerencia ESS al usuario | ESS — `ESSComentariosController` | Al registrar sugerencia | **TO:** `ESSComentario.UserEmail` | **Visible:** `Recepción Campamento {CampamentoNombre}.` **Cuenta:** `MailSettings:MailFromAddress` | **SMTP-Legacy** | *Lectura:* comentario/campamento. Sin `Email_Create` |
| 5 | Avisar pasajero: reserva asignada (habitación) | Reservas — `ReservasControllers` | PUT reserva cuando estado pasa **P → A** | **TO:** email del pasajero | **Visible:** `Recepción Hotelera SGH`. **Cuenta:** `MailFromAddress` | **SMTP-Legacy** | *Lectura:* reserva, pasajero, ubicación. Sin cola |
| 6 | Informar contacto: reservas generadas desde solicitud alojamiento | Gestión solicitud — `SolicitudesAlojamientoControllers` | Tras POST generar reservas por `solicitud/{id}` | **TO:** `EmailContactoCampamento`. **CC:** `CampamentoEmail` (si viene), **`newrest@acgp.cl`** | **Visible:** `Recepción Campamento {nombre}.` **Cuenta:** `MailFromAddress` | **SMTP-Legacy** | *Lectura:* solicitud (`EmailContactoCampamento`, `CampamentoEmail`), pasajeros/reservas generadas |
| 7 | Informar contacto: solicitud empresa aceptada con reservas | Solicitud empresa — mismos controladores de reserva/solicitud | POST generar reservas `solicitud/empresa/{id}` | **TO/CC:** igual fila 6 | Igual fila 6 | **SMTP-Legacy** | *Lectura:* solicitud empresa + pasajeros |
| 8 | Informar contacto: solicitud empresa rechazada | Solicitud empresa — `SolicitudesAlojamientoControllers` (empresa) | PUT solicitud empresa, estado **X** | **TO/CC:** igual fila 6 | Igual fila 6 | **SMTP-Legacy** | *Lectura:* solicitud, observación de rechazo |
| 9 | Confirmar reserva de instalación al usuario interno | Instalaciones — `ReservaInstalacionControllers` | POST alta reserva instalación | **TO:** `Usuario.Email` (quien reservó) | **Visible:** `Recepción Hotelera SGH`. **Cuenta:** `MailFromAddress` | **SMTP-Legacy** | *Lectura:* reserva instalación, usuario |
| 10 | Comprobante de reserva al pasajero (portal público) | Público — `PublicReservasController` | POST confirmar reserva exitosa | **TO:** `PasajeroEmail` (contexto reserva) | **Visible:** `Recepción Hotelera SGH`. **Cuenta:** `MailFromAddress` | **SMTP-Legacy** | *Lectura:* `GetReservaEmailContextAsync` (SP/repositorio público), datos habitación/campamento |
| 11 | Avisar recepción: nuevo pasajero preregistrado (público) | Público — `PublicReservasController` | POST autoregistro pasajero | **TO:** `PublicCampamentoConfiguracionDto.Email` | **Visible:** `Recepción Hotelera SGH`. **Cuenta:** `MailFromAddress` | **SMTP-Legacy** | *Lectura:* `GetConfiguracionCampamentoAsync` → típicamente `Campamentos.Email`; *Escritura negocio:* alta pasajero preregistro |
| 12 | Escalar a recepción: solicitud pública sin habitación | Público — `PublicReservasController` | Flujo público sin camas disponibles (notificación recepción) | **TO:** email configuración campamento | Igual fila 11 | **SMTP-Legacy** | *Lectura:* contexto solicitud sin habitación; *Escritura:* `MarkSolicitudSinHabitacionNotificationSentAsync` (marca notificación enviada) |
| 13 | Escalar a recepción: pasajero con empresa inactiva | Público — `PublicReservasController` | Lookup / completar datos, empresa no habilitada | **TO:** email campamento config | Igual fila 11 | **SMTP-Legacy** | *Lectura:* pasajero, empresa, campamento |
| 14 | Escalar a recepción: pasajero sin perfil pasajero | Público — `PublicReservasController` | Lookup público detecta perfil inválido | **TO:** email campamento config | Igual fila 11 | **SMTP-Legacy** | *Lectura:* pasajero, campamento |
| 15 | Informar contacto: reservas generadas (migración SGH 2.x) | NewRest — Solicitud / `NotificadorSolicitudCorreo` | Después de confirmar generación de reservas en pantalla Mid (reintento manual posible) | **TO:** `EmailContactoCampamento` solamente (**sin** CC legacy) | **Visible:** definido por SMTP (remitente). **Cuenta:** `CorreoSolicitudes:Remitente` + credencial | **SMTP-NewRest** | *Lectura:* detalle solicitud (`EmailContactoCampamento`, `CampamentoEmail` solo informativo en plantilla), pasajeros vía capa solicitud/reserva; sin `Email_Create` |

### Campos de BD recurrentes (referencia rápida)

| Campo / objeto | Tabla u origen | Notificaciones que lo usan |
|----------------|----------------|----------------------------|
| `Campamentos.Email` | `dbo.Campamentos` | 11–14 (público), CC/informativo en 6–8 (`CampamentoEmail`) |
| `EmailContactoCampamento` | Solicitud alojamiento (SP guardado solicitud, ej. `@Email` en NewRest `ComandoSolicitudAlojamiento`) | 6–8, 15 |
| `Pasajero.Email` / `PasajeroEmail` | Pasajero / contexto reserva | 5, 10 |
| `Usuario.Email` | Usuario | 9 |
| `EmailInformante` | Payload ESS desviación / mantención | 1, 2 |
| `Observacion.Email` | Observación ESS | 3 |
| `Email.To`, `Email.CC`, `Email.Body`, `DisplayFrom`, `Sistema`, `RefId` | Parámetros `Email_Create` | 1–3 |

### Plantillas / métodos (detalle técnico)

| # | Método legacy / NewRest | Plantilla |
|---|-------------------------|-----------|
| 1 | Cola + HTML en controlador | `EssRegistraDesviacionEmail.cshtml` (render previo a cola) |
| 2 | Cola | `EssMantencionEmail.cshtml` |
| 3 | Cola | `EssObservacionEmail.cshtml` |
| 4 | `SendEmailIngresoSugerencia` | `IngresoSugerenciaEmail.cshtml` |
| 5 | `SendAsignacionReservaAsync` | `AsignacionReservaEmail.cshtml` |
| 6 | `SendGeneracionReservasSolicitudAlojamientoAsync` | `GeneracionReservasSolicitudAlojamientoEmail.cshtml` |
| 7 | `SendGeneracionReservasSolicitudEmpresaAsync` | `GeneracionReservasSolicitudEmpresaEmail.cshtml` |
| 8 | `SendRechazoSolicitudEmpresaAsync` | `RechazoSolicitudEmpresaEmail.cshtml` |
| 9 | `SendReservaInstalacionAsync` | `ReservaInstalacionEmail.cshtml` |
| 10 | `SendReservaPublicaConfirmadaAsync` | `ReservaPublicaConfirmadaEmail.cshtml` |
| 11 | `SendNuevoPasajeroPreregistradoAsync` | `NuevoPasajeroPreregistroEmail.cshtml` |
| 12 | `SendSolicitudSinHabitacionRecepcionAsync` | `SolicitudSinHabitacionRecepcionEmail.cshtml` |
| 13 | `SendPasajeroEmpresaInactivaRecepcionAsync` | `PasajeroEmpresaInactivaRecepcionEmail.cshtml` |
| 14 | `SendPasajeroSinPerfilRecepcionAsync` | `PasajeroSinPerfilRecepcionEmail.cshtml` |
| 15 | `INotificadorSolicitud.EnviarReservasGeneradasAsync` | `Pages/Correo/ReservasGeneradas.cshtml` |

### Controladores legacy que inyectan `IMailService`

`ESSComentariosController`, `ReservasControllers`, `SolicitudesAlojamientoControllers`, `ReservaInstalacionControllers`, `PublicReservasController`.

### Cola `dbo.Email_Create`

Parámetros enviados desde `EmailRepository` (entidad `Entities.Models.Email`):

`@To`, `@CC`, `@Asunto`, `@TipoBody`, `@Body`, `@UsuarioCreacionId`, `@Sistema`, `@RefId`, `@DisplayFrom`.

El despacho SMTP posterior **no está** en `SGH_OLD_RESPALDO`. Para migración hay que localizar en infraestructura: job SQL, servicio Windows o integración ESS que lee la tabla de correos pendientes.

---

## Comportamiento detallado: solicitudes y CC

Método `MailService.SendEmailSolicitudes`:

1. **TO** = contacto de la solicitud (`emailTo` → típicamente `EmailContactoCampamento`).
2. Si `emailCampamento` no está vacío:
   - **CC** += ese correo (suele ser recepción / `CampamentoEmail`).
   - **CC** += **`newrest@acgp.cl`** (fijo, sin configuración).
3. **From** display: `Recepción Campamento {nombreCampamento}.`
4. Cuerpo multipart/alternative (texto plano + HTML).

**Por qué el CC corporativo:** copia operativa centralizada (ACGP/NewRest) en aceptación/rechazo/generación de reservas por solicitud, además de la recepción del campamento.

**NewRest hoy:** `NotificadorSolicitudCorreo` envía solo a `EmailContactoCampamento`, **sin** CC a campamento ni `newrest@acgp.cl` (brecha de paridad documentada).

---

## Flujo público: cuándo se usa el email del campamento

1. `PublicReservasController` obtiene `PublicCampamentoConfiguracionDto` con `GetConfiguracionCampamentoAsync(campamentoId)`.
2. El DTO expone `Email`, `AllowAutoRegistro`, etc. (`PublicReservasDtos.cs`).
3. Ese `Email` es **TO** para: preregistro, sin habitación, empresa inactiva, sin perfil pasajero.
4. Si `Email` viene vacío, `MailService` registra warning y **no envía** (el flujo HTTP puede continuar).

El valor debe mantenerse en **`Campamentos.Email`** (administración de campamentos / SP público equivalente en HOTELDB).

---

## Migración NewRest_PORT (estado actual)

| Notificación legacy | En NewRest |
|---------------------|------------|
| Reservas generadas desde solicitud (filas 6–7 parcial) | **Sí** — `INotificadorSolicitud` / `NotificadorSolicitudCorreo`, plantilla `Pages/Correo/ReservasGeneradas.cshtml`, SMTP `CorreoSolicitudes` |
| CC campamento + `newrest@acgp.cl` | **No** |
| Rechazo / aceptación empresa, asignación reserva, ESS, público, instalaciones, cola ESS | **No** (pendiente módulos / servicio transversal) |
| Cola `Email_Create` | **No** en monolito actual |

Referencia implementación:

- `SGH.Web/Solicitud/NotificadorSolicitudCorreo.cs`
- `SGH.Application/Configuracion/OpcionesCorreoSolicitudes.cs`
- Tests SMTP locales: `SGH.Tests/Solicitud/NotificadorSolicitudTests.cs`

---

## Checklist operativo para “rescatar” correo en un entorno

1. **SMTP API legacy:** exportar sección `MailSettings` y `PublicAssets:BaseUrl` del servidor API.
2. **SMTP NewRest:** exportar `CorreoSolicitudes` desde secrets del host `SGH.Web`.
3. **BD:** exportar listado `Campamentos.Email` y validar solicitudes con `EmailContactoCampamento` poblado.
4. **Cola ESS:** identificar job que procesa `Email_Create` y su propio `MailFrom` / relay.
5. **Prueba controlada:** en QA, `MailSettings:Enabled=true` y un solo flujo (p. ej. sugerencia ESS o reserva test) con destinatario interno.
6. **Plantillas:** sincronizar carpeta `Templates` del servidor con repo `Services/Templates` si hubo cambios manuales en producción.

---

## ¿Está completo el inventario en el repo?

Para el **código C# del API** en `SGH_OLD_RESPALDO`, el conjunto de **14 notificaciones** anteriores cubre todas las llamadas a `IMailService` y `EmailCreateAsync` encontradas en controladores.

**Exclusiones conocidas:**

- Despachador de cola `Email_Create`.
- Posibles scripts SQL, SSIS o integraciones fuera del repositorio.
- Envíos desde **WEB React** u otros servicios que no llamen a este API.
- Correos de **reportes PDF** (plantillas `*Pdf.cshtml` en Templates) no son correo SMTP en el listado anterior.

Si se agrega un nuevo `Send*` en `MailService` o un `EmailCreateAsync`, actualizar esta tabla.