# Módulo: Informes de disponibilidad y ocupabilidad

## 1. Propósito y Descripción General
Expone las vistas/reportes de disponibilidad y ocupabilidad de habitaciones, mapa/calendario de habitaciones, informe de reservas y consultas de ocupación del censo. Los datos se obtienen mediante controladores de Habitaciones, Censos y Reservas; no hay controlador independiente de reportes de alojamiento.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `src/pages/gestion/informe/disponibilidad/informeDisponibilidad.js`, `informe/habitacion/habitaciones.js`, `informe/mapahabitaciones/mapaHabitaciones.js`, `informe/mapahabitaciones/calendarioHabitacion.js`, `informe/censo/informeCenso.js`, `informe/powerBi/informeOcupabilidadCenso.js`, `informe/informeReserva/informeReserva.js`.
- **Flujo de Navegación / Vistas:** Rutas confirmadas en `Layout.js`: `/app/gestion/informe/disponibilidad`, `/app/gestion/informe/ocupabilidad`, `/app/gestion/informe/mapahabitaciones`, `/app/gestion/informe/mapahabitaciones/:id`, `/app/gestion/informe/habitacion`, `/app/gestion/informe/censo`, `/app/gestion/informe/reserva`.
- **Entradas e Interacciones del Usuario:** Filtros por fechas, empresa, campamento, ubicación, tipo y habitación; consulta de disponibilidad/ocupabilidad/mapa e informes. Exportación a Excel existe en endpoints de Habitaciones y Reservas.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/habitaciones/informe-ocupabilidad` | `HabitacionesControllers.GetInformeDisponibilidad` | Consulta ocupabilidad. |
| GET | `/api/habitaciones/informe-ocupabilidad/excel` | `HabitacionesControllers.GetInformeDisponibilidadExcel` | Exporta ocupabilidad. |
| GET | `/api/habitaciones/informe-disponibilidad` | `HabitacionesControllers.GetInformeDisponibilidadByTipo` | Consulta disponibilidad por tipo. |
| GET | `/api/habitaciones/informe-disponibilidad/excel` | `HabitacionesControllers.GetInformeDisponibilidadExcelByTipo` | Exporta disponibilidad por tipo. |
| GET | `/api/habitaciones/mapa` | `HabitacionesControllers.ObtieneMapaHabitacionesAsync` | Obtiene datos del mapa. |
| GET | `/api/habitaciones/informe-habitacion` | `HabitacionesControllers.GetInformeHabitacionExcel` | Exporta informe de habitaciones. |
| GET | `/api/censos/informe` | `CensosControllers.GetInformeHabitaciones` | Consulta gestión/informe de habitaciones por fecha. |
| GET | `/api/censos/informe-censo` | `CensosControllers.GetInformeCenso` | Consulta informe de censo. |
| GET | `/api/reservas/informe-reserva` | `ReservasControllers.GetInformeReserva` | Consulta informe de reservas. |
| GET | `/api/reservas/informe-reservaexcel` | `ReservasControllers.GetInformeAseoReservaExcel` | Exporta informe de reservas/aseo. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** Lectura de `Habitaciones`, `Reservas`, `Censo` y sus relaciones de ubicación (campamento, pabellón, módulo). La disponibilidad/ocupabilidad de habitaciones se resuelve en `HabitacionRepository`; `CensoRepository` y `ReservaRepository` usan también procedimientos de informe.
- **Operaciones:** Sólo lectura de datos de informe en los endpoints documentados; exportación entrega archivo/informe. No se identifican operaciones de escritura propias del módulo de informes.
- **Campos Clave / Relaciones:** Habitación y capacidad (`CantidadCamas`), fechas y estado de reserva/check-in/check-out, fecha/turno y camas ocupadas en censo, y jerarquía campamento/pabellón/módulo.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
- RN-01: Disponibilidad y ocupabilidad son informes distintos con filtros/rutas separados; conservar la semántica y los parámetros de cada uno.
- RN-02: El informe de censo consulta por filtros de ubicación, fechas, turno y minera; la ocupación reportada depende de `CantidadCamasOcupadas`.
- RN-03: El informe de reservas filtra también por origen/estado, fechas y atributos de empresa/habitación según el repositorio.
- RN-04: Cálculos internos de procedimientos SQL `INF_Censo`, `INF_GestionDia`, `INF_ObtieneInformeReserva` y reportes de disponibilidad/ocupabilidad no están expuestos en el código C# (N/A en esta capa).
