# Conglomerado HOTELDB — un solo archivo

## Archivo generado

| Artefacto | Uso |
|-----------|-----|
| `hoteldb_conglomerado_desde_cero.sql` | DDL idempotente (CREATE TABLE, `ALTER TABLE`, FK) + `CREATE OR ALTER` de todos los `he_sp_*` del repo, en orden. **Sin comentarios** salvo bloques de **auditoría** (`author` / `date` / `description`). |
| `../../tools/generar-conglomerado-hoteldb.py` | Regenerar tras cambiar cualquier `.sql` en `SGH.Infrastructure/**/Persistence/`. |

```bash
python3 tools/generar-conglomerado-hoteldb.py
```

## Qué no incluye

- **Base legado completa**: no crea `Campamentos`, `Habitaciones` originales, ni procedimientos `SOL_*` / `HAB_*` / `USU_*`. Deben existir antes (HOTELDB clásico).
- Scripts de **migración de nombres** (`he_sp_renombrar_*.sql`, sinónimos, inventarios).
- Lote puntual `20261123_modificaciones.sql` (ya absorbido en los `001_*` actuales del repo, salvo despliegues QA viejos).

## Ejecución

1. Respaldar HOTELDB.
2. SSMS o sqlcmd contra la misma base que `ConnectionStrings:Hoteldb`.
3. Ejecutar **`hoteldb_conglomerado_desde_cero.sql`** completo (UTF-8).

El script es **re-ejecutable** en la medida en que lo son los originales (`IF COL_LENGTH`, `CREATE OR ALTER`, `IF OBJECT_ID`).

## Orden interno (28 lotes)

Coincide con `Docs/datos/hoteldb-scripts-orden-ejecucion.md` §1, más Censo QR, reserva anular/reversar/masivo, importación solicitud y menús configuración.

## Auditoría en producción

Las plantillas del repo pueden traer solo algunos bloques `author` / `date` / `description`. En HOTELDB autoritativo conviene alinear con `Docs/datos/hoteldb-sp-auditoria-workflow.md` y volver a exportar el conglomerado si se pega el script auditado desde SSMS (regenerar o editar fuentes en `Persistence/`).