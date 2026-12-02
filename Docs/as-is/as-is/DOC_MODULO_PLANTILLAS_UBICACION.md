# Módulo: Plantillas de ubicación

## 1. Propósito y Descripción General
Configura plantillas por campamento para describir disponibilidad/reserva de ubicaciones, límites de personas y duración, servicios, ventanas de reserva, reglas de anticipación/cancelación y archivos asociados.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/configuracion/plantillaUbicacion/plantillas.js`, `plantillaNew.js`, `plantillaEdit.js`, `components/Forms/NewPlantillaUbicacionForm.js`.
- **Flujo de Navegación / Vistas:** `/app/config/plantillaubicacion`, `/app/config/plantillaubicacion/new`, `/app/config/plantillaubicacion/:id/edit`.
- **Entradas e Interacciones del Usuario:** Filtro por campamento/estado; creación y edición del formulario; carga de archivos/imagen y configuración de días de semana cuando se proporcionan.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/plantilla-ubicacion` | `PlantillaUbicacionControllers.GetAll` | Lista por campamento y estado activo. |
| GET | `/api/plantilla-ubicacion/{id}` | `PlantillaUbicacionControllers.GetById` | Obtiene plantilla y la proyecta a DTO. |
| POST | `/api/plantilla-ubicacion` | `PlantillaUbicacionControllers.CreateHabitacion` | Crea plantilla mediante formulario multipart. |
| PUT | `/api/plantilla-ubicacion/{id}` | `PlantillaUbicacionControllers.Update` | Actualiza plantilla mediante formulario multipart. |
| GET | `/api/plantilla-ubicacion/{plantillaUbicacionId}/file/{id}/download` | `PlantillaUbicacionControllers.FileDownload` | Descarga archivo asociado. |
| DELETE | `/api/plantilla-ubicacion/{id}` | `PlantillaUbicacionControllers.DeletePlantillaUbicacion` | Elimina plantilla. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `PlantillaUbicacion`, `PlantillaUbicacionFile`, `PlantillaUbicacionDiaSemana`, `Campamentos` y `Usuarios`.
- **Operaciones:** Lectura/creación/actualización/eliminación y descarga de bytes/metadata; EF persiste plantilla y adjuntos/días recibidos. El modelo marca `Archivo` e `Image` como no mapeados; el contexto declara entidades separadas para archivos y días.
- **Campos Clave / Relaciones:** `CampamentoId`, `Nombre`, `IsActive`; cantidades mínima/máxima de personas, minutos mínimos/máximos, servicios de alimentación, fechas límite y límites de anticipación, cancelación y total mensual. Archivo se relaciona por `PlantillaUbicacionId`; su clave configurada incluye `Id` y `PlantillaUbicacionId`.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. **RN-01:** Plantilla requiere campamento y nombre (máximo 50 caracteres), estado activo y auditoría de creación.
2. **RN-02:** La lista se filtra por campamento y estado activo.
3. **RN-03:** El archivo se entrega con su `ContentType` y nombre; si no existe el adjunto solicitado, la descarga falla.
4. **RN-04:** Los valores de capacidad, duración, ventanas y límites de reserva/cancelación son configurables y opcionales en el modelo.
5. **RN-05:** Las operaciones administrativas requieren autorización y rol `all`; la API valida `ModelState`.
