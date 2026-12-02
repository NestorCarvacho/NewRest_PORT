# Módulo: Desalojos, objetos y documentos

## 1. Propósito y Descripción General
Registra desalojos, sus objetos y documentos; admite consulta filtrada, alta/edición, anulación, finalización, entrega, descarga de adjuntos y generación/descarga de PDF e informes. Los controladores confirman `api/desalojo` y `api/desalojo-objetos`, sin versión confirmada.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `src/pages/gestion/desalojo/desalojos.js`, `desalojoNew.js`, `desalojoEdit.js`, `desalojoView.js`, `desalojoPrint.js`; acciones y sagas `desalojos.js`, `desalojoObjetos.js`, `desalojoDocumentos.js`.
- **Flujo de Navegación / Vistas:** `Layout.js`: `/app/gestion/desalojos`, `/app/gestion/desalojos/new`, `/app/gestion/desalojos/:id/edit`, `/app/gestion/desalojos/:id/view`, `/app/gestion/desalojos/:id/print` e `/app/gestion/informe/desalojos`.
- **Entradas e Interacciones del Usuario:** Filtrar por campamento, usuarios, ubicación, RUT/nombre de acompañante, fechas y estado; crear/editar, anular, finalizar, registrar entrega, administrar objetos, cargar/descargar documentos e imprimir/descargar PDF.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/desalojo` | `DesalojosController.GetDesalojoByFilterAsync` | Lista desalojos por filtros. |
| GET | `/api/desalojo/{id}` | `DesalojosController.GetDesalojoByIdAsync` | Obtiene desalojo con relaciones. |
| POST | `/api/desalojo` | `DesalojosController.CreateDesalojo` | Registra desalojo. |
| DELETE | `/api/desalojo/{id}` | `DesalojosController.DeleteDesalojo` | Elimina desalojo. |
| PUT | `/api/desalojo/{id}/anulacion` | `DesalojosController.AnulaDesalojo` | Anula desalojo. |
| PUT | `/api/desalojo/{id}/finalizacion` | `DesalojosController.FinalizaDesalojo` | Finaliza desalojo. |
| PUT | `/api/desalojo/{id}/entrega` | `DesalojosController.EntregaDesalojo` | Registra entrega. |
| PUT | `/api/desalojo/{id}` | `DesalojosController.UpdateDesalojo` | Actualiza datos. |
| GET | `/api/desalojo/informe` | `DesalojosController.GetInformeDesalojoBySearchFilter` | Consulta informe filtrado. |
| GET | `/api/desalojo/informe/export` | `DesalojosController.ExportInformeDesalojoBySearchFilter` | Exporta informe. |
| GET | `/api/desalojo/{id}/documento` | `DesalojosController.GetDocumentoByIdAsync` | Obtiene documentos del desalojo. |
| POST | `/api/desalojo/documento` | `DesalojosController.UploadDocumento` | Carga documento. |
| GET | `/api/desalojo/{id}/download` | `DesalojosController.DownloadDocumento` | Descarga documento. |
| GET | `/api/desalojo/{id}/pdf` | `DesalojosController.DownloadPdfDesalojo` | Genera/descarga PDF. |
| GET | `/api/desalojo-objetos` | `DesalojoObjetosController.GetDesalojoObjetoByDesalojoIdAsync` | Lista objetos por desalojo. |
| GET | `/api/desalojo-objetos/{id}` | `DesalojoObjetosController.GetDesalojoObjetoByIdAsync` | Obtiene objeto. |
| POST | `/api/desalojo-objetos` | `DesalojoObjetosController.CreateDesalojoObjeto` | Agrega objeto. |
| DELETE | `/api/desalojo-objetos/{id}` | `DesalojoObjetosController.DeleteDesalojoObjeto` | Elimina objeto. |
| PUT | `/api/desalojo-objetos/{id}` | `DesalojoObjetosController.UpdateDesalojoObjeto` | Actualiza objeto. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** Entidades `Desalojo`, `DesalojoObjeto` y `DesalojoDocumento`; las operaciones se implementan con procedimientos `DJO_DesalojoGetByFilter`, `DJO_DesalojoAgrega`, `DJO_DesalojoGetById`, `DJO_DesalojoDocumentoAgrega`, `DJO_DesalojoDocumentoGetById`, `DJOOBJ_DesalojoObjetosGetByDesalojoId`, `DJOOBJ_DesalojoObjetosGetById` y procedimientos afines. Los nombres físicos de tabla no están especificados en la capa revisada.
- **Operaciones:** Lectura, alta/actualización y eliminación de desalojo y objetos; escritura/lectura de documento y descarga; acciones de estado de desalojo; lectura/exportación de informe.
- **Campos Clave / Relaciones:** `Desalojo` referencia campamento, usuarios/huésped y ubicación desalojada; conserva fechas, estado, información de entrega/anulación/finalización y auditoría. `DesalojoDocumento` tiene `Id`, `DesalojoId`, nombre, tipo de contenido y usuario creador. `DesalojoObjeto` registra descripción, cantidad y vínculo/auditoría.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
- RN-01: El filtro de desalojo considera campamento, receptor, desalojado, pabellón, módulo, habitación, usuario que desalojó, datos de acompañante, rango de fechas y estado.
- RN-02: Anulación, finalización y entrega son operaciones distintas con rutas/DTOs propios; conservar sus datos de usuario y fechas de operación.
- RN-03: La consulta del desalojo agrega objetos asociados antes de construir el resultado; conservar la relación por `DesalojoId`.
- RN-04: Los documentos se persisten/recuperan mediante procedimientos dedicados y se asocian al desalojo por `DesalojoId`; preservar nombre, tipo y contenido.
- RN-05: Transiciones/validaciones internas de los procedimientos `DJO_*` no son visibles en C# (N/A para detalle de regla en esta capa).
