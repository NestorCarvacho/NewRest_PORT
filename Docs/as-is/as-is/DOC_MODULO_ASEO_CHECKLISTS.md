# Módulo: Aseo y checklists

## 1. Propósito y Descripción General
Registra ejecuciones de aseo por habitación con fecha, responsable, grupo de servicio, imagen y respuestas de checklist. Incluye la configuración de los ítems de checklist y consultas operacionales, de mapa y de informe.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `misAseos.js`, `aseoQR.js`, `ItemsSupervisionAseoForm.js`; configuración: `checklistaseo.js`, `checkAseoNew.js`, `checkAseoEdit.js`; consultas: `gestionRegistroAseo.js`, `gestionRegistroAseoView.js`, `informeAseo.js`, `informeAseoView.js`, `mapaHabitacionesAseo.js`.
- **Flujo de Navegación / Vistas:** `/app/gestion/misaseos`, `/app/gestion/aseoqr`, `/app/gestion/informe/gestionregistroaseo`, `/app/gestion/informe/gestionregistroaseo/:id/view`, `/app/gestion/informe/aseo`, `/app/gestion/informe/informeAseo/:id/view`, `/app/gestion/informe/mapahabitacionesaseo`; configuración de checklist: `/app/config/checklistaseo/tipoinstalacion/:id`, `/app/config/checklistaseo/new/:id`, `/app/config/checklistaseo/:id/edit`.
- **Entradas e Interacciones del Usuario:** filtros de empresa/campamento/ubicación/fecha/usuario e instalación; registro QR con habitación, fecha de inicio, checklist, cantidades, grupo de servicio e imagen; consulta de registros propios/asignados; alta, edición y baja de ítems de checklist; exportación de informe y consulta de mapa. La aplicación mantiene registros pendientes sin conexión y dispone de acciones de sincronización.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/aseos` | `AseosControllers.GetAllAseos` | Busca registros mediante filtros de ubicación, empresa, usuario, fecha, instalación, minera y grupo; delega en `ASO_ObtieneAseos`. |
| GET | `/api/aseos/{id}` | `AseosControllers.GetAseoById` | Obtiene el registro y sus datos de habitación, checklist y grupo. |
| POST | `/api/aseos` | `AseosControllers.CreateAseo` | Crea aseo y detalle de checklist. |
| POST | `/api/aseos/save` | `AseosControllers.SaveAseo` | Guarda creación o actualización del aseo y las respuestas del checklist. |
| PUT | `/api/aseos/{id}` | `AseosControllers.UpdateAseo` | Actualiza el registro de aseo. |
| DELETE | `/api/aseos/{id}` | `AseosControllers.DeleteAseo` | Elimina el aseo; devuelve conflicto si hay datos relacionados que impiden la operación. |
| GET | `/api/aseos/asignados` | `AseosControllers.GetAllAseosAsignados` | Consulta aseos asignados con filtros operacionales. |
| GET | `/api/aseos/metricas-dashboard-aseo` | `AseosControllers.GetMetricasDashboardAseo` | Obtiene métricas por campamento, módulo, piso y minera. |
| GET | `/api/aseos/informe-aseo` | `AseosControllers.GetInformeAseo` | Genera un archivo Excel filtrado; repositorio invoca `INF_Aseos`. |
| GET | `/api/aseos/mapa` | `AseosControllers.ObtieneMapaHabitacionesAseoAsync` | Obtiene el mapa de habitaciones por ubicación y estado mediante `ASO_ObtieneMapaHabitacionesAseo`. |
| GET | `/api/aseos/informe-aseo-reserva` | `AseosControllers.GetInformeAseoReserva` | Consulta datos de aseo relacionados con reservas. |
| GET | `/api/aseos/informe-aseo-reservaexcel` | `AseosControllers.GetInformeAseoReservaExcel` | Exporta a Excel el informe de aseo por reserva. |
| GET | `/api/items-check-list-aseo?empresaMandanteId={id}&tipoInstalacion={id}` | `ItemsCheckListAseoControllers.GetAllItemsCheckListAseo` | Lista ítems del checklist por empresa mandante e instalación. |
| GET | `/api/items-check-list-aseo/{id}` | `ItemsCheckListAseoControllers.GetItemCheckListAseoById` | Obtiene un ítem. |
| POST | `/api/items-check-list-aseo` | `ItemsCheckListAseoControllers.CreateItemCheckListAseo` | Crea un ítem de checklist. |
| PUT | `/api/items-check-list-aseo/{id}` | `ItemsCheckListAseoControllers.UpdateItemCheckListAseo` | Actualiza el ítem. |
| DELETE | `/api/items-check-list-aseo/{id}` | `ItemsCheckListAseoControllers.DeleteItemCheckListAseo` | Elimina el ítem; responde conflicto si está referenciado. |
| GET | `/api/items-check-list-aseo/asignado?empresaMandanteId={id}&usuario={id}` | `ItemsCheckListAseoControllers.GetAllItemsCheckListAseoAsignado` | Obtiene checklist asignado al usuario mediante `ASO_ObtieneChecklistGrupoAseo`. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `Aseo`, `AseoCheckList`, `ItemCheckListAseo`; relaciones con `Habitaciones`, `Usuarios`, `TiposInstalacion` y el grupo de actividad de aseo.
- **Operaciones:** Lectura de aseos y checklist; creación/actualización de `Aseo` y respuestas; borrado de aseo e ítems. Lecturas e informes también ejecutan procedimientos SQL (`ASO_ObtieneAseos`, `ASO_ObtieneMapaHabitacionesAseo`, `INF_Aseos`, `ASO_ObtieneChecklistGrupoAseo`).
- **Campos Clave / Relaciones:** `Aseo.Id` es clave; `HabitacionId` relaciona el aseo con habitación, `UsuarioCreacionId` con usuario y `GrupoServicioId` con `GrupoActividadAseo`. `AseoCheckList` relaciona `AseoId` con `ItemCheckListAseoId` y conserva `value`, `Cantidad`, `ServicioItemId` y `Precio`. `ItemCheckListAseo` se asocia a `EmpresaMandanteId` y `TipoInstalacionId`. La relación de checklist con aseo está configurada con borrado en cascada en el modelo; el endpoint puede aun retornar 409 ante otras restricciones.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. El registro de aseo conserva habitación, fechas de creación/inicio/grabación, usuario creador, grupo de servicio, estado activo e imagen.
2. Cada respuesta del checklist se asocia a un ítem y aseo, y mantiene su valor y cantidad; el detalle también soporta precio y servicio asociado.
3. `POST /save` decide creación o actualización según el identificador existente; en actualización graba la fecha de grabación/actualización, actualiza o agrega detalles por ítem y registra artículos de servicio.
4. En creación, el repositorio invoca `ASO_CreaAseo`; si el procedimiento informa `"existe"`, el código actualiza detalles existentes o agrega los faltantes; de otro modo agrega los detalles recibidos.
5. La fecha de consulta de los endpoints de listado e informe se interpreta con formato `dd/MM/yyyy`; se deben mantener filtros y su semántica definida por los procedimientos almacenados.
6. La captura offline conserva el flujo de pendientes y sincronización expuesto por las acciones del frontend; no sustituirlo por una operación que descarte borradores locales.
7. El borrado de un ítem referenciado responde HTTP 409; no convertir restricciones referenciales en borrado silencioso.
8. Los endpoints del controlador requieren autorización; las acciones CRUD estándar restringen roles a `all`.
