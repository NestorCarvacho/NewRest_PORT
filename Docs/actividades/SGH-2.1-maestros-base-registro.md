# Registro de actividad — SGH 2.1 · Maestros base

**Épica / ticket:** SGH 2.1 · Listas, Empresas, Áreas, Divisiones, Unidades de negocio y Departamentos  
**Fecha documento:** 2026-12-03  
**Estado épica:** **EN CURSO** — CRUD organizacional y plantilla Listas en código; cierre global pendiente (Listas por IdTabla + HOTELDB + QA 2.1.5)  
**Rama de referencia:** `cursor/sgh-2-1-empresas-divisiones-31bb`  
**Tickets gestor:** [`../SGH-2.1-documentacion-ticket.md`](../SGH-2.1-documentacion-ticket.md) · [`../SGH-2.1-maestros-base.md`](../SGH-2.1-maestros-base.md)

---

## Texto estándar para registro de actividad (copiar al gestor)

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

---

## Referencias rápidas

| Tema | Ruta |
|------|------|
| Roadmap / criterios épica | `Docs/SGH-2.1-maestros-base.md` |
| Plan vivo (hecho / pendiente) | `Docs/SGH-2.1-plan-actividad.md` |
| Inventario Listas + lotes 2.1.1a–h | `Docs/datos/maestros-listas-inventario.md` |
| Handoff técnico agente | `Docs/actividades/SGH-2.1-handoff-continuacion-agente.md` |
| Deploy SQL único | `SGH.Infrastructure/Persistence/010_deploy_sgh_2_1_maestros_organizacion.sql` |
| Flujo MVC + Mid | `Docs/prompt-proyecto/flujo-mvc-mid.md` |