# Módulo: Estados de artículo

## 1. Propósito y Descripción General
Catálogo de estados disponibles para cada artículo. La entidad `EstadoArticulo` vincula un estado a `ArticuloId`, guarda código/nombre/descripción y tiene vigencia propia (`IsActive`).

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/configuracion/articuloEstado/articuloEstados.js`, `articuloEstadoNew.js`, `articuloEstadoEdit.js`; formularios `Forms/NewArticuloEstadoForm.js`; saga `sagas/articuloEstados.js`.
- **Flujo de Navegación / Vistas:** bajo artículo: `/app/config/grupoarticulos/:grupoId/articulos/:articuloId/estados`, `/new`, `/:id/edit` (`Layout.js`).
- **Entradas e Interacciones del Usuario:** listado filtrado por artículo/vigencia, alta, edición y baja; se accede desde la gestión del artículo.

## 3. Endpoints API (Backend)
Autorización requerida en todos los endpoints; rol `all`.

| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/articulo-estados?articuloId={id}&isActive={0\|1}` | `EstadoArticuloControllers.GetByGrupo` | Lista estados del artículo; `isActive` opcional. |
| GET | `/api/articulo-estados/{id}` | `EstadoArticuloControllers.GetArticulosById` | Obtiene estado por ID. |
| POST | `/api/articulo-estados` | `EstadoArticuloControllers.CreateEstadoArticulo` | Crea tras validación del DTO/model state. |
| PUT | `/api/articulo-estados/{id}` | `EstadoArticuloControllers.UpdateEstadoArticulo` | Actualiza estado existente. |
| DELETE | `/api/articulo-estados/{id}` | `EstadoArticuloControllers.DeleteEstadoArticulo` | Elimina estado existente. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** entidad lógica `EstadoArticulo`, vinculada por `ArticuloId` a `Articulo`.
- **Operaciones:** lectura y CRUD.
- **Campos Clave / Relaciones:** `Id`, `ArticuloId`, `Codigo`, `Nombre`, `Descripcion`, `IsActive` y auditoría. No hay `DbSet<EstadoArticulo>` en `RepositoryContext`; el nombre físico de tabla no está demostrado por el modelo consultado.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. RN-01: cada estado consultado está asociado a un `articuloId`; mantener filtro opcional de vigencia (`null` no filtra, `1` activo, cualquier otro entero recibido inactivo).
2. RN-02: conservar código, nombre, descripción y vigencia del estado.
3. RN-03: alta/edición rechaza DTO nulo o inválido; lectura, actualización y borrado verifican existencia y responden 404 si no existe.
