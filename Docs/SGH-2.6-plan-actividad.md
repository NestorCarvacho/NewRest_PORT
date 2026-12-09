# Plan de ejecución — SGH 2.6 (vivo)

Handoff agente: [`Docs/actividades/SGH-2.6-handoff-prompt-agente.md`](actividades/SGH-2.6-handoff-prompt-agente.md)

## Objetivo

Pantalla **matriz** mandante ↔ áreas contratista (`EmpresasMandanteAreasEmpresaContratista`), MVC + Mid, escritorio NewRest.

## Hecho (en `main`, fuera de 2.6 pero prerequisito)

| ID | Entregable |
|----|------------|
| **2.1.2** | `MidEmpresas`, `/Empresas/Datos`, `he_sp_empresa_admin_*` |
| **2.1.3** | `MidAreasEmpresa`, `/Configuracion/AreasEmpresa`, `he_sp_area_empresa_admin_*` (INSERT/DELETE relación mandante por área) |
| — | Consumo relación en `he_sp_reserva_*`, `he_sp_solicitud_*` |

## Pendiente (épica 2.6)

| ID | Acción |
|----|--------|
| **2.6.0** | Cerrar inventario: menú legado (`dbo.Menus.Link`), capturas as-is, decisión UX matriz vs solo 2.1.3 |
| **2.6.1** | Diseñar SP: `listar` matriz (áreas × asociado), `guardar` lote (diff checkboxes) o `asociar`/`desasociar` por id; documentar `@Ret` y mensajes |
| **2.6.2** | `ReglasMatrizMandanteAreas` (Domain), consulta/comando, `MidMatrizMandanteAreas`, página + JS escritorio (patrón `maestros-paquete` o listado dedicado) |
| **2.6.3** | SQL menú + entrada en `MapeoEnlacesMenu` + `MenuClaves` |
| **2.6.4** | `dotnet test`, QA manual matriz + regresión Solicitud catálogo áreas + Reserva validación área |

## Decisiones abiertas (producto / as-is)

1. ¿La matriz edita **solo** el mandante de sesión o permite elegir mandante dentro de la minera? (Sesión hoy fija `EmpresaMandanteId`.)
2. ¿Guardado **por fila** (como hoy en área) o **un POST** `guardar` con lista de ids marcados?
3. ¿Desasociar debe impedirse si hay reservas/solicitudes activas usando el área? (Verificar as-is / SP antes de inventar regla.)

## Patrón UI (heredado SGH 2.1 / 2.2)

- Autorización: política `AdministrarUsuarios` en GET y POST.
- Avisos: componente global abajo a la derecha (`mostrarAviso`), igual que maestros e inventario 2.5.
- Filtros: empresa contratista, nombre área, «solo asociadas» / «solo sin asociar».
- Listado: DataTables; columna acción o checkbox masivo según diseño 2.6.2.

## QA mínimo (cuando exista código)

```bash
dotnet build SGH.sln
dotnet test SGH.sln -c Release
```

Manual (perfil con menú Configuración):

1. Abrir matriz; listar áreas de la minera con estado asociado al mandante de sesión.
2. Asociar y desasociar un área de prueba; verificar columna/listado y mensaje éxito.
3. En **Solicitud**, abrir catálogo de grupos/áreas y confirmar que el área asociada aparece.
4. En **Reserva**, intentar área no asociada y confirmar mensaje de negocio legado.
5. Revertir datos de prueba.

## Registro para gestor

Al cerrar implementación, actualizar estado en [`Docs/actividades/SGH-2.6-matriz-mandante-areas-contratista.md`](actividades/SGH-2.6-matriz-mandante-areas-contratista.md) y [`Docs/SGH-2.6-documentacion-ticket.md`](SGH-2.6-documentacion-ticket.md) con el bloque «Texto estándar» (mismo esquema que SGH 2.5 Inventario).