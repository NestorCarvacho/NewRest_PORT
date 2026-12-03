# Handoff / Prompt — SGH 2.2.3 + 2.2.6 · TiposModulo y StandardHabitacion

Copia el bloque **«Prompt para el agente»** al lanzar un Cloud Agent o chat nuevo. Continúa **SGH 2.2** después de Campamentos/Pabellones (2.2.1–2.2.2). Misma UI que **SGH 2.1** (solapas escritorio, panel lateral, filtros async).

**Rama sugerida:** `cursor/sgh-2-2-estructura-fisica-cff4` (o `cursor/sgh-2-2-tipos-standard-cff4` desde `main` ya integrado).

**Plan vivo:** [`Docs/SGH-2.2-plan-actividad.md`](../SGH-2.2-plan-actividad.md) · **Inventario:** [`Docs/datos/estructura-fisica-inventario.md`](../datos/estructura-fisica-inventario.md) · **Handoff épica completa:** [`SGH-2.2-handoff-prompt-agente.md`](SGH-2.2-handoff-prompt-agente.md).

---

## Prompt para el agente

Eres un agente en el repositorio **NestorCarvacho/NewRest_PORT**. Implementa las sub-épicas **2.2.3 TiposModulo** y **2.2.6 StandardHabitacion** dentro de **SGH 2.2 · Estructura física**, siguiendo **MVC + Mid** (canon en `Docs/prompt-proyecto/flujo-mvc-mid.md` y regla `.cursor/rules/flujo-mvc-mid.mdc`).

### Contexto de negocio

- **TiposModulo** (`dbo.TiposModulo`): catálogo por **empresa mandante**; clasifica **pabellones y módulos** (`TipoModuloId` en `Pabellones`). Campos clave: `Nombre`, `IsEditable`, `IsActive`, auditoría.
- **Standard habitación** (`dbo.StandardsHabitacion`): estándar por **mandante** (y filtros as-is por **campamento** en listados legado). Campos clave: `EmpresaMandanteId`, `Nombre`, `IsEditable`, `IsActive`, auditoría. Relaciona habitaciones e ítems de inventario en el legado; en 2.2.6 solo **CRUD de configuración del estándar**, no flujos QR/validación (`VST_*`) ni informes (`INF_*`).
- Jerarquía física: Campamento → Pabellón → Módulo → Habitación (`StandardHabitacionId` en habitación).
- As-is: `Docs/as-is/as-is/DOC_MODULO_TIPOS_MODULO.md`, `DOC_MODULO_ESTANDARES_VALIDACION_HABITACION.md` (usar solo la parte **config estándar**).
- **Alcance sesión:** `EmpresaMandanteId`, `CampamentoId`, `MineraId` vienen del servidor (`LectorSesion` / `AlcanceMid`). El JSON **no** define alcance. Mutaciones: registro debe pertenecer al **mandante/minera** de la sesión (`ReglasAlcance` / mensajes de dominio).
- **HOTELDB:** no hay `Guarda*` legado en inventario para estas entidades → crear `he_sp_tipo_modulo_admin_*` y `he_sp_standard_habitacion_admin_*`. Scripts con `GO` en línea sola.

### Lo que ya existe en NewRest (no duplicar; extender)

| Área | Estado | Notas |
|------|--------|--------|
| **2.2.1 Campamentos** | `MidCampamentos`, `001_sp_campamento_admin.sql`, `/Configuracion/Campamentos`, `campamentos-admin.js` | Menú `011` + `013` MenusPerfil |
| **2.2.2 Pabellones** | `MidPabellones`, `002_sp_pabellon_admin.sql`, `/Configuracion/Pabellones`, `pabellones-admin.js` | Combo tipos: `he_sp_pabellon_admin_catalogo_tipos_modulo` — **reutilizar contrato** o delegar al Mid TiposModulo cuando exista |
| **Paquete escritorio** | `estructura-fisica-paquete.js`, `registro-paquetes.js` → paquete `estructurafisica` | Añadir solapas `tiposmodulo` y `standardshabitacion` (o nombres acordados con `MenuClaves`) |
| **Habitaciones operación** | `MidHabitaciones`, solapas habitaciones/baños/tipos cama | **No** sustituir ni romper |
| **Menú** | `MapeoEnlacesMenu`, `MenuRespaldoEstatico` | Tras SQL: **siempre** `Menus` + **`MenusPerfil`** (patrón `012`/`013`; no solo insert en `Menus`) |
| **UI referencia** | `departamentos-admin.js`, `campamentos-admin.js`, `pabellones-admin.js` | Panel lateral; **sin columna Id** en grillas maestros |

### Patrón UI obligatorio (igual SGH 2.1 / 2.2)

1. **Escritorio / solapas:** registrar en `registro-paquetes.js`, plantilla en `_PlantillasEscritorio.cshtml`, página `@page` + `_Listado*.cshtml` + `escritorio.js`.
2. **Panel lateral:** `abrirPanel` + `formulario.js`; sin `<dialog>` legacy.
3. **Filtros:** `formulario-filtros-modulo`; `enlazarFiltrosModulo` con `Promise.all` antes de abrir panel; `"Todas"` como texto vacío en selects.
4. **Edición:** `obtener` + fila grilla (`fusionarDetalle`); `inicializarSelectores` antes de `abrirPanel`.
5. **POST Mid:** `{ "opcion", "id", ... }` → `{ "registros": ... }`.

### Entregables por sub-épica

| ID | Entidad | Entregable mínimo |
|----|---------|-------------------|
| **2.2.3** | TiposModulo | `MidTiposModulo`, `ReglasTipoModulo`, `003_sp_tipo_modulo_admin.sql`, `/Configuracion/TiposModulo` (o ruta alineada a menú), `tipos-modulo-admin.js`, menú `/app/config/tipomodulo` → `MapeoEnlacesMenu`, `MenusPerfil`, tests Mid/Reglas |
| **2.2.6** | StandardHabitacion | `MidStandardsHabitacion` (o nombre corto acordado), `ReglasStandardHabitacion`, `004_sp_standard_habitacion_admin.sql`, página escritorio, `standards-habitacion-admin.js`, menú `/app/config/standardhabitacion`, tests; listar con filtro **mandante sesión** + **campamento** (como as-is GET estándares) |

**Orden sugerido:** implementar **2.2.3 primero** (desbloquea datos reales en combos de Pabellones). Luego **2.2.6**. Actualizar `estructura-fisica-inventario.md` y `SGH-2.2-plan-actividad.md` al cerrar cada una.

### Plantilla de archivos (copiar de Campamentos / Pabellones)

| Pieza | Ruta típica |
|-------|-------------|
| Página | `SGH.Web/Pages/Configuracion/{Entidad}.cshtml` + `_Listado{Entidad}.cshtml` |
| Script admin | `SGH.Web/wwwroot/js/modulos/{entidad}-admin.js` |
| Controlador | `SGH.Web/Controllers/{Entidad}Controller.cs` |
| Mid | `SGH.Application/Mid/Mid{Entidad}.cs` |
| Dominio | `SGH.Domain/EstructuraFisica/Reglas*.cs`, `Interfaces/I*Admin.cs` |
| Infra | `SGH.Infrastructure/EstructuraFisica/Queries`, `Commands`, `Persistence/00N_sp_*` |
| Menú | `0NN_menu_config_*.sql` + extender `013_menusperfil_*` o script por perfil |
| Tests | `SGH.Tests/EstructuraFisica/` |
| DI | `ApplicationServiceCollectionExtensions` / `InfrastructureServiceCollectionExtensions` |
| Autorización | `Program.cs` `AuthorizePage` → `AdministrarUsuarios` |

### Reglas de dominio (as-is)

**TiposModulo (2.2.3)**

- Listar/filtrar por **`EmpresaMandanteId` de sesión** (no confiar en JSON).
- Formulario: `nombre`, `isEditable`, `isActive` (checkbox inactivo → `inactivo` en JSON como en otros maestros).
- Baja: lógica `IsActive = 0` salvo que legado exija otra cosa; FK 547 → mensaje claro (no inventar HTTP en Mid; mensaje en `registros`).

**StandardHabitacion (2.2.6)**

- Tabla **`dbo.StandardsHabitacion`** (diccionario HOTELDB).
- RN: nombre obligatorio; `IsEditable` + `IsActive` persistentes; borrado con relaciones → equivalente a **409 as-is** → mensaje «tiene datos relacionados» en Mid (400 + texto).
- Listado: parámetros alineados a `STD_ObtieneStandardsHabitacion` (**inspeccionar SP en HOTELDB** antes de fijar `@CampamentoId` / joins); mínimo filtro mandante + campamento sesión u opcional en panel filtros.
- **Fuera de alcance:** `VST_GuardaValidacionStandard`, QR, `INF_ValidacionStandardHabitacion`, pantallas `misvalidacionesstandard`.

### Convenciones obligatorias

- Rama: `cursor/sgh-2-2-<nombre>-cff4`.
- Sin SQL ad-hoc en C# (Dapper/AD_Global solo llaman SP).
- Commits atómicos; PR con `ManagePullRequest` (base `main`).
- Grillas: **no mostrar columna Id** (solo `_fila` / hidden en formulario).
- Menú HOTELDB: bloque **MenusPerfil** como en `012_menu_config_pabellones.sql` y `013_menusperfil_campamentos_pabellones_por_perfil.sql`.

### Fuera de alcance en este handoff

- **2.2.4 Módulos**, **2.2.5 Habitaciones config**, **2.2.7** deploy consolidado (salvo menú de estas dos pantallas).
- Validaciones operativas estándar (VST) e informes Excel.
- Refactor total de `MidHabitaciones`.

### Criterio de «hecho» (esta tanda)

- [ ] CRUD Mid funcional **TiposModulo** y **StandardHabitacion** en escritorio (solapa + panel lateral + filtros).
- [ ] Alcance mandante (y campamento donde aplique en estándares) en listar/guardar/eliminar.
- [ ] Menú legacy mapeado + SQL `Menus` + **`MenusPerfil`** probado.
- [ ] `dotnet test` verde; plan 2.2 actualizado.

### Primera acción recomendada

1. `git fetch` y continuar en `cursor/sgh-2-2-estructura-fisica-cff4` (o ramificar desde `main` con los merges de 2.2.1–2.2.2).
2. Leer `DOC_MODULO_TIPOS_MODULO.md` y confirmar link menú `/app/config/tipomodulo`.
3. Implementar **2.2.3** clonando `campamentos-admin.js` / `MidCampamentos` (alcance **mandante sesión**, sin minera salvo validación de mandante ∈ minera).
4. Inspeccionar `STD_ObtieneStandardsHabitacion` en HOTELDB o diccionario; diseñar `he_sp_standard_habitacion_admin_*` y **2.2.6**.
5. Extender `estructura-fisica-paquete.js`, `encabezados-tabla-modulo.json`, wiring (`ensamblar-entorno.js`, `cargador.js`, etc.).

### Referencias clave

```
Docs/as-is/as-is/DOC_MODULO_TIPOS_MODULO.md
Docs/as-is/as-is/DOC_MODULO_ESTANDARES_VALIDACION_HABITACION.md
Docs/datos/estructura-fisica-inventario.md
Docs/actividades/SGH-2.2-handoff-prompt-agente.md
SGH.Application/Mid/MidCampamentos.cs
SGH.Application/Mid/MidPabellones.cs
SGH.Web/wwwroot/js/modulos/campamentos-admin.js
SGH.Web/wwwroot/js/modulos/pabellones-admin.js
SGH.Web/wwwroot/js/modulos/paquetes/estructura-fisica-paquete.js
SGH.Infrastructure/EstructuraFisica/Persistence/002_sp_pabellon_admin.sql
SGH.Infrastructure/Navegacion/Persistence/013_menusperfil_campamentos_pabellones_por_perfil.sql
SGH.Application/Navegacion/MenuRespaldoEstatico.cs
```

---

## Bloque corto para gestor (opcional)

**Título:** SGH 2.2.3 + 2.2.6 · Tipos de módulo y estándares de habitación

**Descripción:** Completar configuración de estructura física en NewRest: CRUD **TiposModulo** (mandante) y **StandardsHabitacion** (mandante/campamento), con UI escritorio y Mid, sin incluir validaciones QR ni informes legacy.

**Objetivo de la documentación:** Handoff reproducible para agente/desarrollador; dependencias con Pabellones ya migrados; menú y MenusPerfil.

**Resultado esperado:** Pantallas operables desde menú; combos de Pabellones alimentados por catálogo formal; `dotnet test` verde.