# Módulo: Política de aceptación

## 1. Propósito y Descripción General
Comprueba si un usuario debe aceptar una política según RUT y versión de aplicación, obtiene el texto de una política y registra la aceptación con metadatos de solicitud.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/Login.js` y la vista/modal de política renderizada desde la pantalla de inicio de sesión; `actions/politica.js`.
- **Flujo de Navegación / Vistas:** La solicitud aparece dentro de `/login` durante la preautenticación; no hay ruta de administración de políticas en la interfaz encontrada.
- **Entradas e Interacciones del Usuario:** Consulta del documento y confirmación de aceptación antes de completar el inicio de sesión, cuando la respuesta indica que debe solicitarse.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/politica/usuario?rut={rut}&version={version}` | `PoliticaController.GetPoliticaStatusFromUsuarioAsync` | Consulta si se requiere aceptación. |
| GET | `/api/politica/{id}` | `PoliticaController.GetPoliticaAsync` | Obtiene política, incluyendo cuerpo. |
| POST | `/api/politica/usuario` | `PoliticaController.SavePoliticaUsuarioAsync` | Registra aceptación del usuario. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** N/A como DbSet en `RepositoryContext`; los modelos `Politica`, `PoliticaStatus` y `PoliticaUsuario` se atienden mediante `IPoliticaRepository`.
- **Operaciones:** Lectura con `POL_ObtenerPoliticaFromRut` y `POL_ObtenerPoliticaById`; escritura de aceptación mediante el procedimiento ejecutado por el repositorio. La persistencia física no está declarada en este contexto.
- **Campos Clave / Relaciones:** Política: `Id`, versión, descripción, tipo, cuerpo y activa. Aceptación: `PolId`, RUT, versión, fecha, IP remota y agente de usuario.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. **RN-01:** Si la versión recibida es `app_version_number`, el backend la normaliza a `0.0`.
2. **RN-02:** La solicitud de aceptación se habilita mediante configuración `Politica:ShowTerminosyCondiciones`; si falta o no es un booleano válido, el controlador usa el valor por defecto `true`.
3. **RN-03:** Al registrar aceptación, se capturan IP y user-agent desde la solicitud HTTP.
4. **RN-04:** La pantalla de login muestra la política únicamente cuando el estado consultado establece `SolicitaPolitica`.
