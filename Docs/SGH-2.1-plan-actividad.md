# Plan de ejecución — SGH 2.1 (vivo)

Ver épica [`SGH-2.1-maestros-base.md`](SGH-2.1-maestros-base.md). Este archivo registra **progreso** y orden de trabajo.

## Hecho

| ID | Entregable |
|----|------------|
| — | Inventario `maestros-listas-inventario.md` + as-is `DOC_MODULO_*` |
| **2.1.1-SP** | `/Configuracion/Listas` + `MidListas` (plantilla lotes Listas) |
| **2.1.1a** | Atajos lote IdTabla 1, 5–8, 17 (`CatalogosListasLotes`) |
| **2.1.4a** | `/Configuracion/UnidadesNegocio` + `MidUnidadesNegocio` |
| **2.1.2** | `/Empresas/Datos` + `MidEmpresas` + `he_sp_empresa_admin_*` |
| **2.1.4b** | `/Configuracion/Divisiones` + `MidDivisiones` |
| **2.1.4c** | `/Configuracion/Departamentos` + `MidDepartamentos` |
| **2.1.3** | `/Configuracion/AreasEmpresa` + `MidAreasEmpresa` + `he_sp_area_empresa_admin_*` |

## En curso / siguiente

| ID | Acción |
|----|--------|
| **2.1.0** | Volcar `Menus` HOTELDB; aclarar 41 vs 40; spike Empresas EF vs SP |
| **2.1.1b–h** | Resto lotes Listas (misma plantilla) |
| **2.1.5** | QA menú Configuración completo |
| **2.7** | UAT usuarios clave (tras 2.1.5 + despliegue UAT) — ver [`SGH-2.7-validacion-funcional-maestros.md`](SGH-2.7-validacion-funcional-maestros.md) |

## Patrón técnico Listas

Un **Mid** + una **pantalla** parametrizada por `IdTabla` (como legado). Mutaciones: `AD_Global` + `LIS_Guarda*` / `LIS_Elimina*`; lecturas: Dapper sobre mismos SP.