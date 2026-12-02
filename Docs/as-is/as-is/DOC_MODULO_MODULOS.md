# Módulo: Módulos

## 1. Propósito y Descripción General
Administra módulos dentro de pabellones y permite listar por pabellón/campamento/minera/tipo, consultar detalle y realizar altas, modificaciones y eliminaciones. API `api/modulos`, sin versión confirmada.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `src/pages/configuracion/modulo/modulos.js`, `moduloNew.js`, `moduloEdit.js`; acciones `src/actions/modulos.js`, saga `src/sagas/modulos.js`.
- **Flujo de Navegación / Vistas:** `Layout.js` declara `/app/config/modulo`, `/app/config/modulo/new`, `/app/config/modulo/:id/edit`.
- **Entradas e Interacciones del Usuario:** Listado filtrado, alta/edición y eliminación de módulo.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/modulos` | `ModulosControllers.GetAllModulos` | Lista módulos por criterios de ubicación/tipo. |
| GET | `/api/modulos/{id}` | `ModulosControllers.GetModuloById` | Obtiene módulo. |
| POST | `/api/modulos` | `ModulosControllers.CreateModulo` | Crea módulo. |
| PUT | `/api/modulos/{id}` | `ModulosControllers.UpdateModulo` | Actualiza módulo. |
| DELETE | `/api/modulos/{id}` | `ModulosControllers.DeleteModulo` | Elimina módulo. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `Modulos` (DbSet `Modulos`); relacionados con `Pabellones` y `Habitaciones`.
- **Operaciones:** Lectura filtrada, alta, actualización y borrado mediante `ModuloRepository`.
- **Campos Clave / Relaciones:** `Id`, `Nombre`, `PabellonId`, observación y auditoría; `Modulo` expone colección de habitaciones.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
- RN-01: Un módulo pertenece a un pabellón (`PabellonId`) y agrupa habitaciones; conservar la relación en filtros y persistencia.
- RN-02: El listado filtra por pabellón/campamento/minera/tipo de pabellón según parámetros del repositorio.
- RN-03: N/A para validaciones adicionales de formato o unicidad no observadas en los métodos consultados.
