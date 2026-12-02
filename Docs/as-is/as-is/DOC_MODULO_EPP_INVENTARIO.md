# Módulo: Inventario EPP

## 1. Propósito y Descripción General
Controla unidades/líneas de EPP por campamento, con asignación, devolución, anulación, bitácora e informes. La API recibe cantidades en alta y el repositorio asigna identificación de fajo.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/configuracion/eppInventario/eppInventarios.js`, `pages/gestion/eppInventario/eppInventarios.js`, `pages/gestion/informe/eppInventario/informeEppInventario.js`; formularios `SeleccionEppInventarioCreateForm.js`, `SearchEppInventarioForm.js`, `SearchEppInventarioAsignaDevuelveForm.js`, `InformeEppInventarioForm.js`; acciones/saga `eppInventarios`.
- **Flujo de Navegación / Vistas:** `/app/config/eppInventario`, `/app/gestion/eppInventario`, `/app/gestion/informe/eppInventarioInforme`.
- **Entradas e Interacciones del Usuario:** crear/consultar EPP, asignar/desasignar/anular, consultar historial, filtrar fechas/código/estado y exportar informe.

## 3. Endpoints API (Backend)
Rutas protegidas con `[Authorize]`, rol `all`.

| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/inventario-epp?{EppInventarioLineaFindDto}` | `EppInventarioController.GetEppLineasByFilterAsync` | Lista líneas por filtro. |
| GET | `/api/inventario-epp/{id}` | `EppInventarioController.GetEppLineaByIdAsync` | Consulta línea. |
| GET | `/api/inventario-epp/Fajo/{id}` | `EppInventarioController.GetEppLineaByFajoNum` | Consulta por número de fajo. |
| POST | `/api/inventario-epp` | `EppInventarioController.CreateEppInvenarioLineas` | Crea cantidad de líneas. |
| PUT | `/api/inventario-epp/{id}` | `EppInventarioController.UpdateEppInventarioLinea` | Actualiza línea. |
| DELETE | `/api/inventario-epp/{id}` | `EppInventarioController.DeleteEppInventarioLinea` | Elimina línea. |
| PUT | `/api/inventario-epp/{id}/asignacion` | `EppInventarioController.AsignaEppInventarioLinea` | Asigna línea. |
| PUT | `/api/inventario-epp/{id}/desasignacion` | `EppInventarioController.DesAsignaEppInventarioLinea` | Desasigna línea. |
| PUT | `/api/inventario-epp/{id}/anulacion?usuarioAnulacionId=` | `EppInventarioController.AnulaEppInventarioLinea` | Anula línea. |
| GET | `/api/inventario-epp/bitacora?{EppInventarioBitacoraFindDto}` | `EppInventarioController.GetEppBitacoraByFilterAsync` | Historial de movimientos. |
| GET | `/api/inventario-epp/informe?{EppInventarioInformeFindDto}` | `EppInventarioController.GetInformeEppInventarioBySearchFilter` | Informe. |
| GET | `/api/inventario-epp/informe/export?{EppInventarioInformeFindDto}` | `EppInventarioController.ExportInformeEppInventarioBySearchFilter` | Exportación. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** entidad lógica `EppInventarioLinea`; `EppInventarioBitacora` e informe de bitácora. Procedimientos `EPP_Inventario*` y `Epp_InventarioModifica`.
- **Operaciones:** alta/edición/borrado, asignación/desasignación/anulación, consulta de movimientos e informes.
- **Campos Clave / Relaciones:** `CampamentoId`, `Codigo`, `Descripcion`, `IdTabla`, `Estado`, `FajoNum`, `BitacoraId`, `Observacion` y auditoría. El almacenamiento se ejecuta mediante procedimientos almacenados.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. RN-01: creación recibe `Cantidad` y el repositorio crea las líneas mediante `EPP_InventarioAgrega`; el dato fajo debe conservarse.
2. RN-02: asignar, desasignar y anular son transiciones explícitas; filtros de lista incluyen campamento, código, estado y rango de fechas de creación.
3. RN-03: bitácora/informe incluyen criterios de movimiento, línea/código, origen/destino y estado; se ofrece exportación.
