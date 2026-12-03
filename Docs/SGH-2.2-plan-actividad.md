# Plan de ejecución — SGH 2.2 (vivo)

Ver handoff: [`Docs/actividades/SGH-2.2-handoff-prompt-agente.md`](actividades/SGH-2.2-handoff-prompt-agente.md).

## Objetivo

CRUD **Campamentos**, **Pabellones**, **Módulos**, **Habitaciones** (configuración), **TiposModulo**, **StandardHabitacion**.

## Hecho

| ID | Entregable |
|----|------------|
| — | Parcial habitación operación (`MidHabitaciones`, solapas habitaciones/baños/tipos cama) — **no** cubre 2.2 completo |
| **2.2.0** | `Docs/datos/estructura-fisica-inventario.md` |
| **2.2.1** | `MidCampamentos`, SQL `001_sp_campamento_admin.sql`, `/Configuracion/Campamentos`, `estructura-fisica-paquete.js`, menú `011_menu_config_campamentos.sql` |

## Pendiente

| ID | Acción |
|----|--------|
| **2.2.2–2.2.6** | Pabellones, TiposModulo, Módulos, Habitaciones config, StandardHabitacion |
| **2.2.7** | Deploy SQL consolidado HOTELDB, QA escritorio completo |

## QA 2.2.1 (agente)

- `dotnet test` verde (incluye `MidCampamentosTests`, `ReglasCampamentoTests`).
- Tras ejecutar SP en HOTELDB: CRUD campamentos desde `/Configuracion/Campamentos` (listar, filtros mandante/nombre, alta/edición panel lateral, desactivar).

## Patrón UI (heredado SGH 2.1)

- Solapas: `registro-paquetes.js` + `_PlantillasEscritorio.cshtml`
- Filtros: `formulario-filtros-modulo` + `enlazarFiltrosModulo` async antes de abrir panel
- Selects: `llenarSelect` / `poblarSelect`; edición: fusión fila + `obtener`