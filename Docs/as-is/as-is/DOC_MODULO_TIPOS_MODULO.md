# Módulo: Tipos de módulo

## 1. Propósito y Descripción General
Mantiene los tipos de módulo asociados a una empresa mandante, con nombre, estado y control de editabilidad.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/configuracion/tipoModulo/tiposModulo.js`, `tipoModuloNew.js`, `tipoModuloEdit.js`, `components/Forms/NewTipoModuloForm.js`.
- **Flujo de Navegación / Vistas:** `/app/config/tipomodulo`, `/app/config/tipomodulo/new`, `/app/config/tipomodulo/:id/edit`.
- **Entradas e Interacciones del Usuario:** Listado filtrado por mandante, alta, edición y eliminación; confirmación de borrado según el listado.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/tipos-modulo?empresaMandanteId={id}` | `TipoModuloController.GetAllTiposModulo` | Lista tipos para el mandante. |
| GET | `/api/tipos-modulo/{id}` | `TipoModuloController.GetTipoModuloById` | Obtiene tipo. |
| POST | `/api/tipos-modulo` | `TipoModuloController.CreateTipoModulo` | Crea tipo. |
| PUT | `/api/tipos-modulo/{id}` | `TipoModuloController.UpdateTipoModulo` | Actualiza tipo. |
| DELETE | `/api/tipos-modulo/{id}` | `TipoModuloController.DeleteTipoModulo` | Elimina tipo. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `TiposModulo` (`TipoModulo`), `Empresas` y módulos asociados.
- **Operaciones:** Lectura, alta, actualización y eliminación mediante `ITipoModuloRepository` y el conjunto `TiposModulo`.
- **Campos Clave / Relaciones:** `Id`, `EmpresaMandanteId`, `Nombre`, `IsEditable`, `IsActive`, auditoría; relación de tipo con módulos.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. **RN-01:** Cada tipo pertenece a una empresa mandante.
2. **RN-02:** Se persisten por separado los indicadores `IsEditable` e `IsActive`.
3. **RN-03:** Las operaciones de escritura requieren autorización/rol `all` y validación del modelo; borrar con relaciones referenciales devuelve `409` ante error FK `547`.
