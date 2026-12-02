# Módulo: Grupos y actividades de aseo

## 1. Propósito y Descripción General
Administra grupos de servicio de aseo, sus actividades (ítems de checklist), asignaciones de grupos a usuarios/habitaciones y el precio de una actividad. El grupo también se relaciona con los registros de aseo mediante `GrupoServicioId`.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `asignaciones.js`, `gruposActividadAseo.js`, `actividadesGrupoAseo.js`.
- **Flujo de Navegación / Vistas:** `/app/gestion/asignacionAseo`, `/app/gestion/grupoActividadAseo`, `/app/gestion/grupos-actividad-aseo/:id`.
- **Entradas e Interacciones del Usuario:** Consulta y edición de grupos por empresa e instalación, selección de ítems de checklist para el detalle del grupo, estado activo/inactivo, asociación de usuario/habitación con fechas de vigencia y grupo, eliminación de grupos/asignaciones/actividades y configuración de precio por actividad.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/asignacion-aseo` | `GrupoActividadAseoControllers.ObtieneAsignacionAseo` | Consulta asignaciones por empresa, id, usuario, habitación, intervalo de fechas y grupo; ejecuta `ASO_ObtieneAsignacionAseo`. |
| POST | `/api/asignacion-aseo` | `GrupoActividadAseoControllers.CreateAsignacionAseo` | Guarda una asignación mediante `ASO_GuardaAsignacionAseo`. |
| DELETE | `/api/asignacion-aseo/{id}` | `GrupoActividadAseoControllers.DeleteAsignacionAseo` | Elimina una asignación mediante `ASO_EliminaAsignacionAseo`. |
| GET | `/api/asignacion-aseo/grupos` | `GrupoActividadAseoControllers.ObtieneGruposActividadAseo` | Busca grupos por empresa, instalación, id y estado; ejecuta `ASO_ObtieneGruposActividadAseo`. |
| GET | `/api/asignacion-aseo/grupos/full` | `GrupoActividadAseoControllers.ObtieneGruposActividadAseoFull` | Consulta grupos con detalle completo mediante `ASO_ObtieneGruposActividadAseoFull` y `ASO_ObtieneGruposActividadAseoDetalleFull`. |
| POST | `/api/asignacion-aseo/grupos` | `GrupoActividadAseoControllers.CreateGrupoActividadAseo` | Guarda un grupo mediante `ASO_GuardaGrupoActividadAseo`; el DTO incluye nombre, instalación, empresa, activo, usuario operador y `AgregarRegistroServicio`. |
| DELETE | `/api/asignacion-aseo/grupos/{id}` | `GrupoActividadAseoControllers.DeleteGrupoActividadAseo` | Elimina un grupo mediante `ASO_EliminaGrupoActividadAseo`. |
| GET | `/api/asignacion-aseo/grupos/detalle` | `GrupoActividadAseoControllers.ObtieneGruposActividadAseoDetalle` | Obtiene actividades del grupo filtradas por id y estado mediante `ASO_ObtieneGruposActividadAseoDetalle`. |
| POST | `/api/asignacion-aseo/grupos/detalle` | `GrupoActividadAseoControllers.CreateGrupoActividadAseoDetalle` | Asocia un ítem de checklist al grupo mediante `ASO_GuardaGrupoActividadAseoDetalle`. |
| DELETE | `/api/asignacion-aseo/grupos/detalle/{id}` | `GrupoActividadAseoControllers.DeleteActividadGrupoAseo` | Elimina actividad del grupo mediante `ASO_EliminaActividadGrupoAseo`. |
| PUT | `/api/asignacion-aseo/grupos/detalle/{idActividadGrupoAseo}/precio?precio={valor}` | `GrupoActividadAseoControllers.ConfiguraPrecioActividadGrupoAseo` | Configura precio mediante `ASO_ConfiguraPrecioActividadGrupoAseo`. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `GrupoActividadAseo` y `GrupoActividadAseoDetalle` existen como modelos de dominio; el código leído no los registra como `DbSet` ni incluye sus tablas físicas en las migraciones inspeccionadas. Asignaciones se gestionan solo a través de procedimientos almacenados, por lo que su tabla física no queda identificada en el código C# consultado. El detalle reutiliza `ItemCheckListAseo`.
- **Operaciones:** Lecturas y escrituras delegadas a `ASO_ObtieneGruposActividadAseo`, `ASO_GuardaGrupoActividadAseo`, `ASO_ObtieneGruposActividadAseoDetalle`, `ASO_GuardaGrupoActividadAseoDetalle`, `ASO_EliminaActividadGrupoAseo`, `ASO_EliminaGrupoActividadAseo`, `ASO_ConfiguraPrecioActividadGrupoAseo`, `ASO_ObtieneAsignacionAseo`, `ASO_GuardaAsignacionAseo` y `ASO_EliminaAsignacionAseo`.
- **Campos Clave / Relaciones:** `GrupoActividadAseo` expone `Id`, `Nombre`, `TipoInstalacionId` e `IsActive`; `GrupoActividadAseoDetalle` contiene `GrupoActividadAseoId`, `ItemCheckListAseoId`, `Id` e `IsActive`. El DTO de grupo incorpora `EmpresaMandanteId` y `AgregarRegistroServicio`. La asignación DTO incluye usuario, habitación, fechas desde/hasta, grupo y empresa. `Aseo.GrupoServicioId` referencia el grupo y `AseoCheckList` conserva los ítems/valores que se utilizan en el flujo.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. Los grupos se filtran por empresa mandante e instalación y admiten filtro de estado; `isActive=2` es el valor predeterminado del controlador para el listado de grupos/detalle.
2. Una actividad del grupo corresponde a un `ItemCheckListAseoId`; no es un ítem libre separado del catálogo de checklist.
3. Las operaciones de escritura envían un resultado con código y errores; resultado positivo se devuelve como éxito y resultado no positivo como HTTP 422.
4. Las asignaciones conservan usuario, habitación, empresa, grupo y fechas de vigencia suministrados en el DTO.
5. El precio se modifica a nivel del registro de actividad del grupo y no en el grupo en abstracto.
6. `AgregarRegistroServicio` pertenece al DTO de grupo y el registro de aseo puede identificar un grupo a través de `GrupoServicioId`; mantener esa conexión.
7. No se debe inferir semántica de borrado físico, reglas de solapamiento de fechas o validación de duplicados: esas reglas, si existen, están dentro de procedimientos almacenados no incluidos en este código.
8. Los endpoints están autorizados y las operaciones de gestión requieren rol `all`.
