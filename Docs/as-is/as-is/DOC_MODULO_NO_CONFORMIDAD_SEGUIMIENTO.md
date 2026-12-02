# Módulo: Seguimiento de no conformidad

## 1. Propósito y Descripción General
Registra revisiones de implementación para una no conformidad: fecha de seguimiento, resultado implementada, verificador y observación.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** subpantalla `pages/gestion/noConformidad/noConformidadSeguimiento.js`; `Forms/NewNoConformidadSeguimientoForm.js`; acciones/saga `noConformidadSeguimiento.js`.
- **Flujo de Navegación / Vistas:** se presenta como etapa de `/app/gestion/noConformidad/:id/edit`, integrada en `noConformidadEdit.js`; no existe ruta React independiente declarada.
- **Entradas e Interacciones del Usuario:** grilla de seguimientos, alta/edición en modal y eliminación con confirmación; fecha, indicador implementada, datos del verificador y observación.

## 3. Endpoints API (Backend)
Requieren autorización y rol `all`; forman parte de `NoConformidadController`.

| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/no-conformidad/{noConformidadId}/seguimiento` | `NoConformidadSeguimientoGetByNoConformidadIdAsync` | Lista seguimientos del padre. |
| GET | `/api/no-conformidad/{noConformidadId}/seguimiento/{id}` | `NoConformidadSeguimientoGetByIdAsync` | Obtiene seguimiento. |
| POST | `/api/no-conformidad/{noConformidadId}/Seguimiento` | `NoConformidadSeguimientoCreateAsync` | Crea seguimiento. |
| PUT | `/api/no-conformidad/{noConformidadId}/Seguimiento/{id}` | `NoConformidadSeguimientoUpdateAsync` | Actualiza seguimiento. |
| DELETE | `/api/no-conformidad/{noConformidadId}/Seguimiento/{id}` | `NoConformidadSeguimientoDeleteAsync` | Elimina seguimiento. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** entidad `NoConformidadSeguimiento`; procedimientos `NCF_NoConformidadSeguimientoGetByNoConformidadId`, `...GetById`, `...Agrega` y modificación/borrado vía repositorio.
- **Operaciones:** lectura y CRUD en contexto de no conformidad.
- **Campos Clave / Relaciones:** `NoConformidadId`, `Correlativo`, `FechaSeguimiento`, `Implementada`, `RutVerificador`, `NombreVerificador`, `Observacion` y auditoría.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. RN-01: cada seguimiento queda anidado a una no conformidad y se consulta por el ID padre.
2. RN-02: registrar resultado booleano `Implementada`, fecha, verificador y observación.
3. RN-03: el controlador valida ID y DTO/model state en alta/edición y devuelve 404 si no encuentra el registro.
