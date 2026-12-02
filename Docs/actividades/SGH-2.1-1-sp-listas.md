# SGH 2.1.1-SP — Plantilla Listas maestras (MVC + Mid)

**Fecha:** 2026-12-02  
**Estado:** Implementado en branch `cursor/sgh-2-1-listas-spike-f10f`

## Entregable

- Página `/Configuracion/Listas` (paridad con legado `/app/config/lista`).
- `MidListas` + `ListasController` → SP `LIS_ObtieneListas`, `LIS_ObtenerListasPorMinera`, `LIS_GuardaItemLista`, `LIS_EliminaItemLista`.
- Mapeo menú `/app/config/lista` → Razor.
- Reglas `ReglasListas` (descripción, IdTabla, minera vía mandante).
- Tests: `ReglasListasTests`, `MidListasTests`, mapeo menú.

## Parámetros

- `IdTabla` inicial por query (`?IdTabla=5`, Origen Reserva).
- Minera resuelta con `Empresas.MineraId` del mandante en sesión.

## Próximo lote

Reutilizar el mismo Mid para cerrar **2.1.1a** (validación regresión Solicitud/Reserva en IdTabla 1, 5–8, 17).