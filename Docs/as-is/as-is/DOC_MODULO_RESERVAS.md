# Módulo: Reservas

## 1. Propósito y Descripción General
Gestiona reservas de habitaciones: consulta y mantenimiento, alta desde solicitudes, check-in/check-out, cancelación, operaciones masivas y registro de artículos vinculados a una reserva. Los endpoints están bajo `api/reservas`; el código revisado no confirma un prefijo de versión.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `src/pages/gestion/reserva/reservas.js`, `reservaNew.js`, `reservaEdit.js`; acciones `src/actions/reservas.js` y saga `src/sagas/reservas.js`.
- **Flujo de Navegación / Vistas:** `Layout.js` declara `/app/gestion/reserva`, `/app/gestion/reserva/new` y `/app/gestion/reserva/:id/edit`.
- **Entradas e Interacciones del Usuario:** Listado y filtros de reservas; creación/edición, check-in/check-out, cancelación, operaciones masivas y registro/edición de artículos por reserva.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/reservas` | `ReservasControllers.GetAllReservas` | Busca reservas con filtros. |
| GET | `/api/reservas/{id}` | `ReservasControllers.GetReservaById` | Obtiene una reserva. |
| POST | `/api/reservas` | `ReservasControllers.CreateReserva` | Crea una reserva. |
| POST | `/api/reservas/solicitud/{id}` | `ReservasControllers.CreateReservaPorSolicitud` | Genera reservas desde solicitud. |
| PUT | `/api/reservas/{id}` | `ReservasControllers.UpdateReserva` | Actualiza una reserva. |
| DELETE | `/api/reservas/{id}` | `ReservasControllers.CancelReserva` | Cancela reserva. |
| PUT | `/api/reservas/{id}/checkin` | `ReservasControllers.CheckInReserva` | Registra check-in. |
| POST | `/api/reservas/{id}/checkx` | `ReservasControllers.CheckInReservaPorRut` | Registra operación de check-in por RUT. |
| PUT | `/api/reservas/{id}/checkout` | `ReservasControllers.CheckOutReserva` | Registra check-out. |
| PUT | `/api/reservas/operacion-masiva` | `ReservasControllers.OperacionMasivaDeReserva` | Ejecuta operación masiva. |
| POST | `/api/reservas/solicitud/empresa/{id}` | `ReservasControllers.CreateReservaPorSolicitudEmpresa` | Genera reservas desde solicitud de empresa. |
| PUT | `/api/reservas/revertir` | `ReservasControllers.RevierteEstadoReserva` | Revierte estado vía operación de repositorio. |
| GET | `/api/reservas/habitacion/{id}` | `ReservasControllers.ObtieneReservasPorHabitacion` | Lista reservas de habitación. |
| GET | `/api/reservas/getReservasPorRut` | `ReservasControllers.GetReservasPorRutESS` | Busca reservas por RUT para ESS. |
| GET | `/api/reservas/informe-reserva` | `ReservasControllers.GetInformeReserva` | Consulta informe de reservas. |
| GET | `/api/reservas/informe-reservaexcel` | `ReservasControllers.GetInformeAseoReservaExcel` | Exporta informe de reservas/aseo. |
| GET | `/api/reservas/{id}/articulos` | `ReservasControllers.ObtieneArticulosReserva` | Consulta artículos de la reserva. |
| POST | `/api/reservas/{id}/articulos` | `ReservasControllers.CreateArticuloReserva` | Agrega artículo a la reserva. |
| PUT | `/api/reservas/{id}/articulos` | `ReservasControllers.UpdateArticuloReserva` | Actualiza artículo asociado. |
| PUT | `/api/reservas/operacion-masiva-articulo` | `ReservasControllers.OperacionMasivaRegistrarArticuloReserva` | Registra artículos masivamente. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `Reservas` (DbSet `Reservas`); relacionadas: `SolicitudesAlojamiento`, `PasajerosSolicitudAlojamiento`, `Habitaciones`, `Campamentos` y artículos de reserva.
- **Operaciones:** Lectura de reservas, informes y artículos; escritura/actualización de reservas, estados de check-in/out, operaciones masivas y artículos; cancelación por endpoint DELETE. El repositorio también consulta y actualiza datos de habitaciones durante transiciones de reserva.
- **Campos Clave / Relaciones:** La entidad `Reserva` identifica la reserva y relaciona habitación, campamento, solicitud y origen; mantiene estado y fechas de reserva/llegada/salida/check-in/check-out. El contexto declara `DbSet<Reserva> Reservas`.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
- RN-01: El repositorio interpreta estados de búsqueda, incluyendo activa sin check-in (`A`), con check-in sin check-out (`I`), con ambos (`O`), anulada (`N`) y finalizada (`F`), y combina la interpretación del estado con fechas de check-in/out.
- RN-02: Las reservas creadas desde una solicitud actualizan su estado de `P` a `R` en la rama implementada.
- RN-03: `CheckOutReservaAsync` cuenta reservas activas de la habitación con check-in y sin check-out antes de guardar; actualiza la habitación a estado `C` si el conteo es exactamente 1.
- RN-04: Al pasar de reserva activa a finalizada, `UpdateReservaAsync` actualiza la habitación a estado `D` sólo si el conteo previo de reservas activas con check-in y sin check-out es 0.
- RN-05: La reversión de estado y ciertas operaciones masivas se ejecutan mediante procedimientos almacenados; preservar resultados y errores devueltos por ellos.
