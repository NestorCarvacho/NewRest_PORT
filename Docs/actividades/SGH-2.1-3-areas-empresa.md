# SGH 2.1.3 — Áreas de empresa (CRUD)

**Fecha:** 2026-12-03

## Entregable

- `/Configuracion/AreasEmpresa` + `MidAreasEmpresa`
- SP nuevo: `he_sp_area_empresa_admin_*` (`SGH.Infrastructure/Empresa/Persistence/003_sp_area_empresa_admin.sql`) — el legado usaba EF sin prefijo CRUD.
- Reglas `ReglasAreaEmpresa`; asociación mandante vía `EmpresasMandanteAreasEmpresaContratista` en guardar.
- Menú `/app/config/areasempresa` → Razor (`009_menu_config_areas_empresa.sql`)

## Regresión

Ejecutar script SP en HOTELDB. Validar combo grupo en **Solicitud** (`he_sp_solicitud_listar_catalogo`) tras asociar área al mandante de sesión.