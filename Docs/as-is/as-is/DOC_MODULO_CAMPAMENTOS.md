# Módulo: Campamentos

## 1. Propósito y Descripción General
Mantiene la configuración de campamentos y su consulta por empresa mandante/minera, incluyendo alta, actualización, eliminación y vistas administrativas. Los campamentos son la raíz geográfica para solicitudes, reservas, pabellones e informes. API `api/campamentos`, sin versión confirmada.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `src/pages/configuracion/campamento/campamentos.js`, `campamentoNew.js`, `campamentoEdit.js`; acciones `src/actions/campamentos.js`, saga `src/sagas/campamentos.js`.
- **Flujo de Navegación / Vistas:** `Layout.js` declara `/app/config/campamento`, `/app/config/campamento/new`, `/app/config/campamento/:id/edit`.
- **Entradas e Interacciones del Usuario:** Búsqueda por empresa/minera, consulta administrativa, alta/edición y eliminación.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/campamentos` | `CampamentosControllers.GetAllCampamentos` | Lista campamentos por empresa mandante. |
| GET | `/api/campamentos/minera` | `CampamentosControllers.GetAllCampamentosMinera` | Lista campamentos por minera. |
| GET | `/api/campamentos/{id}` | `CampamentosControllers.GetCampamentoById` | Obtiene campamento. |
| PUT | `/api/campamentos/{id}` | `CampamentosControllers.UpdateCampamento` | Actualiza campamento. |
| DELETE | `/api/campamentos/{id}` | `CampamentosControllers.DeleteCampamento` | Elimina campamento. |
| GET | `/api/campamentos/camp-sgh` | `CampamentosControllers.GetCampamentoSGHPorCampEss` | Obtiene correspondencia de campamento SGH por id ESS. |
| GET | `/api/campamentos/allcampamentos` | `CampamentosControllers.GetAllAdminCampamentos` | Consulta administrativa. |
| GET | `/api/campamentos/getminera/{id}` | `CampamentosControllers.GetAllMinerasCampamento` | Consulta mineras asociadas al campamento. |
| POST | `/api/campamentos` | `CampamentosControllers.CreateCampamento` | Crea campamento. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `Campamentos` (DbSet `Campamentos`); operaciones de alta/actualización incluyen la relación con empresa y minera.
- **Operaciones:** Lectura por empresa/minera o administración; escritura/actualización y borrado. El repositorio realiza operaciones contra entidad `Campamento`.
- **Campos Clave / Relaciones:** `Id`, `Nombre`, observación/icono, fechas y usuario de auditoría; colecciones de `SolicitudesAlojamiento`, `Reservas` y relaciones con pabellones.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
- RN-01: Los listados se segmentan por empresa mandante o minera según endpoint; mantener el filtro correspondiente.
- RN-02: La creación recibe y persiste asociaciones de empresa/minera según lo implementado en `CreateCampamentoAsync`.
- RN-03: El campamento mantiene relaciones con solicitudes, reservas y pabellones; preservar esas claves en consultas y navegación de alojamiento.
- RN-04: N/A para una validación de unicidad o eliminación lógica no explícita en la capa consultada.
