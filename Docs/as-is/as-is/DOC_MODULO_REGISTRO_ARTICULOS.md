# Módulo: Registro de artículos

## 1. Propósito y Descripción General
Gestiona el encabezado de una entrega/devolución de artículos entre entregador y receptor. Mantiene identidades y datos snapshot de ambas partes, grupo, fecha, turno y estado; los artículos/ubicaciones del registro se administran en el módulo de habitación.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/gestion/registroArticulo/registroArticulos.js`, `registroArticuloNew.js`, `registroArticuloEdit.js`, informe `pages/gestion/informe/registroArticulo/informeRegistroArticulos.js`; `Forms/NewRegistroArticuloForm.js`, `SearchRegistroArticuloForm.js`, `InformeRegistroArticuloForm.js`; acciones/saga `registrosArticulos`.
- **Flujo de Navegación / Vistas:** `/app/gestion/registroarticulos`, `/new`, `/:id/edit`, `/app/gestion/informe/registroarticulos` (`Layout.js`).
- **Entradas e Interacciones del Usuario:** filtros de consulta, alta y edición del encabezado; edición incluye líneas de artículos/habitaciones; operaciones específicas para anular/finalizar; informe consultable/exportable.

## 3. Endpoints API (Backend)
Todos usan autorización y rol `all`.

| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/registro-articulos?{RegistroArticuloFindDto}` | `RegistroArticuloController.GetRegistroBySearchFilter` | Consulta por filtros. |
| GET | `/api/registro-articulos/{id}` | `RegistroArticuloController.GetRegistroArticulosById` | Obtiene encabezado; 404 si no existe. |
| POST | `/api/registro-articulos` | `RegistroArticuloController.CreateRegistroArticulo` | Crea registro de artículo. |
| PUT | `/api/registro-articulos/{id}` | `RegistroArticuloController.UpdateRegistroArticulo` | Actualiza registro existente. |
| DELETE | `/api/registro-articulos/{id}?UsuarioActualizacionId={id}` | `RegistroArticuloController.DeleteRegistroArticulo` | Elimina con usuario de actualización en query. |
| PUT | `/api/registro-articulos/{id}/anulacion` | `RegistroArticuloController.AnularRegistroArticulo` | Anula registro. |
| PUT | `/api/registro-articulos/{id}/finalizacion` | `RegistroArticuloController.FinalizaRegistroArticulo` | Finaliza registro. |
| GET | `/api/registro-articulos/informe?{RegistroArticuloInformeFindDto}` | `RegistroArticuloController.GetInformeRegistroBySearchFilter` | Consulta informe. |
| GET | `/api/registro-articulos/informe/export?{RegistroArticuloInformeFindDto}` | `RegistroArticuloController.ExportInformeRegistroBySearchFilter` | Exporta informe. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** entidad lógica `RegistroArticulo`; almacenamiento consultado por procedimientos `REGART_RegistroArticulosObtenerByFilter`, `REGART_RegistroArticulosAgrega`, `REGART_RegistroArticulosById`, `REGART_RegistroArticulosModifica` e informe `REGART_RegistroArticulosInformeByFilter`.
- **Operaciones:** lectura, alta, edición, borrado, anulación, finalización e informe.
- **Campos Clave / Relaciones:** ID; datos entregador/receptor (usuario/empresa, rut, nombre y cargo); `GrupoArticulosId`, código/nombre del grupo; `FechaEntrega`, `CampamentoId`, `TurnoRecibeId`; `EstadoTabla`, `Estado`, `EstadoNombre`; auditoría. Campos snapshot se almacenan junto a IDs según la entidad.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. RN-01: al crear se crea el encabezado con campamento y grupo; la WEB normaliza `FechaEntrega` a día calendario antes de enviar en alta/edición.
2. RN-02: conservar datos históricos de los participantes (identificación, empresa y cargo) además de los IDs.
3. RN-03: anulación y finalización son operaciones explícitas distintas a editar o borrar y deben permanecer separadas.
4. RN-04: endpoint de borrado requiere `UsuarioActualizacionId`; las acciones de edición/informe deben conservar filtros y exportación actuales.
