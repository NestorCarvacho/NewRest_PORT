# Módulo: Usuarios

## 1. Propósito y Descripción General
Administración y consulta de usuarios, estado, datos de contacto y asociaciones con perfiles y empresas. El alcance aquí es el registro/consulta del usuario; las asignaciones de habitaciones se excluyen por pertenecer al flujo de alojamiento.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/configuracion/usuario/usuarios.js`, `usuarioNew.js`, `usuarioEdit.js`, `components/Forms/NewUsuarioForm.js`, `EditUsuarioForm.js`.
- **Flujo de Navegación / Vistas:** `/app/config/usuario`, `/app/config/usuario/new`, `/app/config/usuario/:id/edit`; `/app/gestion/informe/usuario` es la vista de informe.
- **Entradas e Interacciones del Usuario:** Búsqueda por RUT, nombre, apellidos, cargo, empresa mandante/contratista, perfil, activo y origen; creación/edición, cambio de estado y consulta del informe.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/usuarios` | `UsuariosControllers.GetAllUsuarios` | Lista usuarios filtrados. |
| GET | `/api/usuarios/configuracion` | `UsuariosControllers.GetAllUsuariosConfiguracion` | Lista para configuración, con filtro adicional de tipo de identificador. |
| GET | `/api/usuarios/MenuInforme` | `UsuariosControllers.GetAllUsuariosMenuInforme` | Lista usuarios para informes, con filtros de perfil/campamento/minera. |
| GET | `/api/usuarios/{id}` | `UsuariosControllers.GetUsuarioById` | Obtiene un usuario. |
| POST | `/api/usuarios` | `UsuariosControllers.CreateUsuario` | Crea usuario. |
| PUT | `/api/usuarios/{id}` | `UsuariosControllers.UpdateUsuario` | Actualiza usuario. |
| DELETE | `/api/usuarios/{id}` | `UsuariosControllers.DeleteUsuario` | Verifica que exista y responde `204`; la llamada de borrado al repositorio está comentada. |
| GET | `/api/usuarios/perfiles?usuario={id}&empresaMandante={id}` | `UsuariosControllers.ObtienePerfilesUsuario` | Obtiene perfiles disponibles para el usuario/mandante. |
| GET | `/api/usuarios/campamentos?usuario={id}` | `UsuariosControllers.ObtieneCampamentosUsuario` | Obtiene campamentos del usuario. |
| DELETE | `/api/usuarios/perfiles/delete` | `UsuariosControllers.DeletePerfilUsuario` | Elimina asociación de perfil del usuario. |
| POST | `/api/usuarios/create-simple` | `UsuariosControllers.CreateNuevoUsuarioEnSolucitud` | Crea usuario para el flujo de solicitud. |
| GET | `/api/usuarios/online` | `UsuariosControllers.Online` | Responde `204 No Content`; no devuelve listado de usuarios. |
| GET | `/api/usuarios/informe-usuarios` | `UsuariosControllers.GetInformeUsuario` | Genera informe descargable de usuarios. |
| GET | `/api/usuarios/informe-usuarios-menu-informe` | `UsuariosControllers.GetInformeUsuarioMenuInforme` | Genera variante descargable del informe. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `Usuarios` (`Usuario`), `Perfiles`, `Empresas`, `AreasEmpresa` y `Listas` (cargo/turno); varias consultas de usuario se resuelven mediante procedimientos `USU_*`.
- **Operaciones:** Lectura, creación, actualización y asociación de usuarios; el endpoint DELETE no ejecuta borrado persistente en el código actual. La consulta de configuración utiliza `USU_ObtieneUsuarios` y la consulta por ID utiliza `USU_ObtieneUsuarioById`; el repositorio contiene más operaciones y procedimientos `USU_*`.
- **Campos Clave / Relaciones:** `Id`, `Rut`, nombre/apellidos, `PerfilId`, `EmpresaMandanteId`, `EmpresaContratistaId`, `AreaEmpresaContratistaId`, `IsActive`, `TipoIdentificador`; asociaciones con perfil, empresas, área contratista y listas.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. **RN-01:** El alta verifica duplicidad del RUT en usuarios activos e inactivos; una coincidencia se rechaza con conflicto, incluyendo el caso ya inactivo.
2. **RN-02:** La contraseña se valida con `PasswordService.IsFormatValidoPassword`, excepto para perfil `2` cuando no se informa clave; las claves no vacías se almacenan tras aplicar `CryptoService.MD5Hash`.
3. **RN-03:** Los endpoints de administración requieren autorización y rol `all`; `campamentos` requiere autorización.
4. **RN-04:** Las consultas admiten filtros de perfil, mandante, contratista, RUT, nombre, apellidos, cargo, activo y origen; la variante de configuración añade tipo de identificador.
5. **RN-05:** Los endpoints `habitaciones/asignar` y `habitaciones/asignar/quitar` del mismo controlador no se detallan aquí porque corresponden a la administración de alojamiento.
6. **RN-06:** En actualización, la contraseña solo se procesa si viene no vacía; en ese caso se valida y se transforma antes de guardar. La ruta de borrado actual no persiste el cambio.
