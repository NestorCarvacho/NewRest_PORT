# Sincronizar QA hacia `SGH_new`

Volcado del árbol Git de **NestorCarvacho/NewRest_PORT** (rama `observacion-qa-2026-12-18`) al repo de despliegue QA **francisco-palacios-newrest/SGH_new** (rama `fix/observaciones-qa-2026-12-21`).

Incluye solicitudes (habitaciones por empresa / grupos del mandante), habitación, censo, scripts SQL y UI de la iteración QA del 18-dic.

No se copian `.cursor` ni `.vs` (solo desarrollo local / IDE).

## Windows

```bat
cd C:\Users\...\source\repos\NewRest_PORT
git checkout observacion-qa-2026-12-18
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

Variables: `SYNC_SOURCE_BRANCH`, `SYNC_DEST_BRANCH`, `SYNC_DEST_DIR`, `SYNC_SKIP_PUSH=1`.

## Rama espejo en NewRest_PORT

Para comparar con el mismo nombre que en `SGH_new` existe **`fix/observaciones-qa-2026-12-21`** en NewRest_PORT (mismo commit que `observacion-qa-2026-12-18`).

## Después en HOTELDB QA

1. Script limpio de la rama: `SGH.Infrastructure/Scripts/ejecucionLimpia20261218.sql`
2. O parche mínimo: `SGH.Infrastructure/Solicitud/Persistence/005_sp_habitaciones_solicitud.sql` y catálogo (`002`, `001`, `009` según lo ya aplicado).
3. Publicar la web y recargar con Ctrl+F5.

## Permisos

El push a `francisco-palacios-newrest/SGH_new` debe hacerse desde una máquina con credenciales con acceso de escritura (el agente en la nube no tiene ese remoto).