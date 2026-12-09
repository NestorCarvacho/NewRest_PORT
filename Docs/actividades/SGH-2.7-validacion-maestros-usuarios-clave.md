# Registro de actividad — SGH 2.7 · Validación funcional de maestros con usuarios clave

**Épica / ticket:** SGH 2.7  
**Fecha documento:** 2026-12-09  
**Estado:** **PENDIENTE** (documentación lista; UAT no ejecutada en este registro)  
**Referencias:** [`../SGH-2.7-validacion-funcional-maestros.md`](../SGH-2.7-validacion-funcional-maestros.md) · [`../SGH-2.7-plan-actividad.md`](../SGH-2.7-plan-actividad.md)

---

## Descripción

Actividad de **aceptación funcional (UAT)** sobre mantenimientos migrados a NewRest (patrón MVC + Mid). Los usuarios clave comprueban **paridad con el sistema actual**; QA técnico de sub-épicas (**2.1.5**, QA **2.2**) no sustituye esta validación de negocio.

## Objetivo de la documentación

Dar a coordinación, QA y soporte una **guía reproducible**: pre-requisitos, agenda de sesiones, matriz de casos por pantalla, plantilla de incidencias y acta de cierre.

## Resumen de directrices

- **Ambiente:** UAT con HOTELDB; scripts `010_deploy_sgh_2_1_maestros_organizacion.sql` y `011_deploy_sgh_2_2_estructura_fisica.sql` aplicados.
- **Perfiles:** igual visibilidad Configuración que en legado (`Menus` + `MenusPerfil`; ver SGH 1.5).
- **Listas — primera ronda recomendada:** lote **2.1.1a** (`CatalogosListasLotes`: IdTabla **1, 5, 6, 7, 8, 17**). Ampliar solo tras acta parcial o decisión producto.
- **Evidencia:** capturas o grabación interna; no subir RUT/claves al repo Git.
- **Severidad:** P1 bloquea cierre 2.7; P2/P3 con ticket y fecha.

## Resultado / impacto esperado

Acta que habilita (o condiciona) release de maestros en UAT/producción; trazabilidad para auditoría; desacople explícito entre **2.7** (negocio) y **2.2.7** (deploy homogéneo).

---

## Automatización gate (repo)

| Recurso | Uso |
|---------|-----|
| `tools/sgh-2.7-gate.sh` | `dotnet test` maestros + menú (ejecutar en build UAT) |
| `SGH.Tests/Uat/Sgh27MaestrosGateTests` | Alcance 11 pantallas, mapeo menú, opciones Mid CRUD |
| `Docs/datos/sgh-2.7-gate-hoteldB.sql` | Verificar SP y links menú en HOTELDB |
| `Docs/datos/sgh-2.7-matriz-uat.tsv` | Seguimiento QA interno / usuario clave |
| `Docs/actividades/SGH-2.7-paquete-prueba-facilitador.md` | Guiones S1–S4 |

---

## 2.7.0 — Checklist gate (antes de convocar usuarios)

| # | Ítem | OK | Notas |
|---|------|----|-------|
| 1 | Build UAT publicada (versión: ________) | [ ] | |
| 2 | `010_deploy_sgh_2_1_maestros_organizacion.sql` en HOTELDB UAT | [ ] | |
| 3 | `011_deploy_sgh_2_2_estructura_fisica.sql` en HOTELDB UAT | [ ] | |
| 4 | `MenusPerfil` para perfiles UAT (no solo ejemplo 68) | [ ] | |
| 5 | `dotnet test SGH.sln -c Release` verde en commit desplegado | [ ] | |
| 6 | Inventario SP (`he_sp_inventario_comparar.sql`) sin huecos críticos | [ ] | |
| 7 | QA interno ejecutó matriz § Casos por pantalla | [ ] | |
| 8 | Alcance Listas (`IdTabla`) firmado por producto | [ ] | |
| 9 | Usuarios UAT con mandante/campamento de prueba definidos | [ ] | |
| 10 | Congelación de build durante sesiones (solo hotfix P1) | [ ] | |

**Responsable gate:** _________________ **Fecha:** _________

---

## Participantes sugeridos

| Rol | Responsabilidad en UAT |
|-----|------------------------|
| Facilitador (QA / analista) | Guión, tiempos, registro incidencias |
| Admin configuración | Listas, empresas, organización |
| Operaciones campamento | Estructura física |
| Usuario Solicitudes | Regresión combos UN/Div/Depto |
| Desarrollo | Observador; no debate en vivo |

---

## Agenda de sesiones

| Sesión | Duración | Contenido |
|--------|----------|-----------|
| **S1** | 90 min | Empresas, Áreas, UN, Divisiones, Departamentos + smoke Solicitud |
| **S2** | 60–90 min | `/Configuracion/Listas` — IdTabla del alcance firmado |
| **S3** | 90 min | Campamentos, Pabellones, Tipos módulo, Estándares, Módulos |
| **S4** | 60 min | Re-test P1/P2; firma acta |

---

## Casos transversales (todas las pantallas)

| Código | Caso | Esperado (paridad legado) |
|--------|------|---------------------------|
| T01 | Menú Configuración → solapa | Abre listado; sin error Mid genérico |
| T02 | URL directa sin permiso | Acceso denegado coherente (SGH 1.5) |
| T03 | Listar + filtros | Mismos criterios útiles que legado / as-is |
| T04 | Alta | Validaciones y mensajes según `Docs/as-is/` |
| T05 | Edición | `obtener` + guardar; persistencia visible al relistar |
| T06 | Desactivar / eliminar | Baja lógica si aplica; confirmación por nombre |
| T07 | Alcance sesión | No ver/editar registro de otro mandante/campamento |
| T08 | Inactivos | Filtro «incluir inactivos» muestra bajas |

Marcar en matriz: **OK** / **NO** / **N/A** + id incidencia si NO.

---

## Casos por pantalla (mínimo UAT)

### Listas (`MidListas`) — IdTabla en alcance

| Código | Caso |
|--------|------|
| L01 | Elegir catálogo (cabecera); listar detalle |
| L02 | Editar ítem solo si `IsEditable = 1` en legado |
| L03 | IdTabla **5** y **6**: cambio visible en flujo Reserva (si aplica en UAT) |
| L04 | IdTabla **1**: estados coherentes en Solicitud |
| L05 | Alta/edición rechazada con mensaje legado en catálogo no editable |

**Lote 2.1.1a (referencia código):** `SGH.Domain/Listas/CatalogosListasLotes.cs`.

### Empresas (`MidEmpresas`)

| Código | Caso |
|--------|------|
| E01 | Filtros RUT, nombre, correo |
| E02 | Validación RUT inválido — mensaje as-is |
| E03 | Combo tipo / unidad en formulario |
| E04 | CRUD completo en mandante de sesión |

As-is: `Docs/as-is/as-is/DOC_MODULO_EMPRESAS_AREAS_MANDANTES.md`.

### Áreas empresa (`MidAreasEmpresa`)

| Código | Caso |
|--------|------|
| A01 | Listar por empresa / filtros |
| A02 | Alta área ligada a empresa del mandante |
| A03 | Edición turno / campos obligatorios según as-is |

### Unidades de negocio, Divisiones, Departamentos

| Código | Caso |
|--------|------|
| O01 | Listar con filtros mandante |
| O02 | CRUD en jerarquía UN → División → Departamento |
| O03 | Cascada coherente en formularios |
| O04 | **Regresión Solicitud:** combos muestran lo creado/editado |

As-is: `Docs/as-is/as-is/DOC_MODULO_ESTRUCTURA_ORGANIZACIONAL.md`.

### Estructura física (2.2)

Reutilizar casos de [`SGH-2.2-estructura-fisica-registro.md`](SGH-2.2-estructura-fisica-registro.md) § Pruebas funcionales:

- Campamentos, Pabellones, Tipos módulo, Estándares habitación, Módulos físicos.
- Menú: links legado `/app/config/...` → páginas `/Configuracion/...` (`MapeoEnlacesMenu`).

### Regresión cruzada (2.7.3)

| Código | Caso |
|--------|------|
| R01 | Tras crear UN/Div/Depto en NewRest, abrir Solicitud y verificar combos |
| R02 | `MidHabitaciones` operativo — sin regresión por cambios en campamento/pabellón (smoke) |

---

## Matriz de resultados (copiar a hoja de cálculo)

| Pantalla | T01–T08 | Casos específicos | Usuario clave | Fecha | Resultado | Incidencias |
|----------|---------|-------------------|---------------|-------|-----------|-------------|
| Listas | | L01–L05 | | | | |
| Empresas | | E01–E04 | | | | |
| Áreas empresa | | A01–A03 | | | | |
| UN | | O01–O03 | | | | |
| Divisiones | | O01–O03 | | | | |
| Departamentos | | O01–O04 | | | | |
| Campamentos | | ver 2.2 | | | | |
| Pabellones | | ver 2.2 | | | | |
| Tipos módulo | | ver 2.2 | | | | |
| Estándares habitación | | ver 2.2 | | | | |
| Módulos | | ver 2.2 | | | | |
| Regresión Solicitud | | R01–R02 | | | | |

**Resultado global 2.7:** [ ] Aprobado · [ ] Aprobado con observaciones · [ ] Rechazado

---

## Plantilla incidencia

```text
ID: UAT-2.7-___
Severidad: P1 | P2 | P3
Pantalla:
Paso / caso:
Esperado (legado / as-is):
Actual (NewRest):
Perfil / usuario:
Mandante / campamento:
Evidencia: (adjunto gestor)
Ticket dev:
```

---

## Acta de cierre (2.7.4)

| Campo | Valor |
|-------|--------|
| Fecha cierre | |
| Build / commit | |
| Ambiente | |
| Alcance Listas (IdTabla) | |
| Participantes | |
| P1 abiertas al cierre | |
| Decisión | Aprobado / Con observaciones / Rechazado |
| Próxima ronda (si aplica) | |

**Firmas / registro gestor:** _________________________________________________

---

## Texto estándar para registro en gestor (copiar)

**Título:** SGH 2.7 · Validación funcional de maestros con usuarios clave

**Descripción:** Coordinación de UAT en ambiente HOTELDB sobre mantenimientos migrados (Configuración SGH 2.1 y estructura física SGH 2.2). Sesiones con usuarios clave, matriz de paridad con sistema actual, regresión de combos en Solicitud y acta de aprobación con incidencias priorizadas. Depende del gate 2.7.0 y del alcance acordado de catálogos Listas.

**Objetivo de la documentación:** Evidencia formal de aceptación de negocio antes de promover maestros a producción.

**Resultado:** Acta firmada; matriz de resultados; tickets P1/P2 derivados a desarrollo.