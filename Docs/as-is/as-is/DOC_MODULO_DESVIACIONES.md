# Módulo: Desviaciones, registros y áreas

## 1. Propósito y Descripción General
Configura áreas de desviación por empresa y tipos de desviación por área; registra reportes asociados a habitación (opcionalmente a un aseo), asigna mantenedores y consulta informes, métricas y notificaciones. El registro distingue estado, origen y sistema informante.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** gestión y captura: `misDesviaciones.js`, `desviacionQR.js`, `desviacionQRView.js`, `registroDesviacionForm.js`, `notificacionesRegistro.js`; configuración: `areasDesviacion.js`, `areaDesviacionNew.js`, `areaDesviacionEdit.js`, `desviaciones.js`, `desviacionNew.js`, `desviacionEdit.js`; informes directamente relacionados: `informeMantencion.js`.
- **Flujo de Navegación / Vistas:** `/app/gestion/misdesviaciones`, `/app/gestion/desviacionqr`, `/app/gestion/desviacionqr/:id/view`, `/app/config/areasdesviacion`, `/app/config/areasdesviacion/new`, `/app/config/areasdesviacion/:id/edit`, `/app/gestion/informe/mantencion`. N/A: ruta React verificable para la configuración de tipos de desviación; existen sus componentes, pero no se encontró una declaración trazable en `Layout.js`.
- **Entradas e Interacciones del Usuario:** captura de una o más desviaciones de habitación con imagen, observación e informante; filtros de estado, ubicación, fechas, tipo, usuario reportador/mantenedor, origen y sistema; asignación de mantenedor; configuración de áreas, tipos de desviación y usuarios de notificación por área; consultas de informe y notificaciones.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/areas-desviacion` | `AreasDesviacionController.GetAllAreasDesviacion` | Lista por empresa, estado y paginación. |
| GET | `/api/areas-desviacion/{id}` | `AreasDesviacionController.GetAreaDesviacionById` | Obtiene área. |
| POST | `/api/areas-desviacion` | `AreasDesviacionController.CreateAreaDesviacion` | Crea área; verifica nombre duplicado activo dentro de la empresa. |
| PUT | `/api/areas-desviacion/{id}` | `AreasDesviacionController.UpdateAreaDesviacion` | Actualiza área. |
| DELETE | `/api/areas-desviacion/{id}` | `AreasDesviacionController.DeleteAreaDesviacion` | Elimina área, sujeto a las restricciones de datos relacionados. |
| GET | `/api/areas-desviacion/{id}/usuariosnotificacion` | `AreasDesviacionController.GetUsuariosAreaDesviacion` | Lista usuarios de notificación de un área. |
| PUT | `/api/areas-desviacion/{id}/usuariosnotificacion` | `AreasDesviacionController.UpdateUsuariosAreaDesviacion` | Sincroniza los usuarios de notificación seleccionados. |
| GET | `/api/desviaciones` | `DesviacionesController.GetAllDesviaciones` | Lista tipos por empresa, área, estado y paginación. |
| GET | `/api/desviaciones/qr` | `DesviacionesController.GetAllDesviacionesForQr` | Lista tipos disponibles para captura QR con los mismos filtros base. |
| GET | `/api/desviaciones/{id}` | `DesviacionesController.GetDesviacionById` | Obtiene tipo de desviación. |
| POST | `/api/desviaciones` | `DesviacionesController.CreateDesviacion` | Crea tipo; verifica nombre duplicado activo dentro del área. |
| PUT | `/api/desviaciones/{id}` | `DesviacionesController.UpdateDesviacion` | Actualiza tipo de desviación. |
| DELETE | `/api/desviaciones/{id}` | `DesviacionesController.DeleteDesviacion` | Elimina tipo, sujeto a restricciones referenciales. |
| GET | `/api/registros-desviacion` | `RegistrosDesviacionController.GetAllRegistrosDesviacion` | Lista paginada por ubicación, estado, aseo, tipo, mantenedor, fechas, creador, instalación, activo, origen, sistema y observaciones de mantención. |
| GET | `/api/registros-desviacion/{id}` | `RegistrosDesviacionController.GetRegistroDesviacionById` | Obtiene registro con datos relacionados. |
| POST | `/api/registros-desviacion` | `RegistrosDesviacionController.CreateRegistroDesviacion` | Crea uno o varios reportes enviados en la colección `desviaciones`. |
| PUT | `/api/registros-desviacion/{id}` | `RegistrosDesviacionController.UpdateRegistroDesviacion` | Actualiza turno, observación y usuario a través de `REGDES_ActualizaRegistroDesviacion`. |
| PUT | `/api/registros-desviacion/{id}/mantenedor` | `RegistrosDesviacionController.AsignarUsuarioMantencion` | Asigna mantenedor y cambia el estado a `"E"`. |
| DELETE | `/api/registros-desviacion/{id}` | `RegistrosDesviacionController.DeleteRegistroDesviacion` | Elimina registro. |
| GET | `/api/registros-desviacion/informe-mantencion` | `RegistrosDesviacionController.GetInformeMantencion` | Consulta informe mediante `INF_MantencionOT`. |
| GET | `/api/registros-desviacion/metricas-dashboard` | `RegistrosDesviacionController.GetMetricasDashboardMantencionOt` | Obtiene métricas con `INF_MetricasDashBoardMantencionOT`. |
| GET | `/api/registros-desviacion/notificaciones/{usuarioId}/count` | `RegistrosDesviacionController.NotificacionCount` | Obtiene contador de notificaciones. |
| GET | `/api/registros-desviacion/notificaciones/{usuarioId}/menus` | `RegistrosDesviacionController.NotificacionMenuGetAsync` | Obtiene menús de notificación. |
| GET | `/api/registros-desviacion/informe-desviacion-excel` | `RegistrosDesviacionController.GetInformeDesviacionExcel` | Exporta informe mediante `INF_InformeDesviacionesExcel`. |
| GET | `/api/registros-desviacion/{id}/participantes` | `RegistrosDesviacionController.GetParticipantesFromRegistroDesviacionIdAsync` | Obtiene participantes relacionados. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `AreasDesviacion`, `Desviaciones`, `RegistroDesviacion`, `UsuariosAreaDesviacion`; referencias a `Habitaciones`, `Aseo`, `Usuarios` y `Lista`.
- **Operaciones:** CRUD ORM para áreas/tipos/registros; consultas por procedimiento (`REGDES_ObtieneRegistroDesviacionAll`, `REGDES_ObtieneRegistroDesviacion`, `REGDES_ObtieneParticipantes`); reasignación mediante `REGDES_Reasignar`; actualización del registro mediante `REGDES_ActualizaRegistroDesviacion`; informes y notificaciones mediante `INF_MantencionOT`, `INF_MetricasDashBoardMantencionOT`, `INF_InformeDesviacionesExcel` y procedimientos `REGDES` de notificaciones.
- **Campos Clave / Relaciones:** `AreaDesviacion` tiene `EmpresaId`; `Desviacion.AreaDesviacionId` apunta a un área; `RegistroDesviacion` contiene `HabitacionId`, `AseoId` opcional, `DesviacionId`, estado y claves de origen/sistema. El estado, origen y sistema se relacionan con `Lista` por claves compuestas tabla/valor. `UsuarioAreaDesviacion` relaciona un área con un usuario notificable. Las relaciones de habitación, tipo, creador y mantenedor están configuradas con restricciones de borrado en el modelo.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. El área pertenece a una empresa y el tipo de desviación a un área; al crear, un nombre activo duplicado en el mismo ámbito responde HTTP 422.
2. Los registros de desviación contienen habitación y tipo; si `AseoId` llega 0 se persiste como nulo. La carga desde UI puede incluir varios tipos para una misma habitación.
3. En el registro directo por C#, cada elemento de `desviaciones` genera un registro con estado inicial `"I"`, `IsActive = true`, origen `"C"`/tabla 41, sistema/tabla 51 y fecha recibida (o fecha local actual si no se entrega).
4. El sistema se toma del claim `Sistema` si el DTO no lo proporciona; si sigue vacío y se entregó nombre del informante, el backend asigna `"ESS"`.
5. Para sistema `"ESS"`, se comprueba previamente si existe un reporte con misma habitación, tipo, fecha local y correo normalizado (trim, eliminación de `"null"`, minúsculas). Si hay coincidencias, no crea registros y devuelve el mensaje con ids existentes.
6. Tras crear registro(s) ESS, se intenta enviar un correo al email informado; un error de correo se registra en log y no deshace la creación.
7. La asignación de mantenedor cambia estado a `"E"` y guarda el usuario actualizador desde el claim de identidad; la operación SQL se efectúa mediante `REGDES_Reasignar`.
8. Los filtros de listado incluyen el campo `isActive`; valores de origen/sistema `"undefined"` o `"null"` son tratados por repositorio como nulos.
9. Mantener restricciones referenciales y su respuesta de conflicto; los detalles no expresados por procedimientos almacenados deben verificarse en SQL antes de sustituirlos.
10. Los endpoints usan autorización; algunos listados aceptan roles `all, ideauno`, mientras las operaciones de gestión están limitadas a `all`.
