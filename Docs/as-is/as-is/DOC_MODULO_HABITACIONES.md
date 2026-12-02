# Módulo: Habitaciones

## 1. Propósito y Descripción General
Administra habitaciones, filtros de disponibilidad, mapa y métricas, informes de ocupabilidad/disponibilidad y recursos complementarios como archivos, cargos y otros datos asociados. API `api/habitaciones`, sin versión confirmada.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** Configuración `src/pages/configuracion/habitacion/habitaciones.js`, `habitacionNew.js`, `habitacionEdit.js`; informes `src/pages/gestion/informe/habitacion/habitaciones.js`, `mapahabitaciones/mapaHabitaciones.js`, `mapahabitaciones/calendarioHabitacion.js`, `disponibilidad/informeDisponibilidad.js`; acciones/saga `habitaciones.js`.
- **Flujo de Navegación / Vistas:** `Layout.js`: `/app/config/habitacion`, `/app/config/habitacion/new`, `/app/config/habitacion/:id/edit`; informes `/app/gestion/informe/disponibilidad`, `/app/gestion/informe/mapahabitaciones`, `/app/gestion/informe/mapahabitaciones/:id`, `/app/gestion/informe/habitacion`.
- **Entradas e Interacciones del Usuario:** Filtros por jerarquía/empresa/tipo, formularios de alta/edición, consulta de habitaciones disponibles, mapa/calendario, informes, gestión de cargos/otros y archivos.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/habitaciones` | `HabitacionesControllers.GetAllHabitaciones` | Lista habitaciones filtradas. |
| GET | `/api/habitaciones/menu-informe` | `HabitacionesControllers.GetAllHabitacionesMenuInforme` | Lista habitaciones para filtros de informe. |
| GET | `/api/habitaciones/{id}` | `HabitacionesControllers.GetHabitacionById` | Obtiene habitación. |
| GET | `/api/habitaciones/informe-ocupabilidad` | `HabitacionesControllers.GetInformeDisponibilidad` | Consulta informe de ocupabilidad. |
| GET | `/api/habitaciones/informe-ocupabilidad/excel` | `HabitacionesControllers.GetInformeDisponibilidadExcel` | Exporta ocupabilidad. |
| GET | `/api/habitaciones/informe-disponibilidad` | `HabitacionesControllers.GetInformeDisponibilidadByTipo` | Consulta disponibilidad por tipo. |
| GET | `/api/habitaciones/informe-disponibilidad/excel` | `HabitacionesControllers.GetInformeDisponibilidadExcelByTipo` | Exporta disponibilidad por tipo. |
| GET | `/api/habitaciones/metricas-dashboard` | `HabitacionesControllers.GetMetricasDashboard` | Consulta métricas del dashboard. |
| POST | `/api/habitaciones` | `HabitacionesControllers.CreateHabitacion` | Crea habitación. |
| PUT | `/api/habitaciones/{id}` | `HabitacionesControllers.UpdateHabitacion` | Actualiza habitación. |
| GET | `/api/habitaciones/disponibles` | `HabitacionesControllers.GetAllHabitacionesDisponibles` | Busca habitaciones disponibles. |
| GET | `/api/habitaciones/disponibles-empresa` | `HabitacionesControllers.GetAllHabitacionesDisponiblesEmpresa` | Busca disponibilidad para empresa. |
| GET | `/api/habitaciones/disponibles-usuario` | `HabitacionesControllers.GetAllHabitacionesDisponiblesUsuario` | Busca disponibilidad para usuario. |
| GET | `/api/habitaciones/excelDashboard` | `HabitacionesControllers.GetExcelDashboard` | Exporta datos del dashboard. |
| GET | `/api/habitaciones/informe-habitacion` | `HabitacionesControllers.GetInformeHabitacionExcel` | Exporta informe de habitación. |
| GET | `/api/habitaciones/informe-habitacion-menu` | `HabitacionesControllers.GetInformeHabitacionMenuInformeExcel` | Exporta informe desde menú. |
| GET | `/api/habitaciones/mapa` | `HabitacionesControllers.ObtieneMapaHabitacionesAsync` | Obtiene mapa de habitaciones. |
| GET | `/api/habitaciones/{habitacionId}/file/{id}/download` | `HabitacionesControllers.FileDownload` | Descarga archivo de habitación. |
| GET | `/api/habitaciones/{habitacionId}/cargos` | `HabitacionesControllers.GetHabitacionCargos` | Consulta cargos. |
| POST | `/api/habitaciones/{habitacionId}/cargos` | `HabitacionesControllers.AddCargoHabitacion` | Agrega cargo. |
| DELETE | `/api/habitaciones/cargos/{cargoHabitacionId}` | `HabitacionesControllers.RemoveCargoHabitacion` | Elimina cargo. |
| GET | `/api/habitaciones/{habitacionId}/otros` | `HabitacionesControllers.GetHabitacionOtros` | Consulta otros registros asociados. |
| POST | `/api/habitaciones/{habitacionId}/otros` | `HabitacionesControllers.AddHabitacionOtros` | Guarda otros registros asociados. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `Habitaciones` (DbSet), `HabitacionFiles` (DbSet, esquema `files`); relacionadas por `ModuloId` con `Modulos` y por operaciones con reservas, pasajeros y censos. Los repositorios de informes/disponibilidad usan procedimientos SQL en algunas consultas.
- **Operaciones:** Lectura/creación/actualización de habitaciones; lectura de disponibilidad, ocupabilidad, mapa, métricas e informes; lectura/descarga de archivos; altas/bajas de cargos y escritura de otros registros.
- **Campos Clave / Relaciones:** `ModuloId`, `CantidadCamas`, `TipoInstalacionId`, observación de bloqueo y `FechaReservaHasta`, entre otros. Habitaciones agrupa reservas, pasajeros, censos, archivos y elementos de inventario/aseo.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
- RN-01: La disponibilidad se calcula con filtros de empresa, campamento, pabellón, módulo, usuario y fechas según variante de consulta; preservar filtros opcionales y alcance de usuario.
- RN-02: La capacidad base está representada por `CantidadCamas`; no equiparar disponibilidad calculada con esa capacidad sin aplicar las reglas del repositorio/procedimientos.
- RN-03: Los informes de ocupabilidad y disponibilidad y el mapa usan operaciones de repositorio diferenciadas; mantener cada conjunto de parámetros/salida.
- RN-04: Las asignaciones de reservas actualizan estado de habitación en determinadas transiciones de check-out/finalización descritas en el módulo Reservas.
- RN-05: N/A para fórmulas internas de informes implementadas dentro de procedimientos almacenados no incluidos en este código fuente.
