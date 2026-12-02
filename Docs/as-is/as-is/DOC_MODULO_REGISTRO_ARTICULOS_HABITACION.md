# Módulo: Registro de artículos por habitación

## 1. Propósito y Descripción General
Administra las líneas de un registro de artículos, incluyendo artículo/estado, cantidad, observación y ubicación (pabellón, módulo, habitación); contempla devolución y anulación por línea.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** edición de `pages/gestion/registroArticulo/registroArticuloEdit.js`; `Forms/NewRegistroArticuloHabitacionForm.js`, `SearchRegistroArticuloForm.js`, `SeleccionOpcionArticuloForm.js`; acciones `registrosArticulosHabitacion.js`.
- **Flujo de Navegación / Vistas:** integrada en `/app/gestion/registroarticulos/:id/edit`; no hay ruta React independiente declarada para una línea.
- **Entradas e Interacciones del Usuario:** agregar/editar/eliminar líneas; seleccionar artículo/estado, cantidad, ubicación y sector; registrar devolución o anulación según operación disponible.

## 3. Endpoints API (Backend)
Rutas protegidas con `[Authorize]`, rol `all`.

| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/registro-articulos-habitacion?registroArticuloId={id}` | `RegistroArticuloHabitacionController.GetByArticuloRegistroId` | Lista líneas del encabezado. |
| GET | `/api/registro-articulos-habitacion/{id}` | `RegistroArticuloHabitacionController.GetById` | Obtiene línea. |
| POST | `/api/registro-articulos-habitacion` | `RegistroArticuloHabitacionController.CreateRegistroArticuloHabitacion` | Crea línea mediante procedimiento. |
| PUT | `/api/registro-articulos-habitacion/{id}` | `RegistroArticuloHabitacionController.UpdateRegistroArticuloHabitacion` | Actualiza línea existente. |
| DELETE | `/api/registro-articulos-habitacion/{id}` | `RegistroArticuloHabitacionController.DeleteRegistroArticuloHabitacion` | Elimina línea. |
| PUT | `/api/registro-articulos-habitacion/{id}/devolucion` | `RegistroArticuloHabitacionController.DevolverRegistroArticuloHabitacion` | Registra devolución. |
| PUT | `/api/registro-articulos-habitacion/{id}/anulacion` | `RegistroArticuloHabitacionController.AnularRegistroArticuloHabitacion` | Anula línea. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** entidad lógica `RegistroArticuloHabitacion`; procedimientos `REGARTHAB_RegistroArticulosHabitacionByRegistroArticuloId`, `...ById`, `...Agrega` y `...Modifica`.
- **Operaciones:** lectura y CRUD más devolución/anulación.
- **Campos Clave / Relaciones:** `RegistroArticuloId`; IDs/nombres de ubicación; `ArticuloId`, código/nombre, `ReqDevolucion`; `EstadoArticuloId`, código/nombre; cantidad, próxima fecha de entrega, observación; estado de línea, sector y auditoría. Los vínculos se exponen como campos en el POCO; no se declara navegación EF activa.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. RN-01: cada línea pertenece a un registro (`RegistroArticuloId`) y almacena snapshot de artículo/estado y ubicación.
2. RN-02: cantidad, requisito de devolución, fecha próxima entrega y sector deben preservarse para cada ítem.
3. RN-03: devolución y anulación tienen endpoints propios; no equivalen a borrado.
4. RN-04: la consulta de lista requiere `registroArticuloId`; la creación/modificación se delega a procedimientos `REGARTHAB_*`.
