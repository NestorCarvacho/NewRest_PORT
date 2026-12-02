# Módulo: Inventarios de habitación

## 1. Propósito y Descripción General
Registra y consulta inspecciones de inventario por habitación, con fecha, usuario y detalle de ítems. La WEB incluye modo QR, inventarios del usuario, sincronización de pendientes y un informe.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/gestion/inventarioqr/inventarioQR.js`, `misInventarios.js`, `pages/gestion/informe/inventario/informeInventario.js`; `Forms/InventarioForm.js`, `CheckBoxListInventario.js`, `Forms/InformeInventarioForm.js`; `actions/inventarios.js`, `sagas/inventario.js`.
- **Flujo de Navegación / Vistas:** `/app/gestion/inventarioqr`, `/app/gestion/misinventarios`, informe `/app/gestion/informe/inventario` (`components/Layout.js`).
- **Entradas e Interacciones del Usuario:** escanea/accede a habitación, marca el checklist, añade observación por modal, guarda; muestra registros guardados localmente y sincroniza pendientes cuando hay conexión.

## 3. Endpoints API (Backend)
Autorización `[Authorize]`, rol `all` en rutas de `InventariosControllers`.

| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/inventarios?empresaMandanteId=&campamentoId=&usuarioCreacion=&modulo=&piso=&habitacion=&fecha=&page=&limit=` | `InventariosControllers.GetAllInventarios` | Lista paginada; `fecha` se parsea como `dd/MM/yyyy`; retorna metadatos de paginación y `data`. |
| GET | `/api/inventarios/{id}` | `InventariosControllers.GetInventarioById` | Obtiene DTO de inventario; 404 si no existe. |
| POST | `/api/inventarios` | `InventariosControllers.CreateInventario` | Guarda cabecera más datos de detalle enviados en DTO. |
| PUT | `/api/inventarios/{id}` | `InventariosControllers.UpdateInventario` | Actualiza cabecera existente. |
| DELETE | `/api/inventarios/{id}` | `InventariosControllers.DeleteInventario` | Elimina; si hay FK relacionada retorna 409. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `InventarioHabitacion`, `DetalleInventarioHabitacion`, `ItemInventario`; el listado de API se obtiene mediante procedimiento `INF_Inventario`.
- **Operaciones:** lectura/creación/edición/borrado de cabecera y escritura de detalle en creación.
- **Campos Clave / Relaciones:** `InventarioHabitacion.Id`, `HabitacionId`, fecha y usuario de creación; detalle tiene `InventarioHabitacionId`, `ItemInventarioId`, `Valor` booleano y `Observacion` (máx. 200), fecha/usuario de auditoría. Claves foráneas son obligatorias en detalle.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. RN-01: inventario está asociado a una habitación y registra por ítem una respuesta booleana y observación.
2. RN-02: la búsqueda soporta empresa mandante, campamento, usuario, módulo, piso, habitación y fecha; paginación expone índices, totales y flags de siguiente/anterior.
3. RN-03: API requiere inventario válido; obtener/editar/borrar consulta primero el ID. Error FK 547 en borrado se traduce a HTTP 409.
4. RN-04: WEB mantiene inventarios pendientes/offline en almacenamiento local y expone acciones separadas de sincronización; no se debe perder ese flujo al migrar.
