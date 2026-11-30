# Plan — Modo offline con cola en sesión y sincronización manual

Documento de diseño para revisión antes de implementación. Objetivo: permitir trabajo **sin conexión real** (o con conexión desactivada a propósito) **solo con sesión autenticada**, encolar mutaciones en el navegador y subirlas **solo** cuando el usuario pulse **Sincronizar**. Los datos pendientes **no sobreviven** al cierre del navegador ni al cierre de sesión.

---

## 1. Objetivo y principios

| Principio | Decisión |
|-----------|----------|
| Alcance de login | El interruptor de red, la cola y **Sincronizar** solo en `_Layout.cshtml` con `User.Identity.IsAuthenticated`. Login y layouts mínimos sin cola. |
| Cuándo sincronizar | **Solo manual** con botón explícito. No replicar al evento `online` ni al reconectar (salvo que producto revierta esto). |
| Dónde persistir | **`sessionStorage`**, no `localStorage`. Tooltip honesto: cerrar pestaña/navegador o **Salir** pierde pendientes. |
| Patrón servidor | Sin opción Mid `sincronizar` masiva: cada ítem de cola es un POST Mid existente (`opcion`, cuerpo). |
| UI principal | Interruptor en el **cromo** (junto a idioma/tema), verde = en línea efectiva; apagado = **forzar desconexión**. Icono de red + tooltip + badge/contador si hay pendientes. |
| Complemento UI | **Banner ámbar se mantiene además del cromo** (contador + **Sincronizar**); en móvil refuerza lo que no cabe en la barra superior. |
| Pérdida de red con switch ON | **Mismo procedimiento que offline**: encolar el cambio; pasar a modo offline operativo con **popup** que informa al usuario (diseño usable en pantallas pequeñas). |
| Cerrar pestaña | Si hay pendientes sin sincronizar, **avisar** al usuario (`beforeunload` + mensaje claro en i18n). |

---

## 2. Estado actual en el repo

| Pieza | Ubicación | Comportamiento hoy |
|-------|-----------|---------------------|
| Cola y sync | `SGH.Web/wwwroot/js/core/colaOffline.js` | `localStorage` (`sgh.offline.cola`, `sgh.censos.pendientes`); sync al `online`; botón en banner si hay pendientes y `navigator.onLine`. |
| Censo QR | `colaCensoQr.js`, `censo-qr.js`, `censo-qr-flujo.js` | Encola `guardarqr` si falla el POST. |
| Escritorio | `escritorio.js` | `instalarColaOffline(api.enviar)`; listeners `online` duplicados. |
| Estilos | `escritorio.css` `.banner-offline` | Banner sticky ámbar. |
| Docs previas | `HostEast-plan-requisitos.md` §1, `censo-qr-hosteast-flujo-legacy.md` | Fase 1 censo; cola durable en `localStorage`. |

**Brechas respecto al requisito nuevo:**

1. Persistencia **entre sesiones** (`localStorage`) contradice el mensaje de pérdida al cerrar navegador/sesión.
2. Sincronización **automática** al `online`.
3. Sin interruptor en cabecera ni “modo forzado sin red”.
4. Solo censo QR encola de forma sistemática; el resto de módulos fallan con error de red.

---

## 3. Experiencia de usuario

### 3.1 Interruptor de red (cromo)

Ubicación: `Pages/Shared/_Layout.cshtml`, en `navbar-app`, después de `_SelectorTema` y antes del bloque `usuario`, **solo autenticado**.

Partial sugerido: `_SelectorRed.cshtml` + módulo `wwwroot/js/core/redSesion.js`.

```
┌─────────────────────────────────────────────────────────────┐
│ ☰  Marca   Buscar…   [Idioma] [Tema]  [🌐 ON ●verde]  User │
└─────────────────────────────────────────────────────────────┘
```

| Estado visual | `aria-checked` | Significado |
|---------------|----------------|-------------|
| ON, track/icono **verde** | `true` | En línea **efectiva**: `navigator.onLine === true` y el usuario **no** forzó offline. |
| OFF, neutro/gris | `false` | **Forzar desconexión**: aunque haya red, la app se comporta como offline (encolar mutaciones, no listar vía red salvo lecturas cacheadas si existen). |
| ON pero sin red real | (intención ON) | Operación **offline**: encolar y popup; cromo sin verde hasta haya señal. El usuario no está obligado a bajar el switch. |
| OFF + sin red real | `false` | Igual que forzar OFF; coherente con la fila anterior. |

**Icono:** SVG tipo wifi / nube-off (reutilizar estilo `selector-tema-icono`).

**Tooltip** (atributo `title` + texto accesible en `aria-describedby` vía `idioma.js`):

> Sin conexión o modo desconectado: los cambios se guardan en esta sesión del navegador. Al sincronizar se envían al servidor. Si cierra el navegador o cierra sesión, **se pierden** los datos pendientes.

Variante corta para `aria-label`: «Conexión con el servidor».

### 3.2 Botón Sincronizar

- Visible en **cromo y en banner** cuando `pendientes > 0` (ambos controles activos; en móvil el banner evita depender solo de iconos en la barra).
- Etiqueta: **Sincronizar** (i18n `offline.sincronizar`).
- Habilitado si: hay red real **y** no hay modo forzado offline **y** `pendientes > 0` **y** no hay sync en curso. Si el usuario pulsa sincronizar sin red: **popup** (mismo patrón que pérdida de red) y no se envía la cola.
- Durante sync: estado ocupado; opcional bloquear nuevas mutaciones hasta terminar.

### 3.3 Pérdida de red y transición a offline (switch ON)

Aplica en campamentos móviles con señal intermitente:

1. **Al guardar/cambiar** con switch ON pero sin red (`navigator.onLine === false`, evento `offline`, o fallo de red en `fetch` tras reintentos): encolar la operación (no bloquear con error seco).
2. **Popup modal** (no solo toast en escritorio): título + texto breve, p. ej. «Sin conexión. Los cambios se guardan en esta sesión; sincronice cuando tenga señal.» Botón **Entendido**. Estilos compactos (`max-width`, padding) y z-index por encima del panel lateral; reutilizar velo si existe.
3. Actualizar **cromo** (sin verde / badge offline) y **banner** ámbar en el mismo ciclo que `actualizarBannerOffline`.
4. No sincronizar automáticamente al volver `online`; solo actualizar UI (switch puede volver a verde cuando `navigator.onLine` y el usuario no forzó OFF).

Limitar frecuencia del popup (p. ej. una vez por transición «en línea → offline» o cooldown 30 s) para no molestar en bordes de cobertura.

### 3.4 Feedback al usuario

- Contador: «N pendiente(s)» en cromo (badge) y en banner.
- Avisos `avisos-escritorio`: éxito parcial/total, error de conflicto, token antifalsificación expirado.
- Mutación encolada: warning en avisos + popup en la primera transición a offline de la secuencia.

### 3.5 Cerrar pestaña o navegador

Si `pendientes > 0`, registrar `beforeunload` con mensaje estándar del navegador (i18n donde el motor lo permita) advirtiendo **datos sin sincronizar que se perderán**. Complementar tooltip y banner; no sustituye la confirmación al cerrar.

### 3.6 Cierre de sesión (**Salir**)

Antes de enviar el formulario: si hay pendientes, **confirmación** explícita (dialog) además del aviso de pestaña. Tras confirmar salida, limpiar `sessionStorage` (`sgh.offline.*`).

---

## 4. Modelo técnico

### 4.1 “En línea efectiva”

```text
enLineaEfectiva = navigator.onLine && !forzarOffline
```

- `forzarOffline`: `sessionStorage` clave `sgh.offline.forzar` = `"1"` cuando el switch está OFF.
- Eventos: `window` `online` / `offline` actualizan UI y pueden disparar el **popup** al pasar a offline; **no** disparan sync.
- Si switch ON pero `navigator.onLine === false`: `enLineaEfectiva === false` → mismas reglas de encolado que forzar OFF.

### 4.2 Formato de cola (sessionStorage)

Clave única propuesta: `sgh.offline.cola` (migrar lectura/escritura desde `localStorage`).

```json
{
  "id": "1732982400123-a1b2",
  "url": "/Censo/Mid/MidCenso.cs",
  "cuerpo": { "opcion": "guardarqr", "habitacionId": "12", "...": "..." },
  "meta": {
    "modulo": "censo",
    "etiqueta": "Censo QR habitación 101",
    "creadoEn": "2026-11-30T14:00:00.000Z"
  }
}
```

Unificar `sgh.censos.pendientes` en la misma cola (deprecar segunda clave en fase de refactor).

Orden de replay: **FIFO** por `creadoEn`. En conflicto (404 registro, validación de dominio): detener cola, dejar ítem fallido, mostrar mensaje Mid (`registros.mensaje`).

### 4.3 Capa de transporte

Refactor en `wwwroot/js/core/api.js` + nuevo `estadoRed.js` / extensión de `colaOffline.js`:

```text
enviar(url, cuerpo)
  si !enLineaEfectiva OR esMutacionEncolable(opcion)
    y fallo de red / forzado offline
      → encolar + rechazar con Error tipificado OFFLINE_ENCOLADO
  si no → fetch actual (reintentos solo si en línea efectiva)
```

**Fase 1 — infraestructura + censo QR** (primera entrega de código):

| Alcance | Notas |
|---------|--------|
| `guardarqr` | Ya encola; migrar a `sessionStorage` y capa común. |

**Fase 2 — todas las mutaciones del escritorio** (decisión producto: *todos los movimientos que se realicen*):

| Área | Ejemplos `opcion` / flujos |
|------|---------------------------|
| Censo | Resto de mutaciones Mid además de QR |
| Reserva | `crear`, `editar`, `eliminar`, anular, finalizar, **check-in**, **movimientosmasivo**, etc. |
| Solicitud, habitación, camas | altas/ediciones/bajas según catálogo `Opciones` de cada Mid |
| Otros módulos con POST mutante | Misma regla vía `api.enviar` centralizado |

Criterio técnico: cualquier POST del escritorio cuya `opcion` no sea solo lectura pasa por la política de encolado. Tras sync: refrescar listado del módulo afectado (`sgh-offline-sync-ok`).

**Lecturas (`listar`, `obtener`)** en offline: fase 3 — caché del último listado en `sessionStorage` por módulo o mensaje «Sin conexión; no hay datos en caché».

### 4.4 Idempotencia y duplicados

- Censo QR: valorar clave natural `(habitacionId, fecha, turno)` para **reemplazar** pendiente duplicado en cola en lugar de apilar.
- Re-sync manual del mismo ítem sin quitar de cola: no debe duplicar en servidor si el SP ya persistió — depender de reglas Mid/SP; prueba manual obligatoria.

### 4.5 Antiforgery y sesión 4 h

Cola vive en la misma pestaña; el token en `#antifalsificacion` debe seguir válido al sincronizar. Si el POST devuelve rechazo 400 sin cuerpo: aviso «Actualice la página e intente sincronizar de nuevo» (comportamiento actual de `api.js`).

---

## 5. Arquitectura de archivos (implementación)

| Acción | Archivo |
|--------|---------|
| Nuevo partial | `Pages/Shared/_SelectorRed.cshtml` |
| Nuevo JS | `wwwroot/js/core/estadoRed.js` — switch, `forzarOffline`, `enLineaEfectiva`, eventos |
| Refactor | `wwwroot/js/core/colaOffline.js` — sessionStorage, sync solo exportada, UI cromo |
| Ajuste | `wwwroot/js/escritorio.js` — quitar `online` → auto-sync; inicializar `estadoRed` |
| Ajuste | `wwwroot/js/core/colaCensoQr.js` — misma clave sessionStorage |
| Nuevo / ajuste | `wwwroot/js/core/avisoOffline.js` — popup transición, cooldown, `beforeunload`, confirm en **Salir** |
| Estilos | `wwwroot/css/escritorio.css` — `.selector-red`, `.modal-offline`, banner responsive móvil |
| i18n | `wwwroot/js/core/idioma.js` — claves `offline.*` |
| Doc layout | `Docs/prompt-proyecto/layout-escritorio.md` — mencionar `_SelectorRed` |
| Logout | `Pages/Cuenta/Salir` o script en layout: limpiar cola |

No se requieren cambios en Mid/Repositorio/SP para fase 1 (replay de POSTs existentes).

---

## 6. Flujo (diagrama)

```mermaid
sequenceDiagram
    participant U as Usuario
    participant UI as Cromo + módulo
    participant R as estadoRed
    participant C as colaOffline
    participant API as api.enviar
    participant Mid as Mid POST

  U->>UI: Guardar (censo, etc.)
  UI->>R: enLineaEfectiva?
  alt Offline real o forzado
    R-->>UI: false
    UI->>C: encolar(url, cuerpo)
    C-->>UI: OK local + aviso
  else En línea
    UI->>API: POST
    API->>Mid: fetch
    Mid-->>API: registros
    API-->>UI: éxito / error
  end

  U->>UI: Sincronizar
  UI->>R: enLineaEfectiva?
  R-->>UI: true
  loop FIFO cola
    UI->>API: POST ítem
    API->>Mid: fetch
    Mid-->>API: OK
    API->>C: quitar ítem
  end
```

---

## 7. Criterios de aceptación

1. Usuario autenticado ve interruptor de red en cromo; invitado no.
2. Switch OFF fuerza comportamiento offline aunque DevTools Network esté «Online».
3. Switch ON sin red al guardar o al sincronizar: encolar (si aplica) o abortar sync; **popup** informativo; UI pasa a estado offline operativo.
4. Switch ON con red: POST normales; si falla la red tras reintentos, encolar y popup.
5. Con pendientes, **Sincronizar** (cromo o banner) envía en orden; al terminar, contador en cero y UI coherente.
6. **Banner ámbar** visible junto con controles del cromo cuando hay offline/pendientes.
7. Cerrar pestaña con pendientes: aviso del navegador; **Salir** con pendientes: diálogo de confirmación; tras salir, cola vacía.
8. Reabrir pestaña / nueva sesión: cola vacía (`sessionStorage`).
9. Tooltip y textos i18n coherentes con pérdida de datos al cerrar sesión/navegador.
10. No hay sync automática al reconectar sin pulsar **Sincronizar**.
11. Layout usable en viewport móvil (cromo + banner + popup legibles).

---

## 8. Plan de pruebas

| # | Escenario | Pasos |
|---|-----------|--------|
| T1 | Forzar offline | Login → switch OFF → guardar censo QR → ver pendiente + sin POST en Network. |
| T2 | Sync manual | switch ON → **Sincronizar** → POST `guardarqr` → éxito, cola vacía. |
| T3 | Red caída | DevTools Offline → guardar → encola; Online sin sync → sigue pendiente; sync manual → sube. |
| T4 | Pérdida sesión | Encolar → cerrar pestaña → re-login → cola vacía. |
| T5 | Logout | Encolar → Salir → re-login → cola vacía. |
| T6 | Token | Cola con sesión larga; si falla antiforgery, mensaje claro. |
| T7 | Popup móvil | Emular iPhone width → perder red → guardar → modal visible; banner + cromo. |
| T8 | beforeunload | Pendientes > 0 → cerrar pestaña → aviso del navegador. |
| T9 | Sync sin red | Pendientes > 0, sin red → **Sincronizar** → popup, cola intacta. |
| T10 | Movimiento masivo | Fase 2: check-in masivo offline → encola → sync manual sube. |

---

## 9. Fases de entrega

| Fase | Entregable | Esfuerzo relativo |
|------|------------|-------------------|
| **F0** | Documento + decisiones producto (§11 cerrado) | — |
| **F1** | `sessionStorage`; switch cromo (verde/rojo); banner ámbar + botón; sync manual; popup transición; censo QR; sin auto-sync | Bajo-medio |
| **F2** | **Todas las mutaciones** del escritorio vía `api.enviar`; beforeunload y confirm **Salir**; lista/dedup pendientes donde aplique | Alto |
| **F3** | Caché de lecturas offline por módulo | Medio-alto |

---

## 10. Riesgos y mitigaciones

| Riesgo | Mitigación |
|--------|------------|
| Usuario pierde trabajo al cerrar pestaña | Tooltip + `beforeunload` + confirmación en **Salir** si `pendientes > 0`. |
| Popup repetitivo en cobertura débil | Cooldown / una vez por transición en línea→offline. |
| Cromo saturado en móvil | Banner ámbar con contador y **Sincronizar**; iconos compactos en cromo. |
| Divergencia UI vs servidor tras encolar | Refrescar listados tras sync exitoso; evento `sgh-offline-sync-ok`. |
| `navigator.onLine` impreciso | Switch «forzar offline» + encolar en fallo `TypeError` de `fetch`. |
| Regresión censo legacy | Mantener tests manuales de `mis-censos-qr-vista` y evento `sgh-censo-qr-pendientes`. |

---

## 11. Decisiones de producto (cerradas)

| # | Pregunta | Decisión |
|---|----------|----------|
| 1 | Switch ON pero red caída al sincronizar o al cambiar | **Encolar** (mismo procedimiento que offline). Pasar a offline operativo con **popup** que informa al cambio. Priorizar UX en **resoluciones móviles** (uso sin señal en campo). |
| 2 | Confirmación al cerrar pestaña con pendientes | **Sí**: avisar que hay pendientes sin sincronizar (`beforeunload`); complementar con confirmación al **Salir**. |
| 3 | Alcance encolado fase 2 | **Todos los movimientos** que el usuario realice en el escritorio (incluye check-in, movimientos masivos y demás POST mutantes por Mid). |
| 4 | Banner vs cromo | **Sí, mantener el banner ámbar además del cromo** (ambos con contador / sincronizar según espacio). |

---

## 12. Referencias de código

- `SGH.Web/wwwroot/js/core/colaOffline.js`
- `SGH.Web/wwwroot/js/core/colaCensoQr.js`
- `SGH.Web/wwwroot/js/escritorio.js`
- `SGH.Web/Pages/Shared/_Layout.cshtml`
- `SGH.Web/Pages/Shared/_SelectorTema.cshtml` (patrón switch)
- `Docs/actividades/HostEast-plan-requisitos.md` (requisito 1, actualizar tras F1)
- `Docs/prompt-temas-e-idiomas.md` (accesibilidad `role="switch"`)