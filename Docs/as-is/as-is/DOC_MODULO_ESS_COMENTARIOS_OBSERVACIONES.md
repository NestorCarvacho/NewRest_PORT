# Módulo: ESS comentarios y observaciones

## 1. Propósito y Descripción General
Gestiona sugerencias/comentarios ESS, su consulta por filtros, cierre y exportación, y las observaciones o respuestas asociadas a un comentario. La creación de sugerencias y el envío de respuestas pueden generar correos electrónicos.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `essComentarios.js`, `essComentario.js`; acciones relacionadas: `essComentarios.js` y `essObservaciones.js`.
- **Flujo de Navegación / Vistas:** `/app/gestion/essComentarios` y `/app/gestion/essComentario/:id/edit`. N/A: ruta independiente para observaciones; se documentan como parte del flujo del comentario ESS. La ruta React del formulario público de sugerencias tampoco queda trazada en `Layout.js`.
- **Entradas e Interacciones del Usuario:** listado con filtros, consulta de comentario por id, finalización por usuario y exportación de sugerencias; las acciones del frontend contemplan listar/consultar/crear/actualizar observaciones y enviar una observación por correo. El formulario público de sugerencias se expone por el endpoint de registro de sugerencia; una ruta React dedicada no queda trazada en `Layout.js`.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/comentario-ess` | `ESSComentariosController.GetESSComentariosByFilterAsync` | Filtra comentarios por campamento, nombre, tipo, área, estado y fechas; ejecuta `ESS_ComentariosGetByFilter`. |
| GET | `/api/comentario-ess/{id}` | `ESSComentariosController.GetESSComentariosByESSIdAsync` | Consulta un comentario mediante `ESS_ComentariosGetByESSId`. |
| GET | `/api/comentario-ess/informe-sugerencias` | `ESSComentariosController.GetInformeSugerenciasExcel` | Aplica los filtros de listado y descarga Excel. |
| PUT | `/api/comentario-ess/{id}/finaliza?usuarioFinalizaId={id}` | `ESSComentariosController.FinalizaESSComentario` | Finaliza comentario mediante `ESS_ComentariosFinaliza`. |
| POST | `/api/comentario-ess/registro-sugerencia` | `ESSComentariosController.CreateSugerencia` | Registra sugerencia mediante `ESS_Sugerencia_POST` y envía correo de ingreso si el resultado contiene id positivo. |
| GET | `/api/observacion-ess?ESSId={id}` | `ESSObservacionController.GetESSObservacionesByEssIdAsync` | Lista observaciones asociadas mediante `ESS_ComentarioObservacionesGetByESSId`. |
| GET | `/api/observacion-ess/{id}` | `ESSObservacionController.GetESSObservacionByIdAsync` | Obtiene una observación por id mediante `ESS_ComentarioObservacionesById`. |
| POST | `/api/observacion-ess` | `ESSObservacionController.CreateESSObservacion` | Crea observación mediante `ESS_ComentarioObservacionesAgrega`. |
| PUT | `/api/observacion-ess` | `ESSObservacionController.UpdateESSObservacion` | Actualiza observación mediante `ESS_ComentarioObservacionesModifica`. |
| POST | `/api/observacion-ess/email` | `ESSObservacionController.EmailESSObservacion` | Crea observación y genera correo HTML con `EssObservacionEmail.cshtml`; encola/envía el mensaje mediante repositorio de email. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** modelos de lectura `ESSComentario` y `ESSObservacion` se usan como tipos de consulta; operaciones contra persistencia se efectúan por procedimientos almacenados. No hay `DbSet` dedicado ni definición/migración de tablas ESS en el código inspeccionado, por lo que no se asignan nombres físicos de tablas sin evidencia.
- **Operaciones:** Lectura por procedimientos `ESS_ComentariosGetByFilter`, `ESS_ComentariosGetByESSId`, `ESS_ComentarioObservacionesGetByESSId` y `ESS_ComentarioObservacionesById`; escritura/cierre por `ESS_Sugerencia_POST`, `ESS_ComentariosFinaliza`, `ESS_ComentarioObservacionesAgrega` y `ESS_ComentarioObservacionesModifica`; exportación Excel desde los datos filtrados; alta de registro de email a través de `IEmailRepository`.
- **Campos Clave / Relaciones:** `ESSComentario.Id` identifica comentario y `ESSObservacion.ESSId` lo referencia. El comentario expone datos del usuario, campamento, tipo, área, estado y fechas; `UserFinalizaId` y `FechaFinaliza` documentan el cierre. La observación incluye fecha de gestión, texto, tipo, usuarios/fechas de creación y modificación e indicador de último registro. En `ESSComentario`, `Observacion` es una propiedad no mapeada usada para transportar observación vinculada.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. La consulta de comentario acepta filtros de campamento, nombre, tipo de comentario, área, estado y rango de fechas; el mismo conjunto se aplica a la exportación Excel.
2. La finalización exige `id > 0` y `usuarioFinalizaId != 0`; se verifica existencia antes de invocar el procedimiento de cierre.
3. La creación de sugerencia valida cuerpo no nulo y `ModelState`; con id de resultado positivo recupera comentario y envía correo de ingreso; resultado no positivo responde HTTP 422.
4. La observación se relaciona con el comentario mediante `ESSId`; el tipo, fecha de gestión y usuario creador/modificador se envían a los procedimientos respectivos.
5. Para `POST /email`, se verifica que el comentario tenga `UserEmail`; si está vacío, la operación falla. El correo usa plantilla `EssObservacionEmail.cshtml`, se direcciona a `Observacion.Email` y su referencia es el id de la observación creada.
6. Los endpoints de observación validan payload no nulo y `ModelState`; el flujo de creación/actualización depende del procedimiento almacenado y no de `SaveChanges` de Entity Framework.
7. El controlador de comentarios autoriza creación de sugerencias a roles `all, ideauno`; los demás endpoints de gestión declaran rol `all`. Conservar los niveles de autorización actuales.
8. El esquema y las reglas internas de transición de estado/observaciones viven en procedimientos almacenados no incluidos en el repositorio; no inferir estados ni persistencia física no declarados en los modelos.
