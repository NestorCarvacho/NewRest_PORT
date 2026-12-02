# Plan de ejecución — SGH 2.1 (vivo)

Ver épica [`SGH-2.1-maestros-base.md`](SGH-2.1-maestros-base.md). Este archivo registra **progreso** y orden de trabajo.

## Hecho

| ID | Entregable |
|----|------------|
| — | Inventario `maestros-listas-inventario.md` + as-is `DOC_MODULO_*` |
| **2.1.1-SP** | `/Configuracion/Listas` + `MidListas` (plantilla lotes Listas) |

## En curso / siguiente

| ID | Acción |
|----|--------|
| **2.1.0** | Volcar `Menus` HOTELDB; aclarar 41 vs 40; spike Empresas EF vs SP |
| **2.1.1a** | Regresión IdTabla 1, 5–8, 17 |
| **2.1.2–2.1.4** | Empresas, Áreas, UN/DIV/DEP (usar DOC as-is) |
| **2.1.5** | QA menú Configuración completo |

## Patrón técnico Listas

Un **Mid** + una **pantalla** parametrizada por `IdTabla` (como legado). Mutaciones: `AD_Global` + `LIS_Guarda*` / `LIS_Elimina*`; lecturas: Dapper sobre mismos SP.