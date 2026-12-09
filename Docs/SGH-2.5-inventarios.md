# SGH 2.5 — Inventario de habitaciones

## Alcance implementado

El corte agrega captura QR de inventarios, catálogo de ítems filtrado por mandante y estándar, consulta/listado/detalle/edición/eliminación, inventarios del usuario, sincronización explícita de pendientes locales y generación imprimible de QR. La edición actualiza fecha y detalle dentro de la misma habitación y registra auditoría; conserva ítems históricos inactivos existentes, pero solo permite añadir ítems activos. Los valores `e`, `c`, `h`, `mn`, `pn`, `hn` del QR se serializan en servidor; el JSON recibido solo se usa para leer el identificador de habitación.

Los pendientes se conservan en `localStorage` hasta que el servidor confirma cada guardado. Un fallo de sincronización conserva el registro y deja visible el número y el mensaje de error.

## Despliegue

1. Revisar la estructura real de HOTELDB contra los campos usados por los SP.
2. Ejecutar `SGH.Infrastructure/Inventario/Persistence/001_sp_inventario.sql` en HOTELDB.
3. La infraestructura se registra mediante `services.AddInventarios()` desde `InfrastructureServiceCollectionExtensions.AddInfraestructura`.
4. La ruta `/Inventario/Datos` se mapea desde las entradas heredadas de inventario y usa la política `GestionarInventarios` y la clave de menú `inventarios`.

El módulo no crea tablas: espera `ItemsInventario`, `InventariosHabitacion`, `DetalleInventariosHabitacion`, `Habitaciones`, `Modulos`, `Pabellones` y `Campamentos` existentes. La baja conserva el conflicto FK si existe detalle relacionado.
