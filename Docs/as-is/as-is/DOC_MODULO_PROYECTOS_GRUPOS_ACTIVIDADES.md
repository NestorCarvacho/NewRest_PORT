# Módulo: Proyectos, grupos y actividades

## 1. Propósito y Descripción General
Gestiona proyectos de un campamento, sus grupos y actividades; incluye copia de proyectos y reportes. La asociación de actividad con orden de trabajo (OT) se documenta en `DOC_MODULO_ORDENES_TRABAJO.md` para no duplicar ese alcance.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/gestion/proyecto/proyectos.js`, `proyectoNew.js`, `proyectoEdit.js`, `pages/gestion/informe/proyecto/informeProyecto.js`; `components/Forms/SearchProyectoForm.js`, `ProyectoCreateEditForm.js`, `ProyectoGrupoCreateEditForm.js`, `ProyectoGrupoActividadCreateEditForm.js`.
- **Flujo de Navegación / Vistas:** `/app/gestion/proyectos`, `/app/gestion/proyecto/new`, `/app/gestion/proyecto/:id/edit` y `/app/gestion/informe/proyectoInforme`. No se registran rutas independientes para grupos/actividades: el flujo está contenido en formularios de proyecto.
- **Entradas e Interacciones del Usuario:** Búsqueda por nombre, fecha de inicio, estado, campamento y tipo; alta/edición, inicio, copia y eliminación de proyecto; mantenimiento de grupos/actividades.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/proyecto` | `ProyectoController.GetAllAsync` | Lista por usuario, campamento, nombre, rango de inicio, tipo, activo y estado. |
| GET | `/api/proyecto/{id}` | `ProyectoController.GetProyectoByIdAsync` | Obtiene proyecto. |
| POST | `/api/proyecto` | `ProyectoController.CreateAsync` | Crea proyecto. |
| PUT | `/api/proyecto/{id}` | `ProyectoController.UpdateAsync` | Actualiza proyecto. |
| DELETE | `/api/proyecto/{id}` | `ProyectoController.DeleteAsync` | Elimina proyecto. |
| POST | `/api/proyecto/{id}/copia` | `ProyectoController.CopiaAsync` | Copia proyecto. |
| GET | `/api/proyecto/informe` | `ProyectoController.GetProyectoWithGrupoActividadesInformeAsync` | Consulta actividades para informe. |
| GET | `/api/proyecto/informe/export` | `ProyectoController.GetProyectoWithGrupoActividadesExcelAsync` | Exporta informe a Excel. |
| GET | `/api/proyecto/{proyectoId}/grupo` | `ProyectoGrupoController.GetAllAsync` | Lista grupos. |
| GET | `/api/proyecto/{proyectoId}/grupo/{id}` | `ProyectoGrupoController.GetByIdAsync` | Obtiene grupo. |
| POST | `/api/proyecto/{proyectoId}/grupo` | `ProyectoGrupoController.CreateAsync` | Crea grupo. |
| PUT | `/api/proyecto/{proyectoId}/grupo/{id}` | `ProyectoGrupoController.UpdateAsync` | Actualiza grupo. |
| DELETE | `/api/proyecto/{proyectoId}/grupo/{id}` | `ProyectoGrupoController.DeleteAsync` | Elimina grupo. |
| GET | `/api/proyecto/{proyectoId}/grupo/{proyectoGrupoId}/actividad` | `ProyectoGrupoActividadController.GetAllAsync` | Lista actividades del grupo. |
| GET | `/api/proyecto/{proyectoId}/grupo/{proyectoGrupoId}/grupoActividad` | `ProyectoGrupoActividadController.GetAllWithGrupoAsync` | Lista actividades con datos del grupo. |
| GET | `/api/proyecto/{proyectoId}/grupo/{proyectoGrupoId}/actividad/{id}` | `ProyectoGrupoActividadController.GetByIdAsync` | Obtiene actividad. |
| POST | `/api/proyecto/{proyectoId}/grupo/{proyectoGrupoId}/actividad` | `ProyectoGrupoActividadController.CreateAsync` | Crea actividad. |
| PUT | `/api/proyecto/{proyectoId}/grupo/{grupoId}/actividad/{id}` | `ProyectoGrupoActividadController.UpdateAsync` | Actualiza actividad. |
| DELETE | `/api/proyecto/{proyectoId}/grupo/{grupoId}/actividad/{id}` | `ProyectoGrupoActividadController.DeleteAsync` | Elimina actividad. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** Modelos/DbSet `Proyecto`, `ProyectoGrupo`, `ProyectoGrupoActividad`; los repositorios ejecutan procedimientos `PRY_*`, `PRYGRP_*` y `PRYGRPACT_*`, que ocultan los nombres de tablas físicas.
- **Operaciones:** Lectura/escritura/borrado mediante procedimientos `PRY_ProyectosByCampamento`, `PRY_ProyectoAgrega`, `PRY_ProyectoById`, `PRY_ProyectoModifica`, `PRY_ProyectoCopia`, `PRYGRP_*` y `PRYGRPACT_*`; reportes consultan `PRYGRPACT_ProyectoInforme`.
- **Campos Clave / Relaciones:** Proyecto enlaza `CampamentoId` y contiene grupos; grupo enlaza `ProyectoId` y contiene actividades. Proyecto incluye fechas, estado, tipo, activo e inicio automático.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. **RN-01:** La búsqueda de proyectos considera filtros de campamento/usuario, nombre, rango de inicio, tipo, estado activo y estado del proyecto.
2. **RN-02:** Los registros forman una jerarquía proyecto → grupo → actividad; las rutas de subrecursos incluyen esos identificadores.
3. **RN-03:** La copia requiere proyecto origen existente y un DTO válido; devuelve el nuevo proyecto.
4. **RN-04:** Las altas/ediciones validan el modelo y las operaciones que requieren el recurso comprueban que exista; los endpoints requieren rol `all`.
5. **RN-05:** Las rutas de asociación/eliminación OT se omiten aquí porque están documentadas en `DOC_MODULO_ORDENES_TRABAJO.md`.
