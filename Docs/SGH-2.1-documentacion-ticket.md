# Ticket · SGH 2.1 — Maestros base (Listas, Empresas, Áreas, Divisiones, UN, Departamentos)

Documento para copiar al gestor de incidencias.  
**Estado:** **EN CURSO** — CRUD organizacional y plantilla Listas implementados en rama de trabajo; cierre épica pendiente (Listas por IdTabla, HOTELDB, QA 2.1.5).  
**Plan:** `Docs/SGH-2.1-maestros-base.md`

---

## Resumen (descripción del ticket)

**Objetivo:** Migrar el **CRUD** de los **41 catálogos Listas** y de **Empresas**, **AreasEmpresa**, **Divisiones**, **UnidadesNegocio** y **Departamentos** al patrón NewRest **MVC + Mid**.

**Situación:** Operaciones migradas (Solicitud, Reserva, Censo) **consumen** algunos maestros en **solo lectura** (`UNG_/DIV_/DEP_Obtiene*`). No existen aún pantallas de mantenimiento en NewRest.

**Decisión de gestión:** La épica **2.1 queda registrada como pendiente** y se subdivide en tickets hijos (inventario, lotes de Listas, Empresas, Áreas, organización).

---

## Texto estándar para registro de actividad (copiar)

**Título:** SGH 2.1 · Maestros base (Listas, Empresas, Áreas, Divisiones, Unidades de negocio y Departamentos)

**Descripción:**  
Se migró al patrón NewRest **MVC + Mid** el mantenimiento de **Empresas**, **AreasEmpresa**, **UnidadesNegocio**, **Divisiones** y **Departamentos**, con UI de **escritorio** (solapas, panel lateral, DataTables) y SP legados `UNG_*`, `DIV_*`, `DEP_*` más procedimientos nuevos `he_sp_empresa_admin_*` y `he_sp_area_empresa_admin_*`. Se entrega **Listas** mediante un único `MidListas` y pantalla `/Configuracion/Listas` (catálogo dinámico por `IdTabla`, detalle solo `IsEditable = 1`). Incluye script único de despliegue `SGH.Infrastructure/Persistence/010_deploy_sgh_2_1_maestros_organizacion.sql`, mapeo Dapper alineado a columnas legado (`UnidadNegocio`, `Division`, `Minera`), correcciones de filtros/edición en JS (`llenarSelect`, fusión fila + `obtener`), validación **RUT** en Empresas y registro de menú Configuración (SQL 006–009). La épica **no se cierra** hasta decisión de alcance sobre los **~40 IdTabla** de Listas, ejecución en **HOTELDB** y **QA 2.1.5**.

**Objetivo de la documentación:**  
Registrar avance implementado, convenciones técnicas (MVC + Mid, alcance sesión, sin SQL en C#), despliegue SQL/menú y checklist de cierre (QA escritorio, `MenusPerfil`, lotes Listas 2.1.1b–h o alcance “solo editables”).

**Resumen de directrices definidas:**

- **Patrón:** página `/{Modulo}/{Pagina}.cshtml`, POST `Mid/Mid{Modulo}.cs`, respuesta `{ registros }`; Mid: `AlcanceMid` → `Reglas*` (Domain) → consulta/comando y SP existentes.
- **Listas:** un Mid parametrizado por `IdTabla`; UI muestra catálogos con detalle editable; inventario en `Docs/datos/maestros-listas-inventario.md` (~40 cabeceras; muchos no editables en legado).
- **Organización:** jerarquía UN → División → Departamento; minera desde mandante de sesión (JSON no define alcance).
- **Empresas / Áreas:** CUD vía SP admin documentados; RUT con `RutChileno` y mensajes as-is sin filtrar en Git.
- **Menú:** links legado `/app/config/...` → páginas NewRest vía `MapeoEnlacesMenu`; inserts en `010_deploy_*`; **asignar `MenusPerfil` en HOTELDB** tras el script.
- **Despliegue:** ejecutar deploy con **SSMS/sqlcmd** (`GO` en línea sola); no pegar el script en clientes sin lotes.
- **Épica abierta:** marcar **2.1.5** (QA menú + regresión) y decisión producto **41 vs solo editables** antes de cerrar el ticket padre.

**Resultado / impacto esperado:**  
Módulos de Configuración y Empresas operables en escritorio tras despliegue HOTELDB; **237 tests** `dotnet test` en rama de trabajo; Solicitud/Reserva siguen usando los mismos SP de combos organizacionales. Cierre formal de SGH 2.1 cuando: (1) Listas acordadas y probadas por IdTabla, (2) SQL + perfiles menú en BD, (3) checklist QA (CRUD, filtros, edición, RUT) documentado y (4) merge a `main` con `Docs/SGH-2.1-plan-actividad.md` actualizado.

Versión extendida y referencias: `Docs/actividades/SGH-2.1-maestros-base-registro.md`.

---

## Alcance de la épica (completa, futura)

| Incluido | Excluido de 2.1 (otras épicas) |
|----------|--------------------------------|
| CRUD Listas (41) | Usuarios / perfiles (otro módulo) |
| CRUD Empresas y áreas | Solicitud Empresa (gestión operativa) |
| CRUD Div / UN / Dep | Hotel / habitaciones físicas (`Modulos` campamento) |
| Menú Configuración maestros | Migración masiva de informes |

---

## Estado actual vs objetivo

| Entidad | Hoy | Objetivo 2.1 |
|---------|-----|--------------|
| Listas (41) | Sin UI NewRest | CRUD por catálogo |
| Empresas | Sin UI | CRUD |
| AreasEmpresa | Sin UI | CRUD |
| Divisiones | Combo solicitud | CRUD + combo |
| UnidadesNegocio | Combo solicitud | CRUD + combo |
| Departamentos | Combo solicitud | CRUD + combo |

---

## Sub-tickets sugeridos (backlog)

1. **SGH 2.1.0** — Inventario 41 listas + matriz SP / mensajes / menú legado.  
2. **SGH 2.1.1** — Lote 1 Listas (definir códigos tras inventario).  
3. **SGH 2.1.2** — Empresas.  
4. **SGH 2.1.3** — AreasEmpresa.  
5. **SGH 2.1.4** — Divisiones, UnidadesNegocio, Departamentos (CRUD).  
6. **SGH 2.1.5** — Integración menú + QA cruzada.

---

## Prueba de cierre (épica completa, futura)

```bash
dotnet test SGH.sln -c Release
```

Manual: cada maestro desde menú Configuración; crear/editar/eliminar (o baja lógica) con perfil autorizado; comprobar combos en Solicitud.

---

## Referencias

- `Docs/SGH-2.1-maestros-base.md`
- `Docs/prompt-proyecto/maestros-base-plan.md`
- `Docs/actividades/SGH-2.1-maestros-base-pendiente.md`
- `Docs/prompt-proyecto/flujo-mvc-mid.md`