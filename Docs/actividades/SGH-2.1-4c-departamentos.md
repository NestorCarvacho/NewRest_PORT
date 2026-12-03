# SGH 2.1.4c — Departamentos (CRUD)

**Fecha:** 2026-12-03

## Entregable

- `/Configuracion/Departamentos` + `MidDepartamentos`
- SP legado: `DEP_ObtieneDepartamentosByFilter`, `DEP_ObtieneDepartamento`, `DEP_GuardaDepartamento`, `DEP_EliminaDepartamento`
- Reglas `ReglasDepartamento` (nombre obligatorio, división requerida)
- Menú legado `/app/config/departamentos` → Razor (`008_menu_config_departamentos.sql`)

## Regresión

Tras CUD, validar combo departamento en **Solicitud** (`he_sp_solicitud_listar_organizacion`).