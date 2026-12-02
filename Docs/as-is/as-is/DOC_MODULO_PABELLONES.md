# Módulo: Pabellones

## 1. Propósito y Descripción General
Administra pabellones dentro de campamentos, con consulta general, reservables y por empresa, y operaciones de alta, actualización y eliminación. API `api/pabellones`, sin versión confirmada.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `src/pages/configuracion/pabellon/pabellones.js`, `pabellonNew.js`, `pabellonEdit.js`; acciones `src/actions/pabellones.js` y saga `src/sagas/pabellones.js`.
- **Flujo de Navegación / Vistas:** N/A: no se encontró ruta de página para pabellones en `Layout.js` dentro del código consultado.
- **Entradas e Interacciones del Usuario:** Las páginas de configuración identificadas sugieren listado y formularios de creación/edición; disponibilidad de acceso por navegación no queda trazada en Layout.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/pabellones` | `PabellonesControllers.GetAllPabellones` | Lista por filtros de campamento/minera/tipo. |
| GET | `/api/pabellones/reservables` | `PabellonesControllers.GetAllPabellonesReservables` | Lista pabellones reservables. |
| GET | `/api/pabellones/empresa` | `PabellonesControllers.GetAllPabellonesEmpresa` | Lista pabellones por empresa. |
| GET | `/api/pabellones/{id}` | `PabellonesControllers.GetPabellonById` | Obtiene pabellón. |
| POST | `/api/pabellones` | `PabellonesControllers.CreatePabellon` | Crea pabellón. |
| PUT | `/api/pabellones/{id}` | `PabellonesControllers.UpdatePabellon` | Actualiza pabellón. |
| DELETE | `/api/pabellones/{id}` | `PabellonesControllers.DeletePabellon` | Elimina pabellón. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `Pabellones` (DbSet `Pabellones`); relacionadas con `Campamentos`, `Modulos` y tipo de módulo.
- **Operaciones:** Lectura general/por empresa/reservables; creación, actualización y borrado.
- **Campos Clave / Relaciones:** `CampamentoId`, nombre, `TipoModuloId`, observación, área y auditoría; `Pabellon` expone colección de `Modulos`.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
- RN-01: El pabellón pertenece a un campamento y contiene módulos; preservar jerarquía campamento → pabellón → módulo.
- RN-02: La ruta de pabellones reservables y la consulta general son búsquedas distintas y reciben criterios distintos; no fusionar sus filtros.
- RN-03: N/A para restricciones adicionales de reservabilidad no visibles en el controlador/repositorio revisado.
