# Módulo: Mantenciones

## 1. Propósito y Descripción General
Registra mantenciones realizadas sobre un `RegistroDesviacion`, incluyendo observación, materiales, imagen y participantes; permite consultar el historial por ubicación, desviación, fecha y usuario. La WEB contempla operación QR y almacenamiento/sincronización offline.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/gestion/mantencion/mantencionQR.js`, `misMantenciones.js`; `Forms/MantencionRealizadaForm.js`, `Forms/InformeMantencionForm.js`; acciones/saga `mantenciones.js`, helpers de estado local.
- **Flujo de Navegación / Vistas:** `/app/gestion/mantencionqr`, `/app/gestion/mismantenciones`; informe `/app/gestion/informe/mantencion`.
- **Entradas e Interacciones del Usuario:** añadir materiales y participantes, adjuntar/ver foto, guardar la mantención, solicitar reasignación, mostrar pendientes y sincronizar.

## 3. Endpoints API (Backend)
Autorización requerida y rol `all`.

| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/mantenciones?empresaMandante=&campamento=&modulo=&piso=&habitacion=&registroDesviacion=&fechaCreacion=&usuarioCreacion=&isActive=&page=&limit=` | `MantencionesController.GetAllMantenciones` | Lista filtrada/paginada. Fecha espera `dd/MM/yyyy`; `"Invalid date"` se trata como vacío. |
| GET | `/api/mantenciones/{id}` | `MantencionesController.GetMantencionById` | Obtiene vista por ID. |
| POST | `/api/mantenciones` | `MantencionesController.CreateMantencion` | Crea mantención; recibe también bandera `Reasigna` al repositorio. |
| PUT | `/api/mantenciones/{id}` | `MantencionesController.UpdateMantencion` | Actualiza registro existente. |
| DELETE | `/api/mantenciones/{id}` | `MantencionesController.DeleteMantencion` | Elimina mediante repositorio. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `Mantencion` (`DbSet<Mantencion>`), `Participante` mapeado explícitamente a `MantencionesParticipantes`, `RegistroDesviacion` padre. Alta usa `MAN_NuevaMantencion`.
- **Operaciones:** lectura/CRUD, con notificación por correo en una condición específica.
- **Campos Clave / Relaciones:** `RegistroDesviacionId`, observación, imagen, materiales, fecha/usuario, `IsActive`; colección de participantes con usuario y horas. Mantención referencia el registro de desviación.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. RN-01: mantención siempre se relaciona con `RegistroDesviacionId`; conservar materiales, observación, imagen y participantes/horas.
2. RN-02: lista filtra por ubicación, registro de desviación, fecha, usuario y estado activo, y retorna metadatos de paginación.
3. RN-03: el flujo web guarda mantenciones localmente al fallar API o estar offline y ofrece sincronización; la sincronización procesa pendientes individualmente y reporta fallo parcial.
4. RN-04: al crear, si la desviación tiene `Sistema == "ESS"` y `Estado == "R"`, el API intenta enviar correo de mantención finalizada al informante cuando hay email; fallos de email se registran sin fallar el guardado.
