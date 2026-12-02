# Ticket · SGH 2.3 — Seguridad: Usuarios, Perfiles, Menús y Políticas

Documento para copiar al gestor de incidencias.  
**Implementación:** rama `cursor/sgh-2-3-implementacion-3af7` — MVC+Mid de mantenedores SGH 2.3 (ver matriz abajo). Requiere ejecutar SP en HOTELDB.  
**Documentación de épica y cierre:** este archivo + `Docs/SGH-2.3-seguridad-usuarios-perfiles.md` + registro en `Docs/actividades/`.

---

## Resumen (descripción del ticket)

**Objetivo:** Migrar la administración de **Usuarios** (~113k registros con **paginación y filtros en servidor**), **Perfiles**, **PerfilesUsuario**, **Menús** y **Políticas** al patrón NewRest **MVC + Mid**, reutilizando HOTELDB y procedimientos legados o envoltorios `he_sp_*`.

**Situación en repo (`main` @ 2026-12-02):** implementación mergeada (Usuarios, Perfiles, PerfilesUsuario, Menús, Políticas, SP, tests). Pendiente por entorno: despliegue `001_sp_seguridad_admin.sql` en HOTELDB y QA manual.

---

## Texto estándar para registro de actividad (copiar)

**Descripción:**  
Se documentó la épica **SGH 2.3 · Seguridad** en NewRest_PORT: alcance de los cinco dominios (Usuarios con paginación server-side, Perfiles, PerfilesUsuario, Menús, Políticas), criterios de aceptación, arquitectura MVC+Mid, subdivisión en sub-tickets y **auditoría verificable** contra `main`. Se contrastó con prerrequisitos ya entregados en SGH 1.5 (menú dinámico, RBAC parcial, mapeo a `/Cuenta/Usuarios`).

**Objetivo de la documentación:**  
Permitir cierre formal en gestión de proyectos con criterios objetivos, onboarding de quien implemente los Mid faltantes y QA (volumen usuarios, coherencia menú/autorización).

**Resumen de directrices definidas:**

- **Un POST por acción** con `opcion` y sobre JSON `registros` (`flujo-mvc-mid.md`).
- **Usuarios:** prohibido listado completo en cliente; paginación y filtros en Mid/SP.
- **Menús:** cambios en `Menus` / `MenusPerfil` alineados a `he_sp_menu_obtener_por_perfil`.
- **Autorización:** `AdministrarUsuarios` + `MenuAccesoRequirement` en rutas de administración.
- **Auditoría CUD:** `@UsuarioId` desde sesión (SGH 1.6).
- **Cierre épica:** evidencia en repo (páginas, Mid, SP, tests) además de este documento.

**Resultado / impacto esperado:**  
Fuente de verdad para ticket 2.3, desglose estimable (2.3.0–2.3.5) y reducción de ambigüedad frente a SGH 2.1 (maestros base excluye usuarios/perfiles).

---

## Matriz de cierre (completar al mergear código)

| # | Entregable | Estado en `main` @ b92647a |
|---|------------|----------------------------|
| 1 | Página(s) administración Usuarios | Sí (`/Cuenta/Usuarios`) |
| 2 | Listado usuarios paginado (SP + Mid) | Sí (`he_sp_usuario_admin_listar`) |
| 3 | CRUD Perfiles | Sí (`/Seguridad/Perfiles`) |
| 4 | CRUD PerfilesUsuario | Sí (`/Seguridad/PerfilesUsuario`) |
| 5 | CRUD Menús + MenusPerfil | Sí (Mid `agregarperfil` / `quitarperfil`) |
| 6 | Administración Políticas (alcance definido) | Sí (si existe `dbo.Politicas`) |
| 7 | Tests automatizados del módulo | Sí (`SGH.Tests/Seguridad/*`) |
| 8 | Documentación épica (este paquete) | **Sí** |
| 9 | Prerrequisitos SGH 1.5 (menú, política usuarios) | **Sí** |

**Épica 2.3 “lista” en sentido funcional:** cuando las filas 1–7 pasen a **Sí** y QA manual esté registrada.

---

## Prueba de cierre (cuando exista código)

```bash
dotnet test SGH.sln -c Release
```

Manual (perfil con menú Configuración → Usuarios):

- Listar usuarios página 1 con filtro; comprobar tiempo aceptable y total coherente.
- Crear/editar/dar de baja un usuario de prueba.
- Mantener perfil y asignación `PerfilesUsuario`.
- Ajustar menú de un perfil de prueba y validar navegación tras re-login.

**Baseline tests sin módulo nuevo (2026-12-02):** 187 passed, 0 failed, Release.

---

## Registro para gestor (formato estándar — copiar)

**SGH 2.3 · Seguridad: Usuarios, Perfiles, Menús y Políticas**

### Descripción / Objetivo

Migrar al patrón **MVC + Mid** de NewRest_PORT la administración de **Usuarios** (~113 mil registros con paginación y filtros en servidor), **Perfiles**, **PerfilesUsuario**, **Menús**, **MenusPerfil** y **Políticas**, reutilizando **HOTELDB** y procedimientos `he_sp_*` / legado documentado.

La actividad entrega mantenedores integrados con el escritorio NewRest (pestañas, panel lateral, DataTables server-side en usuarios), capa Application (Mid + reglas de dominio), Infrastructure (consultas, comandos y script SQL), autorización existente (`AdministrarUsuarios`, menú por perfil SGH 1.5) y pruebas automatizadas del módulo, asegurando compilación y tests en verde en `main`.

### Alcance de la actividad

- Definir alcance, criterios y plan de la épica SGH 2.3 (`Docs/SGH-2.3-*`, registro en `Docs/actividades/`).
- Implementar script `001_sp_seguridad_admin.sql` (CRUD administrativo y listado paginado de usuarios).
- Modelar dominio e Infrastructure; crear Mid por subdominio y controladores POST únicos.
- Páginas Razor `/Cuenta/Usuarios` y `/Seguridad/*` con JS alineado a escritorio y `flujo-mvc-mid.md`.
- Pruebas `SGH.Tests/Seguridad/*` y merge a `main` (2026-12-02).

### Criterios de aceptación

1. Mantenedores y rutas Mid en `main` con política `AdministrarUsuarios` donde corresponde.
2. Listado de usuarios paginado en servidor (sin volcar ~113k filas al navegador).
3. Contrato JSON Mid (`opcion`, `registros`); reglas en dominio, no en JS.
4. Auditoría CUD con `@UsuarioId` desde sesión en SP administrativos.
5. Administración de menús coherente con `he_sp_menu_obtener_por_perfil`.
6. `dotnet test SGH.sln -c Release` en verde (193 tests, 2026-12-02).
7. Script SQL versionado y desplegable en HOTELDB.
8. QA manual registrada en el entorno objetivo (pendiente hasta despliegue SQL y permisos).

### Resultado esperado

Módulo SGH 2.3 operativo en código sobre `main`, listo para despliegue en HOTELDB, QA manual y cierre del ticket en gestión.

Detalle extendido: [`actividades/SGH-2.3-seguridad-usuarios-perfiles.md`](actividades/SGH-2.3-seguridad-usuarios-perfiles.md).

---

## Referencias

- Épica: `Docs/SGH-2.3-seguridad-usuarios-perfiles.md`
- **Plan de implementación:** `Docs/SGH-2.3-plan-implementacion.md`
- Actividad: `Docs/actividades/SGH-2.3-seguridad-usuarios-perfiles.md`
- Datos: `Docs/datos/diccionario-hoteldb-perfiles-menus.md`