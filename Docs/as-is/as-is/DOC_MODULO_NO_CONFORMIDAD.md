# Módulo: No conformidad

## 1. Propósito y Descripción General
Gestiona una no conformidad/mejora desde su origen, causa, propuesta y seguimiento hasta cierre/anulación. La WEB modela etapas con estados de código `I`, `C`, `P`, `S`.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/gestion/noConformidad/noConformidad.js`, `noConformidadNew.js`, `noConformidadEdit.js`, `noConformidadPropuesta.js`, `noConformidadSeguimiento.js`; formularios `NewNoConformidadForm.js`, `SeleccionNoConformidadCierreForm.js`, forms de propuesta/seguimiento.
- **Flujo de Navegación / Vistas:** `/app/gestion/noConformidad`, `/new`, `/:id/edit`, informe `/app/gestion/informe/noConformidadInforme`; propuestas y seguimientos se muestran como subcomponentes/etapas de edición.
- **Entradas e Interacciones del Usuario:** búsqueda por filtros; alta, edición por etapas, propuesta/seguimiento, transición de estado, cierre/anulación; se ofrece informe, exportación y PDF.

## 3. Endpoints API (Backend)
Todos requieren autorización y rol `all`; `Controller`: `NoConformidadController`.

| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/no-conformidad?{NoConformidadFindDto}` | `NoConformidadGetByFilterAsync` | Busca por filtros. |
| GET | `/api/no-conformidad/{id}` | `NoConformidadGetByIdAsync` | Obtiene registro. |
| POST | `/api/no-conformidad/origen` | `NoConformidadCreateAsync` | Crea etapa de origen. |
| PUT | `/api/no-conformidad/{id}/origen` | `NoConformidadUpdateOrigenAsync` | Actualiza origen. |
| PUT | `/api/no-conformidad/{id}/causa` | `NoConformidadUpdateCausaAsync` | Actualiza causa. |
| PUT | `/api/no-conformidad/{id}/propuesta` | `NoConformidadUpdatePropuestaAsync` | Actualiza propuesta/solución de la cabecera. |
| PUT | `/api/no-conformidad/{id}/estado` | `NoConformidadChangeEstado` | Cambia estado. |
| PUT | `/api/no-conformidad/{id}/cierre` | `NoConformidadCierreAsync` | Cierra no conformidad. |
| PUT | `/api/no-conformidad/{id}/anulacion` | `NoConformiadadAnulaAsync` | Anula registro. |
| DELETE | `/api/no-conformidad/{id}` | `NoConformidadDeleteAsync` | Elimina registro. |
| GET | `/api/no-conformidad/informe?{NoConformidadInformeFindDto}` | `NoConformidadGetInformeAsync` | Consulta informe. |
| GET | `/api/no-conformidad/informe/export?{NoConformidadInformeFindDto}` | `NoConformidadGetInformeExportAsync` | Exporta informe. |
| GET | `/api/no-conformidad/{id}/pdf` | `NoConformidadPdfAsync` | Genera/descarga PDF incluyendo propuestas y seguimientos. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** entidades lógicas `NoConformidad`, `NoConformidadPropuesta`, `NoConformidadSeguimiento`; procedimientos `NCF_NoConformidad*`. `Propuestas` y `Seguimientos` de la entidad principal están marcadas `[NotMapped]`.
- **Operaciones:** consulta, alta, modificación por etapas, estado, cierre/anulación/borrado, informes y PDF.
- **Campos Clave / Relaciones:** campamento, tipo acción, supervisor, área, origen/mejora, descripción de desviación, receptor/fecha, causa/solución, acciones inmediata/final, evaluación de riesgo, implementación y cierre; estado y auditoría. Las etapas hijas se ligan por `NoConformidadId`.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. RN-01: UI habilita pestañas según estado: `I` origen; `C` causa; `P` propuesta; `S` seguimiento; la edición se permite para esos estados.
2. RN-02: en nueva instancia las etapas de causa/propuesta/seguimiento se deshabilitan; la causa se activa a partir de `C`, propuesta desde `P` y seguimiento sólo en `S`.
3. RN-03: origen, causa, propuesta, cambio de estado, cierre y anulación son operaciones separadas y deben respetar validación de ID/model state del API.
4. RN-04: PDF incluye propuestas y seguimientos consultados por el ID de la no conformidad; informe tiene endpoint de exportación.
