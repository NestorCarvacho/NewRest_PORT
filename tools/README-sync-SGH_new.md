# Sincronizar QA hacia `SGH_new`

Volcado del árbol Git de **NewRest_PORT** al repo de despliegue QA **francisco-palacios-newrest/SGH_new** (rama destino acordada). Incluye aplicación, scripts SQL y UI de la iteración QA.

No se copian `.cursor` ni `.vs` (solo desarrollo local / IDE).

**Guía detallada (rama actual):** [`.github/prompts/PASO-SGH_new-observaciones-qa-2026-12-28.md`](../.github/prompts/PASO-SGH_new-observaciones-qa-2026-12-28.md)

| Default | Rama |
|---------|------|
| Origen | `fix/observaciones-qa-2026-12-23` |
| Destino en SGH_new | `fix/observaciones-qa-2026-12-28` |

## Windows

```bat
cd C:\Users\...\source\repos\NewRest_PORT
git checkout fix/observaciones-qa-2026-12-23
git pull
tools\sync-qa-a-SGH_new.bat
```

Variables útiles: `SYNC_SKIP_PUSH=1`, `SYNC_RUN_BUILD=1`, `SYNC_DEST_DIR=...`, `SYNC_COMMIT_PIN=<sha>`.

## Linux / macOS

```bash
cd /ruta/NewRest_PORT
chmod +x tools/sync-qa-a-SGH_new.sh
./tools/sync-qa-a-SGH_new.sh
```

## Después en HOTELDB QA

1. Ejecutar `SGH.Infrastructure/Scripts/HOTELDB_desplegar_todo.sql` (o los parches `.sql` que cambiaron en la tanda).
2. Publicar la web y recargar con Ctrl+F5.