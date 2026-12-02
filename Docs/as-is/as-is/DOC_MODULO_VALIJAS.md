# Módulo: Valijas

## 1. Propósito y Descripción General
Registra y consulta recepción de valijas y los ítems asociados, y entrega consultas de control. La lógica principal de persistencia no usa una entidad `Valija` EF visible: se delega a `ValijaRepository` y procedimientos `VLJ_*`.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/gestion/controlValija/valijas.js`, `ValijaNew.js`, `ValijaEdit.js`; `Forms/NewValijaForm.js`, `SearchItemsValijaForm.js`, `NewItemValijaForm.js`.
- **Flujo de Navegación / Vistas:** `/app/gestion/controlvalijas`, `/new`, `/:id/edit` (`Layout.js`).
- **Entradas e Interacciones del Usuario:** buscar valijas/ítems, recibir valija, editar datos y administrar lista de ítems mediante modal; desde valija se inicia el flujo de entrega.

## 3. Endpoints API (Backend)
Todos los endpoints del controlador requieren autorización y rol `all`.

| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| POST | `/api/valijas` | `ValijasControllers.CreateValija` | Guarda valija; resultado positivo responde 200, si no 422. |
| PUT | `/api/valijas/{id}` | `ValijasControllers.UpdateValija` | Actualiza valija; resultado no positivo responde 422. |
| GET | `/api/valijas/{id}` | `ValijasControllers.GetValijaById` | Consulta por ID. |
| POST | `/api/valijas/{id}/items` | `ValijasControllers.CreateItemValijaEmpresa` | Agrega ítem a valija. |
| GET | `/api/valijas/{id}/items` | `ValijasControllers.GetItemsValija` | Lista ítems. |
| PUT | `/api/valijas/{id}/items/delete-multiple` | `ValijasControllers.DeleteMultipleItemsValijaEmpresa` | Elimina varios ítems. |
| GET | `/api/valijas/informe-control-valija?{filtros}` | `ValijasControllers.GetInformeControlValija` | Consulta informe de control. |
| GET | `/api/valijas/control-items-valija?{filtros}` | `ValijasControllers.GetControlItemsValija` | Control/listado de ítems. |
| GET | `/api/valijas` | `ValijasControllers.CreateEntregaItemsValija` | El controlador coloca `[HttpGet()]` inmediatamente antes de los atributos de `CreateEntregaItemsValija`; por ello el código también mapea ese método a GET sin raíz, aunque el método está escrito como creación de entrega y requiere cuerpo. No se encontró una acción de listado raíz distinta. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** DTOs `ValijaDto`, `ItemValijaFindDto`, `ValijaForCreationDto` y relacionados; repositorio invoca `VLJ_GuardaValija`, `VLJ_ObtieneValija`, `VLJ_GuardaItemValija`, `VLJ_ObtieneItemsValija`, `VLJ_EliminaItemValija`, `VLJ_ObtieneControlItemsValija`.
- **Operaciones:** lectura, creación/edición de valija y CRUD de ítems/control.
- **Campos Clave / Relaciones:** relación valija–ítem expresada por ID en DTO y ruta `/{id}/items`; el código consultado no incluye entidades/tablas físicas de valija e ítem ni esquema de los DTO completo. La entidad `Lista` es lookup general, no evidencia suficiente para atribuirla como tabla de valijas.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. RN-01: alta/edición de valija y alta/baja múltiple de ítems se ejecutan por separado.
2. RN-02: respuestas de alta/actualización dependen del valor `resultado` devuelto por procedimiento: positivo => 200; no positivo => 422.
3. RN-03: conservar las consultas separadas para informe de control y control de ítems.
4. RN-04: existe una asociación de atributos GET raíz con `CreateEntregaItemsValija`; documentar como comportamiento/posible anomalía del código actual, no como una lista funcional independiente.
