# Módulo: Órdenes de trabajo

## 1. Propósito y Descripción General
La WEB proporciona una bandeja de orden de trabajo y una pantalla de edición de registro de desviación para asignar el mantenedor, mantener observación/turno y ver mantenciones relacionadas. En esta copia de API no se encontró controlador ni ruta `ordenes-trabajo`.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/gestion/ot/ordenTrabajoEdit.js`; `Forms/GestionRegistroDesviacionForm.js`, `Forms/MantencionRealizadaForm.js`; sagas `ordenesTrabajo.js` y `registrosDesviacion.js`.
- **Flujo de Navegación / Vistas:** `/app/gestion/ordentrabajo` y `/app/gestion/ordentrabajo/:id/edit` declaradas en `components/Layout.js`.
- **Entradas e Interacciones del Usuario:** filtra listado por módulo/piso/habitación/estado/desviación/fecha/usuarios; en edición puede asignar nuevo usuario mantenedor (no cero ni el mantenedor actual) y actualizar observación/turno del registro de desviación.

## 3. Endpoints API (Backend)

| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/ordenes-trabajo?modulo=&piso=&habitacion=&estado=&registroDesviacion=&desviacion=&fechaCreacion=&usuarioMantencion=&usuarioCreacion=&isActive=&page=&limit=` | N/A en la API inspeccionada | Llamada prevista en `helpers/api.js`; no se encontró controller/route backend que la implemente en este repositorio. |
| GET | `/api/ordenes-trabajo/{id}` | N/A en la API inspeccionada | Llamada configurada por WEB; endpoint backend no localizado. |
| POST | `/api/ordenes-trabajo` | N/A en la API inspeccionada | Llamada configurada por WEB; endpoint backend no localizado. |
| PUT | `/api/ordenes-trabajo/{id}` | N/A en la API inspeccionada | Llamada configurada por WEB; endpoint backend no localizado. |
| PUT | `/api/registros-desviacion/{id}/mantenedor` | `RegistroDesviacionController.AsignarUsuarioMantencion` | Actualiza mantenedor asignado y marca estado de desviación `E`. |
| POST / DELETE | `/api/proyecto/{proyectoId}/grupo/{proyectoGrupoId}/actividad/{actividadId}/ot` | `ProyectoGrupoActividadController.CreateOTAsync` / `DeleteOTAsync` | Agrega/elimina vínculo OT de actividad de proyecto; no es la API de la bandeja `/ordenes-trabajo`. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** la pantalla trabaja sobre `RegistroDesviacion` (ubicación, desviación, estado, usuario mantenedor, turno, observación); `ProyectoGrupoActividad` y entidad auxiliar `ProyectoGrupoActividadOT` sustentan el vínculo de OT de proyectos. No se halló entidad o DbSet `OrdenTrabajo` en la API consultada.
- **Operaciones:** edición/asignación desde la UI se delega a acciones de desviación; CRUD de `/ordenes-trabajo` aparece sólo en el helper WEB. La asignación de OT de actividad tiene endpoints de proyecto.
- **Campos Clave / Relaciones:** `RegistroDesviacionId`, `UsuarioMantencionId`, estado, turno/observación; actividad proyecto almacena `ProyectoGrupoId`, fechas, activo, habitación, ejecutor/supervisor, avance y estado.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. RN-01: al asignar mantenedor, usuario seleccionado debe ser distinto de cero y distinto al actual; la WEB muestra error en caso contrario.
2. RN-02: observación y turno se actualizan sobre el registro de desviación; la pantalla refresca registro y mantenciones tras asignación.
3. RN-03: separar la orden de trabajo de gestión de desviaciones del vínculo de OT de proyecto.
4. RN-04: limitación de evidencia: no se pudo documentar lógica servidor para `/api/ordenes-trabajo`; el contrato web evidencia sólo parámetros de filtro y GET/POST/PUT.
