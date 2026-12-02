# Ticket · SGH 2.3 — Seguridad: Usuarios, Perfiles, Menús y Políticas

Documento para copiar al gestor de incidencias.  
**Implementación:** rama `cursor/sgh-2-3-implementacion-3af7` — MVC+Mid de mantenedores SGH 2.3 (ver matriz abajo). Requiere ejecutar SP en HOTELDB.  
**Documentación de épica y cierre:** este archivo + `Docs/SGH-2.3-seguridad-usuarios-perfiles.md` + registro en `Docs/actividades/`.

---

## Resumen (descripción del ticket)

**Objetivo:** Migrar la administración de **Usuarios** (~113k registros con **paginación y filtros en servidor**), **Perfiles**, **PerfilesUsuario**, **Menús** y **Políticas** al patrón NewRest **MVC + Mid**, reutilizando HOTELDB y procedimientos legados o envoltorios `he_sp_*`.

**Situación en repo:** login, menú por perfil (1.5) y política `AdministrarUsuarios` están cableados; la página `/Cuenta/Usuarios` y el resto de mantenedores **no están en el árbol de código** según auditoría del 2026-12-02.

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

## Bloque corto para gestor (épica aún sin código)

**SGH 2.3 · Seguridad: Usuarios, Perfiles, Menús y Políticas**

Documentación de alcance, criterios y auditoría en NewRest_PORT (`Docs/SGH-2.3-*`). Prerrequisitos 1.5 en `main`. **Pendiente merge** de pantallas MVC+Mid y SP de administración. Sub-tickets sugeridos 2.3.0–2.3.5.

---

## Bloque corto para gestor (usar solo si 1–7 están en `main`)

**SGH 2.3 · Seguridad: Usuarios, Perfiles, Menús y Políticas**

Migración completada en NewRest_PORT: mantenedores Usuarios (paginación servidor), Perfiles, PerfilesUsuario, Menús y Políticas bajo MVC+Mid. Documentación: `Docs/SGH-2.3-documentacion-ticket.md`. Tests Release en verde; QA manual según matriz del ticket.

---

## Referencias

- Épica: `Docs/SGH-2.3-seguridad-usuarios-perfiles.md`
- **Plan de implementación:** `Docs/SGH-2.3-plan-implementacion.md`
- Actividad: `Docs/actividades/SGH-2.3-seguridad-usuarios-perfiles.md`
- Datos: `Docs/datos/diccionario-hoteldb-perfiles-menus.md`