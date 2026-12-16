# Sincronizar QA hacia `SGH_new`

Volcado del árbol Git de **NewRest_PORT** (rama `fix/observaciones-qa-2026-12-16`) al repo de despliegue QA **francisco-palacios-newrest/SGH_new** (misma rama). Incluye habitaciones, solicitudes, scripts SQL y UI de la iteración QA (incluye el trabajo que antes vivía en ramas `cursor/*` de este repo).

No se copian `.cursor` ni `.vs` (solo desarrollo local / IDE).

## Windows

```bat
cd C:\Users\...\source\repos\NewRest_PORT
git checkout fix/observaciones-qa-2026-12-16
git pull
tools\sync-qa-a-SGH_new.bat
```

Variables útiles: `SYNC_SKIP_PUSH=1`, `SYNC_RUN_BUILD=1`, `SYNC_DEST_DIR=...`.

## Linux / macOS

```bash
cd /ruta/NewRest_PORT
chmod +x tools/sync-qa-a-SGH_new.sh
./tools/sync-qa-a-SGH_new.sh
```

## Después en HOTELDB QA

1. Parche recomendado: `SGH.Infrastructure/Scripts/QA_HOTELDB_conglomerado_2026-12-16.sql`
2. O scripts modulares bajo `SGH.Infrastructure/*/Persistence/` (orden en `Docs/datos/hoteldb-scripts-orden-ejecucion.md`).
3. Publicar la web y recargar con Ctrl+F5.

## Rama fuente vs `cursor/qa-reserva-habitacion-c73a`

Use siempre **`fix/observaciones-qa-2026-12-16`**: es la rama de integración QA y contiene los commits de reserva/habitación más los fixes posteriores (género, `empresaContratista=0`, tarjetas de asignación, etc.).