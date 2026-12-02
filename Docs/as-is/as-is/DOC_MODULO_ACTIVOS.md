# Módulo: Activos

## 1. Propósito y Descripción General
Catálogo de activos del campamento, con clasificación, características y ubicación física. La gestión web presenta búsqueda y alta/edición en modal.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/configuracion/activo/activos.js`, `ActivoCreateEdit.js`; `Forms/SearchActivoForm.js`, `Forms/ActivoCreateEditForm.js`; acciones API de `activo` en `helpers/api.js`.
- **Flujo de Navegación / Vistas:** `/app/config/activos` (`Layout.js`).
- **Entradas e Interacciones del Usuario:** filtrar por nombre, pabellón, módulo, habitación y usuario; buscar, limpiar, abrir modal para crear/editar y eliminar activo.

## 3. Endpoints API (Backend)
Todos requieren autorización y rol `all`.

| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/activo?usuarioId=&campamentoId=&nombre=&pabellonId=&moduloId=&habitacionId=` | `ActivoController.GetAllAsync` | Lista filtrando por DTO de búsqueda. |
| GET | `/api/activo/{id}` | `ActivoController.GetByIdAsync` | Obtiene por ID. |
| POST | `/api/activo` | `ActivoController.CreateAsync` | Crea activo tras validación. |
| PUT | `/api/activo/{id}` | `ActivoController.UpdateAsync` | Actualiza activo existente. |
| DELETE | `/api/activo/{id}` | `ActivoController.DeleteAsync` | Elimina activo existente. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** entidad EF `Activo` (expuesta como `DbSet<Activo> Activo` en `RepositoryContext`); relacionada con campamento y ubicación.
- **Operaciones:** lectura y CRUD.
- **Campos Clave / Relaciones:** `Id`, `CampamentoId`, `Codigo`, `Nombre`, `Descripcion`, clasificación (ID de lista/texto), `M2`, `PabellonId`, `ModuloId`, `HabitacionId`, modelo, serie, observación y auditoría. Respuesta puede incluir nombres de ubicación/usuario.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. RN-01: mantener ubicación del activo por campamento/pabellón/módulo/habitación y habilitar esos mismos filtros.
2. RN-02: conservar código, descripción, clasificación, superficie (`M2`), modelo, serie y observación.
3. RN-03: solicitudes de creación/actualización deben tener DTO y `ModelState` válidos; al actualizar se comprueba existencia y se responde 404 si falta.
