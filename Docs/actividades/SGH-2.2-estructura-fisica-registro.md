# Registro de actividad — SGH 2.2 · Estructura física

**Épica / ticket:** SGH 2.2 · Estructura física: Campamentos, Pabellones, Módulos, Habitaciones y estándares  
**Fecha documento:** 2026-12-04  
**Estado de esta entrega:** **CERRADO (fase 2 — incluye 2.2.4)** — CRUD MVC+Mid de **Campamentos**, **Pabellones**, **Módulos físicos**, **TiposModulo** y **StandardHabitacion**; inventario **2.2.0**; deploy SQL consolidado.  
**Fuera de alcance:** **2.2.5 Habitaciones (config)** hasta validar as-is (`DOC_MODULO_HABITACIONES.md`); operación sigue en `MidHabitaciones`.  
**Ramas / integración:** merge a `main` vía **PR #101** (TiposModulo + Standards + integración Pabellones); script deploy y ajustes SQL/auditoría/UI en rama `cursor/sgh-2-2-deploy-sql-ada6` (pendiente merge según proceso del equipo).  
**Referencias:** [`SGH-2.2-handoff-prompt-agente.md`](SGH-2.2-handoff-prompt-agente.md) · [`../SGH-2.2-plan-actividad.md`](../SGH-2.2-plan-actividad.md) · [`../datos/estructura-fisica-inventario.md`](../datos/estructura-fisica-inventario.md)

---

## Texto estándar para registro de actividad (copiar al gestor)

**Título:** SGH 2.2 · Estructura física — Campamentos, Pabellones, Tipos de módulo y Estándares de habitación (MVC + Mid)

**Descripción:**  
Se migró al patrón NewRest **MVC + Mid** el mantenimiento de **Campamentos** (2.2.1), **Pabellones** (2.2.2), **Tipos de módulo** (2.2.3) y **Estándares de habitación** (2.2.6), con UI de **escritorio** (solapas en paquete `estructurafisica`, panel lateral, DataTables, filtros `formulario-filtros-modulo`). Cada pantalla expone un POST único al Mid (`opcion`: listar, obtener, crear, editar, eliminar y catálogos auxiliares). Persistencia en **SQL Server HOTELDB** mediante procedimientos `he_sp_*_admin_*` (Dapper + `AD_Global` donde aplica), reglas en **SGH.Domain** (`ReglasCampamento`, `ReglasPabellon`, `ReglasTipoModulo`, `ReglasStandardHabitacion`) y alcance **minera/mandante desde sesión** (`AlcanceMid`, sin definir alcance en JSON del navegador). Se documentó el inventario legado vs NewRest en `Docs/datos/estructura-fisica-inventario.md` (2.2.0). Menús Configuración: links legado `/app/config/...` → páginas `/Configuracion/...` vía `MapeoEnlacesMenu`; scripts SQL de menú **011–015** y asignación ejemplo **MenusPerfil** **013** y **016**. Script de despliegue consolidado: `SGH.Infrastructure/Persistence/011_deploy_sgh_2_2_estructura_fisica.sql` (SP + menús; ejecutar en HOTELDB con `GO` en línea sola).  
**No incluye** en esta fase: CRUD de **Módulos físicos** (2.2.4) ni mantenimiento **config** de **Habitaciones** (2.2.5); **`MidHabitaciones`** operativo (solapas habitaciones/baños/tipos cama) se mantiene sin cambio funcional de alcance 2.2.

**Objetivo de la documentación:**  
Dejar evidencia de cierre de la **fase entregada** de la épica: qué quedó operable, cómo desplegar, cómo probar, y qué sub-ítems quedan para un ticket de continuación.

**Resumen de directrices técnicas:**

- **Patrón:** controlador autorizado `AdministrarUsuarios`; ruta Mid absoluta `/Configuracion/Mid/Mid{Entidad}.cs`; respuesta HTTP 200 con `{ registros }`; errores de negocio en `registros.resultado = false`.
- **Jerarquía de datos:** Campamento → Pabellón → (futuro Módulo → Habitación config); **TipoModulo** y **StandardHabitacion** son maestros por mandante/minera con `IsEditable` / `IsActive`.
- **Bajas:** lógicas (`IsActive = 0`) en campamentos, pabellones, tipos y estándares según SP.
- **UI:** listados sin columna **Id** visible en estructura física; confirmación de desactivar por **nombre**; combos cargados con `catalogo` / `campamentos` antes de filtros y formularios.
- **SQL:** bloque de **auditoría** por procedimiento (`author`, `date`, `description`) dentro del `BEGIN` de cada `CREATE OR ALTER PROCEDURE` en `001–004_sp_*_admin.sql`.
- **Despliegue:** tras el script, revisar **`MenusPerfil`** para perfiles distintos de los de ejemplo (`@PerfilId = 68` en 013/016; perfil 1 en script campamentos si aplica).

**Resultado / impacto:**  
Configuración de la **cadena campamento → pabellón** y maestros **tipo módulo / estándar habitación** disponible en escritorio NewRest tras despliegue HOTELDB. **Pruebas automáticas** de solución en verde (**257** tests `dotnet test`, incluye suite `SGH.Tests/EstructuraFisica/*`). **Pruebas funcionales** de CRUD, filtros, edición y desactivar ejecutadas en entorno con HOTELDB (según registro del equipo). La épica **SGH 2.2 completa** solo se cierra al implementar **Módulos** y **Habitaciones config** y completar **2.2.7** (deploy/QA global en todos los ambientes acordados).

---

## Alcance entregado (checklist de cierre fase 1)

| ID | Entidad | Mid | Página NewRest | SQL modular | Menú SQL |
|----|---------|-----|----------------|-------------|----------|
| 2.2.0 | Inventario | — | — | — | — |
| 2.2.1 | Campamentos | `MidCampamentos` | `/Configuracion/Campamentos` | `001_sp_campamento_admin.sql` | `011_menu_config_campamentos.sql` |
| 2.2.2 | Pabellones | `MidPabellones` | `/Configuracion/Pabellones` | `002_sp_pabellon_admin.sql` | `012_menu_config_pabellones.sql` |
| 2.2.3 | Tipos módulo | `MidTiposModulo` | `/Configuracion/TiposModulo` | `003_sp_tipo_modulo_admin.sql` | `014_menu_config_tipos_modulo.sql` |
| 2.2.6 | Estándares habitación | `MidStandardsHabitacion` | `/Configuracion/StandardsHabitacion` | `004_sp_standard_habitacion_admin.sql` | `015_menu_config_standards_habitacion.sql` |
| 2.2.4 | Módulos físicos | `MidModulos` | `/Configuracion/Modulos` | `005_sp_modulo_admin.sql` | `017_menu_config_modulos.sql` |

**Paquete front:** `wwwroot/js/modulos/paquetes/estructura-fisica-paquete.js` · admins `campamentos-admin.js`, `pabellones-admin.js`, `modulos-admin.js`, `tipos-modulo-admin.js`, `standards-habitacion-admin.js` · encabezados `wwwroot/datos/encabezados-tabla-modulo.json`.

**As-is de referencia (2.2.4):** `Docs/as-is/as-is/DOC_MODULO_MODULOS.md` (RN-01: `PabellonId`; listado por campamento/minera/tipo de pabellón).

**Capas backend (por entidad):** `SGH.Domain/EstructuraFisica/` (reglas + interfaces) · `SGH.Infrastructure/EstructuraFisica/Queries|Commands` · `SGH.Web/Controllers/*Controller.cs` · registro DI en `ApplicationServiceCollectionExtensions` / `InfrastructureServiceCollectionExtensions`.

---

## Opciones Mid (contrato `opcion`)

| Mid | Opciones |
|-----|----------|
| `MidCampamentos` | `listar`, `obtener`, `catalogo`, `crear`, `editar`, `eliminar` |
| `MidPabellones` | `listar`, `obtener`, `catalogo`, `crear`, `editar`, `eliminar` (+ catálogo: campamentos y tipos módulo del mandante) |
| `MidTiposModulo` | `listar`, `obtener`, `catalogo`, `crear`, `editar`, `eliminar` |
| `MidStandardsHabitacion` | `listar`, `obtener`, `catalogo`, `campamentos`, `crear`, `editar`, `eliminar` |
| `MidModulos` | `listar`, `obtener`, `catalogo`, `pabellones`, `crear`, `editar`, `eliminar` |

---

## Despliegue HOTELDB

1. Ejecutar en **HOTELDB** (SSMS o `sqlcmd`, lotes `GO` en línea sola):  
   `SGH.Infrastructure/Persistence/011_deploy_sgh_2_2_estructura_fisica.sql`  
   (concatena SP `001–004` + menús `011–015` + MenusPerfil `013` y `016`).
2. Ajustar **`@PerfilId`** en los bloques MenusPerfil si los perfiles de producción no son los del ejemplo.
3. Verificar entradas en **`dbo.Menus`** y **`dbo.MenusPerfil`** para el perfil de prueba.
4. Publicar aplicación NewRest alineada con `main` (y merge de rama deploy si aún no integrado).

Copia de trabajo para ejecución manual (si existe en el entorno del agente): `/opt/cursor/artifacts/EJecucionScript_sgh_2_2_estructura_fisica.sql`.

---

## Pruebas (evidencia de cierre)

### Automatizadas

| Prueba | Estado |
|--------|--------|
| `dotnet test` solución completa | **Ejecutado — OK** (257 tests) |
| `SGH.Tests/EstructuraFisica/MidCampamentosTests` | OK |
| `SGH.Tests/EstructuraFisica/MidPabellonesTests` | OK |
| `SGH.Tests/EstructuraFisica/MidTiposModuloTests` | OK |
| `SGH.Tests/EstructuraFisica/MidStandardsHabitacionTests` | OK |
| `SGH.Tests/EstructuraFisica/Reglas*Tests` (campamento, pabellón, tipo, standard) | OK |
| `MapeoEnlacesMenuTests` (rutas `/app/config/...`) | OK |

### Funcionales (escritorio, con HOTELDB desplegado)

Registrar en el gestor como **ejecutadas** (equipo / QA):

| Pantalla | Casos |
|----------|--------|
| Campamentos | Listar; filtro mandante y nombre; incluir inactivos; nuevo; editar (obtener + guardar); desactivar por nombre |
| Pabellones | Listar; filtro campamento (todos / uno) y tipo módulo; catálogo formulario; CRUD; desactivar |
| Tipos de módulo | Listar; filtro mandante; `IsEditable` en grilla; CRUD; desactivar |
| Estándares habitación | Listar; filtro mandante y campamento en cascada; `IsEditable`; CRUD; desactivar con validación de referencias si aplica |
| Módulos físicos | Listar; filtro campamento/pabellón/tipo; formulario campamento→pabellón; CRUD; desactivar (bloqueo si habitaciones activas) |
| Menú | Acceso desde Configuración con perfil que tenga MenusPerfil; links legado redirigen a páginas NewRest |
| Regresión | Solapas **Habitaciones** operativas (`MidHabitaciones`) sin regresión en baños/tipos cama |

---

## Pendiente (no bloquea cierre de fase 1; sí del ticket épica completo)

| ID | Trabajo |
|----|---------|
| **2.2.5** | Mantenimiento **config** `dbo.Habitaciones` — **excluido** hasta revisar as-is (`DOC_MODULO_HABITACIONES.md`) |
| **2.2.7** | Cierre operativo global: deploy homogéneo en todos los ambientes + QA escritorio end-to-end |

---

## Mapa menú legado → NewRest

| Link legado | Página NewRest | Clave escritorio |
|-------------|----------------|------------------|
| `/app/config/campamento` | `/Configuracion/Campamentos` | `campamentos` |
| `/app/config/pabellones` | `/Configuracion/Pabellones` | `pabellones` |
| `/app/config/tipomodulo` | `/Configuracion/TiposModulo` | `tiposmodulo` |
| `/app/config/standardhabitacion` | `/Configuracion/StandardsHabitacion` | `standardshabitacion` |
| `/app/config/modulo` | `/Configuracion/Modulos` | `modulos` |

Definición: `SGH.Application/Navegacion/MapeoEnlacesMenu.cs`.

---

## Referencias rápidas

| Tema | Ruta |
|------|------|
| Plan vivo | `Docs/SGH-2.2-plan-actividad.md` |
| Inventario SP/tablas | `Docs/datos/estructura-fisica-inventario.md` |
| Handoff agente | `Docs/actividades/SGH-2.2-handoff-prompt-agente.md` |
| Deploy consolidado | `SGH.Infrastructure/Persistence/011_deploy_sgh_2_2_estructura_fisica.sql` |
| Flujo MVC + Mid | `Docs/prompt-proyecto/flujo-mvc-mid.md` |
| As-is campamentos / pabellones / tipos / estándares | `Docs/as-is/as-is/DOC_MODULO_*.md` |