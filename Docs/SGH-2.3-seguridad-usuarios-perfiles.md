# SGH 2.3 · Seguridad: Usuarios, Perfiles, Menús y Políticas

Épica de migración al patrón **MVC + Mid** (NewRest_PORT) de los mantenedores de seguridad y navegación en HOTELDB, con **paginación y filtros en servidor** en el listado de usuarios (~113 mil filas).

**Referencias técnicas:** [`prompt-proyecto/flujo-mvc-mid.md`](prompt-proyecto/flujo-mvc-mid.md), [`datos/diccionario-hoteldb-perfiles-menus.md`](datos/diccionario-hoteldb-perfiles-menus.md), [`prompt-proyecto/autorizacion-rbac.md`](prompt-proyecto/autorizacion-rbac.md), SGH 1.5 (menú dinámico y políticas base).

---

## Objetivo

| Ámbito | Contenido |
|--------|-----------|
| **Usuarios** | ABM (o equivalente legado), búsqueda por RUT/nombre/estado, **listado paginado en SP** (no cargar 113k filas al cliente). |
| **Perfiles** | Catálogo `dbo.Perfiles` — listar, crear, editar, baja lógica si aplica legado. |
| **PerfilesUsuario** | Asignaciones usuario ↔ campamento ↔ perfil (`dbo.PerfilesUsuario`). |
| **Menús** | Mantenimiento de `dbo.Menus` y matriz `dbo.MenusPerfil` (coherente con `he_sp_menu_obtener_por_perfil`). |
| **Políticas** | Administración alineada al legado (p. ej. `PoliticaUsuario` / aceptación en login — contrastar BD y as-is). |

Cada pantalla: Razor vacía + JS + controlador POST único + `MidSeguridad` (o Mid por subdominio) + repositorios `AD_Global` + `Reglas*` en dominio.

---

## Prerrequisitos ya en `main` (no son el cierre 2.3)

| Entregable | Estado |
|------------|--------|
| Login, `he_sp_usuario_*`, `PerfilesUsuario` en segundo paso | Hecho (Cuenta) |
| Menú dinámico `he_sp_menu_obtener_por_perfil` | Hecho (SGH 1.5) |
| Política `AdministrarUsuarios` + claim `perfilId` | Hecho |
| Mapeo menú legado → `/Cuenta/Usuarios` | Hecho (`MapeoEnlacesMenu`) |
| Página Razor `/Cuenta/Usuarios` + Mid administración | **Presente en `main`** (merge 2026-12-02) |

---

## Criterios de aceptación (épica completa)

1. Rutas Razor bajo Configuración/Seguridad (convención acordada) con `[Authorize(Policy = AdministrarUsuarios)]` donde corresponda.
2. Opciones Mid documentadas en catálogo: `listar` / `obtener` / `crear` / `editar` / `eliminar` (y `listarPagina` o filtros en `listar` para usuarios).
3. Listado de usuarios: respuesta incluye **total de registros** y página actual; filtros enviados en JSON; SP con `@Pagina`, `@TamanoPagina` (nombres según legado).
4. Sin reglas de negocio en JavaScript; mensajes desde `Reglas*` / Mid.
5. Auditoría CUD con `@UsuarioId` desde sesión (`SGH 1.6`).
6. Entradas en `Menus` / `MenusPerfil` para perfiles de gestión TI (patrón scripts `00x_menu_*.sql`).
7. `dotnet test SGH.sln -c Release` en verde + prueba manual por mantenedor.

---

## Auditoría en repositorio (`main`, commit `b92647a`, 2026-12-02)

Veredicto: **los criterios 1–7 de implementación MVC+Mid no están cubiertos en el código actual**. Existen política, mapeo de menú y documentación de tablas; **no** hay `MidSeguridad`, controladores de administración ni `Pages/Cuenta/Usuarios`.

| Criterio | Evidencia esperada | Hallazgo |
|----------|-------------------|----------|
| Mid seguridad | `SGH.Application/Mid/MidSeguridad*.cs` o equivalente | No existe |
| Páginas | `SGH.Web/Pages/Cuenta/Usuarios*` (y perfiles/menús/políticas) | No existe |
| Controlador POST | `*Controller` con ruta `Mid/...` | Solo Censo, Reserva, Solicitud, Habitaciones |
| Repositorio listado paginado | `he_sp_usuario_listar_*` o legado envuelto | Solo SP login/cuenta en `Infrastructure/Cuenta` |
| Tests módulo | `SGH.Tests/.../MidSeguridad*` | No existe |

Si el cierre de gestión exige código en `main`, **hay que mergear la implementación** o adjuntar rama/PR; este documento no sustituye esa evidencia.

---

## Arquitectura objetivo (resumen)

```
Pages/Seguridad|Cuenta/*.cshtml  →  Controller.Ejecutar  →  MidSeguridad  →  Reglas*  →  *Repository  →  he_sp_*
wwwroot/.../Js/*.js               POST { opcion, id, filtros, pagina, tamanoPagina, ... }
```

**Usuarios (volumen):** el `listar` del Mid debe aceptar filtro + paginación; el JS pinta una página y pide la siguiente sin DataTables client-side sobre el universo completo.

**Menús:** tras cambiar `Menus` / `MenusPerfil`, la sesión activa puede requerir nuevo login para ver el menú; documentar en QA.

**Alcance datos:** operaciones que toquen campamento deben validar sesión (`AlcanceMid`); administración global puede requerir perfil gestión TI (`MatrizPerfiles`) — definir en `ReglasSeguridad` al implementar.

---

## Sub-entregas sugeridas (si se subdivide el ticket)

| Id | Alcance |
|----|---------|
| 2.3.0 | Inventario SP legado (`USU_*`, perfiles, menús) + nomenclatura `he_sp_*` |
| 2.3.1 | Usuarios (paginación + filtros) |
| 2.3.2 | Perfiles |
| 2.3.3 | PerfilesUsuario |
| 2.3.4 | Menús + MenusPerfil |
| 2.3.5 | Políticas + QA cruzada con SGH 1.5 |

---

## Plan de implementación

Roadmap por fases (2.3.0 inventario → 2.3.1–2.3.5), contrato de paginación usuarios, checklists y riesgos: **[`SGH-2.3-plan-implementacion.md`](SGH-2.3-plan-implementacion.md)**.

## Referencias

- Registro de actividad: [`actividades/SGH-2.3-seguridad-usuarios-perfiles.md`](actividades/SGH-2.3-seguridad-usuarios-perfiles.md)
- Ticket gestor: [`SGH-2.3-documentacion-ticket.md`](SGH-2.3-documentacion-ticket.md)
- Exclusión explícita en 2.1: usuarios/perfiles → épica 2.3 (`SGH-2.1-documentacion-ticket.md`)