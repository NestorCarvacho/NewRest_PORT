# Plan de ejecución — SGH 2.2

Ver handoff: [`Docs/actividades/SGH-2.2-handoff-prompt-agente.md`](actividades/SGH-2.2-handoff-prompt-agente.md).

## Objetivo épica

CRUD **Campamentos**, **Pabellones**, **Módulos**, **Habitaciones** (configuración), **TiposModulo**, **StandardHabitacion**.

## Estado (2026-12-04)

| Ámbito | Estado |
|--------|--------|
| **Desarrollo (ticket entregable)** | **CERRADO** — registro [`Docs/actividades/SGH-2.2-estructura-fisica-registro.md`](actividades/SGH-2.2-estructura-fisica-registro.md) |
| **2.2.7 Deploy / QA ambientes** | **Externo** — operaciones; no bloquea cierre desarrollo |
| **2.2.5 Habitaciones config** | **Pendiente** — ticket futuro (as-is) |

## Hecho (integrado en `main`)

| ID | Entregable |
|----|------------|
| — | Parcial habitación operación (`MidHabitaciones`, solapas habitaciones/baños/tipos cama) — **no** sustituye 2.2.5 |
| **2.2.0** | `Docs/datos/estructura-fisica-inventario.md` |
| **2.2.1** | `MidCampamentos`, SQL `001_sp_campamento_admin.sql`, `/Configuracion/Campamentos`, menú `011_menu_config_campamentos.sql` |
| **2.2.2** | `MidPabellones`, SQL `002_sp_pabellon_admin.sql`, `/Configuracion/Pabellones`, menú `012_menu_config_pabellones.sql` |
| **2.2.3** | `MidTiposModulo`, SQL `003_sp_tipo_modulo_admin.sql`, `/Configuracion/TiposModulo`, menú `014_menu_config_tipos_modulo.sql` |
| **2.2.4** | `MidModulos`, SQL `005_sp_modulo_admin.sql`, `/Configuracion/Modulos`, menús `017` / `018` |
| **2.2.6** | `MidStandardsHabitacion`, SQL `004_sp_standard_habitacion_admin.sql`, `/Configuracion/StandardsHabitacion`, menú `015_menu_config_standards_habitacion.sql` |

Paquete escritorio: `estructura-fisica-paquete.js` (solapas campamentos, pabellones, módulos, tipos, estándares).

## Pendiente (otros tickets / responsables)

| ID | Acción | Responsable |
|----|--------|-------------|
| **2.2.5** | Habitaciones config — as-is `DOC_MODULO_HABITACIONES.md` | Desarrollo (futuro) |
| **2.2.7** | Ejecutar `011_deploy_sgh_2_2_estructura_fisica.sql` y QA escritorio en ambientes | **Externos / operaciones** |

## Cierre ticket (gestor)

Texto y checklist: [`Docs/actividades/SGH-2.2-estructura-fisica-registro.md`](actividades/SGH-2.2-estructura-fisica-registro.md) — sección *Texto estándar para registro de actividad*.

## QA de referencia

- **Automatizado:** `dotnet test` (264 tests; `Mid*Tests` estructura física, `MapeoEnlacesMenu`).
- **Funcional:** matriz en registro; módulos — SP `005`, menús `017`/`018`, `/Configuracion/Modulos` (filtros, cascada campamento→pabellón, desactivar con bloqueo por habitaciones activas).

## Patrón UI (heredado SGH 2.1)

- Solapas: `registro-paquetes.js` + `_PlantillasEscritorio.cshtml`
- Filtros: `formulario-filtros-modulo` + `enlazarFiltrosModulo` async antes de abrir panel
- Selects: `llenarSelect` / `poblarSelect`; edición: fusión fila + `obtener`