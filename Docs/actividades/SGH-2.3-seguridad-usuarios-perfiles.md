# Registro de actividad — SGH 2.3 Seguridad (Usuarios, Perfiles, Menús y Políticas)

**Épica / ticket:** SGH 2.3 · Seguridad: Usuarios, Perfiles, Menús y Políticas  
**Fecha documentación:** 2026-12-02  
**Repositorio auditado:** `main` @ `b92647a`  
**Estado documentación de gestión:** **Completada**  
**Estado implementación épica en código:** **No verificada** en `main` (ver auditoría)

**Referencias:** `Docs/SGH-2.3-documentacion-ticket.md`, `Docs/SGH-2.3-seguridad-usuarios-perfiles.md`, `Docs/datos/diccionario-hoteldb-perfiles-menus.md`, `Docs/prompt-proyecto/autorizacion-rbac.md`

---

## Descripción

Se elaboró el **paquete formal de cierre documental** para la épica SGH 2.3: objetivo (migrar administración de Usuarios ~113k con paginación/filtros en servidor, más Perfiles, PerfilesUsuario, Menús y Políticas), criterios de aceptación MVC+Mid, desglose en sub-entregas 2.3.0–2.3.5, textos copiables al gestor de incidencias y **auditoría objetiva** del árbol de código en `main`. La actividad de **documentación** queda lista para registro en gestión; la **funcionalidad** de la épica requiere evidencia adicional (merge de páginas, Mid, SP y tests) no encontrada en la auditoría del 2026-12-02.

## Objetivo de la documentación

Dar al equipo y a PM una única referencia para: qué significa “2.3 cerrada”, qué ya aportó SGH 1.5, cómo probar cuando exista código, y evitar cerrar el ticket solo con documentación si la matriz de entregables 1–7 sigue en “No”.

## Resumen de directrices definidas

- **Patrón:** vista vacía + JS + POST Mid + `Reglas*` + repositorio/SP (`flujo-mvc-mid.md`).
- **Usuarios:** paginación y filtros en servidor; sin volcar ~113k filas al navegador.
- **Menús:** coherencia con `he_sp_menu_obtener_por_perfil` y scripts `Menus`/`MenusPerfil`.
- **Seguridad HTTP:** `AdministrarUsuarios` + acceso por menú (`MenuAccesoRequirement`).
- **Prerrequisitos en `main`:** login `he_sp_usuario_*`, menú 1.5, mapeo `/Cuenta/Usuarios` — **no equivalen** al cierre 2.3.
- **Gestión:** usar bloque “épica sin código” o “épica con código” del ticket según matriz § Matriz de cierre.

## Resultado / impacto esperado

Registro estándar en `Docs/actividades/` indexado en README; ticket listo para copiar. El gestor puede marcar **documentación 2.3 lista** hoy; **épica implementada** solo cuando la matriz 1–7 del ticket pase a verde con PR en `main`.

---

## Inventario de entregables (esta actividad)

| Tipo | Entregable |
|------|------------|
| Docs | `Docs/SGH-2.3-seguridad-usuarios-perfiles.md` |
| Docs | `Docs/SGH-2.3-documentacion-ticket.md` |
| Docs | Este registro |

## Verificación

```bash
dotnet test SGH.sln -c Release
```

187 tests passed (Release), 2026-12-02 — línea base sin tests del módulo 2.3.

---

## Anexo — Auditoría rápida (comandos)

```bash
# Mid de seguridad / usuarios admin (vacío en main al 2026-12-02)
git ls-files '**/Mid*Seguridad*' '**/Pages/Cuenta/Usuarios*' '**/Mid*Usuario*'

# Política y convención de página (sí existen)
rg 'AdministrarUsuarios' SGH.Web/Program.cs
rg 'Cuenta/Usuarios' Docs/prompt-proyecto/autorizacion-rbac.md
```