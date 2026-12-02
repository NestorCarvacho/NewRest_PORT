# Módulo: Pasajeros de solicitud

## 1. Propósito y Descripción General
Administra pasajeros asociados a solicitudes de alojamiento: altas, modificaciones, eliminación individual o múltiple, carga masiva y asignación de habitaciones. Incluye también rutas de pasajeros de solicitud de empresa. El controlador usa `api/solicitudes/{solicitudId}/pasajeros`, sin prefijo versionado confirmado.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `src/pages/gestion/solicitudAlojamiento/solicitudDetail.js` (pasajeros en el detalle de solicitud); acciones `src/actions/pasajerosSolicitudAlojamiento.js`, saga `src/sagas/pasajerosSolicitud.js`.
- **Flujo de Navegación / Vistas:** Integrado en `/app/gestion/solicitud/:id`; no se identifica una ruta React independiente para pasajeros.
- **Entradas e Interacciones del Usuario:** Alta/edición/borrado individual, selección para borrado múltiple, carga masiva y asignación de habitaciones; algunas acciones también manejan pasajeros de solicitudes de empresa.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/solicitudes/{solicitudId}/pasajeros` | `PasajerosSolicitudAlojamientoControllers.GetAllPasajerosSolicitudAlojamiento` | Lista pasajeros de solicitud. |
| GET | `/api/solicitudes/{solicitudId}/pasajeros/{pasajeroId}` | `PasajerosSolicitudAlojamientoControllers.GetPasajeroSolicitudAlojamientoById` | Obtiene pasajero. |
| POST | `/api/solicitudes/{solicitudId}/pasajeros` | `PasajerosSolicitudAlojamientoControllers.CreatePasajeroSolicitudAlojamiento` | Crea pasajero. |
| PUT | `/api/solicitudes/{solicitudId}/pasajeros/{pasajeroId}` | `PasajerosSolicitudAlojamientoControllers.UpdatePasajeroSolicitudAlojamiento` | Actualiza pasajero. |
| DELETE | `/api/solicitudes/{solicitudId}/pasajeros/{pasajeroId}` | `PasajerosSolicitudAlojamientoControllers.DeletePasajeroSolicitudAlojamiento` | Elimina pasajero. |
| PUT | `/api/solicitudes/{solicitudId}/pasajeros` | `PasajerosSolicitudAlojamientoControllers.AsignaHabitacionesSolicitud` | Asigna habitaciones a pasajeros. |
| PUT | `/api/solicitudes/{solicitudId}/pasajeros/carga` | `PasajerosSolicitudAlojamientoControllers.CargaMasivaPasajerosPorSolicitud` | Carga pasajeros masivamente. |
| GET | `/api/solicitudes/{solicitudId}/pasajeros/empresa` | `PasajerosSolicitudAlojamientoControllers.GetPasajerosSolicitudEmpresa` | Lista pasajeros de solicitud empresa. |
| POST | `/api/solicitudes/{solicitudId}/pasajeros/empresa` | `PasajerosSolicitudAlojamientoControllers.CreatePasajeroSolicitudEmpresa` | Crea pasajero de solicitud empresa. |
| PUT | `/api/solicitudes/{solicitudId}/pasajeros/empresa/delete-multiple` | `PasajerosSolicitudAlojamientoControllers.DeleteMultiplePasajeroSolicitudEmpresa` | Elimina múltiples pasajeros empresa. |
| PUT | `/api/solicitudes/{solicitudId}/pasajeros/empresa/{pasajeroId}` | `PasajerosSolicitudAlojamientoControllers.UpdatePasajeroSolicitudEmpresa` | Actualiza pasajero empresa. |
| PUT | `/api/solicitudes/{solicitudId}/pasajeros/empresa/carga` | `PasajerosSolicitudAlojamientoControllers.CargaMasivaPasajerosPorSolicitudEmpresa` | Carga pasajeros empresa masivamente. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `PasajerosSolicitudAlojamiento`; relaciones con `SolicitudesAlojamiento` y `Habitaciones`.
- **Operaciones:** Lectura y escritura de pasajeros y asignaciones; baja individual/múltiple; cargas masivas. El repositorio usa procedimientos en creación/actualización/carga y guarda `CheckIn`/`CheckOut` normalizados a fecha local.
- **Campos Clave / Relaciones:** `Id`, `SolicitudAlojamientoId`, `UsuarioPasajeroId`, `CheckIn`, `CheckOut`, `HabitacionId`, auditoría de creación/actualización. La entidad tiene relación de solicitud y habitación nullable.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
- RN-01: Un pasajero pertenece a una solicitud mediante `SolicitudAlojamientoId`; puede estar vinculado a una habitación mediante `HabitacionId`, que es nullable.
- RN-02: Check-in/check-out se convierten a fecha local antes de pasar a los procedimientos del repositorio.
- RN-03: Para tipo de identificador `rut`, la lógica de carga masiva tiene una rama específica; debe conservarse, junto con la condición de resultado que habilita el alta.
- RN-04: Asignación de habitaciones y cargas masivas tienen endpoints propios y flujos independientes; conservar los resultados/errores emitidos por procedimientos asociados.
- RN-05: N/A para reglas de validación adicionales no visibles en los controladores y repositorio consultados.
