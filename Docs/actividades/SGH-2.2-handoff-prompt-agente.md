# Handoff / Prompt — SGH 2.2 · Estructura física

Copia el bloque **«Prompt para el agente»** al lanzar un Cloud Agent o chat nuevo. Incorpora lecciones de **SGH 2.1** (solapas escritorio, panel lateral, filtros y edición).

---

## Prompt para el agente

Eres un agente en el repositorio **NestorCarvacho/NewRest_PORT**. Tu objetivo es implementar la épica **SGH 2.2 · Estructura física**: migrar el **CRUD** de **Campamentos**, **Pabellones**, **Módulos** (`dbo.Modulos`), **Habitaciones** (mantenimiento configuración), **TiposModulo** y **StandardHabitacion**, siguiendo **MVC + Mid** (canon en `Docs/prompt-proyecto/flujo-mvc-mid.md` y regla `.cursor/rules/flujo-mvc-mid.mdc`).

### Directriz obligatoria (as-is antes de implementar)

Antes de diseñar SP, Mid, UI o reglas de cada sub-épica, **revisar y citar el as-is del módulo legado** correspondiente en `Docs/as-is/as-is/DOC_MODULO_*.md` y el inventario `Docs/datos/estructura-fisica-inventario.md`. Si el legado **no** documenta pantalla/CRUD (p. ej. duda sobre mantenimiento de habitaciones), **no inventar alcance**: dejar explícito en el plan y el registro de actividad qué queda fuera. **2.2.5 Habitaciones (config)** queda excluida salvo nueva decisión de producto tras revisión as-is.

### Contexto de negocio

- Jerarquía legado: **Campamento → Pabellón → Módulo → Habitación**; **TipoModulo** clasifica pabellones/módulos; **StandardHabitacion** define estándares por mandante/campamento para inventario/validación.
- As-is API/React: `Docs/as-is/as-is/DOC_MODULO_CAMPAMENTOS.md`, `DOC_MODULO_PABELLONES.md`, `DOC_MODULO_MODULOS.md`, `DOC_MODULO_HABITACIONES.md`, `DOC_MODULO_TIPOS_MODULO.md`, `DOC_MODULO_ESTANDARES_VALIDACION_HABITACION.md`.
- **Alcance sesión:** `EmpresaMandanteId`, `CampamentoId`, `MineraId` vienen del servidor (`LectorSesion` / `AlcanceMid`); el JSON del navegador **no** define alcance. En mutaciones con `id`, comprobar que el registro pertenece al campamento/mandante de la sesión (mensajes `ReglasAlcance` / `RegistroAjenoCampamento` cuando aplique).
- **HOTELDB:** reutilizar SP legados cuando existan; si legado usaba EF sin SP, inventariar en HOTELDB y documentar `he_sp_*_admin_*` nuevos (como 2.1 Empresas/Áreas). Scripts SQL con `GO` en línea sola; deploy consolidado recomendado.

### Directriz obligatoria antes de implementar cada entidad

**Antes** de revisar código NewRest, diseñar SP o UI de una sub-épica, **verificar el as-is del legacy** del módulo correspondiente:

1. Leer `Docs/as-is/as-is/DOC_MODULO_<ENTIDAD>.md` (pantallas, API, tablas, RN a conservar).
2. Contrastar con `Docs/datos/estructura-fisica-inventario.md` y extractos SP (`CAM_*`, `PAB_*`, `MOD_*`, etc.).
3. Si el as-is **no documenta** CRUD o pantalla (p. ej. duda sobre Habitaciones config), **no asumir alcance**: documentar la brecha y escalar; no implementar por inferencia.
4. Solo entonces implementar Mid + SP + UI alineados al as-is y al canon MVC + Mid.

### Lo que ya existe en NewRest (no duplicar sin integrar)

| Área | Estado | Notas |
|------|--------|--------|
| **Habitaciones operación** | `MidHabitaciones`, `habitacion.js`, solapas `habitaciones` / `banos` / `tiposcama` | Listado, catálogo `he_sp_habitacion_catalogo`, baños, tipos cama, plantilla camas — **no** sustituye CRUD Campamento/Pabellón/Módulo/Tipo/Standard |
| **Menú habitación** | `002_menu_config_habitacion_bano.sql`, `MapeoEnlacesMenu` | Parcial |
| **Campamentos / Pabellones / Módulos / TiposModulo / Standards** | Sin Mid MVC+Mid de mantenimiento en NewRest | Objetivo 2.2 |
| **SGH 2.1 UI (referencia)** | `maestros-paquete.js`, `*-admin.js`, `_Listado*.cshtml`, `_PlantillasEscritorio.cshtml` | **Usar este patrón**, no `<dialog>` ni páginas React |

### Patrón UI obligatorio (lecciones SGH 2.1 — aplicar en 2.2)

1. **Escritorio / solapas**
   - Registrar módulos en `wwwroot/js/core/registro-paquetes.js` (`PANTALLAS_ESCRITORIO`, `PANTALLA_A_PAQUETE`, plantillas en `Pages/Shared/Modulos/_PlantillasEscritorio.cshtml`).
   - Páginas dedicadas: `@page` + `_ModuloPagina` + partial `_Listado*` + `escritorio.js` (como `/Configuracion/Departamentos`).
   - Definiciones: paquete JS `estructura-fisica-paquete.js` (o ampliar `habitacion-paquete` solo si no mezcla responsabilidades).

2. **Panel lateral (side modal) — edición y filtros**
   - Usar `panel-lateral.js` + `dependencias.abrirPanel(titulo, form)`; **no** modales `<dialog>` legacy.
   - Formularios altas/edición: `formulario.js` (`seccion` / `campo` / Select2 cuando `busqueda: true`).

3. **Filtros**
   - Form oculto en partial: `form.formulario-filtros-modulo` con `data-modulo="{id}"` (ver `_ListadoDepartamentos.cshtml`).
   - `filtros-modulo.js` abre panel **después** de `Promise.all` en `enlazarFiltros*` (catálogos async) — **no** abrir el panel antes de poblar combos.
   - Poblar selects con `llenarSelect` / `actualizarSelector(select, opciones, vacio)` exportados en `formularios.js`; en módulos usar helper `poblarSelect` (ver `departamentos-admin.js`).
   - Opción vacía de filtro: pasar `"Todas"` como tercer argumento (no solo `true` → texto «Todos»).
   - Cascadas: campamento → pabellón → módulo (patrón unidad → división en departamentos); Mid opciones `catalogo` / `hijos` con `incluirInactivas` cuando edición necesite registros inactivos.

4. **Edición desde grilla**
   - Al pulsar Editar: `abrirEdicion(id, registro)` fusionando **`obtener`** + **fila listado** (`Object.assign` / `fusionarDetalle`) para no perder nombres de cascada.
   - Tras armar combos, llamar `inicializarSelectores(form)` **antes** de `abrirPanel`.
   - Dapper: tipos `*Db` si el SP devuelve columnas sin sufijo `Id` (ej. `Campamento`, `Pabellon`).

5. **Contrato API**
   - POST único: `{ "opcion": "...", "id": n, ... }` → HTTP 200 `{ "registros": ... }`.
   - JS: `wwwroot/js/core/api.js` desenvuelve `registros`; errores `registros.resultado === false`.

### Orden de implementación sugerido (sub-épicas)

| ID | Entidad | Entregable mínimo |
|----|---------|-------------------|
| **2.2.0** | Inventario | Matriz SP/tablas en `Docs/datos/` (añadir `estructura-fisica-inventario.md`): prefijos `CAM_*`, `PAB_*`, `MOD_*`, `STD_*`, parámetros TSV, mensajes as-is |
| **2.2.1** | Campamentos | `MidCampamentos`, Domain `ReglasCampamento`, consulta/comando, `/Configuracion/Campamentos` o ruta acordada, solapa escritorio |
| **2.2.2** | Pabellones | CRUD filtrado por `CampamentoId` sesión; `TipoModuloId` en formulario |
| **2.2.3** | TiposModulo | Por `EmpresaMandanteId`; `IsEditable` / `IsActive` |
| **2.2.4** | Módulos | `PabellonId`; jerarquía con pabellón |
| **2.2.5** | Habitaciones (config) | Alinear con jerarquía; decidir si extiende `MidHabitaciones` o Mid separado solo admin; **no** romper solapas baños/tipos cama |
| **2.2.6** | StandardHabitacion | SP `STD_*`; relación mandante + campamento; reglas RN as-is |
| **2.2.7** | Cierre | SQL menú + `MapeoEnlacesMenu` + `MenusPerfil`; script deploy único; QA escritorio |

Cada sub-épica cierra con: tests mínimos Mid/Reglas, `dotnet test`, evidencia manual (CRUD + filtros + edición).

### Plantilla de archivos por entidad (copiar de 2.1.4c Departamentos)

| Pieza | Ruta típica |
|-------|-------------|
| Página | `SGH.Web/Pages/Configuracion/{Entidad}.cshtml` + `_Listado{Entidad}.cshtml` |
| Script admin | `SGH.Web/wwwroot/js/modulos/{entidad}-admin.js` |
| Controlador | `SGH.Web/Controllers/{Entidad}Controller.cs` |
| Mid | `SGH.Application/Mid/Mid{Entidad}.cs` |
| Dominio | `SGH.Domain/.../Reglas{Entidad}.cs`, interfaces consulta/comando |
| Infra | `SGH.Infrastructure/.../Consulta*.cs`, `Comando*.cs` o `AD_Global` en comando |
| SQL nuevo | `SGH.Infrastructure/.../Persistence/00N_sp_*_admin.sql` |
| Menú | `SGH.Infrastructure/Navegacion/Persistence/0NN_menu_config_*.sql` |
| Tests | `SGH.Tests/.../Mid{Entidad}Tests.cs` |
| DI | `ApplicationServiceCollectionExtensions` / `InfrastructureServiceCollectionExtensions` |
| Autorización | `Program.cs` `AuthorizePage` según política existente |

### Convenciones obligatorias

- Rama agente: `cursor/sgh-2-2-<nombre>-cff4` (prefijo `cursor/`, sufijo `-cff4`).
- No SQL ad-hoc en C#; respetar nombres/parámetros SP legados.
- Commits atómicos; PR con `ManagePullRequest` (base `main` salvo indicación).
- Recarga forzada en QA: módulos ES importados **no** llevan `asp-append-version` (solo `escritorio.js`).

### Fuera de alcance salvo ticket explícito

- Informes mapa/ocupabilidad/disponibilidad habitación (endpoints masivos en DOC_MODULO_HABITACIONES).
- Cargos habitación, archivos, métricas dashboard.
- Migración completa de `habitacion.js` monolítico a `*-admin.js` si no es necesaria para CRUD config.

### Criterio de «hecho» épica 2.2

- [ ] CRUD Mid funcional para las **6 entidades** en escritorio (solapas + panel lateral).
- [ ] Filtros con cascada y edición con datos precargados (patrón 2.1).
- [ ] Alcance campamento/mandante en mutaciones.
- [ ] Menú legado enlazado vía `MapeoEnlacesMenu`; SQL desplegado en HOTELDB + `MenusPerfil`.
- [ ] Inventario SP documentado; sin inventar contratos.
- [ ] `dotnet test` verde; QA documentado en `Docs/SGH-2.2-plan-actividad.md`.

### Primera acción recomendada

1. `git fetch` y ramificar desde `main` (o rama acordada).
2. Crear **2.2.0**: leer as-is + `hoteldb-maestros-sp-filtrados.tsv` / grep `CAM_|PAB_|MOD_|STD_` en `Docs/datos/`.
3. Implementar **2.2.1 Campamentos** con UI idéntica a `departamentos-admin.js` (filtros vacíos o por minera/mandante según as-is).
4. Encadenar pabellón → módulo → habitación; **TiposModulo** y **StandardHabitacion** en paralelo cuando no bloqueen jerarquía.

### Referencias clave

```
Docs/as-is/as-is/DOC_MODULO_CAMPAMENTOS.md
Docs/as-is/as-is/DOC_MODULO_PABELLONES.md
Docs/as-is/as-is/DOC_MODULO_MODULOS.md
Docs/as-is/as-is/DOC_MODULO_TIPOS_MODULO.md
Docs/as-is/as-is/DOC_MODULO_ESTANDARES_VALIDACION_HABITACION.md
Docs/as-is/as-is/DOC_MODULO_HABITACIONES.md
Docs/datos/hab-guarda-habitacion-as-is.md
Docs/actividades/SGH-2.1-handoff-continuacion-agente.md  (patrón UI)
SGH.Web/wwwroot/js/modulos/departamentos-admin.js
SGH.Web/wwwroot/js/core/filtros-modulo.js
SGH.Web/wwwroot/js/core/formularios.js
SGH.Application/Mid/MidHabitaciones.cs
SGH.Application/Mid/MidDepartamentos.cs
```

---

## Bloque corto para gestor (opcional)

**Título:** SGH 2.2 · Estructura física (Campamentos, Pabellones, Módulos, Habitaciones, TiposModulo, StandardHabitacion)

**Descripción:** Migrar CRUD de la jerarquía física del hotel/campamento a NewRest **MVC + Mid**, con UI **escritorio en solapas**, **panel lateral** para filtros y formularios (patrón validado en SGH 2.1), respeto de SP legados HOTELDB y alcance por sesión (mandante/campamento).

**Objetivo de la documentación:** Handoff reproducible para agentes/desarrolladores; inventario SP; sub-épicas 2.2.0–2.2.7; checklist QA.

**Resultado esperado:** Configuración de estructura física operable desde menú; sin regresión en `MidHabitaciones` operativo (baños/camas); deploy SQL + menú documentado.