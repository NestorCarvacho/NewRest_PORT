# Módulo: Estándares y validación de habitación

## 1. Propósito y Descripción General
Permite definir estándares de habitación asociados a una empresa mandante y a ítems de inventario, y registrar validaciones de esos ítems por habitación y usuario. Incluye consultas y exportación del informe de validación.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** configuración: `standardsHabitacion.js`, `standardHabitacionNew.js`, `standardHabitacionEdit.js`; operación: `misValidacionesStandard.js`, `validacionStandardQR.js`, `ItemsSupervisionAseoForm.js`; informe: `informeValidacionStandard.js`, `informeValidacionStandardView.js`.
- **Flujo de Navegación / Vistas:** `/app/config/standardhabitacion`, `/app/config/standardhabitacion/new`, `/app/config/standardhabitacion/:id/edit`, `/app/config/itemsinventario/standardhabitacion/:id`, `/app/gestion/misvalidacionesstandard`, `/app/gestion/validacionstandardqr`, `/app/gestion/informe/validacionstandard`.
- **Entradas e Interacciones del Usuario:** alta/edición/eliminación de estándar y administración de ítems asociados; selección/escaneo QR de habitación para responder validación; consulta y filtros de validaciones e informe por ubicación, usuario, fechas y estándar.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/standards-habitacion?empresaMandanteId={id}&campamento={id}` | `StandardHabitacionControllers.GetAllStandardsHabitacion` | Lista estándares por empresa y campamento mediante `STD_ObtieneStandardsHabitacion`. |
| GET | `/api/standards-habitacion/{id}` | `StandardHabitacionControllers.GetStandardHabitacionById` | Obtiene estándar y datos asociados. |
| POST | `/api/standards-habitacion` | `StandardHabitacionControllers.CreateStandardHabitacion` | Crea estándar. |
| PUT | `/api/standards-habitacion/{id}` | `StandardHabitacionControllers.UpdateStandardHabitacion` | Actualiza estándar. |
| DELETE | `/api/standards-habitacion/{id}` | `StandardHabitacionControllers.DeleteStandardHabitacion` | Elimina estándar; devuelve HTTP 409 cuando tiene datos relacionados. |
| GET | `/api/validacionesStandard` | `ValidacionesStandardControllers.GetAllValidacionesStandard` | Consulta validaciones por empresa, campamento, fecha, usuario, ubicación y estándar usando `VST_ObtieneValidacionesStandard`. |
| POST | `/api/validacionesStandard` | `ValidacionesStandardControllers.CreateValidacionStandard` | Crea validación y sus valores mediante procedimientos `VST_GuardaValidacionStandard` y `VST_GuardaItemValidacionStandard`. |
| GET | `/api/validacionesStandard/informe-validacion-standard` | `ValidacionesStandardControllers.GetInformeValidacionStandard` | Genera Excel mediante `INF_ValidacionStandardHabitacion`. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `StandardsHabitacion`, `Habitaciones`, `ItemsInventario` y `DetalleInventariosHabitacion` están declaradas en el contexto/modelo; las validaciones y sus detalles se gestionan con procedimientos almacenados y no tienen entidad/tablas expuestas como `DbSet` específico en el código consultado.
- **Operaciones:** CRUD ORM para estándares; lectura de estándar por procedimiento almacenado; consulta, alta de cabecera/detalle e informe de validación vía procedimientos `VST_ObtieneValidacionesStandard`, `VST_GuardaValidacionStandard`, `VST_GuardaItemValidacionStandard` e `INF_ValidacionStandardHabitacion`.
- **Campos Clave / Relaciones:** `StandardHabitacion.Id`, `EmpresaMandanteId`, `Nombre`, `IsEditable` e `IsActive`; la relación con `Empresa` usa `EmpresaMandanteId`. El estándar tiene colecciones de habitaciones e ítems de inventario; `Habitacion` e `ItemInventario` son los objetos de selección/validación. El POST de validación recibe `HabitacionId`, `UsuarioCreacionId`, `FechaCreacion` y lista de `ItemInventarioId` con `Value`.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. El estándar se define por empresa mandante y nombre, con indicadores `IsEditable` e `IsActive`; su fecha y usuario de creación/modificación se conservan.
2. Una validación registra fecha, usuario y habitación, y después guarda cada ítem con el identificador de inventario, su valor y usuario.
3. La segunda fase de detalle solo se ejecuta cuando `VST_GuardaValidacionStandard` devuelve id positivo; el resultado no positivo se devuelve como HTTP 422 con errores.
4. La consulta de validación trata la fecha recibida como fecha desde y hasta del mismo día; se aceptan además filtros de empresa, campamento, usuario, módulo, piso, habitación y estándar.
5. El informe filtra por empresa/campamento/ubicación/usuario/intervalo de fechas/estándar/minera y se descarga como Excel.
6. Un estándar con datos referenciados no debe borrarse como si estuviera libre: el endpoint traduce el error de restricción SQL 547 a HTTP 409.
7. Los procedimientos SQL contienen la implementación material de lectura/escritura de validaciones; conservar su contrato hasta disponer de una especificación de esas reglas y tablas.
8. Los endpoints requieren autorización y rol `all`.
