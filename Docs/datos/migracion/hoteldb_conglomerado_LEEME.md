# Script único HOTELDB para DBA

## Archivo a ejecutar

**`hoteldb_conglomerado_desde_cero.sql`**

- Un solo archivo, UTF-8.
- Orden: extensiones de tabla (CREATE / ALTER / FK) y luego `CREATE OR ALTER PROCEDURE` `he_sp_*`.
- Sin comentarios explicativos; solo bloques de **auditoría** dentro de algunos SP (`author`, `date`, `description`).
- Idempotente donde aplica (`IF COL_LENGTH`, `IF OBJECT_ID`, `CREATE OR ALTER`).

## Pasos (SSMS o sqlcmd)

1. Respaldo de **HOTELDB**.
2. Confirmar que la base **legado** ya existe (tablas `Habitaciones`, `Campamentos`, `Usuarios`, procedimientos `SOL_*`, `HAB_*`, `USU_*`, etc.). Este script **no** instala HOTELDB desde cero.
3. Abrir `hoteldb_conglomerado_desde_cero.sql`.
4. Ejecutar **todo** el archivo (el script abre con `USE [HOTELDB];`).

## Contenido (28 bloques, `GO` entre lotes)

Login y columnas en `Usuarios` · Menú · Censo y Censo QR · Reserva (listado, anular, reversar, masivo) · Habitación (tablas `Banos`/`Camas`/`TipoCama`, columnas en `Habitaciones`/`Camas`, SP habitación/baño/cama) · Solicitud (alta, pasajeros, habitaciones, generar reservas, importación) · Menús configuración habitaciones/baños/tipos cama.

## Qué **no** trae este archivo

- Renombres `sp_*` → `he_sp_*`, sinónimos, inventarios (`he_sp_renombrar_*.sql`, etc.).
- Creación del esquema legado completo.

Orden detallado por archivo fuente del equipo de desarrollo: `Docs/datos/hoteldb-scripts-orden-ejecucion.md`.