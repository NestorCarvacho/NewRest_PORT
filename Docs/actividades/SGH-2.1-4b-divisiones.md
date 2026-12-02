# SGH 2.1.4b — Divisiones (CRUD)

**Fecha:** 2026-12-02

## Entregable

- `/Configuracion/Divisiones` + `MidDivisiones`
- SP legado: `DIV_ObtieneDivisionesByFilter`, `DIV_ObtieneDivision`, `DIV_GuardaDivision`, `DIV_EliminaDivision`
- Reglas `ReglasDivision` (nombre obligatorio, unidad de negocio requerida)
- Menú legado `/app/config/divisiones` → Razor

## Regresión

Tras CUD, validar combos división en **Solicitud** (`he_sp_solicitud_listar_organizacion`).