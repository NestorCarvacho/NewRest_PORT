# Registro de actividad — SGH 2.2 · Estructura física

**Épica / ticket:** SGH 2.2 · Estructura física: Campamentos, Pabellones, Módulos, Habitaciones y estándares  
**Fecha documento:** 2026-12-04  
**Estado ticket desarrollo:** **CERRADO** — entrega de código y documentación para **2.2.0–2.2.4** y **2.2.6** (CRUD MVC+Mid en escritorio, SP admin, menús, tests).  
**Fuera de alcance de este ticket:** **2.2.5** mantenimiento config `dbo.Habitaciones` (ticket futuro tras as-is); operación habitaciones sigue en `MidHabitaciones`.  
**No bloquea este cierre:** **2.2.7** despliegue HOTELDB y QA integral en ambientes — **a cargo de equipo externo / operaciones**.  
**Integración código:** `main` — PR **#101** (tipos, estándares, pabellones), PR **#104–#105** (módulos físicos y ajustes UI); script consolidado y auditoría SQL en `cursor/sgh-2-2-deploy-sql-ada6` según proceso del equipo.  
**Referencias:** [`SGH-2.2-handoff-prompt-agente.md`](SGH-2.2-handoff-prompt-agente.md) · [`../SGH-2.2-plan-actividad.md`](../SGH-2.2-plan-actividad.md) · [`../datos/estructura-fisica-inventario.md`](../datos/estructura-fisica-inventario.md)

---

## Texto estándar para registro de actividad (copiar al gestor)

**Título:** SGH 2.2 · Estructura física — Campamentos, Pabellones, Módulos físicos, Tipos de módulo y Estándares de habitación (MVC + Mid)

**Descripción:**  
Se migró al patrón NewRest **MVC + Mid** el mantenimiento de **Campamentos** (2.2.1), **Pabellones** (2.2.2), **Módulos físicos** (2.2.4), **Tipos de módulo** (2.2.3) y **Estándares de habitación** (2.2.6), con UI de **escritorio** (solapas en paquete `estructurafisica`, panel lateral, DataTables, filtros `formulario-filtros-modulo`). Cada pantalla expone un POST único al Mid (`opcion`: listar, obtener, crear, editar, eliminar y catálogos auxiliares). Persistencia en **SQL Server HOTELDB** mediante procedimientos `he_sp_*_admin_*` (`001`–`005`, Dapper + `AD_Global` donde aplica), reglas en **SGH.Domain** (`ReglasCampamento`, `ReglasPabellon`, `ReglasModulo`, `ReglasTipoModulo`, `ReglasStandardHabitacion`) y alcance **minera/mandante desde sesión** (`AlcanceMid`, sin definir alcance en JSON del navegador). Inventario legado vs NewRest: `Docs/datos/estructura-fisica-inventario.md` (2.2.0). Menús Configuración: links legado `/app/config/...` → `/Configuracion/...` vía `MapeoEnlacesMenu`; scripts SQL de menú **011–015** y **017**, asignación ejemplo **MenusPerfil** **013**, **016** y **018**. Script de despliegue consolidado: `SGH.Infrastructure/Persistence/011_deploy_sgh_2_2_estructura_fisica.sql` (SP + menús; ejecutar en HOTELDB con `GO` en línea sola).  
**No incluye:** mantenimiento **config** de **Habitaciones** (2.2.5); **`MidHabitaciones`** (solapas habitaciones/baños/tipos cama) sin cambio de alcance en este ticket.  
**Despliegue multi-ambiente y QA E2E homogéneo (2.2.7):** responsabilidad de **terceros / operaciones**, no del cierre de desarrollo.

**Objetivo de la documentación:**  
Evidencia de cierre del **ticket de desarrollo**: qué quedó implementado, cómo desplegar en HOTELDB, cómo probar, y qué queda en tickets distintos (2.2.5, 2.2.7 externo).

**Resumen de directrices técnicas:**

- **Patrón:** controlador autorizado `AdministrarUsuarios`; ruta Mid absoluta `/Configuracion/Mid/Mid{Entidad}.cs`; respuesta HTTP 200 con `{ registros }`; errores de negocio en `registros.resultado = false`.
- **Jerarquía de datos:** Campamento → Pabellón → **Módulo físico**; **Habitación config** (2.2.5) pendiente de ticket aparte; **TipoModulo** y **StandardHabitacion** son maestros por mandante/minera con `IsEditable` / `IsActive`.
- **Bajas:** lógicas (`IsActive = 0`) en campamentos, pabellones, módulos, tipos y estándares según SP; módulo con bloqueo si hay habitaciones activas.
- **UI:** listados sin columna **Id** visible en estructura física; confirmación de desactivar por **nombre**; combos con `catalogo` / `pabellones` (módulos) antes de filtros y formularios; API de solapa módulos expuesta como `modulosFisicos` en ensamblado (evita colisión con mapa de solapas `modulos`).
- **SQL:** bloque de **auditoría** por procedimiento (`author`, `date`, `description`) en `001–005_sp_*_admin.sql`.
- **Despliegue (referencia para operaciones):** tras `011`, revisar **`MenusPerfil`** (`@PerfilId` de ejemplo en 013/016/018).

**Resultado / impacto:**  
Cadena **campamento → pabellón → módulo** y maestros **tipo módulo / estándar habitación** disponibles en escritorio NewRest tras publicar aplicación y ejecutar script en HOTELDB. **Pruebas automáticas:** `dotnet test` solución en verde (**264** tests, suite `SGH.Tests/EstructuraFisica/*` incluye módulos). **Pruebas funcionales** de CRUD en entorno con HOTELDB según matriz inferior (equipo / QA / externos en 2.2.7). **Ticket desarrollo SGH 2.2:** cerrado; épica producto puede mantener abierto solo **2.2.5** si aplica.

---

## Alcance entregado (checklist cierre desarrollo)

| ID | Entidad | Mid | Página NewRest | SQL modular | Menú SQL |
|----|---------|-----|----------------|-------------|----------|
| 2.2.0 | Inventario | — | — | — | — |
| 2.2.1 | Campamentos | `MidCampamentos` | `/Configuracion/Campamentos` | `001_sp_campamento_admin.sql` | `011_menu_config_campamentos.sql` |
| 2.2.2 | Pabellones | `MidPabellones` | `/Configuracion/Pabellones` | `002_sp_pabellon_admin.sql` | `012_menu_config_pabellones.sql` |
| 2.2.3 | Tipos módulo | `MidTiposModulo` | `/Configuracion/TiposModulo` | `003_sp_tipo_modulo_admin.sql` | `014_menu_config_tipos_modulo.sql` |
| 2.2.4 | Módulos físicos | `MidModulos` | `/Configuracion/Modulos` | `005_sp_modulo_admin.sql` | `017_menu_config_modulos.sql` |
| 2.2.6 | Estándares habitación | `MidStandardsHabitacion` | `/Configuracion/StandardsHabitacion` | `004_sp_standard_habitacion_admin.sql` | `015_menu_config_standards_habitacion.sql` |

**Paquete front:** `wwwroot/js/modulos/paquetes/estructura-fisica-paquete.js` · admins `campamentos-admin.js`, `pabellones-admin.js`, `modulos-admin.js`, `tipos-modulo-admin.js`, `standards-habitacion-admin.js` · encabezados `wwwroot/datos/encabezados-tabla-modulo.json`.

**As-is de referencia (2.2.4):** `Docs/as-is/as-is/DOC_MODULO_MODULOS.md` (RN-01: `PabellonId`; RN-02: filtros campamento/minera/pabellón/tipo).

**Capas backend (por entidad):** `SGH.Domain/EstructuraFisica/` · `SGH.Infrastructure/EstructuraFisica/Queries|Commands` · `SGH.Web/Controllers/*Controller.cs` · DI en `ApplicationServiceCollectionExtensions` / `InfrastructureServiceCollectionExtensions`.

---

## Opciones Mid (contrato `opcion`)

| Mid | Opciones |
|-----|----------|
| `MidCampamentos` | `listar`, `obtener`, `catalogo`, `crear`, `editar`, `eliminar` |
| `MidPabellones` | `listar`, `obtener`, `catalogo`, `crear`, `editar`, `eliminar` (+ catálogo: campamentos y tipos módulo del mandante) |
| `MidModulos` | `listar`, `obtener`, `catalogo`, `pabellones`, `crear`, `editar`, `eliminar` |
| `MidTiposModulo` | `listar`, `obtener`, `catalogo`, `crear`, `editar`, `eliminar` |
| `MidStandardsHabitacion` | `listar`, `obtener`, `catalogo`, `campamentos`, `crear`, `editar`, `eliminar` |

---

## Despliegue HOTELDB (handoff a operaciones / 2.2.7)

1. Ejecutar en **HOTELDB** (SSMS o `sqlcmd`, lotes `GO` en línea sola):  
   `SGH.Infrastructure/Persistence/011_deploy_sgh_2_2_estructura_fisica.sql`  
   (incluye SP admin **`001–005`**, menús **`011–015`** y **`017`**, MenusPerfil ejemplo **`013`**, **`016`**, **`018`**).
2. Ajustar **`@PerfilId`** en bloques MenusPerfil según perfiles de cada ambiente.
3. Verificar **`dbo.Menus`** y **`dbo.MenusPerfil`** para el perfil de prueba.
4. Publicar aplicación NewRest desde rama **`main`** (o release acordado).

---

## Pruebas (evidencia de cierre desarrollo)

### Automatizadas

| Prueba | Estado |
|--------|--------|
| `dotnet test` solución completa | **OK** (264 tests, última verificación 2026-12-04) |
| `SGH.Tests/EstructuraFisica/MidCampamentosTests` | OK |
| `SGH.Tests/EstructuraFisica/MidPabellonesTests` | OK |
| `SGH.Tests/EstructuraFisica/MidModulosTests` | OK |
| `SGH.Tests/EstructuraFisica/MidTiposModuloTests` | OK |
| `SGH.Tests/EstructuraFisica/MidStandardsHabitacionTests` | OK |
| `SGH.Tests/EstructuraFisica/Reglas*Tests` (campamento, pabellón, **módulo**, tipo, standard) | OK |
| `MapeoEnlacesMenuTests` (incl. `/app/config/modulo`) | OK |

### Funcionales (escritorio + HOTELDB)

Matriz de referencia para QA / 2.2.7 (no condiciona cierre de desarrollo si ya validado en ambiente de desarrollo):

| Pantalla | Casos |
|----------|--------|
| Campamentos | Listar; filtro mandante y nombre; incluir inactivos; nuevo; editar; desactivar por nombre |
| Pabellones | Listar; filtro campamento y tipo módulo; catálogo formulario; CRUD; desactivar |
| Módulos físicos | Listar; filtro campamento/pabellón/tipo; formulario campamento→pabellón; CRUD; desactivar (bloqueo si habitaciones activas) |
| Tipos de módulo | Listar; filtro mandante; `IsEditable`; CRUD; desactivar |
| Estándares habitación | Listar; filtro mandante y campamento; `IsEditable`; CRUD; desactivar |
| Menú | Configuración con MenusPerfil; links legado → páginas NewRest |
| Regresión | Solapas **Habitaciones** (`MidHabitaciones`) sin regresión |

---

## Fuera de este ticket

| ID | Responsable | Notas |
|----|-------------|--------|
| **2.2.5** | Desarrollo (futuro) | Config `dbo.Habitaciones` — excluido hasta as-is `DOC_MODULO_HABITACIONES.md` |
| **2.2.7** | **Externos / operaciones** | Deploy `011` y QA E2E en todos los ambientes; no depende del cierre del ticket de desarrollo |

---

## Mapa menú legado → NewRest

| Link legado | Página NewRest | Clave escritorio |
|-------------|----------------|------------------|
| `/app/config/campamento` | `/Configuracion/Campamentos` | `campamentos` |
| `/app/config/pabellones` | `/Configuracion/Pabellones` | `pabellones` |
| `/app/config/modulo` | `/Configuracion/Modulos` | `modulos` |
| `/app/config/tipomodulo` | `/Configuracion/TiposModulo` | `tiposmodulo` |
| `/app/config/standardhabitacion` | `/Configuracion/StandardsHabitacion` | `standardshabitacion` |

Definición: `SGH.Application/Navegacion/MapeoEnlacesMenu.cs`.

---

## Referencias rápidas

| Tema | Ruta |
|------|------|
| Plan | `Docs/SGH-2.2-plan-actividad.md` |
| Inventario SP/tablas | `Docs/datos/estructura-fisica-inventario.md` |
| Handoff agente | `Docs/actividades/SGH-2.2-handoff-prompt-agente.md` |
| Deploy consolidado | `SGH.Infrastructure/Persistence/011_deploy_sgh_2_2_estructura_fisica.sql` |
| Flujo MVC + Mid | `Docs/prompt-proyecto/flujo-mvc-mid.md` |
| As-is módulos | `Docs/as-is/as-is/DOC_MODULO_MODULOS.md` |