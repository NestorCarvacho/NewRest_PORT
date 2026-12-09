# Inventario SGH 2.2 · Estructura física

**Estado:** 2.2.0–2.2.6 + **2.2.4 Módulos** en NewRest; **2.2.5** habitaciones config fuera de alcance (validar as-is). Registro: `Docs/actividades/SGH-2.2-estructura-fisica-registro.md`.  
**Fuentes:** `Docs/datos/Diccionario_de_datos_HotelDB.xlsx` (hojas Tablas / Procedimientos), `Docs/as-is/as-is/DOC_MODULO_*.md`, `extractos/hoteldb-maestros-sp-filtrados.tsv`.

## Jerarquía y tablas

| Entidad | Tabla | FK principal | NewRest Mid mantenimiento |
|---------|-------|--------------|---------------------------|
| Campamento | `dbo.Campamentos` | `EmpresaMandanteId` → `Empresas` | **2.2.1** `MidCampamentos` |
| Pabellón | `dbo.Pabellones` | `CampamentoId`, `TipoModuloId` | **2.2.2** `MidPabellones` |
| Módulo físico | `dbo.Modulos` | `PabellonId` | **2.2.4** `MidModulos` |
| Habitación (config) | `dbo.Habitaciones` | `ModuloId`, `StandardHabitacionId` | 2.2.5 excluida (validar as-is; operación: `MidHabitaciones`) |
| Tipo módulo | `dbo.TiposModulo` | `EmpresaMandanteId` | **2.2.3** `MidTiposModulo` |
| Standard habitación | `dbo.StandardsHabitacion` | mandante; filtro listado por campamento | **2.2.6** `MidStandardsHabitacion` |

> **`dbo.Modulos`** es módulo físico del campamento, no menú de aplicación (`Docs/datos/diccionario-hoteldb-perfiles-menus.md`).

## SP legados en HOTELDB (prefijos)

### `CAM_` / `CAMP_` — campamentos (lectura / legado)

| Procedimiento | Rol as-is | CRUD admin NewRest |
|---------------|-----------|-------------------|
| `CAM_ObtieneCampamentosMinera` | Listado por minera (API) | Sustituido por `he_sp_campamento_admin_listar` (@MineraId) |
| `CAMP_AllObtieneCampamentos` | Vista administrativa | Referencia as-is |
| `CAMP_CreacionCampamento` | Alta legado | Sustituido por `he_sp_campamento_admin_guardar` |
| `CAM_ObtieneCampamentoSghPorCodigoCampEssHome` | Mapeo ESS | Fuera alcance 2.2 salvo ticket |

Legado **API campamentos** usaba EF sin prefijo CRUD dedicado en el extracto §2 maestros.

### `PAB_` — pabellones

| Procedimiento | Rol |
|---------------|-----|
| `PAB_ObtienePabellones` | Lista por campamento |
| `PAB_ObtienePabellonesEmpresa` | En `hoteldb-maestros-sp-filtrados.tsv` |
| `PAB_ObtienePabellonesReservables` | Reservables |

Sin `PAB_Guarda*` en diccionario exportado → CRUD en `he_sp_pabellon_admin_*` (`002_sp_pabellon_admin.sql`).

### `MOD_` — módulos físicos

| Procedimiento | Rol |
|---------------|-----|
| `MOD_ObtieneModulos` | Lista filtrada |

CRUD admin NewRest → `he_sp_modulo_admin_*` (`005_sp_modulo_admin.sql`).

### `STD_` / `VST_` / `INF_` — estándares habitación

| Procedimiento | Rol |
|---------------|-----|
| `STD_ObtieneStandardsHabitacion` | Lista estándares |
| `VST_ObtieneValidacionesStandard`, `VST_GuardaValidacionStandard`, `VST_GuardaItemValidacionStandard` | Validación estándar |
| `INF_ValidacionStandardHabitacion` | Informe |

### `HAB_` — habitaciones (operación vs config)

Decenas de `HAB_Obtiene*` / disponibilidad / mapa — **fuera de alcance** informes masivos (handoff 2.2).  
NewRest ya usa `he_sp_habitacion_*` en `MidHabitaciones`. **2.2.5** alineará mantenimiento config sin romper solapas baños/tipos cama.

## SP NewRest SGH 2.2 (HOTELDB)

| Procedimiento | Sub-épica | Ubicación script |
|---------------|-----------|------------------|
| `he_sp_campamento_admin_listar` | 2.2.1 | `SGH.Infrastructure/EstructuraFisica/Persistence/001_sp_campamento_admin.sql` |
| `he_sp_usuario_campamento_admin_listar` | Seguridad | `SGH.Infrastructure/Seguridad/Persistence/001_sp_seguridad_admin.sql` |
| `he_sp_campamento_admin_obtener` | 2.2.1 | idem |
| `he_sp_campamento_admin_guardar` | 2.2.1 | idem |
| `he_sp_campamento_admin_eliminar` | 2.2.1 | baja lógica `IsActive = 0` |
| `he_sp_campamento_admin_catalogo_mandantes` | 2.2.1 | empresas mandantes activas en minera |
| `he_sp_pabellon_admin_listar` | 2.2.2 | `SGH.Infrastructure/EstructuraFisica/Persistence/002_sp_pabellon_admin.sql` |
| `he_sp_pabellon_admin_obtener` | 2.2.2 | idem |
| `he_sp_pabellon_admin_guardar` / `he_sp_pabellon_admin_eliminar` | 2.2.2 | idem |
| `he_sp_pabellon_admin_catalogo_campamentos` | 2.2.2 | combos |
| `he_sp_pabellon_admin_catalogo_tipos_modulo` | 2.2.2 | combos mandante |

| `he_sp_tipo_modulo_admin_*` | 2.2.3 | `SGH.Infrastructure/EstructuraFisica/Persistence/003_sp_tipo_modulo_admin.sql` |
| `he_sp_standard_habitacion_admin_*` | 2.2.6 | `SGH.Infrastructure/EstructuraFisica/Persistence/004_sp_standard_habitacion_admin.sql` |

| `he_sp_modulo_admin_*` | 2.2.4 | `SGH.Infrastructure/EstructuraFisica/Persistence/005_sp_modulo_admin.sql` |

**2.2.5:** sin SP admin nuevos hasta revisión as-is.

**Deploy consolidado (2.2.1–2.2.4 + tipos/standards):** `SGH.Infrastructure/Persistence/011_deploy_sgh_2_2_estructura_fisica.sql` (sqlcmd/SSMS; incluye menús y MenusPerfil ejemplo).

## Alcance sesión (mensajes)

| Regla | Mensaje (`ReglasAlcance` / dominio) |
|-------|-------------------------------------|
| Sin mandante/campamento en sesión | `ReglasAlcance.SinEmpresaMandante` / `SinCampamento` |
| Mutación con `id` ajeno a minera/mandante | `ReglasAlcance.RegistroAjenoCampamento` o mensaje específico de entidad |
| Campamento: nombre vacío | `ReglasCampamento.NombreVacio` |
| Campamento: mandante inválido | `ReglasCampamento.MandanteInvalido` |

## Menú legado (as-is → NewRest)

| Link legado | Página NewRest | Clave |
|-------------|----------------|-------|
| `/app/config/campamento` | `/Configuracion/Campamentos` | `campamentos` |
| `/app/config/pabellones` | `/Configuracion/Pabellones` | `pabellones` |
| `/app/config/modulo` | `/Configuracion/Modulos` | `modulos` |

## Referencias as-is

- `Docs/as-is/as-is/DOC_MODULO_CAMPAMENTOS.md`
- `Docs/as-is/as-is/DOC_MODULO_PABELLONES.md`
- `Docs/as-is/as-is/DOC_MODULO_MODULOS.md`
- `Docs/as-is/as-is/DOC_MODULO_TIPOS_MODULO.md`
- `Docs/as-is/as-is/DOC_MODULO_ESTANDARES_VALIDACION_HABITACION.md`
- `Docs/as-is/as-is/DOC_MODULO_HABITACIONES.md`