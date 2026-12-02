# Módulo: Artículos

## 1. Propósito y Descripción General
Catálogo de artículos de entrega, definido por grupo y campamento. `Articulo` incluye código, nombre, vigencia (`IsActive`), indicador de devolución (`ReqDevolucion`) y días para próxima entrega. API: `ArticuloController`; WEB: configuración de artículos.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/configuracion/articulo/articulos.js`, `articuloNew.js`, `articuloEdit.js`; `Forms/NewArticuloForm.js`; acciones `actions/articulos.js`, saga `sagas/articulos.js`.
- **Flujo de Navegación / Vistas:** desde la configuración de grupos, `/app/config/grupoarticulos/:grupoId/articulos`; alta `/new`; edición `/:id/edit` (rutas declaradas en `components/Layout.js`).
- **Entradas e Interacciones del Usuario:** crear/editar artículo y seleccionar grupo; grilla con acciones de edición y baja y acceso a los estados asociados. La consulta utiliza campamento, grupo y filtro `isActive`.

## 3. Endpoints API (Backend)
Todos los endpoints requieren autorización `[Authorize]` y rol `all`.

| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/articulos?campamentoId={id}&grupoId={id}&isActive={0\|1}` | `ArticuloControllers.GetByCampamentoAndGrupo` | Lista por campamento y grupo; `isActive` opcional (omitido = sin filtro). |
| GET | `/api/articulos/codigo?campamentoId={id}&codigo={codigo}&isActive={0\|1}` | `ArticuloControllers.GetByCampamentoAndCodigo` | Búsqueda por código/grupo en campamento. |
| GET | `/api/articulos/{id}` | `ArticuloControllers.GetArticulosById` | Obtiene por ID; 404 si no existe. |
| POST | `/api/articulos` | `ArticuloControllers.CreateArticulo` | Valida DTO/model state y crea. |
| PUT | `/api/articulos/{id}` | `ArticuloControllers.UpdateArticulo` | Valida, busca y actualiza; 404 si no existe. |
| DELETE | `/api/articulos/{id}` | `ArticuloControllers.DeleteArticulo` | Elimina artículo; 404 si no existe. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** entidad `Articulo`; relacionada lógicamente con `GrupoArticulos` y `EstadoArticulo`.
- **Operaciones:** lectura y CRUD.
- **Campos Clave / Relaciones:** `Id`, `GrupoId`, `Codigo`, `Nombre`, `IsActive`, `ReqDevolucion`, `DiasProxEntrega`, campos de auditoría. `Articulo` y sus grupos/estados no aparecen como `DbSet` en `RepositoryContext`; el código no permite asegurar aquí el nombre físico de las tablas ni afirmar que `DELETE` sea lógico.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. RN-01: las consultas del catálogo están acotadas por `campamentoId` y `grupoId`, o por código en el campamento; el filtro de activo es opcional y el API convierte `1` en `true` y otros valores recibidos en `false`.
2. RN-02: el indicador `ReqDevolucion` y `DiasProxEntrega` forman parte del artículo y deben conservarse al entregar y controlar artículos.
3. RN-03: el API rechaza cuerpo nulo o `ModelState` inválido, devuelve 404 en lectura/edición/borrado de ID inexistente y valida existencia antes de actualizar o borrar.
