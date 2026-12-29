# Prompt de desarrollo — Observaciones QA (2026-12-10)

Usá este documento como **instrucción única** para agentes o desarrolladores que implementen el feedback de QA en **NewRest_PORT**. La lista fuente está en [`observaciones-qa-2026-12-10.md`](observaciones-qa-2026-12-10.md).

---

## Rol

Sos desarrollador de **Gestión Hotelera (SGH / NewRest_PORT)**. Debés cerrar cada ítem de QA respetando el **flujo MVC + Mid** (página → POST con `opcion` → `Mid*` → repositorio / procedimientos SQL Server `Hoteldb`), reglas en `SGH.Domain` (`Reglas*`) y el contrato JSON `{ "registros": ... }`.

**Rama de trabajo:** `fix/observaciones-qa-2026-12-10`.

---

## Fuentes de verdad

| Fuente | Repositorio / ruta | Uso |
|--------|-------------------|-----|
| **Legacy (as-is en producción histórica)** | [NestorCarvacho/SGH_OLD_RESPALDO](https://github.com/NestorCarvacho/SGH_OLD_RESPALDO) | Comportamiento y documentación **as-is** (`Docs/as-is/`, React + API .NET 2.1). **No** copiar stack; solo paridad funcional y mensajes. |
| **Actual (TO-BE en construcción)** | [NestorCarvacho/NewRest_PORT](https://github.com/NestorCarvacho/NewRest_PORT) | Implementación Razor Pages + Mid + `he_sp_*` / procedimientos legado reutilizados. |
| Arquitectura Mid | `.github/flujo-mvc-mid.mdc`, `.github/copilot-instructions.md` | Canon técnico del repo actual. |
| As-is documentado (legacy) | `SGH_OLD_RESPALDO/Docs/as-is/INFORME_AS_IS_CONSOLIDADO.md`, `DOC_MODULO_*.md` | Reglas de negocio a conservar. |

### Arquitectura: legacy vs actual

| Aspecto | Legacy (`SGH_OLD_RESPALDO`) | Actual (`NewRest_PORT`) |
|---------|----------------------------|-------------------------|
| Frontend | React + Redux (`WEB/hotel-web-app/`) | Razor + módulos JS (`SGH.Web/wwwroot/js/modulos/`) |
| API | REST `api/*` (`API/sgh-hotel-api_net2.1/`) | POST único por pantalla `Mid/Mid*.cs` |
| Sesión / campamento | Redux `state.campamento.activeCampamentos` | Cookie + claims (`CompletarSesion`, `LectorSesion`) |
| Reservas — listado | `reservas.js`: selección masiva, anular masivo, reversar | `reserva.js` + `movimientos-reserva.js`: masivo check-in/out/finalizar; anular parcial |
| Reservas — por habitación | `GET /api/reservas/habitacion/{id}` | Aún sin equivalente Mid documentado en UI |
| Habitaciones | API + pantallas React | `MidHabitaciones`, `habitacion.js`, `HAB_GuardaHabitacion` |
| Login campamento | Flujo SPA (múltiples campamentos en store) | `Pages/Cuenta/Login.cshtml`: `<select>` sin buscador |

---

## Contexto de negocio — turnos

- El **sistema de turnos** planifica reservas que cubren el tiempo de estadía (solicitud y reserva).
- Etiqueta esperada: **`{patrón} - {día|noche}`** (ej. `10x10 - día`, `10x10 - turno noche`).
- Con switch **“por turno” = sí**, los días de ocupación/bloqueo de habitación se **fraccionan** según el patrón (ej. `4x3`, `10x10`). Validar contra disponibilidad al alargar estadía.

---

## Instrucciones de implementación

1. **Antes de codificar** un ítem, contrastá legacy (`SGH_OLD_RESPALDO`) y actual (tabla siguiente). Si el as-is legacy contradice el pedido de QA, **gana QA** y registrá el cambio en commit/PR.
2. **Un commit lógico por ítem o grupo** (ej. `fix(habitacion): H3 activar habitación inactiva`).
3. **No** dupliques reglas en JavaScript: validación de negocio en `Reglas*` + Mid.
4. Mutaciones con `id`: comprobar campamento de sesión.
5. Procedimientos: respetar nombres y parámetros existentes; cambios en `SGH.Infrastructure/**/Persistence/`.
6. Textos nuevos: `wwwroot/js/core/idioma.js` si la pantalla ya internacionaliza.
7. Al cerrar un ítem, marcá el checklist en este archivo (o en el PR) y dejá pasos de prueba manual.

---

## Checklist comparativo — Legacy vs actual vs QA

Leyenda **Estado actual:** ✅ paridad o QA cumplido · ⚠️ parcial · ❌ pendiente / regresión · 🔍 verificar en QA

| ID | Requerimiento QA (TO-BE) | Legacy / as-is (`SGH_OLD_RESPALDO`) | Actual (`NewRest_PORT`) | Gap / acción |
|----|--------------------------|-------------------------------------|-------------------------|--------------|
| **L1** | Perfil **gestión TI** puede cambiar campamento sin cerrar sesión | Usuarios multi-campamento en SPA; perfiles en formularios usuario (`gestionTI` en DTOs/forms). Cambio de campamento vía estado Redux del campamento activo. | Sesión fijada al login (`CompletarSesion`, `AsignacionPerfilId`). No hay UI de cambio de campamento post-login. | ❌ Implementar flujo solo para perfil autorizado; actualizar claims y menú. |
| **L2** | Combobox **con buscador** en login (campamento/perfil) | Selector en flujo SPA (no equivalente directo en login monolítico documentado). | `Login.cshtml`: `<select class="login-select">` sin `selector-buscable`. | ❌ Aplicar `formularios.js` / patrón `selector-buscable` en login. |
| **T1** | Etiqueta turno `tipo - día/noche` | Listas/catálogo turnos en solicitud/reserva legacy (tabla tipo turno). | Catálogo en `solicitud.js` / `reserva.js` (`turnos` del Mid). | ⚠️ Formatear descripción en Mid, SP o JS. |
| **T2** | Fraccionar días de reserva si “por turno” activo | Lógica en solicitud/reserva legacy + BD (revisar SP y `DOC_MODULO_*` solicitud). | `conSistemaTurno`, `turnoId` en solicitud; reserva con turno en alta. Fraccionamiento de bloqueos no verificado end-to-end. | ❌ Alinear dominio, SP disponibilidad/bloqueo y UI. |
| **S1** | Asterisco en obligatorios; fecha solicitud **default hoy** | Formularios React con validación de solicitud. | `solicitud.js`: `required` en algunos campos; fecha solicitud en alta **vacía** (no default hoy); asteriscos no uniformes. | ❌ UI + default `fechaActual()` + `Reglas*` solicitud si aplica. |
| **R1** | Historial por habitación en filtros reserva | `GET /api/reservas/habitacion/{id}` — `ReservasControllers.ObtieneReservasPorHabitacion`. | Filtro habitación en `_Listado.cshtml` listado general; sin vista “historial completo” dedicada. | ❌ Nueva opción Mid/consulta + UI (filtros existentes). |
| **R2** | Botón **Anular reserva** individual y **masivo**, color **rojo** | `reservas.js`: `openDeleteModal` / `cancelReserva`; **masivo** `openOperacionMasivaModal('anular')`. | `movimientos-reserva.js`: anular individual sin movimiento (`opcion: anular`). **Sin** anular masivo en `reserva.js`. Estilo no rojo dedicado. | ❌ Masivo + clase CSS roja; reutilizar `he_sp_reserva_anular`. |
| **R3** | Renombrar “Anular” → **Revertir check-in / Revertir check-out** (según caso) | `actionRevierte` + `revierteEstadoReserva` (ícono historial). | `reversar` con texto **“Anular”** en `movimientos-reserva.js`. | ❌ Solo textos/confirmaciones (Mid `reversar` ya existe). |
| **R4** | **Anular reserva finalizada** permitido | `CancelReserva` / reglas API (revisar estados permitidos en repositorio legacy). | `ReglasReserva.ValidarAnular` rechaza estado **finalizada** (`F`). | ❌ Ajustar regla + SP si QA confirma; hoy ❌ vs QA. |
| **R5** | En editar reserva, **fecha reserva** solo lectura | Edición en `reservaEdit.js` (validar campos bloqueados en legacy). | `reserva.js` campo `fechaReserva` editable en edición. | ❌ `soloLectura` en edición y no enviar cambio. |
| **R6** | Mostrar **habitación utilizada** al editar / en tabla | Columna `camaPathName` / habitación en grid `reservas.js`. | Columna `habitacion` en listado; revisar visibilidad en modal edición. | ⚠️ Asegurar columna/celda en tabla y formulario edición. |
| **R7** | Cambiar **persona** y **habitación** en reserva | `UpdateReserva` legacy. | `reserva.js` permite `habitacionId` y pasajero según estado. | ⚠️ Verificar reglas Mid + disponibilidad (ligado a R8). |
| **R8** | Al **alargar** fecha salida, validar habitación | Validaciones en `UpdateReservaAsync` / SP legacy. | `ReglasReserva.ValidarAlta` fechas; validación disponibilidad al extender puede faltar. | ❌ Dominio + consulta disponibilidad al extender checkout. |
| **H1** | **Fix** duplicidad al crear habitación | `HAB_GuardaHabitacion` vía API única. | `habitacion.js` + Mid `crear` — QA reporta doble insert. | 🔍 Reproducir doble submit/evento; corregir JS o idempotencia Mid. |
| **H2** | Estado inicial habitación **disponible** | Alta habitación legacy. | SP `HAB_GuardaHabitacion` / defaults `IsActive`, estado habitación. | 🔍 Verificar valor estado al crear vs QA. |
| **H3** | **Activar** habitación inactivada | Reactivación en módulo habitaciones legacy. | `inactivar` en Mid; **sin** `activar` habitación (sí `activarbano`, `activartipocama`). | ❌ Simetría con baños: opción Mid + SP + botón fila. |
| **H4** | Columna **Activo/Inactivo** en tabla | Listado legacy con estado. | `habitacion.js` mapea `estado`; encabezados en `encabezados-tabla-modulo.json` (mezcla Por turnos/Exclusivo). | ⚠️ Columna explícita activo/inactivo según QA. |
| **H5** | Quitar **minutos** higienización; ocultar reservable, uso turno, exclusivo | Formulario habitación legacy con flags visibles. | `_ModuloHabitacionBanos.cshtml` + checkboxes visibles. | ❌ Ocultar campos; defaults seguros al guardar. |
| **H6** | Acciones fila: **hover** a la derecha, no quedar pegadas | UX grid legacy con íconos por celda. | Botones acciones en tabla habitaciones. | ❌ CSS/JS una fila activa + hover. |
| **C1** | **Aplicar filtro** censo disabled sin módulo **y** piso | Filtros censo legacy. | `Pages/Censo/_Listado.cshtml` + `filtros-modulo.js`; validar botón aplicar. | ❌ Habilitar solo con ambos seleccionados. |
| **C2** | Validar camas **on change** ≤ disponibles | Validación en captura censo legacy. | `censo-camas-logica.js`, `censo-camas-selector.js`. | ⚠️ Confirmar onChange bloquea exceso. |
| **C3** | Input **naranja** si ocupado ≠ check-in | Indicador visual legacy. | Sin estilo documentado en módulo censo actual. | ❌ CSS condicional en fila/input. |
| **C4** | Excluir habitaciones **bloqueadas** del censo | Filtro en búsqueda censo / SP legacy. | `MidCenso` → `he_sp_censo_buscar`. | ❌ Filtro en SP o Mid según regla bloqueo. |

---

## Checklist de ejecución (marcar al implementar)

Copiá esta lista en el PR y tachá ítems al cerrarlos.

### Sesión y login
- [x] **L1** Cambio de campamento perfil gestión TI en sesión
- [x] **L2** Buscador en selector campamento/perfil login

### Turnos
- [x] **T1** Etiquetas turno `patrón - día/noche`
- [ ] **T2** Fraccionamiento por turno en reserva/solicitud + bloqueos — ver guía local [`T2-turnos-bbdd-local.md`](T2-turnos-bbdd-local.md)

### Solicitud
- [x] **S1** Asteriscos obligatorios + fecha solicitud default hoy

### Reservas
- [x] **R1** Historial por habitación en filtros
- [x] **R2** Anular individual y masivo (botón rojo)
- [x] **R3** Textos Revertir check-in / check-out
- [x] **R4** Anular reserva finalizada
- [x] **R5** Fecha reserva solo lectura en edición
- [x] **R6** Habitación utilizada visible en tabla/edición
- [x] **R7** Cambio persona y habitación
- [x] **R8** Validación habitación al alargar salida (dominio; disponibilidad SP pendiente con T2)

### Habitaciones
- [x] **H1** Fix duplicidad creación
- [x] **H2** Estado disponible al crear (defaults SP/`HabitacionLegadoDefaults`)
- [x] **H3** Activar habitación inactiva
- [x] **H4** Columna activo/inactivo
- [x] **H5** Ocultar campos formulario (higienización minutos, flags)
- [x] **H6** Hover acciones fila

### Censo
- [x] **C1** Aplicar filtro requiere módulo y piso
- [x] **C2** Validación camas on change
- [x] **C3** Naranja si ocupado ≠ check-in
- [x] **C4** Excluir habitaciones bloqueadas

---

## Mapa de archivos — actual (punto de partida)

| Módulo | Archivos clave |
|--------|----------------|
| Login | `SGH.Web/Pages/Cuenta/Login.cshtml`, `Login.cshtml.cs`, `SGH.Application/Cuenta/UseCases/CompletarSesion.cs` |
| Solicitud | `SGH.Web/wwwroot/js/modulos/solicitud.js`, `MidSolicitudes.cs` |
| Reserva | `reserva.js`, `movimientos-reserva.js`, `MidReservas.cs`, `ReglasReserva.cs`, `OperacionesReserva.cs` |
| Habitación | `habitacion.js`, `MidHabitaciones.cs`, `Pages/Habitacion/_ModuloHabitacionBanos.cshtml`, `Habitacion/Persistence/001_sp_habitacion.sql` (+ incrementales) |
| Censo | `censo.js`, `censo-camas-*.js`, `Pages/Censo/_Listado.cshtml`, `MidCenso.cs` |
| Selectores buscables | `SGH.Web/wwwroot/js/core/formularios.js` (`selector-buscable`) |

## Mapa de archivos — legacy (referencia)

| Módulo | Archivos clave |
|--------|----------------|
| Reservas UI | `WEB/.../gestion/reserva/reservas.js`, `reservaEdit.js` |
| Reservas API | `API/.../Controllers/ReservaControllers.cs`, `Repository/ReservaRepository.cs` |
| As-is | `Docs/as-is/DOC_MODULO_RESERVAS.md`, `INFORME_AS_IS_CONSOLIDADO.md` |

---

## Orden sugerido

1. Fixes críticos: **H1**, **H3**, **L1**
2. UX rápida: **L2**, **S1**, **R3**, **H5**, **H6**
3. Reservas: **R2**, **R4**, **R5**, **R6**, **R7**, **R8**
4. Turnos: **T1**, **T2**
5. Censo: **C1**–**C4**
6. **R1** historial habitación (puede requerir nuevo SP)

---

## Definición de hecho (por ítem)

- [ ] Comportamiento alineado a fila QA y, cuando aplique, paridad con legacy salvo excepción documentada.
- [ ] Prueba manual o automatizada descrita en el PR.
- [ ] Sin regresión en POST Mid de la pantalla.
- [ ] Mensajes desde `Reglas*` o SP legado, no strings huérfanos en JS.

---

## Prompt corto para agente (copiar/pegar)

```text
Implementá las observaciones QA en NewRest_PORT siguiendo .github/prompts/PROMPT-OBSERVACIONES-QA-2026-12-10.md y observaciones-qa-2026-12-10.md.

Legacy as-is: https://github.com/NestorCarvacho/SGH_OLD_RESPALDO (solo referencia funcional y Docs/as-is).
Actual: rama fix/observaciones-qa-2026-12-10, arquitectura MVC+Mid (.github/flujo-mvc-mid.mdc).

Por cada ítem: leé la tabla Legacy vs Actual, implementá, marcá el checklist y dejá pasos de prueba.
Prioridad: H1, H3, L1, L2, S1, R2–R4, R3 textos, luego T2 y censo.
```