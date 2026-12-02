# Módulo: Entregas de valija

## 1. Propósito y Descripción General
Registra entregas de ítems de valija, sus líneas, estado/lista asociada y archivos cargados. Opera como subflujo asociado a valija en el mismo controlador y repositorio.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/gestion/controlValija/EntregaItemValijaNew.js`, `EntregaItemValijaEdit.js`; `Forms/NewEntregaItemValijaForm.js`; acciones/saga `valijas.js`.
- **Flujo de Navegación / Vistas:** `/app/gestion/controlvalijas/entrega/new` y `/app/gestion/controlvalijas/entrega/:id/edit`; puede iniciarse desde la edición de valija.
- **Entradas e Interacciones del Usuario:** crear/editar entrega, administrar sus ítems, finalizar entrega, cargar y descargar archivo adjunto.

## 3. Endpoints API (Backend)
Controlador `[Authorize]`, rol `all`.

| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| POST | `/api/valijas/entrega` | `ValijasControllers.CreateEntregaItemsValija` | Crea cabecera de entrega. |
| PUT | `/api/valijas/entrega/{id}` | `ValijasControllers.UpdateEntregaItemsValija` | Actualiza cabecera. |
| GET | `/api/valijas/entrega/{id}` | `ValijasControllers.GetEntregaItemsValijaById` | Obtiene entrega por ID. |
| POST | `/api/valijas/entrega/{id}/items` | `ValijasControllers.CreateItemEntregaValija` | Agrega línea de entrega. |
| GET | `/api/valijas/entrega/{id}/items` | `ValijasControllers.GetItemsEntregaValija` | Lista líneas de entrega. |
| GET | `/entrega/{id}/file` | `ValijasControllers.GetEntregaItemValijaFileByIdAsync` | Consulta archivo asociado; el atributo declara ruta absoluta, fuera del prefijo `/api/valijas`. |
| POST | `/api/valijas/entrega/file` | `ValijasControllers.UploadEntregaItemsValijaFile` | Sube archivo de entrega. |
| GET | `/api/valijas/entrega/{id}/download` | `ValijasControllers.DownloadEntregaItemsValijaFile` | Descarga archivo. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** DTOs `EntregaItemsValijaDto`, `ItemEntregaValijaFindDto`, `EntregaItemValijaFileDto`; modelo `EntregaItemValijaFile` (`Id`, `EntregaItemValijaId`, nombre, bytes, content type, usuario); procedimientos `VLJ_GuardaEntregaItemsValija`, `VLJ_GuardaItemEntregaValija`, `VLJ_ObtieneEntregaItemsValija`, `VLJ_ObtieneItemsEntregaValija`, `VLJ_EntregaItemValijaFile*`.
- **Operaciones:** CRUD de entrega/ítems, carga/lectura/descarga de archivo.
- **Campos Clave / Relaciones:** `EntregaItemValijaId` conecta archivo con entrega; bytes y tipo MIME se conservan. Entrega/ítems se manipulan con procedimientos; no se encontró modelo de persistencia completo de sus tablas.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. RN-01: entrega tiene cabecera y líneas independientes, con endpoints separados.
2. RN-02: carga/descarga debe conservar archivo binario, nombre, content type y usuario creador.
3. RN-03: operación de finalización y carga documental se presentan en la edición de entrega; no confundir con cierre/eliminación de valija.
4. RN-04: mantener la ruta absoluta inusual del endpoint de consulta de archivo hasta aclarar si es intencional; no asumir que está bajo `/api/valijas`.
