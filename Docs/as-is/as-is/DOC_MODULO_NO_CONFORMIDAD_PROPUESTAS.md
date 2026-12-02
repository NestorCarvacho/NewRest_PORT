# Módulo: Propuestas de no conformidad

## 1. Propósito y Descripción General
Administra acciones correctivas/propuestas asociadas a una no conformidad, con correlativo, causa básica, acción, responsable, fecha compromiso y estado.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** subpantalla `pages/gestion/noConformidad/noConformidadPropuesta.js`; `Forms/NewNoConformidadPropuestaForm.js`; acciones/saga `noConformidadPropuesta.js`.
- **Flujo de Navegación / Vistas:** componente incrustado como etapa en `noConformidadEdit.js`; no tiene ruta independiente en `Layout.js`.
- **Entradas e Interacciones del Usuario:** grilla por correlativo, causa, acción, responsable, fecha y estado; modal para crear/ver/editar y confirmación de eliminación.

## 3. Endpoints API (Backend)
Autorización requerida, rol `all`; endpoints pertenecen a `NoConformidadController`.

| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/no-conformidad/{noConformidadId}/propuesta` | `NoConformidadPropuestaGetByNoConfimidadIdAsync` | Lista propuestas del padre. |
| GET | `/api/no-conformidad/{noConformidadId}/propuesta/{id}` | `NoConformidadPropuestaGetByIdAsync` | Obtiene propuesta por ID. |
| POST | `/api/no-conformidad/{noConformidadId}/propuesta` | `NoConformidadPropuestaCreateAsync` | Crea propuesta. |
| PUT | `/api/no-conformidad/{noConformidadId}/Propuesta/{id}` | `NoConformidadPropuestaUpdateAsync` | Actualiza propuesta (la plantilla de ruta usa `Propuesta`, ASP.NET Core enruta sin distinción de mayúsculas en configuración usual). |
| DELETE | `/api/no-conformidad/{noConformidadId}/Propuesta/{id}` | `NoConformidadPropuestaDeleteAsync` | Elimina propuesta. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** entidad `NoConformidadPropuesta`; procedimientos `NCF_NoConformidadPropuestaGetByNoConformidadId`, `...GetById`, `...Agrega` y modificación/borrado del repositorio.
- **Operaciones:** lectura y CRUD dentro del contexto padre.
- **Campos Clave / Relaciones:** `NoConformidadId`, `Correlativo`, `CausaBasica`, `Accion`, `UsuarioResponsableId`, nombre/apellidos responsable, `FechaCompromiso`, estado y auditoría.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. RN-01: toda propuesta queda asociada al ID de no conformidad de la ruta.
2. RN-02: el listado muestra correlativo/orden, causa básica, acción, responsable, fecha compromiso y estado.
3. RN-03: alta/edición validan DTO/model state; la eliminación se realiza mediante ruta anidada del padre, no como entidad global independiente.
