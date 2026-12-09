# Ticket · SGH 2.6 — Matriz mandante y áreas de empresa contratista

Documento para copiar al gestor de incidencias.  
**Implementación:** **pendiente** en `main` (asociación parcial vía SGH 2.1.3).  
**Documentación de épica:** este archivo + `Docs/SGH-2.6-matriz-mandante-areas-contratista.md` + registro en `Docs/actividades/`.

---

## Resumen (descripción del ticket)

**Objetivo:** Migrar la pantalla legado de **matriz** `EmpresasMandanteAreasEmpresaContratista` al patrón NewRest **MVC + Mid**, con alcance mandante/minera desde sesión, procedimientos en HOTELDB y UI de escritorio coherente con maestros (SGH 2.1) e inventario (SGH 2.5).

**Situación en repo:** la relación mandante–área se puede crear o quitar al **editar cada área** en `/Configuracion/AreasEmpresa` (SGH 2.1.3). No existe aún pantalla matriz ni `Mid` dedicado.

---

## Texto estándar para registro de actividad (copiar al gestor)

**Título:** SGH 2.6 · Matriz de empresas mandante y áreas de empresa contratista

**Estado:** **Documentación de alcance lista** en NewRest_PORT (`Docs/SGH-2.6-*`, inventario `Docs/datos/matriz-mandante-areas-inventario.md`). **Migración MVC+Mid de la pantalla matriz pendiente** en `main`. La asociación mandante–área ya es posible de forma puntual en SGH 2.1.3 (`/Configuracion/AreasEmpresa`, checkbox por área y SP `he_sp_area_empresa_admin_guardar`). Completar este texto cuando exista implementación: indicar resultado de `dotnet build` / `dotnet test`, QA manual (matriz + regresión Solicitud/Reserva) y si la sesión de prueba dejó datos persistentes o se revirtió.

**Descripción:**  
Épica para migrar la **matriz** entre empresa **mandante** y **áreas de empresa contratista**, tabla `dbo.EmpresasMandanteAreasEmpresaContratista`, siguiendo **MVC + Mid** y conservando alcance de mandante, minera (vía mandante de sesión) y usuario tomado de la sesión del servidor. El legado documenta empresas, áreas y la relación explícita con clave compuesta (`Docs/as-is/as-is/DOC_MODULO_EMPRESAS_AREAS_MANDANTES.md`). NewRest ya usa la tabla en reservas y solicitudes para filtrar áreas habilitadas; SGH 2.1.3 cubre CRUD de área con flag de asociación al mandante de sesión. SGH 2.6 entrega la **experiencia matriz** (listado masivo, filtros, asociar/desasociar en bloque o por fila según diseño cerrado en 2.6.0–2.6.1) sin duplicar reglas de negocio fuera de `SGH.Domain`.

**Limitaciones conocidas (hasta implementar 2.6):**

- Sin pantalla matriz en menú NewRest; operadores deben usar Áreas de empresa (2.1.3) área por área.
- El `Link` exacto del menú legado debe confirmarse en HOTELDB (inventario 2.6.0); no mapeado aún en `MapeoEnlacesMenu`.
- Reglas de bloqueo al desasociar (reservas/solicitudes en curso) no están unificadas en dominio hasta revisar as-is y SP.

**Documentación:** Matriz mandante–áreas contratista — `Docs/SGH-2.6-matriz-mandante-areas-contratista.md`, plan `Docs/SGH-2.6-plan-actividad.md`, datos `Docs/datos/matriz-mandante-areas-inventario.md`, registro `Docs/actividades/SGH-2.6-matriz-mandante-areas-contratista.md`.

**Objetivos de la documentación:**

- Registrar el alcance funcional a migrar y el control de acceso basado en sesión (`AdministrarUsuarios`, mandante no enviado por el cliente como fuente de verdad).
- Describir el uso previsto de la matriz (filtros, asociación masiva, coherencia con CRUD de áreas 2.1.3) y la regresión en Solicitud/Reserva.
- Explicitar requisitos sobre tabla y procedimientos existentes en HOTELDB, y la relación con `he_sp_area_empresa_admin_*` ya desplegados en SGH 2.1.
- Facilitar mantenimiento, pruebas y futuras mejoras (handoff agente en `Docs/actividades/SGH-2.6-handoff-prompt-agente.md`).

---

## Matriz de cierre (completar al mergear código)

| # | Entregable | Estado |
|---|------------|--------|
| 1 | Inventario 2.6.0 (`matriz-mandante-areas-inventario.md`) | **Sí** (documentación) |
| 2 | SP matriz en HOTELDB | No |
| 3 | `MidMatrizMandanteAreas` + controlador POST único | No |
| 4 | Página Razor + JS escritorio | No |
| 5 | Menú + `MapeoEnlacesMenu` | No |
| 6 | `ReglasMatrizMandanteAreas` + tests | No |
| 7 | QA manual matriz + Solicitud + Reserva registrada | No |
| 8 | Este ticket actualizado (estado implementado) | Parcial |

**Épica 2.6 “cerrada”:** filas 2–7 en **Sí** y evidencia de build/test/QA en el registro de actividad.

---

## Prueba de cierre (cuando exista código)

```bash
dotnet build SGH.sln
dotnet test SGH.sln -c Release
```

Manual: ver checklist en `Docs/SGH-2.6-plan-actividad.md` (§ QA mínimo).

---

## Bloque corto para gestor (épica sin pantalla matriz)

**SGH 2.6 · Matriz mandante y áreas contratista**

Documentación de alcance y plan en NewRest_PORT. Asociación mandante–área disponible solo vía **Áreas de empresa (2.1.3)**. Pendiente implementación de pantalla matriz MVC+Mid y SP dedicados.

---

## Referencias

- Épica: `Docs/SGH-2.6-matriz-mandante-areas-contratista.md`
- Plan: `Docs/SGH-2.6-plan-actividad.md`
- Actividad: `Docs/actividades/SGH-2.6-matriz-mandante-areas-contratista.md`
- As-is: `Docs/as-is/as-is/DOC_MODULO_EMPRESAS_AREAS_MANDANTES.md`