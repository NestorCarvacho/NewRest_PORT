# Módulo: Áreas de casilleros EPP

## 1. Propósito y Descripción General
Mantiene áreas de casilleros EPP por campamento, con nombre, observación y vigencia. El catálogo constituye el nivel superior de las secciones y casilleros.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/configuracion/eppCasillero/eppCasilleroAreas.js`; `Forms/SeleccionEppCasilleroAreaCreateEditForm.js`, búsqueda de área; acciones/saga `eppCasilleroAreas`.
- **Flujo de Navegación / Vistas:** `/app/config/eppcasilleroareas` (`components/Layout.js`).
- **Entradas e Interacciones del Usuario:** filtrar áreas, crear/editar/eliminar; asigna campamento, nombre, observación y vigencia.

## 3. Endpoints API (Backend)
Autorización `[Authorize]` y rol `all`.

| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/casillero-epp-area?{EppCasilleroAreaFindDto}` | `EppCasilleroAreasController.GetEppCasilleroAreaByFilterAsync` | Filtra área. |
| GET | `/api/casillero-epp-area/{id}` | `EppCasilleroAreasController.GetEppCasilleroAreaByIdAsync` | Obtiene área. |
| POST | `/api/casillero-epp-area` | `EppCasilleroAreasController.CreateEppCasilleroArea` | Crea área. |
| PUT | `/api/casillero-epp-area/{id}` | `EppCasilleroAreasController.UpdateEppCasilleroArea` | Actualiza área. |
| DELETE | `/api/casillero-epp-area/{id}?usuarioActualizacionId=` | `EppCasilleroAreasController.DeleteEppCasilleroArea` | Elimina; el método exige ID positivo y usuario de actualización. |
| POST | `/api/casillero-epp-area/delete-masive` | `EppCasilleroAreasController.DeleteMasiveEppCasilleroArea` | Elimina lote indicado en DTO de operación. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** entidad lógica `EppCasilleroArea`; procedimientos `EPP_CasilleroAreaByFilter`, `...Agrega`, `...ById` y operaciones SQL del repositorio.
- **Operaciones:** consulta y CRUD individual/masivo.
- **Campos Clave / Relaciones:** `Id`, `CampamentoId`, `Nombre`, `IsActive`, `Observacion` y auditoría. Procedimientos almacenados median persistencia; no se expone el nombre físico de tabla.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. RN-01: cada área pertenece a un campamento y puede filtrarse por campamento/nombre/estado activo según DTO.
2. RN-02: borrado individual requiere `usuarioActualizacionId` distinto de cero; operación masiva requiere usuario de operación y lista no vacía de IDs. En WEB, la llamada de borrado masivo envía query string pero no cuerpo, mientras el API espera `EppCasilleroMasiveOperacionDto` en el cuerpo.
3. RN-03: alta/edición valida DTO/model state y update requiere que el área exista.
