# Registro de actividad — SGH 2.3 Seguridad (Usuarios, Perfiles, Menús y Políticas)

**Épica / ticket:** SGH 2.3 · Seguridad: Usuarios, Perfiles, Menús y Políticas  
**Fecha cierre en repositorio:** 2026-12-02  
**Repositorio:** `NestorCarvacho/NewRest_PORT` · rama `main` @ `bee3939`  
**Estado implementación (código):** Completada y mergeada (PR [#65](https://github.com/NestorCarvacho/NewRest_PORT/pull/65) documentación; PR [#66](https://github.com/NestorCarvacho/NewRest_PORT/pull/66)–[#78](https://github.com/NestorCarvacho/NewRest_PORT/pull/78) implementación)  
**Estado operativo HOTELDB / QA manual:** Pendiente en cada entorno (despliegue de SP y pruebas con credenciales con `CONNECT` en `HOTELDB`)

**Referencias:** `Docs/SGH-2.3-documentacion-ticket.md`, `Docs/SGH-2.3-seguridad-usuarios-perfiles.md`, `Docs/SGH-2.3-plan-implementacion.md`, `Docs/datos/seguridad-admin-inventario-sp.md`, `Docs/prompt-proyecto/flujo-mvc-mid.md`

---

## Descripción / Objetivo

Migrar al patrón **MVC + Mid** de NewRest_PORT la administración de **Usuarios** (~113 mil registros con paginación y filtros en servidor), **Perfiles**, **PerfilesUsuario**, **Menús**, **MenusPerfil** y **Políticas**, reutilizando **HOTELDB** y procedimientos `he_sp_*` / legado documentado.

La actividad entrega mantenedores integrados con el escritorio NewRest (pestañas, panel lateral, DataTables server-side en usuarios), capa Application (Mid + reglas de dominio), Infrastructure (consultas, comandos y script SQL), autorización existente (`AdministrarUsuarios`, menú por perfil SGH 1.5) y pruebas automatizadas del módulo, asegurando compilación y tests en verde en `main`.

## Alcance de la actividad

- Definir alcance, criterios y plan de la épica SGH 2.3 (`Docs/SGH-2.3-*`, registro en `Docs/actividades/`).
- Implementar script `SGH.Infrastructure/Seguridad/Persistence/001_sp_seguridad_admin.sql` (listar/obtener/guardar usuarios, perfiles, asignaciones, menús, políticas; listado paginado de usuarios con `@PerfilId` / `@UsuarioId`).
- Modelar dominio (`ReglasUsuarioAdmin`, contratos `ISeguridadAdministracion`) e implementar consultas/comandos en Infrastructure.
- Crear Mid y catálogos de opciones: `MidUsuarios`, `MidPerfilesAdmin`, `MidPerfilesUsuario`, `MidMenusAdmin`, `MidPoliticasAdmin`; registrar dependencias en `Program.cs`.
- Exponer controladores POST únicos (`UsuariosAdminController`, `SeguridadAdminController`) y páginas Razor (`/Cuenta/Usuarios`, `/Seguridad/Perfiles`, `PerfilesUsuario`, `Menus`, `Politicas`).
- Integrar **Usuarios** en el patrón escritorio (`registro-paquetes`, plantilla `_ListadoUsuarios`, `usuarios-admin.js`: filtros perfil/usuario Select2, página por defecto 10, edición en panel lateral).
- Mantener coherencia con menú operativo (`he_sp_menu_obtener_por_perfil`) y matriz `MenusPerfil` vía opciones de administración de menús.
- Añadir pruebas `SGH.Tests/Seguridad/*` y validar `dotnet test SGH.sln -c Release`.
- Merge a `main` y documentación de inventario SP (`Docs/datos/seguridad-admin-inventario-sp.md`).

## Criterios de aceptación

1. En `main` existen páginas y rutas Mid para Usuarios, Perfiles, PerfilesUsuario, Menús y Políticas bajo política `AdministrarUsuarios` donde corresponde.
2. El listado de usuarios no trae el universo completo al cliente: paginación y filtros en Mid/SP (`he_sp_usuario_admin_listar` con total + página).
3. Cada acción de pantalla usa un POST JSON con `opcion` y respuesta `{ registros }` según `flujo-mvc-mid.md`; reglas en `SGH.Domain`, no en JavaScript.
4. Las mutaciones envían `@UsuarioId` desde sesión (auditoría SGH 1.6) en los procedimientos administrativos.
5. La administración de menús permite mantener `Menus` y asociaciones `MenusPerfil` sin romper el contrato del menú por perfil ya usado en login/navegación.
6. `dotnet test SGH.sln -c Release` finaliza sin fallos (193 pruebas pasando en la validación del 2026-12-02).
7. El script `001_sp_seguridad_admin.sql` está versionado con cabeceras de auditoría y listo para ejecutar en HOTELDB del entorno.
8. Prueba manual de aceptación registrada en gestión (listar/filtrar usuarios, ABM de prueba, perfiles, asignación campamento–perfil, menú de prueba y re-login) — **pendiente por entorno** hasta despliegue SQL y permisos de base.

## Resultado esperado

Módulo **SGH 2.3 · Seguridad** operativo en NewRest_PORT sobre `main`: mantenedores de usuarios a escala (paginación servidor), perfiles, asignaciones, menús y políticas alineados a HOTELDB, con arquitectura en capas Web → Mid → Reglas → repositorio/SP y tests automatizados en verde. La solución queda lista para despliegue del script en cada HOTELDB, QA manual por perfil de gestión y cierre formal del ticket en el gestor de proyectos una vez validado en el ambiente objetivo.

---

## Verificación en repositorio

```bash
dotnet test SGH.sln -c Release
```

**Última verificación documentada:** 193 passed, 0 failed, Release (2026-12-02).

## Despliegue SQL (entorno)

```bash
# Ejecutar en SSMS/sqlcmd contra HOTELDB del entorno
# SGH.Infrastructure/Seguridad/Persistence/001_sp_seguridad_admin.sql
```

Orden general y dependencias: `Docs/datos/hoteldb-scripts-orden-ejecucion.md`.

## Inventario técnico (referencia rápida)

| Capa | Entregable principal |
|------|----------------------|
| SQL | `001_sp_seguridad_admin.sql` |
| Web | `Pages/Cuenta/Usuarios*`, `Pages/Seguridad/*`, `usuarios-admin.js`, `seguridad-admin.css` |
| Application | `MidUsuarios`, `MidPerfilesAdmin`, `MidPerfilesUsuario`, `MidMenusAdmin`, `MidPoliticasAdmin` |
| Domain | `ReglasUsuarioAdmin`, `ISeguridadAdministracion` |
| Infrastructure | `ConsultaSeguridadAdmin`, `ComandoSeguridadAdmin` |
| Tests | `SGH.Tests/Seguridad/MidUsuariosTests.cs`, `ReglasUsuarioAdminTests.cs` |