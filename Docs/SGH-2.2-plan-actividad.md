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
| **2.2.2** | `MidPabellones`, SQL `002_sp_pabellon_admin.sql`, `/Configuracion/Pabellones`, `pabellones-admin.js`, menú `012_menu_config_pabellones.sql` |
| **2.2.3** | `MidTiposModulo`, SQL `003_sp_tipo_modulo_admin.sql`, `/Configuracion/TiposModulo`, menú `014_menu_config_tipos_modulo.sql` |
| **2.2.6** | `MidStandardsHabitacion`, SQL `004_sp_standard_habitacion_admin.sql`, `/Configuracion/StandardsHabitacion`, menú `015_menu_config_standards_habitacion.sql` |

## Cierre fase 1 (documentación)

Registro para gestor y QA: [`Docs/actividades/SGH-2.2-estructura-fisica-registro.md`](actividades/SGH-2.2-estructura-fisica-registro.md) (Campamentos, Pabellones, TiposModulo, StandardHabitacion + deploy SQL; pruebas registradas).

## Pendiente (épica completa)

| ID | Acción |
|----|--------|
| **2.2.4–2.2.5** | Módulos, Habitaciones config |
| **2.2.7** | Deploy `011_deploy_sgh_2_2_estructura_fisica.sql` en todos los ambientes; QA escritorio cuando existan 2.2.4–2.2.5 |

## QA 2.2.1 (agente)

- `dotnet test` verde (incluye `MidCampamentosTests`, `ReglasCampamentoTests`).
- Tras ejecutar SP en HOTELDB: CRUD campamentos desde `/Configuracion/Campamentos` (listar, filtros mandante/nombre, alta/edición panel lateral, desactivar).

## QA 2.2.3 y 2.2.6 (agente)

- `dotnet test` verde (`MidTiposModuloTests`, `MidStandardsHabitacionTests`, reglas, `MapeoEnlacesMenuTests`).
- Tras ejecutar SP `003` y `004` en HOTELDB: CRUD desde escritorio en solapas Tipos de módulo y Estándares de habitación (filtros mandante/campamento, `IsEditable`, desactivar).

## Patrón UI (heredado SGH 2.1)

- Solapas: `registro-paquetes.js` + `_PlantillasEscritorio.cshtml`
- Filtros: `formulario-filtros-modulo` + `enlazarFiltrosModulo` async antes de abrir panel
- Selects: `llenarSelect` / `poblarSelect`; edición: fusión fila + `obtener`