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
| **2.2.4** | `MidModulos`, SQL `005_sp_modulo_admin.sql`, `/Configuracion/Modulos`, menú `017_menu_config_modulos.sql` |

## Cierre fase 1 (documentación)

Registro para gestor y QA: [`Docs/actividades/SGH-2.2-estructura-fisica-registro.md`](actividades/SGH-2.2-estructura-fisica-registro.md) (incluye **2.2.4 Módulos**; **2.2.5** excluida hasta as-is).

## Pendiente (épica completa)

| ID | Acción |
|----|--------|
| **2.2.5** | Habitaciones config — **excluida** hasta validar as-is (`DOC_MODULO_HABITACIONES.md`; operación cubierta por `MidHabitaciones`) |
| **2.2.7** | Deploy `011_deploy_sgh_2_2_estructura_fisica.sql` en todos los ambientes; QA escritorio integral |

**UAT negocio (maestros 2.1 + 2.2):** épica transversal [`SGH-2.7-validacion-funcional-maestros.md`](SGH-2.7-validacion-funcional-maestros.md) — no sustituye **2.2.7** (deploy).

## QA 2.2.1 (agente)

- `dotnet test` verde (incluye `MidCampamentosTests`, `ReglasCampamentoTests`).
- Tras ejecutar SP en HOTELDB: CRUD campamentos desde `/Configuracion/Campamentos` (listar, filtros mandante/nombre, alta/edición panel lateral, desactivar).

## QA 2.2.4 (agente)

- `dotnet test` verde (`MidModulosTests`, `ReglasModuloTests`, `MapeoEnlacesMenu` `/app/config/modulo`).
- Tras ejecutar SP `005` y menú `017`/`018` en HOTELDB: CRUD en `/Configuracion/Modulos` (filtros campamento/pabellón/tipo, cascada campamento→pabellón en formulario, desactivar con bloqueo si hay habitaciones activas).

## QA 2.2.3 y 2.2.6 (agente)

- `dotnet test` verde (`MidTiposModuloTests`, `MidStandardsHabitacionTests`, reglas, `MapeoEnlacesMenuTests`).
- Tras ejecutar SP `003` y `004` en HOTELDB: CRUD desde escritorio en solapas Tipos de módulo y Estándares de habitación (filtros mandante/campamento, `IsEditable`, desactivar).

## Patrón UI (heredado SGH 2.1)

- Solapas: `registro-paquetes.js` + `_PlantillasEscritorio.cshtml`
- Filtros: `formulario-filtros-modulo` + `enlazarFiltrosModulo` async antes de abrir panel
- Selects: `llenarSelect` / `poblarSelect`; edición: fusión fila + `obtener`