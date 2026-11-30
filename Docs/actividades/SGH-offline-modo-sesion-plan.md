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
| Complemento UI | Banner compacto opcional cuando hay pendientes o red forzada/caída (evolución del `banner-offline` actual). |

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
| OFF + sin red real | `false` | Mismo comportamiento; el switch puede mostrarse deshabilitado para “encender” hasta que `navigator.onLine` vuelva (opción A) o permitir ON y fallar sync hasta haya red (opción B — **recomendada**: permitir ON siempre; sync valida red). |

**Icono:** SVG tipo wifi / nube-off (reutilizar estilo `selector-tema-icono`).

**Tooltip** (atributo `title` + texto accesible en `aria-describedby` vía `idioma.js`):

> Sin conexión o modo desconectado: los cambios se guardan en esta sesión del navegador. Al sincronizar se envían al servidor. Si cierra el navegador o cierra sesión, **se pierden** los datos pendientes.

Variante corta para `aria-label`: «Conexión con el servidor».

### 3.2 Botón Sincronizar

- Visible en cromo (junto al switch) **o** en banner cuando `pendientes > 0`.
- Etiqueta: **Sincronizar** (i18n `offline.sincronizar`).
- Habilitado si: en línea efectiva **y** `pendientes > 0` **y** no hay sync en curso.
- Durante sync: estado ocupado, deshabilitar acciones que añadan a la cola (opcional fase 1).

### 3.3 Feedback al usuario

- Contador: «N pendiente(s)» junto al botón o badge en el switch.
- Avisos existentes `avisos-escritorio`: éxito parcial/total, error de conflicto, token antifalsificación expirado.
- Mutación encolada: mensaje tipo warning (como censo QR hoy), no error fatal.

### 3.4 Cierre de sesión

En el formulario `Salir` (`/Cuenta/Salir`): antes del submit o en página de salida, **`sessionStorage` limpia claves `sgh.offline.*`**. Documentar en tooltip.

---

## 4. Modelo técnico

### 4.1 “En línea efectiva”

```text
enLineaEfectiva = navigator.onLine && !forzarOffline
```

- `forzarOffline`: `sessionStorage` clave `sgh.offline.forzar` = `"1"` cuando el switch está OFF.
- Eventos: `window` `online` / `offline` actualizan UI; no disparan sync.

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

**Fase 1 — opciones encolables (propuesta):**

| Módulo | `opcion` | Notas |
|--------|----------|--------|
| Censo | `guardarqr` | Ya implementado; ajustar storage. |
| Censo | Otras mutaciones | Fase 2 según negocio. |
| Reserva / Solicitud / Habitación | `crear`, `editar`, `eliminar`, movimientos | Fase 2; requiere UX optimista o refresco post-sync. |

**Lecturas (`listar`, `obtener`)** en offline: fase 2 — cache de último listado en `sessionStorage` por módulo o mensaje «Sin conexión; no hay datos en caché».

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
| Estilos | `wwwroot/css/escritorio.css` — `.selector-red`, variante `--activo-verde` |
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
3. Switch ON y red disponible: POST normales; sin encolar salvo fallo de red transitorio (política: encolar en fallo de red incluso si switch ON — **recomendado**).
4. Con pendientes, **Sincronizar** envía en orden; al terminar, contador en cero y UI coherente (p. ej. Mis Censos QR).
5. Cerrar pestaña y abrir nueva sesión login: cola vacía.
6. **Salir**: cola vacía.
7. Tooltip y textos i18n coherentes con pérdida de datos al cerrar sesión/navegador.
8. No hay sync automática al reconectar sin pulsar **Sincronizar**.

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

---

## 9. Fases de entrega

| Fase | Entregable | Esfuerzo relativo |
|------|------------|-------------------|
 **F0** | Este documento + acuerdo de producto (lecturas offline, módulos encolables) | — |
 **F1** | sessionStorage, switch cromo, sync manual, censo QR alineado, sin auto-sync | Bajo-medio |
 **F2** | Lista de pendientes en UI (Mis Censos / panel), deduplicación censo | Medio |
 **F3** | Encolar mutaciones reserva/solicitud/habitación + cache lecturas | Alto |

---

## 10. Riesgos y mitigaciones

| Riesgo | Mitigación |
|--------|------------|
| Usuario pierde trabajo al cerrar pestaña | Tooltip visible; considerar confirmación al salir si `pendientes > 0` (fase 2). |
| Divergencia UI vs servidor tras encolar | Refrescar listados tras sync exitoso; evento `sgh-offline-sync-ok`. |
| `navigator.onLine` impreciso | Switch «forzar offline» + encolar en fallo `TypeError` de `fetch`. |
| Regresión censo legacy | Mantener tests manuales de `mis-censos-qr-vista` y evento `sgh-censo-qr-pendientes`. |

---

## 11. Preguntas abiertas para producto

1. ¿En switch ON pero red caída, encolar automáticamente o bloquear con error?
2. ¿Confirmación al cerrar pestaña con pendientes?
3. ¿Fase 2 incluye solo censo o también check-in/movimientos masivos?
4. ¿El banner ámbar se mantiene además del cromo o se reemplaza por controles en cabecera?

---

## 12. Referencias de código

- `SGH.Web/wwwroot/js/core/colaOffline.js`
- `SGH.Web/wwwroot/js/core/colaCensoQr.js`
- `SGH.Web/wwwroot/js/escritorio.js`
- `SGH.Web/Pages/Shared/_Layout.cshtml`
- `SGH.Web/Pages/Shared/_SelectorTema.cshtml` (patrón switch)
- `Docs/actividades/HostEast-plan-requisitos.md` (requisito 1, actualizar tras F1)
- `Docs/prompt-temas-e-idiomas.md` (accesibilidad `role="switch"`)