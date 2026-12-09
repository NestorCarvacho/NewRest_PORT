# Handoff — SGH 2.6 Matriz mandante ↔ áreas contratista

Copia el bloque **«Prompt para el agente»** al iniciar un Cloud Agent. Actualizado: 2026-12-09.

---

## Prompt para el agente

Eres un agente en **NestorCarvacho/NewRest_PORT**. Implementa la épica **SGH 2.6 · Matriz mandante y áreas de empresa contratista** siguiendo **MVC + Mid** (`Docs/prompt-proyecto/flujo-mvc-mid.md`, `.cursor/rules/flujo-mvc-mid.mdc`).

### Contexto

- Tabla: `dbo.EmpresasMandanteAreasEmpresaContratista` (clave `EmpresaMandanteId`, `AreaEmpresaContratistaId`).
- As-is: `Docs/as-is/as-is/DOC_MODULO_EMPRESAS_AREAS_MANDANTES.md`
- Inventario: `Docs/datos/matriz-mandante-areas-inventario.md`
- **Ya existe** asociación al guardar área en **SGH 2.1.3** (`MidAreasEmpresa`, `he_sp_area_empresa_admin_guardar`). No romper 2.1.3.
- Reserva/Solicitud dependen de filas en la tabla de relación.

### Objetivo de tu turno

1. Completar **2.6.0**: localizar menú legado en HOTELDB (o documentar si no hay pantalla separada).
2. Implementar **2.6.1–2.6.2**: SP matriz, `ReglasMatrizMandanteAreas`, `MidMatrizMandanteAreas`, controlador, Razor, JS escritorio (avisos globales).
3. **2.6.3** menú + `MapeoEnlacesMenu`.
4. Tests + actualizar `Docs/SGH-2.6-plan-actividad.md` y registro `Docs/actividades/SGH-2.6-matriz-mandante-areas-contratista.md` con estado implementado (estilo SGH 2.5).

### Convenciones

- Autorización: `AdministrarUsuarios` como otras pantallas Configuración.
- Mid: `AlcanceMid` → reglas Domain → consulta/comando → SP.
- Rama: `cursor/sgh-2-6-matriz-mandante-areas-08e7` (o similar con sufijo `-08e7`).
- `dotnet test` en verde; QA manual matriz + Solicitud + Reserva.

### Archivos plantilla

```
SGH.Application/Mid/MidAreasEmpresa.cs
SGH.Web/wwwroot/js/modulos/areas-empresa-admin.js
SGH.Infrastructure/Empresa/Persistence/003_sp_area_empresa_admin.sql
Docs/SGH-2.6-plan-actividad.md
```

### No hacer

- No declarar épica cerrada sin QA de regresión en Solicitud/Reserva.
- No poner SQL literal en C#.
- No usar mandante del JSON como fuente de alcance sin validar sesión.