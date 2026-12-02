# Módulo: Departamentos, divisiones y unidades de negocio

## 1. Propósito y Descripción General
Consulta y mantiene la estructura de organización usada para clasificar empresas por unidad de negocio, división y departamento.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/configuracion/departamento/departamentos.js`, `divisiones.js`, `unidadesNegocio.js`; `SearchDepartamentoForm.js`, `SeleccionDepartamentoCreateEditForm.js`, `SearchDivisionForm.js`, `SeleccionDivisionCreateEditForm.js`, `SearchUnidadNegocioForm.js`, `SeleccionUnidadNegocioCreateEditForm.js`.
- **Flujo de Navegación / Vistas:** `/app/config/departamentos`, `/app/config/divisiones`, `/app/config/unidadesNegocio`.
- **Entradas e Interacciones del Usuario:** Listado y filtrado por unidad/división, minera, nombre y estado según cada pantalla; formularios de alta/edición donde se habilitan.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/departamentos` | `DepartamentoControllers.GetDepartamentos` | Lista departamentos. |
| GET | `/api/departamentos/filter` | `DepartamentoControllers.GetDepartamentosByFilter` | Filtra departamentos. |
| GET | `/api/departamentos/{id}` | `DepartamentoControllers.GetDepartamentoById` | Obtiene departamento. |
| POST | `/api/departamentos` | `DepartamentoControllers.CreateDepartamento` | Crea departamento. |
| PUT | `/api/departamentos/{id}` | `DepartamentoControllers.UpdateDepartamento` | Actualiza departamento. |
| DELETE | `/api/departamentos/{id}` | `DepartamentoControllers.DeleteDepartamento` | Elimina departamento. |
| GET | `/api/divisiones` | `DivisionControllers.GetDivisiones` | Lista divisiones. |
| GET | `/api/divisiones/filter` | `DivisionControllers.GetDivisionesByFilter` | Filtra divisiones. |
| GET | `/api/divisiones/{id}` | `DivisionControllers.GetDivisionById` | Obtiene división. |
| POST | `/api/divisiones` | `DivisionControllers.CreateDivision` | Crea división. |
| PUT | `/api/divisiones/{id}` | `DivisionControllers.UpdateDivision` | Actualiza división. |
| DELETE | `/api/divisiones/{id}` | `DivisionControllers.DeleteDivision` | Elimina división. |
| GET | `/api/unidades-negocio` | `UnidadNegocioControllers.GetUnidadesNegocio` | Lista unidades de negocio. |
| GET | `/api/unidades-negocio/{id}` | `UnidadNegocioControllers.GetUnidadNegocioById` | Obtiene unidad de negocio. |
| POST | `/api/unidades-negocio` | `UnidadNegocioControllers.CreateUnidadNegocio` | Crea unidad de negocio. |
| PUT | `/api/unidades-negocio/{id}` | `UnidadNegocioControllers.UpdateUnidadNegocio` | Actualiza unidad de negocio. |
| DELETE | `/api/unidades-negocio/{id}` | `UnidadNegocioControllers.DeleteUnidadNegocio` | Elimina unidad de negocio. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `UnidadesNegocio` (`UnidadNegocio`). El contexto no declara `DbSet` para departamento o división; el acceso se realiza mediante proyecciones y procedimientos.
- **Operaciones:** Lecturas mediante `DEP_ObtieneDepartamentos`, `DEP_ObtieneDepartamentosByFilter`, `DEP_ObtieneDepartamento`, `DIV_ObtieneDivisiones`, `DIV_ObtieneDivision`, `DIV_ObtieneDivisionesByFilter`, `UNG_ObtieneUnidadesNegocio` y `UNG_ObtieneUnidadNegocio`; altas/cambios/bajas se ejecutan en los repositorios. No se exponen aquí las tablas físicas que usan los procedimientos.
- **Campos Clave / Relaciones:** Unidad de negocio tiene `Id` y `Nombre`; las consultas de departamentos/divisiones reciben filtros de unidad de negocio, división, minera y estado.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. **RN-01:** La jerarquía se filtra por unidad de negocio y división; departamento/división también admiten minera y estado activo en sus consultas de filtro.
2. **RN-02:** Los endpoints administrativos requieren autorización y rol `all`, y las operaciones de alta/edición validan el modelo recibido.
3. **RN-03:** Las operaciones de alta, edición y baja de departamentos devuelven `422` cuando el repositorio informa resultado no exitoso.
4. **RN-04:** El modelo `UnidadNegocio.Nombre` es obligatorio y tiene longitud máxima de 9 caracteres.
