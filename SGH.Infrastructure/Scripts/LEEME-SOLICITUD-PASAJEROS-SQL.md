# SQL — pasajeros solicitud (importación y eliminación bulk)

Ejecutar en **HOTELDB** los archivos modulares (en orden):

1. `Solicitud/Persistence/007_sp_solicitud_asegurar_periodo.sql`
2. `Solicitud/Persistence/008_sp_reserva_finalizar_checkout.sql`
3. `Solicitud/Persistence/009_sp_cargar_pasajero_masivo_core.sql`
4. `Solicitud/Persistence/006_sp_cargar_pasajero.sql`
5. `Solicitud/Persistence/010_tvp_cargar_pasajeros_bulk.sql`
6. `Solicitud/Persistence/011_indexes_importacion_pasajeros.sql` (índices; validar en prod)
7. `Solicitud/Persistence/012_sp_eliminar_pasajeros_bulk.sql`

Opcional: `python3 tools/generar-patch-solicitud-pasajeros.py` concatena lo anterior en  
`Scripts/PATCH_solicitud_pasajeros_bulk.sql` **solo en tu máquina** (no versionado).

Medición: `Scripts/QA_importacion_perf_medicion.sql`.