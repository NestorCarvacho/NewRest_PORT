# Módulo: EPP casilleros

## 1. Propósito y Descripción General
Administra casilleros individuales asociados a área y sección, incluyendo numeración, estado, observación, asignación/desasignación y bitácora.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/configuracion/eppCasillero/eppCasilleros.js`, `pages/gestion/eppCasillero/eppCasilleroAsignacion.js`; `Forms/SeleccionEppCasilleroCreateEditForm.js`, `SearchEppCasilleroForm.js`, `SearchEppCasilleroAsignaDevuelveForm.js`, `InformeEppCasilleroForm.js`.
- **Flujo de Navegación / Vistas:** configuración `/app/config/eppcasilleros`, asignación `/app/gestion/eppCasilleros`, informe `/app/gestion/informe/eppCasilleroInforme` (`Layout.js`).
- **Entradas e Interacciones del Usuario:** filtrar casilleros; alta/edición/baja o anulación; asignar/desasignar persona; revisar bitácora e informe/exportación.

## 3. Endpoints API (Backend)
Todos requieren `[Authorize]`, rol `all`.

| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/casillero-epp?{EppCasilleroFindDto}` | `EppCasillerosController.GetEppCasilleroByFilterAsync` | Filtro de casilleros. |
| GET | `/api/casillero-epp/{id}` | `EppCasillerosController.GetEppCasilleroByIdAsync` | Consulta por ID. |
| POST | `/api/casillero-epp` | `EppCasillerosController.CreateEppCasillero` | Crea casillero. |
| PUT | `/api/casillero-epp/{id}` | `EppCasillerosController.UpdateEppCasillero` | Actualiza casillero. |
| DELETE | `/api/casillero-epp/{id}?usuarioActualizacionId=` | `EppCasillerosController.DeleteEppCasillero` | Elimina con usuario de actualización. |
| PUT | `/api/casillero-epp/{id}/anulacion?usuarioAnulacionId=` | `EppCasillerosController.AnulaEppCasillero` | Anula casillero. |
| POST | `/api/casillero-epp/delete-masive` | `EppCasillerosController.DeleteMasiveEppCasillero` | Baja masiva por lista de IDs y usuario de operación en el cuerpo. |
| PUT | `/api/casillero-epp/{id}/asignacion` | `EppCasillerosController.AsignaEppCasillero` | Asigna casillero. |
| PUT | `/api/casillero-epp/{id}/desasignacion` | `EppCasillerosController.DesAsignaEppCasillero` | Desasigna casillero. |
| GET | `/api/casillero-epp/bitacora?{EppCasilleroBitacoraFindDto}` | `EppCasillerosController.GetEppBitacoraByFilterAsync` | Consulta historial. |
| GET | `/api/casillero-epp/informe?{EppCasilleroInformeFindDto}` | `EppCasillerosController.GetInformeCasilleroBySearchFilter` | Informe. |
| GET | `/api/casillero-epp/informe/export?{EppCasilleroInformeFindDto}` | `EppCasillerosController.ExportInformeEppCasilleroBySearchFilter` | Exportación. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** entidad lógica `EppCasillero`, además de `EppCasilleroBitacora` e informe de bitácora; repositorio consulta procedimientos `EPP_Casillero*`.
- **Operaciones:** consulta, CRUD, anulación, asignación/desasignación, bitácora e informe.
- **Campos Clave / Relaciones:** casillero incluye `AreaId`, `SeccionId`, número, estado, observación y auditoría; `BitacoraId` y nombres de área/sección se exponen en la forma. La persistencia se efectúa mediante procedimientos almacenados; no se confirma un nombre físico de tabla en este modelo.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. RN-01: mantener la relación del casillero con área y sección y su número/estado.
2. RN-02: asignar, desasignar, anular y borrar son operaciones diferentes y producen historial de operación según el repositorio de bitácora.
3. RN-03: las operaciones masivas exigen usuario de operación y al menos un ID; el borrado individual valida ID. La acción WEB de borrado masivo envía query string sin cuerpo, pero el API espera `EppCasilleroMasiveOperacionDto` en el cuerpo.
4. RN-04: conservar filtros, bitácora e informes/exportación disponibles.
