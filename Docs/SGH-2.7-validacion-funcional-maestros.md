# SGH 2.7 · Validación funcional de maestros con usuarios clave

## Estado

| Campo | Valor |
|-------|--------|
| **Estado global** | **PENDIENTE** — actividad de UAT / negocio (no desarrollo) |
| **Tipo** | Aceptación funcional transversal sobre maestros migrados |
| **Depende de** | Despliegue HOTELDB (`010` + `011`), build UAT, QA interno **2.1.5** / bloques QA **2.2** |
| **No confundir con** | **SGH 2.2.7** (deploy multi-ambiente estructura física) |

## Objetivo

Validar con **usuarios clave** que los mantenimientos migrados a NewRest (**SGH 2.1**, **SGH 2.2**) cumplen con lo que hace el **sistema actual** (legado / HostEast): mismos datos, reglas de negocio, mensajes y efecto en módulos que consumen esos maestros (p. ej. combos en **Solicitud**).

## Resultado esperado

- Acta de validación: por pantalla **Aprobado** / **Aprobado con observaciones** / **Rechazado**.
- Incidencias P1/P2 enlazadas en el gestor; re-UAT de correcciones críticas.
- Registro en [`Docs/actividades/SGH-2.7-validacion-maestros-usuarios-clave.md`](actividades/SGH-2.7-validacion-maestros-usuarios-clave.md).

## Alcance (primera ronda UAT)

| Origen | Pantalla NewRest | Mid |
|--------|------------------|-----|
| 2.1 | `/Configuracion/Listas` | `MidListas` — **IdTabla** acordados (mínimo lote **2.1.1a**: 1, 5–8, 17) |
| 2.1 | `/Empresas/Datos` | `MidEmpresas` |
| 2.1 | `/Configuracion/AreasEmpresa` | `MidAreasEmpresa` |
| 2.1 | `/Configuracion/UnidadesNegocio` | `MidUnidadesNegocio` |
| 2.1 | `/Configuracion/Divisiones` | `MidDivisiones` |
| 2.1 | `/Configuracion/Departamentos` | `MidDepartamentos` |
| 2.2 | `/Configuracion/Campamentos` | `MidCampamentos` |
| 2.2 | `/Configuracion/Pabellones` | `MidPabellones` |
| 2.2 | `/Configuracion/TiposModulo` | `MidTiposModulo` |
| 2.2 | `/Configuracion/StandardsHabitacion` | `MidStandardsHabitacion` |
| 2.2 | `/Configuracion/Modulos` | `MidModulos` |

**Fuera de alcance 2.7:** **2.2.5** Habitaciones (config); CRUD **SGH 2.3** (usuarios/perfiles); UAT completa de Solicitud/Reserva/Censo (solo **regresión** de dependencias de maestros).

## Sub-fases

| ID | Nombre | Entregable |
|----|--------|------------|
| **2.7.0** | Gate UAT | Checklist ambiente + perfiles + QA interno previo |
| **2.7.1** | Paquete de prueba | Guías por pantalla; datos semilla; alcance Listas firmado |
| **2.7.2** | Sesiones usuarios clave | Evidencia; registro hallazgos |
| **2.7.3** | Regresión cruzada | Combos organizacionales en Solicitud tras cambios UN/Div/Depto |
| **2.7.4** | Cierre | Acta; actualización plan vivo |

Plan de ejecución: [`SGH-2.7-plan-actividad.md`](SGH-2.7-plan-actividad.md).

**Gate técnico (repo):** `tools/sgh-2.7-gate.sh` · SQL [`datos/sgh-2.7-gate-hoteldB.sql`](datos/sgh-2.7-gate-hoteldB.sql) · paquete facilitador [`actividades/SGH-2.7-paquete-prueba-facilitador.md`](actividades/SGH-2.7-paquete-prueba-facilitador.md).

## Criterios de aceptación

- [ ] Gate **2.7.0** completado (scripts `010` / `011`, `MenusPerfil`, build UAT, `dotnet test` verde en esa build).
- [ ] Cada pantalla en alcance validada por al menos un usuario clave (no solo QA técnico).
- [ ] Sin incidencias **P1** abiertas al cierre.
- [ ] Regresión Solicitud (combos UN → División → Departamento) aprobada.
- [ ] Acta y matriz resultados archivadas (gestor + registro en `Docs/actividades/`).

**Paridad legado:** no exige UI idéntica; exige equivalencia funcional según [`Docs/as-is/as-is/`](as-is/README-modulos-legacy.md) y mensajes de negocio.

## Texto corto para el gestor

```
SGH 2.7 — Validación funcional de maestros con usuarios clave

Coordinar UAT en ambiente HOTELDB actualizado sobre Configuración
(SGH 2.1: Listas, Empresas, organización; SGH 2.2: estructura física).
Sesiones con administración y operaciones; matriz de paridad con sistema
actual; regresión combos en Solicitud; acta de aprobación e incidencias.

Doc: Docs/SGH-2.7-validacion-funcional-maestros.md
Detalle: Docs/actividades/SGH-2.7-validacion-maestros-usuarios-clave.md
```

## Referencias

- Maestros base: [`SGH-2.1-maestros-base.md`](SGH-2.1-maestros-base.md), [`SGH-2.1-plan-actividad.md`](SGH-2.1-plan-actividad.md)
- Estructura física: [`SGH-2.2-plan-actividad.md`](SGH-2.2-plan-actividad.md), [`actividades/SGH-2.2-estructura-fisica-registro.md`](actividades/SGH-2.2-estructura-fisica-registro.md)
- Inventario Listas: [`datos/maestros-listas-inventario.md`](datos/maestros-listas-inventario.md)
- Menú / RBAC: [`SGH-1.5-documentacion-ticket.md`](SGH-1.5-documentacion-ticket.md)
- Despliegue SQL: `SGH.Infrastructure/Persistence/010_deploy_sgh_2_1_maestros_organizacion.sql`, `011_deploy_sgh_2_2_estructura_fisica.sql`