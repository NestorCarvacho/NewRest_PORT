# Despliegue SQL en un solo archivo (HOTELDB)

## Archivos conglomerado

| Archivo | Uso |
|---------|-----|
| `ejecucionLimpia20261218.sql` | **QA 2026-12-18** — un solo script para instalar o actualizar todos los `he_sp_*` desde cero (recomendado en HOTELDB existente). |
| `HOTELDB_desplegar_todo.sql` | Mismo contenido que el anterior; se regenera junto con él. |

Ambos concatenan los scripts modulares de `SGH.Infrastructure/**/Persistence/` en orden (login → menú → censo → habitación → reserva → solicitud), incluyendo parches incrementales y turnos (T2 parcial).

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

## Qué no incluye

- `Scripts/T2_investigacion_local.sql` (solo consultas de diagnóstico).
- `Scripts/solicitud_diagnostico_habitacion_disponible.sql` (diagnóstico asignación solicitud).

## Asignación de habitaciones (solicitud) — legado vs NewRest

El flujo conserva los SP legados en HOTELDB (`HAB_ObtieneHabitacionesDisponiblesV2`, `SOL_AsignaHabitacionPasajeroSolicitudEmpresa`, `RES_CreaReserva`).

| Paso | Legado (React + API) | NewRest (`he_sp_*`) |
|------|----------------------|---------------------|
| Listado disponibles | `areaEmpresaContratistaId` = grupo de la solicitud + `empresaContratistaId` = empresa del área (`AreasEmpresa.EmpresaId`) | `he_sp_solicitud_habitaciones_disponibles` → V2 con `@grupoEmpresa` y `@empresaContratista=0` (incluye habitaciones de libre uso del grupo; ver comentario en `005_sp_habitaciones_solicitud.sql`). Opcional `@solicitudEmpresaId` si el V2 lo expone. |
| Preasignación | `SOL_AsignaHabitacionPasajeroSolicitudEmpresa` en `PasajerosSolicitudAlojamiento.HabitacionId` antes de generar reservas | Igual vía `he_sp_solicitud_asignar_habitacion` |
| Generar reservas | Tras validar que todos los pasajeros tienen habitación | `he_sp_solicitud_generar_reservas` → `RES_CreaReserva` |

Si una habitación preasignada no aparece en el listado, ejecutar `solicitud_diagnostico_habitacion_disponible.sql`.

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