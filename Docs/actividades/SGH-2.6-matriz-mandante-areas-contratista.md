# Registro de actividad — SGH 2.6 · Matriz mandante y áreas contratista

**Épica / ticket:** SGH 2.6 · Matriz de empresas mandante y áreas de empresa contratista  
**Fecha documento:** 2026-12-09  
**Estado de esta entrega:** **DOCUMENTACIÓN** — alcance, inventario y ticket gestor; **implementación pendiente**  
**Referencias:** [`../SGH-2.6-documentacion-ticket.md`](../SGH-2.6-documentacion-ticket.md) · [`../SGH-2.6-matriz-mandante-areas-contratista.md`](../SGH-2.6-matriz-mandante-areas-contratista.md) · [`../SGH-2.6-plan-actividad.md`](../SGH-2.6-plan-actividad.md) · [`../datos/matriz-mandante-areas-inventario.md`](../datos/matriz-mandante-areas-inventario.md)

---

## Texto estándar para registro de actividad (copiar al gestor)

**Título:** SGH 2.6 · Matriz de empresas mandante y áreas de empresa contratista

**Estado:** Paquete de documentación publicado en el repositorio (épica, plan, ticket, inventario HOTELDB y handoff agente). **La pantalla matriz MVC+Mid no está implementada en `main`.** La relación `EmpresasMandanteAreasEmpresaContratista` ya se mantiene de forma **unitaria** en SGH 2.1.3 al crear/editar áreas (`/Configuracion/AreasEmpresa`). Tras implementar 2.6, reemplazar este párrafo por el estado de build, tests y QA (mismo criterio que SGH 2.5 Inventario).

**Descripción:**  
Se definió la épica **SGH 2.6** para migrar la pantalla legado de **matriz** entre empresa **mandante** y **áreas de empresa contratista**, sobre `dbo.EmpresasMandanteAreasEmpresaContratista`, siguiendo **MVC + Mid** (`opcion` en POST único, respuesta `{ registros }`, alcance mandante/minera desde `LectorSesion`). Se diferenció el alcance de **SGH 2.1.3** (CRUD de área con checkbox «Disponible para el mandante de sesión») y de los consumidores **Solicitud** y **Reserva**, que ya filtran áreas por esta tabla. Se propuso roadmap 2.6.0–2.6.4 (inventario, SP matriz, Mid/página, menú, QA).

**Objetivo de la documentación:**  
Registrar el alcance funcional a migrar y el control de acceso basado en sesión; describir el uso previsto de la matriz frente al mantenimiento área a área; explicitar requisitos de objetos y procedimientos en HOTELDB; facilitar mantenimiento, pruebas y futuras mejoras por desarrollo, QA y gestión de proyectos.

**Resumen de directrices definidas:**

- **Patrón:** página `/{Modulo}/{Pagina}.cshtml`, POST `Mid/MidMatrizMandanteAreas.cs` (nombre provisional), `AlcanceMid` → `ReglasMatrizMandanteAreas` → SP; sin SQL en C#.
- **Datos:** clave compuesta mandante + área; auditoría en INSERT como en `he_sp_area_empresa_admin_guardar`.
- **Alcance:** mandante y usuario desde sesión; listados acotados por `MineraId` del mandante de sesión.
- **Coexistencia:** 2.1.3 sigue siendo fuente de CRUD de área; 2.6 no duplica CUD de `AreasEmpresa` salvo decisión explícita de producto.
- **Regresión obligatoria:** catálogo Solicitud y validación Reserva tras cambios en asociaciones.
- **Despliegue:** scripts modulares + entrada en deploy agregado cuando existan (patrón `010_deploy` / `011_deploy`).

**Resultado / impacto esperado:**  
Fuente de verdad para abrir ticket 2.6, estimar sub-entregas y evitar confundir la matriz con el CRUD de áreas ya entregado en 2.1.3. Próximo hito: cerrar **2.6.0** (menú legado en HOTELDB) e implementar **2.6.1–2.6.2** con evidencia `dotnet test` y QA manual.

---

## Descripción

Elaboración del paquete documental de la épica **SGH 2.6** en NewRest_PORT: objetivo de negocio, estado actual (asociación parcial en 2.1.3), inventario de tabla y SP, plan por fases, texto copiable al gestor (formato alineado a **SGH 2.5 — Inventario y catálogos**) y prompt de handoff para el agente implementador.

## Objetivo de la documentación

Onboarding, QA y cierre formal en gestión: qué significa «matriz migrada», qué ya hace 2.1.3, y qué pruebas ejecutar cuando exista la pantalla.

## Resumen de directrices / contenidos definidos

- Épica y criterios de aceptación: `Docs/SGH-2.6-matriz-mandante-areas-contratista.md`
- Plan vivo y QA: `Docs/SGH-2.6-plan-actividad.md`
- Ticket gestor: `Docs/SGH-2.6-documentacion-ticket.md`
- Inventario datos/SP: `Docs/datos/matriz-mandante-areas-inventario.md`
- Handoff: `Docs/actividades/SGH-2.6-handoff-prompt-agente.md`

## Resultado / impacto esperado

Reduce ambigüedad entre **Áreas de empresa (2.1.3)** y **matriz (2.6)**; habilita copiar el bloque «Texto estándar» al registro de actividad del gestor hoy, y actualizarlo con estado «implementado» al terminar el desarrollo.