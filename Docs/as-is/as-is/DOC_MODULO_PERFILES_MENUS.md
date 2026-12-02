# Módulo: Perfiles y menús

## 1. Propósito y Descripción General
Administra perfiles y sus permisos de navegación mediante asociaciones perfil-menú; expone también los menús jerárquicos que se muestran en la aplicación. La consulta de campamentos asociados a perfiles forma parte del controlador de perfiles.

## 2. Pantallas / Frontend (React)
- **Componentes Principales:** `pages/configuracion/perfil/perfiles.js`, `components/Forms/NewPerfilForm.js`; navegación dinámica desde `components/Layout.js`.
- **Flujo de Navegación / Vistas:** `/app/config/perfil`; no se encontró una ruta de administración de menús independiente.
- **Entradas e Interacciones del Usuario:** Alta/edición de perfil, activación, asignación de menús y selección de campamentos cuando se habilita esa configuración; el menú de navegación se obtiene según el perfil.

## 3. Endpoints API (Backend)
| Método | Endpoint | Controller / Método | Descripción / Acción |
| :--- | :--- | :--- | :--- |
| GET | `/api/perfiles/minera/{minera}` | `PerfilesControllers.GetAllPerfiles` | Lista perfiles por minera. |
| GET | `/api/perfiles/{id}` | `PerfilesControllers.GetPerfilById` | Obtiene perfil. |
| POST | `/api/perfiles` | `PerfilesControllers.CreatePerfil` | Crea perfil. |
| PUT | `/api/perfiles/{id}` | `PerfilesControllers.UpdatePerfil` | Actualiza perfil. |
| DELETE | `/api/perfiles/{id}` | `PerfilesControllers.DeletePerfil` | Elimina perfil. |
| GET | `/api/perfiles/{perfilId}/menus` | `PerfilesControllers.GetAllMenusByPerfil` | Obtiene menús asociados al perfil. |
| GET | `/api/perfiles/{perfilId}/menusimple` | `PerfilesControllers.GetAllMenusByPerfilSimple` | Obtiene menú en formato simple. |
| POST | `/api/perfiles/{id}/menus` | `PerfilesControllers.UpdateMenusPerfil` | Actualiza asociación de menús del perfil. |
| GET | `/api/perfiles/gestion/{minera}` | `PerfilesControllers.GetAllCampamentosByPerfilGestionAdminMinera` | Lista campamentos para perfiles de gestión minera. |
| POST | `/api/perfiles/gestion/{minera}` | `PerfilesControllers.UpdateCampamentosPerfilGestionAdminMinera` | Actualiza asociación de campamentos del perfil. |
| GET | `/api/menus?perfil={id}` | `MenuControllers.GetAllMenus` | Obtiene menú aplicable a un perfil. |

## 4. Tablas y Modelo de Datos Involucrado
- **Tablas Afectadas:** `Perfiles`, `Menus`, `MenusPerfil` y campamentos; `RepositoryContext` configura clave compuesta para `MenuPerfil` (`PerfilId`, `MenuId`).
- **Operaciones:** Lectura/escritura/borrado de perfiles y asociaciones. Las consultas de menús y perfiles usan `MNU_ObtieneMenus`, `MNU_ObtieneMenusPerfilUsuario` y `PER_ObtienePerfiles`; el código no expone las tablas internas de esos procedimientos.
- **Campos Clave / Relaciones:** Perfil tiene nombre, descripción y `IsActive`; menú tiene `Nombre`, `Link`, `PadreId`, `Orden`, `Ubicacion`, icono y estado. `MenuPerfil` enlaza perfil con menú.

## 5. Reglas de Negocio a Conservar (Requerimiento para TO-BE)
1. **RN-01:** El árbol de navegación conserva relación padre-hijo (`PadreId`/`MenusHijos`) y orden/ubicación de cada opción.
2. **RN-02:** El conjunto de menús se filtra por perfil; las opciones asignadas se persisten en la asociación de clave compuesta `MenuPerfil`.
3. **RN-03:** Los perfiles distinguen estado activo y mantienen auditoría de creación/actualización.
4. **RN-04:** La gestión de menús de un perfil y la gestión de campamentos de gestión minera usan operaciones separadas.
