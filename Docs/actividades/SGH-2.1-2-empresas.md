# SGH 2.1.2 — Empresas (CRUD)

**Fecha:** 2026-12-02

## Entregable

- `/Empresas/Datos` + `MidEmpresas`
- SP nuevo: `he_sp_empresa_admin_listar`, `_obtener`, `_guardar`, `_eliminar` (`SGH.Infrastructure/Empresa/Persistence/001_sp_empresa_admin.sql`)
- Reglas `ReglasEmpresa` (tipo lista IdTabla 3, RN as-is contacto y mandante)
- Menú legado `/app/config/empresa` → Razor

## Regresión

Ejecutar script SP en HOTELDB. `dbo.Empresas` legado no tiene `FechaEdicion` / `UsuarioEdicionId`; los SP no actualizan esas columnas. Validar filtros RUT/nombre/correo y combo tipo/unidad en formulario. Áreas (2.1.3) queda pendiente.