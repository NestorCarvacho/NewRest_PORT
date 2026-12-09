# Inventario — Matriz mandante ↔ áreas contratista (SGH 2.6.0)

**Estado:** inventario desde código NewRest + as-is legado; **pendiente** volcado de menú HOTELDB (`Link` pantalla matriz).  
**Épica:** SGH 2.6 · **Registro:** `Docs/actividades/SGH-2.6-matriz-mandante-areas-contratista.md`

---

## Tabla principal

| Objeto | Clave | Columnas relevantes |
|--------|-------|---------------------|
| `dbo.EmpresasMandanteAreasEmpresaContratista` | `(EmpresaMandanteId, AreaEmpresaContratistaId)` | `FechaCreacion`, `UsuarioCreacionId` |

## Tablas relacionadas

| Tabla | Rol en la matriz |
|-------|------------------|
| `dbo.Empresas` | Mandante (`Id` = `@EmpresaMandanteId` sesión) y contratistas (`MineraId` filtra áreas listables) |
| `dbo.AreasEmpresa` | Área contratista (`Id`, `EmpresaId`, `TurnoId`, `IsActive`) |
| `dbo.Turnos` | Turno por mandante; validado al guardar área (2.1.3) |

## Procedimientos ya usados por NewRest (no sustituir sin regresión)

| Procedimiento | Módulo | Uso de la relación |
|---------------|--------|-------------------|
| `he_sp_area_empresa_admin_listar` | 2.1.3 | `LEFT JOIN` relación → `AsociadaMandanteSesion` |
| `he_sp_area_empresa_admin_obtener` | 2.1.3 | Igual |
| `he_sp_area_empresa_admin_guardar` | 2.1.3 | `INSERT` / `DELETE` en relación según `@AsociarMandante` |
| `he_sp_reserva_*` | Reservas | EXISTS sobre relación al validar área contratista |
| `he_sp_solicitud_*` | Solicitudes | Catálogo áreas/grupos vía `EmpresasMandanteAreasEmpresaContratista` |

Fuente modular áreas: `SGH.Infrastructure/Empresa/Persistence/003_sp_area_empresa_admin.sql`  
Deploy 2.1: `SGH.Infrastructure/Persistence/010_deploy_sgh_2_1_maestros_organizacion.sql`

## Procedimientos sugeridos para 2.6 (a crear / confirmar en HOTELDB)

| Procedimiento propuesto | Propósito |
|-------------------------|-----------|
| `he_sp_mandante_area_matriz_listar` | Áreas de la minera con flag `Asociada`, filtros empresa/nombre/soloAsociadas |
| `he_sp_mandante_area_matriz_guardar` | Aplicar lote de asociaciones (o pares `asociar` / `desasociar` en Mid) |

**No inventar nombres en código** hasta contrastar si el legado ya expone SP `EMP_*` / `USU_*` para matriz. Consultar hoja Procedimientos del diccionario HOTELDB y completar esta tabla al cerrar 2.6.0.

## Capas NewRest existentes (2.1.3)

| Capa | Ruta |
|------|------|
| Mid | `SGH.Application/Mid/MidAreasEmpresa.cs` |
| Reglas | `SGH.Domain/Empresa/ReglasAreaEmpresa.cs` |
| Consulta / comando | `SGH.Infrastructure/Empresa/Queries/ConsultaAreasEmpresaAdmin.cs`, `Commands/ComandoAreasEmpresaAdmin.cs` |
| Web | `SGH.Web/Controllers/AreasEmpresaController.cs`, `Pages/Configuracion/AreasEmpresa.cshtml` |
| JS | `SGH.Web/wwwroot/js/modulos/areas-empresa-admin.js` (checkbox `asociarMandante`) |
| Tests | `SGH.Tests/Empresa/MidAreasEmpresaTests.cs` |

## Menú y navegación

| Ítem | Estado |
|------|--------|
| `/app/config/areasempresa` → `/Configuracion/AreasEmpresa` | **Mapeado** (`MapeoEnlacesMenu`, `009_menu_config_areas_empresa.sql`) |
| Link legado pantalla **matriz** | **Pendiente** localizar en `dbo.Menus` (búsqueda sugerida: nombre contiene «matriz», «mandante», «área») |

## Reglas de negocio as-is a conservar

Desde `DOC_MODULO_EMPRESAS_AREAS_MANDANTES.md`:

1. **RN-03:** asociación mandante–área contratista explícita, clave compuesta y auditoría en alta.
2. **RN-04:** autenticación y rol administrativo en operaciones de gestión (en NewRest: `AdministrarUsuarios` + menú perfil).

## Checklist 2.6.0

- [ ] `Link` menú legado matriz anotado en esta página.
- [ ] Captura o descripción UX legado (grilla vs lista).
- [ ] Confirmación si guardado masivo existía en API o solo en edición empresa.
- [ ] Decisión SP nuevos vs extender solo `he_sp_area_empresa_admin_guardar`.