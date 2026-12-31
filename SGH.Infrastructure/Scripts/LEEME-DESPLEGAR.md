# Despliegue SQL HOTELDB (modular)

La **evidencia** y la fuente para ejecutar cambios están en  
`SGH.Infrastructure/<Módulo>/Persistence/*.sql`.  
No se versionan archivos `.sql` concatenados en esta carpeta.

## Orden sugerido (instalación o actualización completa)

Ejecutar en SSMS/sqlcmd, en este orden (misma lista que `tools/generar-hotldb-desplegar-todo.py`):

1. `Cuenta/Persistence/001_sp_login.sql`
2. `Cuenta/Persistence/002_sp_login_passwordv2_dual.sql`
3. `Navegacion/Persistence/001_sp_menu.sql` … `005_menusperfil_tipos_cama_por_perfil.sql`
4. `Censo/Persistence/001_sp_censo.sql`, `005_sp_censo_qr.sql` (si guardar QR falla por `@CodigoCama`: `006_patch_restaurar_he_sp_censo_guardar.sql`)
5. `Habitacion/Persistence/001_sp_habitacion.sql` … `007_sp_habitacion_resolver_nombre.sql`
6. `Reserva/Persistence/001_sp_reserva.sql` … `010_sp_turno_disponibilidad.sql`
7. `Solicitud/Persistence/001_sp_solicitud.sql` … `005_sp_habitaciones_solicitud.sql`
8. `Solicitud/Persistence/009_sp_solicitud_buscar_listado.sql`
9. Parche pasajeros import/eliminación bulk: ver `LEEME-SOLICITUD-PASAJEROS-SQL.md`

Solo cambió un módulo: ejecutar los `.sql` de ese módulo que hayas modificado.

## Un solo archivo local (opcional)

Si necesitás un único `.sql` para sqlcmd:

```bash
python3 tools/generar-hotldb-desplegar-todo.py
```

Genera **`HOTELDB_desplegar_todo.sql` en esta carpeta** (archivo local; no commitear).  
Parche solo pasajeros: `python3 tools/generar-patch-solicitud-pasajeros.py` → `PATCH_solicitud_pasajeros_bulk.sql`.

## Scripts que sí viven en `Scripts/` (no duplican Persistence)

- `QA_importacion_perf_medicion.sql` — plantilla de medición
- `solicitud_diagnostico_habitacion_disponible.sql` — diagnóstico
- `T2_investigacion_local.sql` — consultas locales

## Errores conocidos (usar módulo Persistence)

| Síntoma | Ejecutar |
|--------|----------|
| Censo `guardarqr` / `he_sp_censo_guardar` exige `@CodigoCama` | `Censo/Persistence/006_patch_restaurar_he_sp_censo_guardar.sql` o `001_sp_censo.sql` |
| Usuarios: orden de columnas en grilla | `Seguridad/Persistence/001_sp_seguridad_admin.sql` (`@OrdenColumna`, `@OrdenAsc`) |
| Anular reserva finalizada (51025) | `Reserva/Persistence/003_sp_reserva_anular.sql` |
| Catálogo habitación historial reserva | `Reserva/Persistence/001_sp_reserva.sql` (procedimiento catálogo actualizado) |

Tras cambios SQL, recargar la aplicación.