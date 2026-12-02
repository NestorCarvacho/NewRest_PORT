# Módulo: Tipos de instalación

## 1. Propósito y Descripción General
Configura tipos de instalación por empresa mandante; el tipo puede marcarse como reservable y relacionarse con grupo de actividades de aseo.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/configuracion/tipoInstalacion/tiposInstalacion.js`, `tipoInstalacionNew.js`, `tipoInstalacionEdit.js`, `components/Forms/NewTipoInstalacionForm.js`.
- **Flujo de Navegación / Vistas:** `/app/config/tipoinstalacion`, `/app/config/tipoinstalacion/new`, `/app/config/tipoinstalacion/:id/edit`.
- **Entradas e Interacciones del Usuario:** Listado, alta, edición y eliminación; el formulario permite configurar nombre y datos de empresa/estado y, cuando se ofrece, reservabilidad y grupo de actividad.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/tipos-instalacion` | `TipoInstalacionController.GetAllTiposInstalacion` | Lista tipos con filtros de mandante/campamento/minera. |
| GET | `/api/tipos-instalacion/{id}` | `TipoInstalacionController.GetTipoInstalacionById` | Obtiene tipo. |
| POST | `/api/tipos-instalacion` | `TipoInstalacionController.CreateTipoInstalacion` | Crea tipo. |
| PUT | `/api/tipos-instalacion/{id}` | `TipoInstalacionController.UpdateTipoInstalacion` | Actualiza tipo. |
| DELETE | `/api/tipos-instalacion/{id}` | `TipoInstalacionController.DeleteTipoInstalacion` | Elimina tipo. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `TiposInstalacion` (`TipoInstalacion`), `Empresas`, habitaciones e ítems de checklist relacionados.
- **Operaciones:** Lectura de tipos con `TIN_ObtieneTiposInstalacion`; alta/cambio/baja mediante el repositorio y `TiposInstalacion`.
- **Campos Clave / Relaciones:** `EmpresaMandanteId`, `Nombre`, `GrupoActividadAseoId`, `IsEditable`, `IsActive`, `IsReservable`; relaciones con habitaciones y elementos de checklist.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. **RN-01:** El tipo de instalación requiere una empresa mandante y nombre; mantiene estado activo y bandera de editabilidad.
2. **RN-02:** `IsReservable` y `GrupoActividadAseoId` son opcionales en el modelo y deben conservarse cuando se informan.
3. **RN-03:** La eliminación puede producir conflicto `409` cuando hay datos relacionados (error de FK 547).
4. **RN-04:** Los endpoints administrativos requieren rol `all` y validan `ModelState` para altas y cambios.
