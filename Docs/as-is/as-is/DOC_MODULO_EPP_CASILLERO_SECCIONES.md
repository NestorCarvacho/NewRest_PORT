# Módulo: Secciones de casilleros EPP

## 1. Propósito y Descripción General
Define secciones bajo un área de casilleros, con prefijo y rango/número que se usan para organizar e identificar casilleros.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/configuracion/eppCasillero/eppCasilleroSecciones.js`; `Forms/SeleccionEppCasilleroSeccionCreateEditForm.js`, `SearchEppCasilleroSeccionForm.js`; acciones/saga `eppCasilleroSecciones`.
- **Flujo de Navegación / Vistas:** `/app/config/eppcasillerosecciones` (`components/Layout.js`).
- **Entradas e Interacciones del Usuario:** filtra por criterios de sección; crea, edita y elimina; formulario usa área, nombre, prefijo, número/cantidad, observación y vigencia.

## 3. Endpoints API (Backend)
Todos requieren autorización y rol `all`.

| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/casillero-epp-seccion?{EppCasilleroSeccionFindDto}` | `EppCasilleroSeccionesController.GetEppCasilleroSeccionByFilterAsync` | Lista por filtros. |
| GET | `/api/casillero-epp-seccion/{id}` | `EppCasilleroSeccionesController.GetEppCasilleroSeccionByIdAsync` | Obtiene sección. |
| POST | `/api/casillero-epp-seccion` | `EppCasilleroSeccionesController.CreateEppCasilleroSeccion` | Crea sección y pasa `Cantidad` al repositorio. |
| PUT | `/api/casillero-epp-seccion/{id}` | `EppCasilleroSeccionesController.UpdateEppCasilleroSeccion` | Actualiza sección existente. |
| DELETE | `/api/casillero-epp-seccion/{id}?usuarioActualizacionId=` | `EppCasilleroSeccionesController.DeleteEppCasilleroSeccion` | Elimina sección; requiere ID positivo y usuario no cero. |
| POST | `/api/casillero-epp-seccion/delete-masive` | `EppCasilleroSeccionesController.DeleteMasiveEppCasilleroSeccion` | Operación masiva con IDs. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** entidad lógica `EppCasilleroSeccion`; procedimientos `EPP_CasilleroSeccionByFilter`, `...ById` y operaciones del repositorio.
- **Operaciones:** lectura/CRUD individual y masivo.
- **Campos Clave / Relaciones:** `AreaId`, `AreaNombre`, `Nombre`, `Prefijo`, `Numero`, `IsActive`, `Observacion`, auditoría. El DTO de creación incorpora `Cantidad`, que el repositorio recibe para la creación. No se identifica nombre físico de tabla en el modelo.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. RN-01: una sección tiene `AreaId` padre; conservar el prefijo y número para organizar casilleros.
2. RN-02: creación transmite además `Cantidad` al repositorio, no sólo los campos visibles de la entidad.
3. RN-03: las operaciones masivas exigen usuario de operación e IDs; el borrado individual valida ID y usuario de actualización. La acción WEB de borrado masivo sólo envía query string y el API espera el DTO de operación en el cuerpo.
