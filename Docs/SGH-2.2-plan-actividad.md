# Plan de ejecución — SGH 2.2 (vivo)

Ver handoff: [`Docs/actividades/SGH-2.2-handoff-prompt-agente.md`](actividades/SGH-2.2-handoff-prompt-agente.md).

## Objetivo

CRUD **Campamentos**, **Pabellones**, **Módulos**, **Habitaciones** (configuración), **TiposModulo**, **StandardHabitacion**.

## Hecho

| ID | Entregable |
|----|------------|
| — | Parcial habitación operación (`MidHabitaciones`, solapas habitaciones/baños/tipos cama) — **no** cubre 2.2 completo |

## Pendiente

| ID | Acción |
|----|--------|
| **2.2.0** | Inventario SP + `estructura-fisica-inventario.md` |
| **2.2.1–2.2.6** | Un Mid + pantalla escritorio por entidad (patrón 2.1) |
| **2.2.7** | Menú, deploy SQL, QA |

## Patrón UI (heredado SGH 2.1)

- Solapas: `registro-paquetes.js` + `_PlantillasEscritorio.cshtml`
- Filtros: `formulario-filtros-modulo` + `enlazarFiltrosModulo` async antes de abrir panel
- Selects: `llenarSelect` / `poblarSelect`; edición: fusión fila + `obtener`