# Plan de implementación — SGH 2.3 Seguridad

Migración de **Usuarios** (~113k filas, paginación/filtros en servidor), **Perfiles**, **PerfilesUsuario**, **Menús** y **Políticas** al patrón **MVC + Mid**.  
**Épica:** [`SGH-2.3-seguridad-usuarios-perfiles.md`](SGH-2.3-seguridad-usuarios-perfiles.md) · **Patrón:** [`prompt-proyecto/flujo-mvc-mid.md`](prompt-proyecto/flujo-mvc-mid.md)

---

## Estado y dependencias

| Campo | Valor |
|-------|--------|
| **Estado** | Por implementar (documentación lista 2026-12-02) |
| **Dependencias listas** | SGH 1.5 (menú + `AdministrarUsuarios`), 1.6 (`EjecutorPeticionMid`, auditoría SP), login `he_sp_usuario_*` |
| **No mezclar con** | SGH 2.1 (maestros Listas/Empresas — usuarios/perfiles van en 2.3) |
| **Base de datos** | HOTELDB; respetar SP legados o envoltorios `he_sp_*` |

---

## Decisión de arquitectura

| Tema | Decisión | Motivo |
|------|----------|--------|
| ¿Un solo `MidSeguridad`? | **No** — **un Mid por pantalla/entidad** | Misma razón que 2.1: catálogo `Opciones`, pruebas y PRs acotados |
| Nombres Mid sugeridos | `MidUsuarios`, `MidPerfiles`, `MidPerfilesUsuario`, `MidMenus`, `MidPoliticas` | Paralelizar tickets |
| Carpeta Web | `Pages/Seguridad/*` **o** `Pages/Cuenta/Usuarios` + `Pages/Seguridad/{Perfiles,Menus,…}` | El menú ya mapea Usuarios → `/Cuenta/Usuarios`; el resto puede vivir bajo `/Seguridad/...` con nuevos `Link` en `Menus` |
| Autorización HTTP | `PoliticasAplicacion.AdministrarUsuarios` + `MenuAccesoRequirement` | Ya registrado en `Program.cs`; ampliar claves en `MenuClaves` |
| Alcance campamento | **Usuarios listado global** vs **PerfilesUsuario** filtrado por mandante | Definir en `ReglasSeguridad` / `ReglasPerfilUsuario` tras inventario SP; no confiar en JSON cliente para mandante |
| Contraseñas en ABM usuario | Reusar `PoliticaContrasena`, BCrypt, flujos `he_sp_usuario_actualizar_password` | Sin duplicar lógica de login |

---

## Flujo objetivo (por módulo)

```mermaid
flowchart LR
  subgraph web [SGH.Web]
    P[Razor Datos.cshtml]
    JS[wwwroot/.../Js]
    C[Controller POST]
  end
  subgraph app [SGH.Application]
    M[MidX]
    R[ReglasX]
  end
  subgraph infra [SGH.Infrastructure]
    REP[Repository AD_Global]
    SP[(he_sp_* / USU_* )]
  end
  P --> JS
  JS -->|opcion JSON| C
  C --> M
  M --> R
  M --> REP
  REP --> SP
```

---

## Fase 0 — SGH 2.3.0 Inventario (bloqueante)

**Objetivo:** tabla de verdad SP ↔ pantalla ↔ mensaje legado, antes de cualquier C#.

| Tarea | Entregable |
|-------|------------|
| En SSMS / script: listar `USU_%`, `sp_Usuario_%`, `PER_%`, `POL_%`, CRUD sobre `Menus`, `MenusPerfil` | `Docs/datos/seguridad-admin-inventario-sp.md` (nuevo) |
| Contrastar con `Diccionario_de_datos_HotelDB.xlsx` y [`diccionario-hoteldb-perfiles-menus.md`](datos/diccionario-hoteldb-perfiles-menus.md) | Columnas obligatorias en alta/edición |
| Localizar listado paginado usuarios (nombre legado; ej. `USU_ObtieneUsuarios`) | Parámetros `@Pagina`, `@Tamano`, filtros RUT/nombre/estado |
| Documentar mensajes de error conocidos | `Docs/as-is/seguridad-usuarios-legado.md` (nuevo) |
| Decidir renombre `he_sp_*` o synonym | Seguir [`he-sp-nomenclatura-procedimientos.md`](datos/he-sp-nomenclatura-procedimientos.md) |
| Matriz menú Configuración | Qué `Menus.Link` existen y qué falta en `MapeoEnlacesMenu` |

**Criterio de salida:** por cada entidad, fila con `listar | obtener | crear | editar | eliminar` → **SP concreto** o “crear SP nuevo documentado”.

**Consultas sugeridas (ajustar nombres al resultado del inventario):**

```sql
SELECT o.name, o.type_desc, o.modify_date
FROM sys.objects o
WHERE o.schema_id = SCHEMA_ID('dbo')
  AND o.type = 'P'
  AND (o.name LIKE 'USU_%' OR o.name LIKE 'sp_Usuario%' OR o.name LIKE 'PER_%'
       OR o.name LIKE 'POL_%' OR o.name LIKE 'sp_Menu%' OR o.name LIKE 'he_sp_usuario%')
ORDER BY o.name;
```

---

## Fase 1 — SGH 2.3.1 Usuarios (crítico por volumen)

**Pantalla:** `Pages/Cuenta/Usuarios.cshtml` (ya cableada política en `Program.cs`).  
**Mid:** `MidUsuarios` · **Ruta POST:** `/Cuenta/Mid/MidUsuarios.cs` (convención relativa al folder Cuenta/Seguridad según controlador).

### Contrato listado paginado (propuesta)

POST `listar`:

```json
{
  "opcion": "listar",
  "filtro": {
    "texto": "pérez",
    "rut": "12345678",
    "soloActivos": true,
    "pagina": 1,
    "tamanoPagina": 25
  }
}
```

Respuesta (dentro de `registros`):

```json
{
  "filas": [ { "id": 1, "rut": "...", "nombre": "..." } ],
  "totalRegistros": 113042,
  "pagina": 1,
  "tamanoPagina": 25
}
```

**Reglas:**

- SP hace `ORDER BY` estable (ej. `Id` o `Rut`) + `OFFSET/FETCH` o patrón legado equivalente.
- JS: paginador propio o DataTables **solo serverSide** contra `listar`; nunca cargar todas las filas.
- Filtros vacíos = listado acotado por regla de negocio (mandante, activos, etc.) definida en inventario.
- **No** devolver `Password` / hash al cliente en `listar` ni `obtener`.

### Opciones Mid mínimas

| opcion | RequiereId | Notas |
|--------|------------|-------|
| `listar` | No | Paginación + filtros |
| `obtener` | Sí | Modal edición |
| `crear` | No | Contraseña vía `ReglasCuenta` / `PoliticaContrasena` |
| `editar` | Sí | Auditoría `@UsuarioId` |
| `eliminar` / `desactivar` | Sí | Según legado (`IsActive`) |

### Capas (checklist)

- [ ] `ReglasUsuarioAdmin` (o extender `ReglasCuenta`) — RUT, nombres, perfil default, estados
- [ ] `UsuarioAdminRepository` + SP inventariados
- [ ] `UsuariosController` + `EjecutorPeticionMid`
- [ ] `wwwroot/Cuenta/Js/usuarios.js` — patrón `fncListar` / `respuestaOk`
- [ ] Tests: paginación (totales), validación RUT, rechazo sin `opcion`
- [ ] i18n: cadenas en `idioma.js`

### Prueba manual

- Página 1 con 25 filas, salto a última página, filtro por RUT parcial, tiempo &lt; umbral acordado con DBA.
- Crear usuario de prueba, editar, desactivar.

---

## Fase 2 — SGH 2.3.2 Perfiles

**Pantalla:** `Pages/Seguridad/Perfiles.cshtml` (o ruta que defina inventario de `Menus.Link`).  
**Mid:** `MidPerfiles` sobre `dbo.Perfiles`.

| Foco | Detalle |
|------|---------|
| Volumen | Bajo (catálogo) — `listar` puede ser completo sin paginación si &lt; ~500 filas |
| Campos | `Nombre`, `Descripcion`, flags `PerfilGestionTI`, `MineraId`, `IsActive` |
| Reglas | No borrar perfiles en uso (`MenusPerfil`, `PerfilesUsuario`) — validar en dominio o SP `@Ret` |
| Menú | Script SQL tipo `00x_menu_config_perfiles.sql` + `MenusPerfil` para perfil admin |

Opciones estándar: `listar`, `obtener`, `crear`, `editar`, `eliminar`.

---

## Fase 3 — SGH 2.3.3 PerfilesUsuario

**Pantalla:** `Pages/Seguridad/PerfilesUsuario.cshtml` (asignaciones campamento–perfil).  
**Mid:** `MidPerfilesUsuario`.

| Foco | Detalle |
|------|---------|
| Relación | `usuarioId`, `perfilId`, `campamentoId`, `empresaMandanteId`, `IsActive` |
| Login | Coherencia con `he_sp_usuario_obtener_campamentos_y_perfiles` — tras mutar, QA segundo paso login |
| Alcance | Mutaciones deben respetar mandante del operador (`ReglasAlcance` / regla nueva) |
| UX | Combo usuario (búsqueda remota paginada reutilizando `MidUsuarios.listar` con filtro) |

---

## Fase 4 — SGH 2.3.4 Menús y MenusPerfil

**Pantalla(s):** árbol `Menus` + matriz por `PerfilId`. Puede ser **dos pestañas** o dos páginas.  
**Mid:** `MidMenus` (ítems) y opcional `MidMenusPerfil` (matriz) o opciones `listarPerfil` en el mismo Mid.

| Foco | Detalle |
|------|---------|
| Lectura operativa | Ya existe `he_sp_menu_obtener_por_perfil` — **no romper** contrato de columnas |
| CUD | Inventario: ¿SP legado o nuevos `he_sp_menu_*`? |
| Mapeo NewRest | Tras cambiar `Link`, actualizar `MapeoEnlacesMenu` y doc [`diccionario-hoteldb-perfiles-menus.md`](datos/diccionario-hoteldb-perfiles-menus.md) |
| QA | Perfil de prueba: solo Configuración; ver barra + autorización HTTP alineada (SGH 1.5) |

**Riesgo:** editar `MenusPerfil` del propio perfil en sesión puede dejar al admin sin ruta de vuelta — documentar flujo de recuperación (perfil 1 / SQL).

---

## Fase 5 — SGH 2.3.5 Políticas

**Alcance:** administración de textos/versiones y aceptación (`PoliticaUsuario`, `POL_*` según [`login-pendiente-revision-base-de-datos.md`](login-pendiente-revision-base-de-datos.md)), **distinto** de `PoliticasAplicacion` (ASP.NET).

| Foco | Detalle |
|------|---------|
| Login | Mantener flujo actual de aceptación en `Login.cshtml` al cambiar política vigente |
| Mid | `MidPoliticas` — `listar`, `obtener`, `editar`, `publicar` (si legado distingue versión) |
| PII | No registrar IP/user-agent en logs de app; solo persistencia legado si aplica |

Si inventario muestra que no hay CRUD de políticas en legado (solo lectura en login), acotar ticket a **consulta + edición de versión activa** y dejar historial fuera de alcance.

---

## Fase 6 — Cierre épica 2.3.5b QA transversal

| Check | Acción |
|-------|--------|
| Menú | Todos los enlaces Configuración → Seguridad abren Razor migrada |
| RBAC | Pasajero (`perfilId=2`) no entra por URL directa |
| Regresión login | Usuario con múltiples `PerfilesUsuario` sigue pudiendo elegir campamento |
| Tests | `dotnet test SGH.sln -c Release` |
| Documentación | Actualizar matriz en `SGH-2.3-documentacion-ticket.md` a **Sí** |
| Actividad | Registro cierre en `Docs/actividades/` con evidencia manual |

---

## Orden de ejecución recomendado

```text
2.3.0 Inventario
    → 2.3.1 Usuarios (paginación)
    → 2.3.2 Perfiles
    → 2.3.3 PerfilesUsuario (depende usuarios + perfiles)
    → 2.3.4 Menús
    → 2.3.5 Políticas
    → QA cierre
```

**Paralelizable** (tras 2.3.0): 2.3.2 Perfiles puede avanzar en paralelo con 2.3.1 si dos desarrolladores; **2.3.3** requiere ambos.

---

## Plantilla técnica por sub-ticket

Copiar de [`prompt-proyecto/maestros-base-plan.md`](prompt-proyecto/maestros-base-plan.md) y añadir:

1. `Register` en `Program.cs`: repositorio + Mid `AddScoped`.
2. Convención página: `@section Scripts { <script type="module" src="~/Cuenta/Js/usuarios.js"> }` o ruta modular equivalente.
3. `AuthorizePage` + política ya existente o nueva.
4. `MenuClaves` + entrada en menú respaldo si BD vacía.

**Definition of Done (cada sub-ticket):**

- [ ] Inventario SP referenciado en comentario de `Opciones` del Mid
- [ ] Sin SQL en C#
- [ ] Tests Mid/dominio
- [ ] Manual con perfil administración
- [ ] PR único por sub-épica

---

## Riesgos y mitigaciones

| Riesgo | Mitigación |
|--------|------------|
| Listado usuarios lento | Índices en BD (DBA); filtros obligatorios; tamaño página máximo (ej. 100) en `ReglasUsuarioAdmin` |
| SP legado sin paginación | Wrapper `he_sp_usuario_listar` nuevo documentado; no traer 113k al Mid |
| Fugas de hash/clave | DTO de listado sin campos sensibles; revisión en PR |
| Menú desincronizado con autorización | Misma fuente `MenusPerfil`; prueba E2E SGH 1.5 |
| Mezcla épica 2.1 / 2.3 | Tickets separados en gestor |

---

## Estimación de tickets (gestión)

| Ticket | Contenido aproximado |
|--------|----------------------|
| 2.3.0 | Inventario + as-is |
| 2.3.1 | Usuarios MVC+Mid + paginación |
| 2.3.2 | Perfiles |
| 2.3.3 | PerfilesUsuario |
| 2.3.4 | Menús + MenusPerfil |
| 2.3.5 | Políticas + QA cierre |

No cerrar **SGH 2.3** padre hasta que 2.3.1–2.3.5 estén en `main`.

---

## Referencias

- Épica y auditoría: [`SGH-2.3-seguridad-usuarios-perfiles.md`](SGH-2.3-seguridad-usuarios-perfiles.md)
- Ticket gestor: [`SGH-2.3-documentacion-ticket.md`](SGH-2.3-documentacion-ticket.md)
- Ejemplo Mid: `SGH.Application/Mid/MidReservas.cs`
- Política usuarios: `SGH.Web/Program.cs` (`AdministrarUsuarios`, `AuthorizePage` `/Cuenta/Usuarios`)