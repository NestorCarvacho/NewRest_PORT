# Handoff — SGH 2.1 Maestros base (continuar en otro agente)

Copia el bloque **«Prompt para el agente»** al iniciar un Cloud Agent o chat nuevo. Actualizado: 2026-12-03, rama de trabajo `cursor/sgh-2-1-empresas-divisiones-31bb` (alineada con los commits de UI Listas/Empresas/RUT).

---

## Prompt para el agente

Eres un agente en el repositorio **NestorCarvacho/NewRest_PORT**. Tu objetivo es **continuar la épica SGH 2.1 · Maestros base** hasta cerrar lo que falta del CRUD de Listas, Empresas, AreasEmpresa, Divisiones, UnidadesNegocio y Departamentos, siguiendo **MVC + Mid** (canon en `Docs/prompt-proyecto/flujo-mvc-mid.md` y regla `.cursor/rules/flujo-mvc-mid.mdc`).

### Contexto de negocio

- Migrar desde legado HOTELDB: **41 catálogos** `dbo.Listas` (en la práctica ~40 cabeceras `IdTabla`) + **Empresas**, **AreasEmpresa**, **Divisiones**, **UnidadesNegocio**, **Departamentos**.
- La épica global está **PENDIENTE** (`Docs/SGH-2.1-maestros-base.md`, `Docs/SGH-2.1-plan-actividad.md`).
- Alcance sesión: mandante/campamento/minera vía `LectorSesion` / `AlcanceMid`; JSON del cliente **no** define alcance.

### Ya implementado (no rehacer salvo bugs)

| Ticket | Qué hay |
|--------|---------|
| **2.1.1-SP / plantilla** | `MidListas`, `ListasController`, `/Configuracion/Listas`, SP legado `LIS_*` |
| **2.1.1a** | Atajos lote IdTabla 1,5–8,17 (`CatalogosListasLotes`) — ahora sustituidos en UI por catálogo dinámico |
| **2.1.2** | `MidEmpresas`, `/Empresas/Datos`, `he_sp_empresa_admin_*`, `ReglasEmpresa`, `ConsultaEmpresasAdmin` |
| **2.1.4a** | `MidUnidadesNegocio`, `/Configuracion/UnidadesNegocio` |
| **2.1.4b** | `MidDivisiones`, `/Configuracion/Divisiones` |
| **2.1.4c** | `MidDepartamentos`, `/Configuracion/Departamentos` |
| **2.1.3** | `MidAreasEmpresa`, `/Configuracion/AreasEmpresa` |

**UI escritorio (solapas)** en rama actual:

- Paquete `maestros`: `wwwroot/js/modulos/paquetes/maestros-paquete.js`, `empresas-admin.js`, `listas-admin.js`
- Partials: `Pages/Empresas/_Listado.cshtml`, `Pages/Configuracion/_ListadoListasMaestras.cshtml`
- Plantillas en `Pages/Shared/Modulos/_PlantillasEscritorio.cshtml` + `_Layout.cshtml` (no solo Index)
- `registro-paquetes.js`: módulos `empresas`, `listasmaestras`

**Listas — comportamiento acordado:**

- Catálogo lateral (sin panel Filtros): solo catálogos con **algún Detalle `IsEditable = 1`** (`listarCatalogos` con `soloConDetalleEditable`).
- `listar` excluye filas `Tipo = Cabecera` y solo ítems `IsEditable`.
- Catálogos globales `MineraId NULL`: fallback SQL en `ConsultaListasMaestras` si `LIS_ObtenerListasPorMinera` / `LIS_ObtieneListas` devuelve vacío.

**RUT (Empresas + Usuarios formularios):**

- Dominio: `SGH.Domain/Cuenta/RutChileno.cs` (módulo 11, cuerpo 7–9 dígitos).
- Mensajes usuario: «Ingrese el RUT.» / «Ingrese un RUT válido.» (sin mencionar módulo 11).
- UI: `wwwroot/js/core/rut-chileno.js` — error bajo el input (`.campo-rut-validacion`), sin toast.
- Empresas: guardar/listar formateado; usuarios: guardar `SinFormato`, mostrar formateado; login `VerificacionClaveUsuario` prueba `RutChileno.SinFormato` antes del `NormalizadorRut` legado.
- Búsqueda RUT: SP normalizado en `001_sp_empresa_admin.sql` y `001_sp_seguridad_admin.sql` — **hay que ejecutar en HOTELDB** si no está desplegado.
- **Despliegue SGH 2.1 (un solo archivo):** `SGH.Infrastructure/Persistence/010_deploy_sgh_2_1_maestros_organizacion.sql` (SP `he_sp_empresa_admin_*`, `he_sp_area_empresa_admin_*` y menús 006–009). Los `.sql` modulares se conservan como fuente. Ejecutar con **sqlcmd** o SSMS (reconocen `GO` en línea sola); no pegar el archivo entero en un cliente que no soporte lotes.

**Modelo Listas (importante):**

- Por `IdTabla`: fila `Tipo=Cabecera`, `Valor1=0` = nombre del catálogo; detalles = `Tipo=Detalle` (A, S, P, …).
- IdTabla **3** tipos empresa: cabeceras suelen tener `MineraId NULL`.

### Pendiente explícito (hacer en este orden sugerido)

1. **2.1.4c — Departamentos**  
   - SP legado: `DEP_*` (ver `Docs/datos/maestros-listas-inventario.md`, extractos `hoteldb-maestros-sp-parametros.tsv`).
   - Crear: `MidDepartamentos`, repositorio/ consulta/ comando, `DepartamentosController`, página Razor, registro escritorio si aplica, tests mínimos en `SGH.Tests`.
   - Jerarquía: `UnidadNegocio` → `Division` → `Departamento` (`MineraId`).

2. **2.1.3 — AreasEmpresa**  
   - Sin Mid en repo; legado en `Docs/as-is/as-is/DOC_MODULO_EMPRESAS_AREAS_MANDANTES.md`.
   - Inventariar SP reales en HOTELDB (doc dice EF en legado; puede no haber `EMP_*` CRUD claro).
   - Diseñar pantalla y relación mandante / contratista / turno según as-is.

3. **Listas — cerrar expectativa de “41 catálogos”**  
   - Hoy la **UI de mantenimiento** solo muestra catálogos editables (~4 típicos: 2, 4, 13, 23).
   - Decidir con producto: ¿vista **solo consulta** para no editables (lote 211a) o solo backend?
   - Completar lotes **2.1.1b–h** según `maestros-listas-inventario.md`.
   - Verificar `ComandoListasMaestras` vs `LIS_GuardaItemLista` (Valor1 en SP si falta).

4. **Organización — UX escritorio**  
   - UN y Divisiones tienen página propia pero **no** el mismo patrón solapas/DataTables que Empresas/Listas.
   - Opcional: migrar a `maestros-paquete` o `_Listado` homogéneo.

5. **2.1.5 — Cierre**  
   - Menú `MapeoEnlacesMenu` / SQL menú (`006_menu_config_listas_organizacion.sql` y similares).
   - QA escritorio: login, abrir solapas Empresas/Listas/UN/Divisiones, CRUD feliz + RUT inválido inline.
   - Actualizar checklists en `SGH-2.1-maestros-base.md` y `SGH-2.1-plan-actividad.md`.

### Convenciones obligatorias

- Controlador: solo valida `opcion`, llama Mid, responde `{ registros }` HTTP 200.
- Mid: `AlcanceMid` → reglas `Reglas*` en Domain → repositorio/SP.
- Repositorio lista: `new AD_Global()`, `DBOpen(300)`, proc almacenado, `DBClose`, `LIB_ControlResultado`.
- Rutas página: `/{Modulo}/{Pagina}.cshtml`; POST `Mid/Mid{Modulo}.cs`.
- Registrar `AddScoped` en `Program.cs`.
- Rama agente: prefijo `cursor/`, sufijo `-31bb` si creas ramas nuevas; PR con `ManagePullRequest`.
- Tests: `dotnet test` (baselina ~229 tests tras RUT).

### Archivos clave

```
Docs/SGH-2.1-maestros-base.md
Docs/SGH-2.1-plan-actividad.md
Docs/datos/maestros-listas-inventario.md
SGH.Application/Mid/MidEmpresas.cs | MidListas.cs | MidDivisiones.cs | MidUnidadesNegocio.cs
SGH.Infrastructure/Listas/Queries/ConsultaListasMaestras.cs
SGH.Infrastructure/Empresa/Persistence/001_sp_empresa_admin.sql
SGH.Domain/Cuenta/RutChileno.cs
SGH.Web/wwwroot/js/modulos/empresas-admin.js | listas-admin.js
```

### Riesgos conocidos

- **HOTELDB** no está en el agente local: cambios SP requieren script + nota al usuario para ejecutar.
- **Login** y RUT en BD: mezcla filas con/sin formato; búsqueda usa normalización; nuevos usuarios van `SinFormato`.
- **PR**: puede requerir aprobación manual; rama principal de trabajo reciente `cursor/sgh-2-1-empresas-divisiones-31bb` (también existió `cursor/sgh-2-1-empresas-listas-review-31bb`, pueden estar alineadas).

### Criterio de “hecho” para tu turno

No declares la épica SGH 2.1 cerrada hasta que **Áreas**, **Departamentos** y la decisión de **Listas (41 vs editables)** estén implementados o documentados como out-of-scope aprobado. Entrega: código + tests + evidencia QA + actualización de `Docs/SGH-2.1-plan-actividad.md`.

### Primera acción recomendada

1. `git fetch` y revisar `main` vs rama de trabajo.  
2. Leer `MidDivisiones` + `MidUnidadesNegocio` como plantilla para **Departamentos**.  
3. Implementar **2.1.4c**, luego **2.1.3**, luego alinear Listas/resto de épica.

---

## Notas para el humano

- Este archivo es la fuente de handoff; adjuntarlo o pegar la sección «Prompt para el agente» al lanzar el siguiente agente.
- Si el siguiente agente parte de `main`, hacer merge o rebase de `cursor/sgh-2-1-empresas-divisiones-31bb` antes de nuevas features.