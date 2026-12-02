# Inventario SP — administración SGH 2.3

Script: `SGH.Infrastructure/Seguridad/Persistence/001_sp_seguridad_admin.sql`

UI: `wwwroot/css/seguridad-admin.css`, combos vía opciones `catalogo*` en Mid, editor MenúsPerfil en `/Seguridad/Perfiles`.

| Entidad | listar | obtener | crear/editar | Otros |
|---------|--------|---------|--------------|-------|
| Usuarios | `he_sp_usuario_admin_listar` (paginado) | `he_sp_usuario_admin_obtener` | `he_sp_usuario_admin_guardar` | — |
| Perfiles | `he_sp_perfil_listar` | `he_sp_perfil_obtener` | `he_sp_perfil_guardar` | — |
| PerfilesUsuario | `he_sp_perfiles_usuario_listar` | (vía listar + id en Mid) | `he_sp_perfiles_usuario_guardar` | — |
| Menús | `he_sp_menu_admin_listar` | `he_sp_menu_admin_obtener` | `he_sp_menu_admin_guardar` | `he_sp_menus_perfil_*` (UPDATE menú **sin** `FechaActualizacion`/`UsuarioActualizacionId` en `dbo.Menus`) |
| Políticas | `he_sp_politica_admin_listar` | `he_sp_politica_admin_obtener` | `he_sp_politica_admin_guardar` | Requiere tabla `dbo.Politicas` |

Rutas Mid: ver `MidUsuarios`, `MidPerfilesAdmin`, `MidPerfilesUsuario`, `MidMenusAdmin`, `MidPoliticasAdmin`.