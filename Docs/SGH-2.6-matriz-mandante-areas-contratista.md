# SGH 2.6 · Matriz mandante — áreas de empresa contratista

## Estado

| Campo | Valor |
|-------|--------|
| **Estado global** | **PENDIENTE** — pantalla matriz dedicada sin migrar en `main` |
| **Estrategia** | Migración **MVC + Mid** alineada a SGH 2.1 (maestros) y SGH 2.5 (registro de actividad) |
| **Patrón** | `Docs/prompt-proyecto/flujo-mvc-mid.md` · regla `.cursor/rules/flujo-mvc-mid.mdc` |
| **Dependencias previas** | **SGH 2.1.2** Empresas · **SGH 2.1.3** Áreas de empresa (asociación puntual ya en SP) · **SGH 1.5** menú y política `AdministrarUsuarios` |

## Objetivo

Migrar la pantalla legado de **matriz** entre **empresa mandante** y **áreas de empresa contratista** (`dbo.EmpresasMandanteAreasEmpresaContratista`), de modo que un operador pueda revisar y mantener en bloque qué áreas contratistas están habilitadas para el mandante de su sesión (y, si el as-is lo exige, para otros mandantes de la misma minera bajo reglas de dominio).

Esta épica **no** sustituye el CRUD de `AreasEmpresa` (SGH 2.1.3); lo **complementa** con una vista orientada a la relación N:M mandante ↔ área.

## Situación actual en NewRest_PORT

| Pieza | En `main` hoy | Notas |
|-------|----------------|-------|
| Tabla `EmpresasMandanteAreasEmpresaContratista` | Usada en SP | Clave `(EmpresaMandanteId, AreaEmpresaContratistaId)` |
| Asociación al guardar área | **Sí** (2.1.3) | `he_sp_area_empresa_admin_guardar` + checkbox «Disponible para el mandante de sesión» en `/Configuracion/AreasEmpresa` |
| Listado con columna mandante | **Sí** (2.1.3) | `AsociadaMandanteSesion` en listar/obtener |
| Pantalla matriz dedicada | **No** | Sin `Mid` ni Razor propios; menú legado sin mapeo en `MapeoEnlacesMenu` hasta inventariar `Link` en HOTELDB |
| Consumidores downstream | **Sí** | `he_sp_reserva_*`, `he_sp_solicitud_*` filtran áreas por filas en la tabla de relación |

## Por qué épica separada (2.6 vs 2.1.3)

- **UX legado:** la matriz suele mostrar empresas/áreas en grilla o listado masivo con marcar/desmarcar, distinto del formulario área a área.
- **Operación:** configuración inicial de campamento (muchas áreas de una vez) vs mantenimiento diario de catálogo de áreas.
- **Riesgo:** un guardado masivo mal diseñado puede romper combos de Solicitud/Reserva; conviene Mid y SP explícitos con reglas y pruebas de regresión.

## Roadmap propuesto (sub-épicas)

| Fase | ID | Alcance | Entregable mínimo |
|------|-----|---------|-------------------|
| 0 | **2.6.0** | Inventario as-is, menú legado, SP existentes | `Docs/datos/matriz-mandante-areas-inventario.md` |
| 1 | **2.6.1** | SP matriz (`he_sp_mandante_area_matriz_*` o reutilización documentada) | Scripts en `SGH.Infrastructure/Empresa/Persistence/` |
| 2 | **2.6.2** | `MidMatrizMandanteAreas` + controlador + página escritorio | `/Configuracion/MatrizMandanteAreas` (ruta final sujeta a menú BD) |
| 3 | **2.6.3** | Menú + `MapeoEnlacesMenu` + `MenusPerfil` | SQL en `SGH.Infrastructure/Navegacion/Persistence/` |
| 4 | **2.6.4** | QA + regresión Solicitud/Reserva | Registro en `Docs/actividades/SGH-2.6-matriz-mandante-areas-contratista.md` |

## Criterios de aceptación (épica completa)

- [ ] Pantalla matriz operable en escritorio NewRest con autorización `AdministrarUsuarios` y alcance mandante/minera desde sesión (JSON no define mandante).
- [ ] Mutaciones solo sobre áreas de empresas con `MineraId` coherente al mandante de sesión.
- [ ] Conservar RN as-is de `DOC_MODULO_EMPRESAS_AREAS_MANDANTES.md` (clave compuesta, auditoría `UsuarioCreacionId` / `FechaCreacion` en altas).
- [ ] Sin SQL ad hoc en C#; procedimientos documentados y desplegables en HOTELDB.
- [ ] Regresión: combo de área/grupo en **Solicitud** y validaciones en **Reserva** tras cambios en la matriz.
- [ ] Tests de dominio/Mid y `dotnet test` en verde.
- [ ] Registro de actividad y ticket actualizados con estado «implementado» y limitaciones de QA.

## Referencias

- As-is: [`Docs/as-is/as-is/DOC_MODULO_EMPRESAS_AREAS_MANDANTES.md`](as-is/as-is/DOC_MODULO_EMPRESAS_AREAS_MANDANTES.md)
- Inventario técnico: [`Docs/datos/matriz-mandante-areas-inventario.md`](datos/matriz-mandante-areas-inventario.md)
- Áreas CRUD: [`Docs/actividades/SGH-2.1-3-areas-empresa.md`](actividades/SGH-2.1-3-areas-empresa.md)
- Plan vivo: [`Docs/SGH-2.6-plan-actividad.md`](SGH-2.6-plan-actividad.md)
- Ticket gestor: [`Docs/SGH-2.6-documentacion-ticket.md`](SGH-2.6-documentacion-ticket.md)