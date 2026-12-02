# Módulo: Órdenes de servicio

## 1. Propósito y Descripción General
Administra órdenes de servicio por empresa mandante, con número de orden, razón social, check-in/check-out y trazabilidad de creación/actualización.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** API web `ordenServicio` en `helpers/api.js`; formularios `Forms/NewOrdenServicioForm.js` y `SearchOtForm.js` participan en flujos de mantención/orden. La fuente consultada no muestra una página de lista autónoma de órdenes de servicio.
- **Flujo de Navegación / Vistas:** N/A como ruta frontend independiente identificada; se consume desde vistas/selección de orden.
- **Entradas e Interacciones del Usuario:** seleccionar empresa, consultar órdenes, crear/editar datos de orden donde el formulario se invoca.

## 3. Endpoints API (Backend)
Todas las rutas requieren autorización y rol `all`.

| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/ordenes-servicio?empresaMandanteId={id}` | `OrdenServicioControllers.GetAllOrdenesServicio` | Lista por empresa mandante. |
| GET | `/api/ordenes-servicio/{id}` | `OrdenServicioControllers.GetOrdenServicioById` | Obtiene vista por ID. |
| POST | `/api/ordenes-servicio` | `OrdenServicioControllers.CreateOrdenServicio` | Crea orden. |
| PUT | `/api/ordenes-servicio/{id}` | `OrdenServicioControllers.UpdateOrdenServicio` | Actualiza existente. |
| DELETE | `/api/ordenes-servicio/{id}` | `OrdenServicioControllers.DeleteOrdenServicio` | Elimina; FK relacionada genera HTTP 409. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `OrdenServicio` (`DbSet<OrdenServicio> OrdenesServicio`), con relación a `Empresa` y `Usuario` de auditoría.
- **Operaciones:** lectura y CRUD.
- **Campos Clave / Relaciones:** `NumeroOrden` (requerido, máximo 20), `EmpresaMandanteId` (requerido), `RazonSocial` (requerida, máximo 100), `CheckIn` requerido, `CheckOut` opcional, fechas/usuarios de auditoría.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. RN-01: consulta de lista requiere empresa mandante.
2. RN-02: número, empresa, razón social y check-in son requeridos según anotaciones del modelo; razón social y número mantienen límites 100 y 20 caracteres.
3. RN-03: update/delete comprueban existencia; borrar con dependencia SQL 547 responde 409.
