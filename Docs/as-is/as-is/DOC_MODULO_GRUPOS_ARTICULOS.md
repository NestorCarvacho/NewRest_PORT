# Módulo: Grupos de artículos

## 1. Propósito y Descripción General
Agrupa el catálogo de artículos por campamento. `GrupoArticulos` contiene `CampamentoId`, código, nombre y `IsActive`; los artículos referencian al grupo.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/configuracion/grupoArticulos/grupoArticulos.js`; `Forms/NewGrupoArticulosForm.js`; acciones `actions/grupoArticulos.js`, saga `sagas/grupoArticulos.js`.
- **Flujo de Navegación / Vistas:** lista `/app/config/grupoarticulos`; alta `/new/:campamentoId`; edición `/:id/edit`; desde la fila se abre el catálogo de artículos del grupo (`Layout.js`).
- **Entradas e Interacciones del Usuario:** filtra por campamento y vigencia; alta/edición/borrado y navegación a artículos del grupo.

## 3. Endpoints API (Backend)
Todos requieren `[Authorize]` y rol `all`.

| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/grupo-articulos?campamentoId={id}&isActive={0\|1}` | `GrupoArticulosControllers.GetByCampamento` | Lista por campamento; vigencia opcional. |
| GET | `/api/grupo-articulos/{id}` | `GrupoArticulosControllers.GetGrupoArticulosById` | Obtiene grupo por ID. |
| POST | `/api/grupo-articulos` | `GrupoArticulosControllers.CreateGrupoArticulos` | Crea grupo. |
| PUT | `/api/grupo-articulos/{id}` | `GrupoArticulosControllers.UpdateGrupoArticulos` | Actualiza grupo existente. |
| DELETE | `/api/grupo-articulos/{id}` | `GrupoArticulosControllers.DeleteGrupoArticulos` | Elimina grupo existente. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** entidad `GrupoArticulos`; relación lógica 1:N con `Articulo` vía `Articulo.GrupoId`.
- **Operaciones:** lectura y CRUD.
- **Campos Clave / Relaciones:** `Id`, `CampamentoId`, `Codigo`, `Nombre`, `IsActive` y campos de auditoría. No hay `DbSet<GrupoArticulos>` en `RepositoryContext`, por lo que no se confirma nombre físico de tabla.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. RN-01: las listas están limitadas al campamento solicitado y pueden filtrar por `IsActive`.
2. RN-02: `Articulo.GrupoId` identifica el grupo padre; se navega desde grupo a artículos asociados.
3. RN-03: alta/edición requiere DTO y `ModelState` válido; update/delete primero resuelven el ID y retornan 404 si no existe.
