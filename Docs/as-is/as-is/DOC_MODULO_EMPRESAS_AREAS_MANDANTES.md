# Módulo: Empresas, áreas y mandantes

## 1. Propósito y Descripción General
Administra empresas contratistas/mandantes, áreas asociadas a una empresa y la relación entre las áreas de una contratista y una empresa mandante. La edición de empresa también muestra sus órdenes de servicio, documentadas en `DOC_MODULO_ORDENES_SERVICIO.md`.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/configuracion/empresa/empresas.js`, `empresaNew.js`, `empresaEdit.js`, `components/Forms/NewEmpresaForm.js`, `SearchEmpresaForm.js`.
- **Flujo de Navegación / Vistas:** `/app/config/empresa`, `/app/config/empresa/new`, `/app/config/empresa/:id/edit`.
- **Entradas e Interacciones del Usuario:** Búsqueda paginada por RUT, nombre, tipo, correo, teléfono y estado; alta/edición; edición de áreas/relación con mandante; selección de unidad de negocio. La lista muestra tipo de empresa, unidad y estado.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/empresas` | `EmpresasControllers.GetAllEmpresas` | Busca empresas con filtros. |
| GET | `/api/empresas/{id}` | `EmpresasControllers.GetEmpresaById` | Obtiene empresa. |
| POST | `/api/empresas` | `EmpresasControllers.CreateEmpresa` | Crea empresa. |
| PUT | `/api/empresas/{id}` | `EmpresasControllers.UpdateEmpresa` | Actualiza empresa. |
| PUT | `/api/empresas/{id}/areas` | `EmpresasControllers.UpdateAreasEmpresa` | Actualiza áreas relacionadas. |
| DELETE | `/api/empresas/{id}` | `EmpresasControllers.DeleteEmpresa` | Elimina empresa. |
| GET | `/api/areas-empresa` | `AreaEmpresaController.GetAllAreasEmpresa` | Lista áreas de empresa. |
| GET | `/api/areas-empresa/{id}` | `AreaEmpresaController.GetAreaEmpresaById` | Obtiene área. |
| POST | `/api/areas-empresa` | `AreaEmpresaController.CreateAreaEmpresa` | Crea área. |
| PUT | `/api/areas-empresa/{id}` | `AreaEmpresaController.UpdateAreaEmpresa` | Actualiza área. |
| DELETE | `/api/areas-empresa/{id}` | `AreaEmpresaController.DeleteAreaEmpresa` | Elimina área. |
| GET | `/api/areas?empresaMandanteId={id}` | `AreaEmpresaMandanteControllers.GetAllAreasEmpresaMandanteAsync` | Lista áreas disponibles para mandante. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `Empresas`, `AreasEmpresa`, `EmpresasMandanteAreasEmpresaContratista` (DbSet `EmpresaMandanteAreaEmpresa`) y `UnidadesNegocio`.
- **Operaciones:** Lectura, creación, actualización y eliminación de empresas/áreas; lectura de áreas por mandante; cambios de relaciones empresa-área. `Empresa` y `AreaEmpresa` se persisten mediante EF.
- **Campos Clave / Relaciones:** Empresa: RUT, nombre, tipo, unidad de negocio, empresa mandante, estado y contacto. Área: nombre, `EmpresaId`, `TurnoId`, estado. La unión mandante-área contratista tiene clave compuesta (`EmpresaMandanteId`, `AreaEmpresaContratistaId`).

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. **RN-01:** El tipo de empresa se guarda mediante `TipoEmpresaTabla`/`TipoEmpresa` y se vincula a la lista correspondiente; la empresa puede asociarse a una unidad de negocio y a una empresa mandante.
2. **RN-02:** Las áreas pertenecen a una empresa y pueden estar vinculadas a un turno; el estado activo se conserva.
3. **RN-03:** La asociación mandante-área contratista es una relación explícita con clave compuesta y auditoría de creación.
4. **RN-04:** Las operaciones de gestión requieren autenticación y rol `all`; las entradas se validan antes de persistir.
