# Módulo: Solicitudes de alojamiento

## 1. Propósito y Descripción General
Administra solicitudes de alojamiento y su ciclo de consulta, alta, actualización y eliminación; incluye consultas e informes de solicitudes y endpoints de solicitudes de empresa dentro del mismo controlador. API bajo `api/solicitudes`, sin versión confirmada.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `src/pages/gestion/solicitudAlojamiento/solicitudes.js`, `solicitudNew.js`, `solicitudEdit.js`, `solicitudDetail.js`; solicitudes de empresa en `src/pages/gestion/solicitudEmpresa/solicitudes.js`, `solicitudEmpresaNew.js`, `solicitudEmpresaEdit.js`; acciones/sagas `solicitudesAlojamiento.js`.
- **Flujo de Navegación / Vistas:** `Layout.js`: `/app/gestion/solicitud`, `/app/gestion/solicitud/new`, `/app/gestion/solicitud/:id`, `/app/gestion/solicitud/:id/edit`; empresa: `/app/gestion/solicitudEmpresa/`, `/app/gestion/solicitudEmpresa/new`, `/app/gestion/solicitudEmpresa/:id/edit`. Informe de solicitudes de empresa: `/app/gestion/informe/solicitudEmpresa`.
- **Entradas e Interacciones del Usuario:** Filtros/listado, creación/edición/detalle, eliminación y filtros de informe; el detalle se relaciona con pasajeros y sus asignaciones.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/solicitudes` | `SolicitudesAlojamientoControllers.GetAllSolicitudesAlojamiento` | Lista solicitudes filtradas. |
| GET | `/api/solicitudes/{id}` | `SolicitudesAlojamientoControllers.GetSolicitudAlojamientoById` | Obtiene solicitud. |
| POST | `/api/solicitudes` | `SolicitudesAlojamientoControllers.CreateSolicitudAlojamiento` | Crea solicitud. |
| PUT | `/api/solicitudes/{id}` | `SolicitudesAlojamientoControllers.UpdateSolicitudAlojamiento` | Actualiza solicitud. |
| DELETE | `/api/solicitudes/{id}` | `SolicitudesAlojamientoControllers.DeleteSolicitudAlojamiento` | Elimina solicitud. |
| PUT | `/api/solicitudes/{id}/pasajeros/delete-multiple` | `SolicitudesAlojamientoControllers.DeleteMultiplePasajeroSolicitudAlojamiento` | Elimina pasajeros seleccionados. |
| GET | `/api/solicitudes/informe-solicitud` | `SolicitudesAlojamientoControllers.GetInformeSolicitud` | Consulta informe de solicitudes. |
| POST | `/api/solicitudes/empresa` | `SolicitudesAlojamientoControllers.CreateSolicitudEmpresa` | Crea solicitud de empresa. |
| PUT | `/api/solicitudes/empresa/{id}` | `SolicitudesAlojamientoControllers.UpdateSolicitudEmpresa` | Actualiza solicitud de empresa. |
| GET | `/api/solicitudes/empresa/{id}` | `SolicitudesAlojamientoControllers.GetSolicitudEmpresaById` | Obtiene solicitud de empresa. |
| GET | `/api/solicitudes/empresa/usuario/{id}/ultima` | `SolicitudesAlojamientoControllers.GetUltimaSolicitudEmpresaByUsuario` | Obtiene última solicitud de empresa del usuario. |
| GET | `/api/solicitudes/empresa` | `SolicitudesAlojamientoControllers.GetSolicitudesEmpresa` | Lista solicitudes de empresa. |
| GET | `/api/solicitudes/informe-solicitudes-empresa` | `SolicitudesAlojamientoControllers.GetInformeSolicitudesEmpresa` | Consulta informe de solicitudes de empresa. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `SolicitudesAlojamiento` (DbSet del mismo nombre); `PasajerosSolicitudAlojamiento` en operaciones de eliminación múltiple. Repositorio `SolicitudAlojamientoRepository` ejecuta operaciones de consulta/guardado asociadas y procedimientos para algunas operaciones.
- **Operaciones:** Lectura y escritura de solicitudes, actualización y eliminación; lectura de informes; borrado múltiple de pasajeros en acción relacionada. Solicitudes de empresa se gestionan mediante los endpoints marcados `empresa`.
- **Campos Clave / Relaciones:** La entidad enlaza con campamento y mantiene fechas de check-in/check-out y estado; los pasajeros están relacionados por `SolicitudAlojamientoId`. El contexto declara `DbSet<SolicitudAlojamiento> SolicitudesAlojamiento`.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
- RN-01: Los filtros de estado aceptan `0` como selector sin restringir por estado, o comparan con el estado solicitado.
- RN-02: Las fechas de check-in/check-out se convierten a fecha local antes de pasarse al procedimiento de guardado consultado; preservar fecha sin hora en esa ruta.
- RN-03: Al crear reservas asociadas a una solicitud cuyo estado es `P`, la lógica de reserva cambia la solicitud a `R` (ver módulo Reservas).
- RN-04: El borrado múltiple de pasajeros se expone también en el controlador de solicitudes; conservar la relación entre solicitud y selección de pasajeros.
- RN-05: El detalle de validación/estados de solicitudes está parcialmente encapsulado en procedimientos almacenados; no inferir reglas adicionales fuera de los resultados que devuelve el repositorio.
