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

## Inventario de notificaciones (legacy API)

Leyenda **Canal**: `SMTP` = `MailService`; `COLA` = `Email_Create`.

| # | Área | Cuándo (disparador) | Por qué (negocio) | Cómo (método / plantilla) | TO | CC | Canal |
|---|------|---------------------|-------------------|---------------------------|----|----|-------|
| 1 | ESS | POST registro desviación | Avisar al informante | Cola; cuerpo HTML (plantilla ESS en controlador) | `EmailInformante` | — | COLA |
| 2 | ESS | POST mantención, estado **R** | Avisar responsable | Cola `EssMantencionEmail` | `EmailInformante` | — | COLA |
| 3 | ESS | POST envío email observación | Responder a contacto de observación | Cola; requiere `UserEmail` en comentario | `Observacion.Email` | — | COLA |
| 4 | ESS | POST registro sugerencia | Confirmar recepción al usuario | `SendEmailIngresoSugerencia` / `IngresoSugerenciaEmail.cshtml` | `UserEmail` | — | SMTP |
| 5 | Reservas | PUT reserva, cambio **P→A** | Pasajero con habitación asignada | `SendAsignacionReservaAsync` | Email pasajero | — | SMTP |
| 6 | Solicitud alojamiento | POST generar reservas desde solicitud | Contacto sabe que hay reservas | `SendGeneracionReservasSolicitudAlojamientoAsync` | `EmailContactoCampamento` | `CampamentoEmail`, **`newrest@acgp.cl`** | SMTP |
| 7 | Solicitud empresa | POST generar reservas | Igual para flujo empresa | `SendGeneracionReservasSolicitudEmpresaAsync` | Contacto solicitud | CC igual §6 | SMTP |
| 8 | Solicitud empresa | PUT rechazo estado **X** | Notificar rechazo | `SendRechazoSolicitudEmpresaAsync` | Contacto | CC igual §6 | SMTP |
| 9 | Instalaciones | POST reserva instalación | Usuario que reservó | `SendReservaInstalacionAsync` | `Usuario.Email` | — | SMTP |
| 10 | Público | POST confirmar reserva | Comprobante al pasajero | `SendReservaPublicaConfirmadaAsync` | `PasajeroEmail` | — | SMTP |
| 11 | Público | POST autoregistro pasajero | Avisar recepción nuevo preregistro | `SendNuevoPasajeroPreregistradoAsync` | `GetConfiguracionCampamentoAsync().Email` | — | SMTP |
| 12 | Público | Lookup / flujo sin habitación | Recepción debe asignar | `SendSolicitudSinHabitacionRecepcionAsync` | Email campamento config | — | SMTP |
| 13 | Público | Empresa inactiva en flujo | Recepción interviene | `SendPasajeroEmpresaInactivaRecepcionAsync` | Email campamento config | — | SMTP |
| 14 | Público | Pasajero sin perfil pasajero | Recepción valida perfil | `SendPasajeroSinPerfilRecepcionAsync` | Email campamento config | — | SMTP |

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