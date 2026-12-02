# Módulo: Reserva de instalaciones

## 1. Propósito y Descripción General
Permite consultar, crear, actualizar y eliminar reservas de instalaciones del campamento, administrar archivos adjuntos y exportar el informe de reservas. El controlador confirma la ruta `api/reserva-instalacion`, sin prefijo API versionado.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `src/pages/gestion/reservaInstalacion/reservasInstalacion.js` y `src/pages/gestion/informe/reservaInstalacion/reservasInstalacion.js`; acciones `src/actions/reservasInstalacion.js` y saga `src/sagas/reservasInstalacion.js`.
- **Flujo de Navegación / Vistas:** `Layout.js` declara `/app/gestion/reservainstalacion` y `/app/gestion/informe/reservasinstalacion`.
- **Entradas e Interacciones del Usuario:** Filtrado de reservas por ubicación y fechas; creación/edición, adjunto/descarga de archivo, eliminación y exportación del informe.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/reserva-instalacion` | `ReservaInstalacionControllers.GetAll` | Busca reservas según filtros. |
| GET | `/api/reserva-instalacion/{id}` | `ReservaInstalacionControllers.GetReservaInstalacionById` | Obtiene una reserva. |
| POST | `/api/reserva-instalacion` | `ReservaInstalacionControllers.CreateReservaInstalacion` | Crea reserva con datos/formulario. |
| PUT | `/api/reserva-instalacion/{id}` | `ReservaInstalacionControllers.Update` | Actualiza reserva, recibida como formulario. |
| GET | `/api/reserva-instalacion/{ReservaInstalacionId}/file/{id}/download` | `ReservaInstalacionControllers.FileDownload` | Descarga archivo de la reserva. |
| DELETE | `/api/reserva-instalacion/{id}` | `ReservaInstalacionControllers.DeleteReservaInstalacion` | Elimina reserva. |
| GET | `/api/reserva-instalacion/informe/export` | `ReservaInstalacionControllers.GetInformeAll` | Exporta informe filtrado. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** Entidades `ReservaInstalacion` y `ReservaInstalacionFile`. La persistencia y consulta invocan procedimientos `RESINS_GuardarReservaInstalacion`, `RESINS_ObtenerReservasInstalacion`, `RESINS_ObtenerReservaInstalacion`, `RESINS_ObtieneReservaInstalacionFile` y `RESINS_ObtenerInformeReservasInstalacion`; los nombres físicos de tablas no están declarados en la configuración consultada.
- **Operaciones:** Lectura de reservas, archivos e informe; escritura de alta/actualización y archivo; eliminación por endpoint. La operación de guardar recibe `Id`, `CampamentoId`, `UbicacionId`, rango de fecha/hora, cantidad de personas, usuario/perfil y archivo.
- **Campos Clave / Relaciones:** La entidad contiene `Id`, `CampamentoId`, `UbicacionId`, `CantidadPersonas`, `FecHorInicio`, `FecHorTermino` y `UsuarioReservaId`; el archivo asociado incluye identificador, nombre, tipo de contenido y contenido.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
- RN-01: Las búsquedas transmiten campamento y filtros opcionales de pabellón, módulo, ubicación, intervalo y tipo/usuario de reserva al procedimiento `RESINS_ObtenerReservasInstalacion`.
- RN-02: La creación/actualización se centraliza en `RESINS_GuardarReservaInstalacion`; conservar parámetros, resultado y errores de ese procedimiento.
- RN-03: El rango de vigencia se almacena como fecha/hora de inicio y término; la validación de solapamiento no está expresada en el código C# consultado (N/A en esta capa).
- RN-04: La descarga requiere tanto el identificador de reserva como el identificador del archivo.
