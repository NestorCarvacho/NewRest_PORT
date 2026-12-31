# Plan de implementación: Operaciones → Aseo QR (Registrar aseo)

**Rama:** `cursor/plan-aseo-qr-registrar-d2c9`  
**Base:** `main` (2026-12-31)  
**Alcance del documento:** plan técnico y funcional; el módulo **no está implementado** en NewRest_PORT a la fecha de este plan.

---

## 1. Objetivo

Habilitar en el escritorio SGH, bajo el grupo de menú **Operaciones**, el flujo **Aseo QR** para que personal de operaciones (perfiles A/B) pueda **registrar el aseo de una habitación** leyendo el mismo código QR usado en censos e inventarios, con soporte **offline** acorde a otros flujos móviles del sistema.

Resultado esperado para el usuario final:

1. Abrir **Operaciones → Aseo QR** (o ítem equivalente definido en menú de BD).
2. Escanear QR de habitación o seleccionar habitación manualmente (fallback).
3. Ver contexto de la habitación y el formulario/checklist de aseo según reglas legado.
4. Confirmar y guardar el registro (usuario y campamento desde sesión).
5. Consultar registros propios del día/período y reintentar pendientes si hubo fallo de red.

---

## 2. Estado actual en NewRest_PORT

| Área | Estado |
|------|--------|
| Código C# / JS / SQL de aseo | **Ausente** (solo menciones en README e i18n) |
| `MapeoEnlacesMenu` | No mapea rutas de aseo; ítems aparecen como **No disponible** |
| `MenuClaves` | Sin clave `aseoQr` |
| Políticas en `Program.cs` | Sin `GestionarAseo` (o equivalente) |
| Referencia de menú en tests | `Asignación Servicio` → `/app/gestion/asignacionaseo` (Gestión, no Operaciones) |
| Referencia paralela implementada | **Censo QR** (`miscensos`) e **Inventario QR** (`inventarioqr` / `misinventarios`) |

**Conclusión:** la implementación debe ser un módulo nuevo, reutilizando patrones de Censo QR e Inventario, no un parche menor.

---

## 3. Referencias arquitectónicas en el repo (plantillas)

### 3.1 Censo QR (flujo operativo sin página Razor dedicada)

- **Menú:** `/app/gestion/miscensos` → `MenuClaves.CensoQr`, `rutaPagina: null`, política `GestionarCensos`.
- **Mid:** `SGH.Application/Mid/MidCenso.cs` — opciones `obtenerhabitacionqr`, `guardarqr`, `miscensos`.
- **UI:** wizard en panel lateral (`censo-qr-flujo.js`, `censo-qr-escaner.js`, `mis-censos-qr-vista.js`).
- **Offline:** `colaCensoQr.js` + integración en `colaOffline.js`.
- **QR habitación:** JSON `{ "h": <habitacionId> }` (`GeneradorCodigoQr.CrearPngCensoHabitacion`).
- **SQL:** `he_sp_censo_obtener_habitacion_qr`, `he_sp_censo_guardar` (005_sp_censo_qr.sql).

### 3.2 Inventario QR (registro por habitación + cola local)

- **Mid:** `MidInventarios.cs` — `habitacionqr`, `miscinventarios`, `guardar`.
- **UI:** `inventario.js` — escáner reutilizado, `localStorage` para pendientes.
- **SQL:** `he_sp_inventario_habitacion_qr` y familia `he_sp_inventario_*`.

### 3.3 Convenciones obligatorias del proyecto

- Alcance **mandante + campamento** desde sesión (`AlcanceMid`, `DatosSesion`); no confiar en IDs del cliente.
- Lecturas en scripts nuevos/portados: `WITH (NOLOCK)` en `SELECT` / `EXISTS` sobre tablas base (HOTELDB).
- API: POST único por módulo con `opcion` en JSON; respuesta `registros`.
- Capas: Domain (reglas) → Application (casos de uso + Mid) → Infrastructure (Dapper/SP) → Web (JS + controlador Mid).

---

## 4. Fase 0 — Descubrimiento en HOTELDB y legado (bloqueante)

Antes de codificar contratos, validar en la base **HOTELDB** de QA/producción (y código legado si está disponible):

### 4.1 Menú y permisos

```sql
-- Ejemplo orientativo: ajustar nombres de tablas según esquema real
SELECT m.Id, m.Nombre, m.Link, m.PadreId, m.Orden, m.Ubicacion
FROM dbo.Menus m WITH (NOLOCK)
WHERE m.Link LIKE N'%aseo%' OR m.Nombre LIKE N'%aseo%'
ORDER BY m.PadreId, m.Orden;
```

Documentar:

- Texto exacto del ítem bajo **Operaciones** (¿“Aseo QR”, “Registrar aseo”, otro?).
- `Link` SPA esperado (p. ej. `/app/gestion/registroaseo`, `/app/operaciones/aseoqr`).
- Perfiles con acceso (típicamente Operaciones A/B = ids 4 y 5 en dominio actual).

### 4.2 Tablas y procedimientos legado

Inventariar objetos relacionados (nombres orientativos):

- Tablas: `RegistroAseo`, `AseoHabitacion`, `ActividadAseo`, `GrupoAseo`, `ChecklistAseo`, etc.
- SP históricos: prefijos `ASE_`, `ASEO_`, `he_sp_aseo_*`, o procedimientos sin prefijo `he_` que deban envolverse.

Para cada SP candidato registrar: parámetros, validaciones, mensajes de error, si exige **asignación previa** (`asignacionaseo`).

### 4.3 Reglas de negocio a confirmar con negocio/QA

Checklist de preguntas (marcar Sí/No tras discovery):

- [ ] ¿El mismo QR de habitación que censo/inventario?
- [ ] ¿Un registro por habitación por turno/día o múltiples?
- [ ] ¿Checklist obligatorio por estándar de habitación o por grupo de servicio?
- [ ] ¿Solo habitaciones asignadas al usuario en “Asignación servicio”?
- [ ] ¿Estados posteriores al guardar (supervisión, validación estándar)?
- [ ] ¿Foto/comentario obligatorio en algún caso?
- [ ] ¿Bloqueo si la habitación está inactiva (`IsActive`)?

**Entregable Fase 0:** documento `as-is` corto (puede ser anexo en este mismo archivo o `Docs/as-is/aseo-qr.md`) con diagrama de datos, lista de SP a reutilizar vs crear, y capturas del legado si existen.

---

## 5. Diseño funcional propuesto (alineado a patrones SGH)

### 5.1 Actores y permisos

- **Usuario:** perfiles operaciones (sesión larga ya configurada en `Sesion:MinutosOperaciones`).
- **Política nueva sugerida:** `GestionarAseo` (o reutilizar política existente en BD de perfiles si el legado ya la define).
- **Menú:** nueva clave `MenuClaves.AseoQr = "aseoQr"`.

### 5.2 Flujo UX (wizard, espejo de Censo QR)

| Paso | Contenido |
|------|-----------|
| 1. Escanear | Cámara (`iniciarEscaner` / `detenerEscaner` compartidos); entrada manual con catálogo pabellón → piso → habitación si aplica. |
| 2. Detalle | Datos habitación + checklist/actividades + campos obligatorios (turno, observación, etc. según legado). |
| 3. Confirmar | Resumen; botón registrar. |
| Post-guardado | Aviso éxito; volver a listado “Mis registros de aseo”. |

Pantalla contenedora sugerida (patrón `misCensos`):

- Listado del usuario por fecha (hoy por defecto).
- Botón **Nuevo aseo QR**.
- Contador de pendientes offline.

### 5.3 Opciones Mid (borrador de contrato)

Ruta sugerida: `/Aseo/Mid/MidAseo.cs` (o `/Operaciones/Mid/MidAseo.cs` — elegir uno y mantener consistencia con carpetas Web).

| `opcion` | Descripción | SP / acción |
|----------|-------------|-------------|
| `miscensos` → **`misaseos`** | Listar registros del usuario en fecha | `he_sp_aseo_listar_por_usuario` (nuevo o wrapper) |
| `obtenerhabitacionqr` | Detalle habitación + checklist | `he_sp_aseo_obtener_habitacion_qr` |
| `catalogo` | Pabellón/piso/habitación manual | reutilizar trozos de censo o SP dedicado |
| `guardarqr` | Persistir registro | wrapper a legado o `he_sp_aseo_guardar` |
| `validar` (opcional) | Pre-check asignación | si legado lo exige antes de mostrar checklist |

Payload `guardarqr` (orientativo, ajustar tras Fase 0):

```json
{
  "opcion": "guardarqr",
  "habitacionId": 123,
  "fecha": "2026-12-31",
  "turno": "D",
  "actividades": [{ "id": 1, "realizada": true }],
  "comentario": "..."
}
```

### 5.4 Offline

- Nueva cola `colaAseoQr.js` (clave localStorage versionada, p. ej. `sgh.aseo.qr.pendientes.v1`).
- Integrar en `colaOffline.js` para reintento al recuperar conectividad.
- Idempotencia: definir con negocio si un reintento puede duplicar registro; si sí, el SP debe rechazar duplicados por (habitacion, fecha, turno, usuario).

---

## 6. Diseño por capas (estructura de carpetas)

```
SGH.Domain/Aseo/
  Entities/          RegistroAseo, HabitacionAseoQr, ActividadChecklist, ...
  ReglasAseo.cs      Validaciones puras (fechas, checklist completo, turno)
  Interfaces/        IAseoConsulta, IAseoComando

SGH.Application/Aseo/
  DTOs/
  Interfaces/        IBuscarMisAseos, IGuardarAseoQr, IObtenerHabitacionAseoQr
  UseCases/          Implementaciones de casos de uso
  Mid/MidAseo.cs     Orquestación + LecturaPeticion

SGH.Infrastructure/Aseo/
  Queries/AseoConsulta.cs
  Commands/AseoComando.cs
  Persistence/001_sp_aseo.sql   (y siguientes si el módulo crece)
  AseoServiceCollectionExtensions.cs

SGH.Web/
  Controllers/AseoController.cs   (POST Mid)
  Pages/Aseo/...                  (solo si se requiere página estática; preferir panel como Censo QR)
  wwwroot/js/modulos/aseo-qr-*.js
  wwwroot/js/modulos/paquetes/aseo-paquete.js
  wwwroot/css/aseo.css              (si hace falta; reutilizar clases censo-qr donde sea posible)

SGH.Tests/Aseo/
  ReglasAseoTests.cs
  MidAseoTests.cs                   (mocks de consulta/comando)
```

---

## 7. Persistencia SQL (plan)

### 7.1 Enfoque

1. **Preferir wrappers** `he_sp_*` que llamen procedimientos legado probados en QA.
2. Si el legado no tiene SP transaccional adecuado, implementar `he_sp_aseo_*` nuevo con las mismas reglas documentadas en Fase 0.
3. Todas las lecturas de tablas en el script con `WITH (NOLOCK)`.
4. Validar `@CampamentoId` / `@EmpresaMandanteId` contra habitación antes de insertar.

### 7.2 Scripts mínimos sugeridos (nombres a confirmar)

| Script | Contenido |
|--------|-----------|
| `001_sp_aseo_qr.sql` | `he_sp_aseo_obtener_habitacion_qr`, `he_sp_aseo_listar_por_usuario`, `he_sp_aseo_guardar` |
| `LEEME-ASEO-SQL.md` | Orden de despliegue en HOTELDB |

Añadir entrada en `SGH.Infrastructure/Scripts/LEEME-DESPLEGAR.md` cuando existan los scripts.

---

## 8. Integración menú, navegación y escritorio

1. **`MenuClaves`:** agregar `AseoQr`.
2. **`MapeoEnlacesMenu`:** mapear el `Link` real de BD (descubierto en Fase 0), por ejemplo:
   - `("/app/gestion/registroaseo", new(MenuClaves.AseoQr, null, "GestionarAseo", false))`
   - o ruta bajo `/app/operaciones/...` según menú.
3. **`Program.cs`:** política `GestionarAseo` + `MenuAccesoRequirement(MenuClaves.AseoQr)` en controlador/páginas si aplican.
4. **`registro-paquetes.js`:** pantalla lazy `misAseos` / `aseoQr`, paquete `aseo`, propiedades `aseoQrFlujo`, `abrirFlujoAseoQr`.
5. **`escritorio.js` / `menu-modulos.js`:** atajo opcional desde menú Operaciones (como `abrirCensoQr`).
6. **Tests:** `MapeoEnlacesMenuTests`, `ConstruirMenuEscritorioTests` con fila de menú de ejemplo.
7. **i18n:** entradas en `idioma.js` para títulos del wizard y mensajes.

---

## 9. Plan de trabajo por fases

### Fase 0 — Discovery (1 iteración, sin merge a main)

- SQL + legado + acuerdo de reglas (sección 4).
- Actualizar este plan con links/SP reales.

### Fase 1 — Contrato y dominio

- Entidades y `ReglasAseo.cs`.
- Tests unitarios de reglas (checklist incompleto, habitación inválida, fecha/turno).

### Fase 2 — SQL en HOTELDB QA

- Scripts en `Infrastructure/Aseo/Persistence`.
- Ejecución manual en QA y registro en LEEME.

### Fase 3 — Backend

- Consulta/comando + casos de uso + `MidAseo`.
- Registro DI en `ApplicationServiceCollectionExtensions` e `Infrastructure`.
- `AseoController` + antifalsificación (mismo patrón que `CensoController`).

### Fase 4 — Frontend

- Paquete JS, wizard QR, listado “mis aseos”, cola offline.
- Reutilizar `censo-qr-escaner.js` sin duplicar lógica de cámara.

### Fase 5 — Seguridad y menú

- Política, mapeo menú, lazy load en escritorio.
- Verificar perfil operaciones en ambiente QA.

### Fase 6 — Pruebas automatizadas y QA manual

- `dotnet test` para Mid y reglas.
- Manual en dispositivo móvil/desktop: escanear QR real, modo offline, rechazo de habitación fuera de campamento.
- Evidencia en `/opt/cursor/artifacts/` (video del flujo).

---

## 10. Dependencias y módulos relacionados (fuera de este alcance inicial)

Estos ítems del README **no están portados**; pueden condicionar reglas de aseo:

| Módulo legado | Impacto en Aseo QR |
|---------------|-------------------|
| Asignación servicio (`/app/gestion/asignacionaseo`) | Puede restringir qué habitaciones puede registrar el usuario |
| Grupos y actividades de aseo | Define checklist mostrado en paso 2 |
| Supervisión / validación estándar | Flujos posteriores al registro |
| Config estándar habitación | Ya parcialmente en estructura física |

**Estrategia:** implementar Aseo QR con contrato mínimo (habitación + checklist devuelto por SP legado). Planificar iteraciones 2 para asignación y supervisión.

---

## 11. Riesgos y mitigaciones

| Riesgo | Mitigación |
|--------|------------|
| SP legado inexistente o distinto entre mandantes | Fase 0 en cada HOTELDB; feature flag por campamento si hiciera falta |
| Duplicados al sincronizar cola offline | Validación en SP + mensaje claro en UI |
| Menú con link distinto por perfil | Mapear todos los sufijos conocidos en `MapeoEnlacesMenu` |
| Checklist vacío sin maestros de aseo | Mostrar error accionable; no permitir guardar vacío si legado exige actividades |

---

## 12. Criterios de aceptación (Definition of Done)

- [ ] Ítem de menú **Operaciones → Aseo QR** abre flujo sin “No disponible”.
- [ ] QR válido de habitación del campamento de sesión carga detalle y permite guardar.
- [ ] QR/habitación de otro campamento o inválido: error 400 con mensaje en español.
- [ ] Listado “mis aseos” muestra el registro recién creado.
- [ ] Con red caída, el registro queda en cola y se envía al volver online (si negocio lo permite).
- [ ] Scripts SQL documentados y aplicados en QA.
- [ ] Tests automatizados de reglas y Mid en CI verdes.
- [ ] Sin regresión en Censo QR e Inventario (smoke rápido).

---

## 13. Siguiente paso inmediato recomendado

1. Ejecutar consultas de Fase 0 en HOTELDB QA y pegar en un issue/PR los nombres reales de menú, tablas y SP.
2. Abrir rama de implementación `cursor/aseo-qr-registrar-d2c9` (o continuar en esta) con Fase 1 tras cerrar contrato.

---

## Referencias rápidas en el repositorio

| Tema | Ubicación |
|------|-----------|
| Mid Censo QR | `SGH.Application/Mid/MidCenso.cs` |
| Wizard Censo QR | `SGH.Web/wwwroot/js/modulos/censo-qr-flujo.js` |
| Cola offline censo | `SGH.Web/wwwroot/js/core/colaCensoQr.js` |
| Mid Inventario QR | `SGH.Application/Mid/MidInventarios.cs` |
| Formato QR habitación | `SGH.Infrastructure/Transversal/GeneradorCodigoQr.cs` |
| Mapeo menú | `SGH.Application/Navegacion/MapeoEnlacesMenu.cs` |
| Perfiles operaciones | `SGH.Domain/Cuenta/MatrizPerfiles.cs` |