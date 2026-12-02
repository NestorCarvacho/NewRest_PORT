# Módulo: Ítems de inventario

## 1. Propósito y Descripción General
Administra el catálogo de elementos que se incluyen en el checklist por empresa mandante y estándar de habitación. Cada línea posee nombre, vigencia y auditoría.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/configuracion/itemInventario/itemsInventario.js`, `itemInventarioNew.js`, `itemInventarioEdit.js`; `Forms/NewItemInventarioForm.js`, `CheckBoxListInventario.js`; `actions/itemsInventario.js`, `sagas/itemsInventario.js`.
- **Flujo de Navegación / Vistas:** `/app/config/itemsinventario/standardhabitacion/:id`, `/app/config/itemsinventario/new/:id`, `/app/config/itemsinventario/:id/edit` (`Layout.js`).
- **Entradas e Interacciones del Usuario:** lista vinculada a estándar, alta/edición; búsqueda de ítems también se realiza para configurar detalle de inventario.

## 3. Endpoints API (Backend)
Todos los endpoints requieren autorización y rol `all`.

| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/items-inventario?empresaMandanteId={id}&standardHabitacion={id}` | `ItemsInventarioControllers.GetAllItemsInventario` | Lista los ítems del contexto mandante/estándar. |
| GET | `/api/items-inventario/{id}` | `ItemsInventarioControllers.GetItemInventarioById` | Obtiene vista por ID. |
| POST | `/api/items-inventario` | `ItemsInventarioControllers.CreateItemInventario` | Crea ítem. |
| PUT | `/api/items-inventario/{id}` | `ItemsInventarioControllers.UpdateItemInventario` | Actualiza ítem existente. |
| DELETE | `/api/items-inventario/{id}` | `ItemsInventarioControllers.DeleteItemInventario` | Elimina ítem; dependencias FK producen 409. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `ItemInventario`; `DetalleInventarioHabitacion` referencia el catálogo.
- **Operaciones:** lectura y CRUD.
- **Campos Clave / Relaciones:** `Id`, `Nombre` (obligatorio, máx. 50), `EmpresaMandanteId`, `StandardHabitacionId`, `IsActive`, auditoría; las relaciones de mandante y estándar se exponen como navegaciones.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. RN-01: filtrar lista por `EmpresaMandanteId` y `StandardHabitacionId`; no intercambiar ítems entre estos contextos.
2. RN-02: nombre es obligatorio y tiene máximo de 50 caracteres; conservar el indicador `IsActive`.
3. RN-03: operaciones de alta/edición validan modelo; update/delete detectan ID ausente. El borrado no puede proceder si hay detalle relacionado: API responde 409 ante SQL FK 547.
