# Módulo: Autenticación

## 1. Propósito y Descripción General
Inicio de sesión por credenciales, preautenticación para selección de perfil, autenticación ESS, cambio de contraseña y entrega del texto de autorización. La autenticación está implementada en `UsuariosControllers`.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/Login.js`, formularios y diálogos renderizados por `Login`.
- **Flujo de Navegación / Vistas:** `/login`; la aplicación redirige `/` a `/app`, que requiere `PrivateRoute`. Cierre de sesión en `/app/auth/logout`.
- **Entradas e Interacciones del Usuario:** RUT/identificador y contraseña; preingreso y selección de perfil cuando se ofrecen perfiles; envío de credenciales, cambio de contraseña y lectura/aceptación de política cuando se solicita.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| POST | `/api/usuarios/authenticate` | `UsuariosControllers.Authenticate` | Autentica credenciales y emite respuesta/token. |
| POST | `/api/usuarios/authenticate-ess` | `UsuariosControllers.AuthenticateEss` | Autentica flujo ESS con RUT, token, campamento y correo. |
| POST | `/api/usuarios/preauthenticate` | `UsuariosControllers.PreAuthenticate` | Comprueba credenciales y devuelve información previa a la selección de perfil. |
| GET | `/api/usuarios/mensajeAutorizacion` | `UsuariosControllers.MensajeAutorizacion` | Devuelve título y cuerpo configurados del mensaje de autorización. |
| POST | `/api/usuarios/cambiapassword` | `UsuariosControllers.CambiaPassword` | Valida y cambia la contraseña. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `Usuarios` (`Usuario`); consulta adicional de perfiles/campamentos del usuario.
- **Operaciones:** Lectura de autenticación/estado/perfiles y escritura de cambio de contraseña. El repositorio invoca, entre otros, `USU_ObtieneUsuarioAuth`, `USU_ObtieneUsuarioAuthEss`, `USU_ObtieneCampamentosYPerfilesUsuario` y `USU_ValidaEstadoUsuario`; el código no revela las tablas físicas usadas internamente por esos procedimientos.
- **Campos Clave / Relaciones:** Identidad del usuario, RUT, contraseña, identificador del perfil, empresa mandante y estado. `Usuario` se relaciona con `Perfil`.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. **RN-01:** Las credenciales de los flujos estándar y preautenticación se procesan con `CryptoService.MD5Hash` antes de consultar el repositorio.
2. **RN-02:** La autenticación estándar valida el estado del usuario; estado `0` permite continuar y `-2` se informa como clave caducada. Otros estados producen error.
3. **RN-03:** Si la autenticación estándar devuelve el usuario `ideauno`, se responde con el formato de integración que contiene RUT y token.
4. **RN-04:** El flujo ESS recibe RUT, token, campamento y correo; un resultado distinto de cero se devuelve como error de autenticación.
5. **RN-05:** El cambio de clave aplica `PasswordService.IsFormatValidoPassword`; la clave reutilizada y las credenciales inválidas se rechazan.
6. **RN-06:** La sesión web usa la respuesta de autenticación y almacenamiento local; al cerrar sesión se limpian estado y datos locales de la aplicación.
