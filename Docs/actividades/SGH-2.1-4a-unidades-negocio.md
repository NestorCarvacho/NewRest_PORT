# SGH 2.1.4a — Unidades de negocio (CRUD)

**Fecha:** 2026-12-02

## Entregable

- `/Configuracion/UnidadesNegocio` + `MidUnidadesNegocio`
- SP legado: `UNG_ObtieneUnidadesNegocio`, `UNG_ObtieneUnidadNegocio`, `UNG_GuardaUnidadNegocio`, `UNG_EliminaUnidadNegocio`
- Regla RN-04 as-is: nombre máx. 9 caracteres (`ReglasUnidadNegocio`)

## Regresión

Tras CUD, validar combos UN en **Solicitud** (`he_sp_solicitud_listar_organizacion`).