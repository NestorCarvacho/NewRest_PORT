# Módulo: Supervisión de aseo

## 1. Propósito y Descripción General
Registra la revisión de un aseo, con responsable y fecha, más una respuesta y observación por ítem del checklist. La supervisión referencia un registro de aseo; si se recibe habitación/fecha en vez de `AseoId`, el repositorio busca el aseo correspondiente.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `supervisionAseos.js`, `aseoReview.js`, `aseoReviewOffline.js`, `supervisionAseoView.js`, `ItemsSupervisionAseoForm.js`.
- **Flujo de Navegación / Vistas:** `/app/gestion/supervisionaseos`, `/app/gestion/supervisionaseos/:id/review`, `/app/gestion/supervisionaseos/reviewOffline`, `/app/gestion/supervisionaseos/:id/view`.
- **Entradas e Interacciones del Usuario:** Lista filtrable/paginada de supervisiones; revisión online u offline del checklist, marcado de respuestas y observaciones por ítem, consulta de supervisión existente. En revisión online se muestra el estado original del aseo y, según el indicador `agregarRegistroServicio`, cantidades de servicio; los controles del checklist de origen aparecen deshabilitados.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/supervision-aseos` | `SupervisionAseosControllers.GetAllSupervisionAseos` | Lista por aseo, usuario y fecha, con página/límite; el repositorio incluye respuestas y elementos de checklist. |
| GET | `/api/supervision-aseos/{id}` | `SupervisionAseosControllers.GetSupervisionAseoById` | Recupera supervisión, usuario creador, aseo y checklist. |
| POST | `/api/supervision-aseos` | `SupervisionAseosControllers.CreateSupervisionAseo` | Crea cabecera y líneas de checklist. |
| PUT | `/api/supervision-aseos/{id}` | `SupervisionAseosControllers.UpdateSupervisionAseo` | Actualiza la cabecera y agrega o actualiza las líneas recibidas. |
| DELETE | `/api/supervision-aseos/{id}` | `SupervisionAseosControllers.DeleteSupervisionAseo` | Elimina supervisión; devuelve HTTP 409 si hay referencias que impiden borrarla. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `SupervisionAseo`, `SupervisionAseoCheckList`; relaciones con `Aseo`, `ItemCheckListAseo` y `Usuarios`.
- **Operaciones:** Lectura filtrada y paginada; alta de supervisión y detalles; actualización de cabecera y detalles; borrado de cabecera. Los cambios de detalles se guardan individualmente en `SaveChangesAsync`.
- **Campos Clave / Relaciones:** `SupervisionAseo.Id` es clave; `AseoId` relaciona con `Aseo`; cada `SupervisionAseoCheckList` relaciona `SupervisionAseoId` con `ItemCheckListAseoId`, y contiene `value`, `observacion` (máximo 200), fecha y usuario de creación/modificación. El modelo configura borrado restrictivo para líneas relacionadas y vínculo a usuario.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. Cuando `AseoId` es 0, se busca el aseo más reciente por `HabitacionId` y fecha: usa `Aseo.FechaCreacion` cuando está definida; en caso contrario, compara `FechaInicioAseo`.
2. Si no se encuentra aseo para la habitación/fecha, la creación retorna una entidad con `Id = -1` y no crea supervisión ni detalle.
3. La cabecera guarda `AseoId`, fecha y usuario creador; cada línea recibida guarda el ítem, valor, observación, fecha y usuario.
4. En actualización, la línea con `Id = 0` se agrega; la línea con id existente se actualiza y recibe `FechaActualizacion = DateTime.Now` y el usuario de actualización de la cabecera.
5. Las observaciones de línea están limitadas a 200 caracteres por el modelo; mantener también la asociación a cada ítem.
6. El listado permite filtrar por aseo, usuario y fecha; fecha se parsea como `dd/MM/yyyy` en el controlador.
7. Mantener el modo de revisión offline expuesto en frontend y no tratarlo como un endpoint API diferente: las acciones de persistencia final invocan la API cuando se sincronizan.
8. El acceso a endpoints requiere autorización y rol `all`.
