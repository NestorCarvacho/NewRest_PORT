# Despliegue SQL en un solo archivo (HOTELDB)

## Archivo

`HOTELDB_desplegar_todo.sql` — concatena todos los scripts modulares de `SGH.Infrastructure/**/Persistence/` en el orden correcto (login → menú → censo → habitación → reserva → solicitud), incluyendo parches incrementales y turnos (T2 parcial).

## Cómo ejecutar

**SSMS:** conectar a la instancia, `USE HOTELDB`, abrir `HOTELDB_desplegar_todo.sql` y ejecutar (F5).

**sqlcmd:**

```bash
sqlcmd -S localhost -d HOTELDB -E -i SGH.Infrastructure/Scripts/HOTELDB_desplegar_todo.sql
```

Ajustá `-S`, autenticación (`-U`/`-P`) y nombre de base si no es `HOTELDB`.

## Regenerar el archivo

Tras cambiar cualquier `.sql` en `Persistence/`:

```bash
python3 tools/generar-hotldb-desplegar-todo.py
```

Commiteá el `.sql` generado si querés que quien haga pull ejecute la versión actual sin correr Python.

## Parche solo pasajeros (import / eliminar bulk)

Si la base ya tiene solicitud y solo actualizás importación o eliminación en lote:

```bash
python3 tools/generar-patch-solicitud-pasajeros.py
```

→ `PATCH_solicitud_pasajeros_bulk.sql` (ver también `LEEME-SOLICITUD-PASAJEROS-SQL.md`).

## Qué no incluye

- `**/20261120_*.sql` (bundles equivalentes; redundantes con `001` + incrementales).
- `001_sp_login_borrador.sql`
- `Scripts/T2_investigacion_local.sql` (solo consultas de diagnóstico).

## Después del script

Recargar la aplicación. El catálogo de solicitud en el navegador puede cachearse ~5 minutos.

## Error al anular reserva finalizada (51025)

Si al pulsar **Anular reserva** en una fila **finalizada (F)** aparece  
`(51025) La reserva ya está anulada o finalizada.`, la base aún tiene el procedimiento antiguo.

Ejecutar solo:

`PATCH_anular_reserva_finalizada_51025.sql`

(o `Reserva/Persistence/003_sp_reserva_anular.sql`).

La aplicación (.NET) ya permite anular **F**; el bloqueo venía del SQL legacy.

## Catálogo habitación (historial reserva)

Si el filtro solo lista oficinas, ejecutar  
`PATCH_reserva_catalogo_habitaciones_historial.sql` (o el bundle completo).