# Módulo: Censos

## 1. Propósito y Descripción General
Registra censos de camas ocupadas por habitación, fecha y turno; permite consultar censos por filtros/usuario y producir informes de gestión, ocupabilidad y estado de pago. API `api/censos`, sin versión confirmada.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `src/pages/gestion/censo/censos.js`, `misCensos.js`, `censoQR.js`, `src/pages/gestion/informe/censo/informeCenso.js` y `src/pages/gestion/informe/powerBi/informeOcupabilidadCenso.js`; acciones/saga `censos.js`.
- **Flujo de Navegación / Vistas:** `Layout.js` declara `/app/gestion/censo`, `/app/gestion/miscensos`, `/app/gestion/censoqr`, `/app/gestion/informe/censo` y `/app/gestion/informe/ocupabilidad`.
- **Entradas e Interacciones del Usuario:** Selección de campamento/habitación/fecha/turno, captura y sincronización de ocupación, consulta de censos propios y filtros de informes.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/censos` | `CensosControllers.GetAllCensos` | Consulta censos por parámetros. |
| GET | `/api/censos/creados` | `CensosControllers.GetAllCensosByUser` | Consulta censos creados por usuario. |
| GET | `/api/censos/informe` | `CensosControllers.GetInformeHabitaciones` | Consulta informe de habitaciones/gestión. |
| GET | `/api/censos/{id}` | `CensosControllers.GetCensoById` | Obtiene censo por id. |
| PUT | `/api/censos` | `CensosControllers.CreateCenso` | Guarda el conjunto de datos de censo. |
| GET | `/api/censos/informe-censo` | `CensosControllers.GetInformeCenso` | Consulta informe de censo. |
| GET | `/api/censos/informe-estadopago` | `CensosControllers.GetInformeEstadoPago` | Consulta informe de estado de pago. |
| GET | `/api/censos/informe-estadopago-pantalla` | `CensosControllers.GetInformeEstadoPagoPantalla` | Consulta estado de pago para pantalla. |
| GET | `/api/censos/informe-estadopago-servicio` | `CensosControllers.GetInformeEstadoPagoServicio` | Consulta estado de pago por servicio. |
| GET | `/api/censos/informe-estadopagoservicio-pantalla` | `CensosControllers.GetInformeEstadoPagoServicioPantalla` | Consulta estado de pago por servicio para pantalla. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `Censo` (tabla confirmada en el snapshot de modelo; `DbSet<Censo> Censo`); lecturas de gestión y ocupabilidad llaman `HAB_ObtieneCensos`, `CSO_ObtieneCensoByUser`, `INF_GestionDia`, `INF_Censo`, `INF_EstadoPago`, `INF_EstadoPagoPantalla` e `INF_EstadoPagoServicioPantalla`.
- **Operaciones:** Lecturas de censo/informes; escritura directa con `Censo.Add` y `SaveChangesAsync`, actualización del entity y guardado masivo mediante `CSO_GuardaCenso`.
- **Campos Clave / Relaciones:** La entidad registra `HabitacionId`, `CantidadCamasOcupadas`, `Fecha`, turno (`TipoTurnoTabla`/`TipoTurno`) y auditoría de creación/actualización.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
- RN-01: El censo es específico de habitación, fecha y turno; preservar esos valores al guardar cada elemento recibido.
- RN-02: Los filtros reportados incluyen empresa mandante, campamento, pabellón/módulo, piso, habitación, fecha y turno según la consulta.
- RN-03: `CSO_GuardaCenso` devuelve resultado por elemento y el repositorio acumula errores; conservar resultado/error por registro.
- RN-04: Los informes de estado de pago/servicio y ocupabilidad se calculan mediante procedimientos almacenados; la fórmula de cálculo no está visible en la capa C# consultada (N/A).
