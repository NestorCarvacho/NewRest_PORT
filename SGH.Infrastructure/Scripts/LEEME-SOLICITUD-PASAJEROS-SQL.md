# SQL — pasajeros solicitud (importación y eliminación bulk)

## Fuente de verdad (evidencia por módulo)

Ejecutar o revisar en **`Solicitud/Persistence/`**, en este orden para el parche de import/eliminación:

1. `007_sp_solicitud_asegurar_periodo.sql`
2. `008_sp_reserva_finalizar_checkout.sql`
3. `009_sp_cargar_pasajero_masivo_core.sql`
4. `006_sp_cargar_pasajero.sql`
5. `010_tvp_cargar_pasajeros_bulk.sql`
6. `011_indexes_importacion_pasajeros.sql` (índices; validar en prod)
7. `012_sp_eliminar_pasajeros_bulk.sql`

El resto del módulo solicitud (`001`–`005`, `002_sp_pasajeros_solicitud`, `009_sp_solicitud_buscar_listado`, etc.) son los scripts modulares habituales.

## Un solo archivo en QA (parche incremental)

Tras cambiar los `.sql` modulares:

```bash
python3 tools/generar-patch-solicitud-pasajeros.py
```

Genera **`PATCH_solicitud_pasajeros_bulk.sql`** (no reemplaza una instalación desde cero).

## Instalación completa HOTELDB

Ver `LEEME-DESPLEGAR.md` y `HOTELDB_desplegar_todo.sql` (`python3 tools/generar-hotldb-desplegar-todo.py`).

## Medición

`QA_importacion_perf_medicion.sql` — plantilla para `STATISTICS TIME` sobre `he_sp_solicitud_cargar_pasajeros_bulk`.