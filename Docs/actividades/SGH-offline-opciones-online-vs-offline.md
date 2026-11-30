# Mid — qué exige red y qué puede hacerse offline

Referencia para validación de producto. **Offline operativo** = mutaciones encoladas en `sessionStorage` y enviadas con **Sincronizar**. **Requiere red** = el navegador debe poder llamar al Mid; si no hay señal, la acción **no** suma al contador de pendientes (desde el fix de `organizacion` / solo lectura).

---

## Regla técnica actual (`api.enviar`)

| Tipo | Comportamiento sin red |
|------|------------------------|
| **Solo lectura** (listar, catalogo, organizacion, detalle, plantilla, prefijos `listar*`, `obtener*`, etc.) | Error claro: hace falta conexión para consultar. **No encola.** |
| **Mutación** (crear, editar, guardar, movimiento, asignar, importar, …) | **Encola** y sube al sincronizar. |

---

## Solicitud (`MidSolicitudes.cs`)

| Opción | Uso típico | Offline |
|--------|------------|---------|
| `listar` | Grilla | Requiere red |
| `catalogo` | Filtros / combos del listado | Requiere red |
| `organizacion` | Combos Unidad / División / Depto (**Nueva solicitud**) | Requiere red |
| `detalle` | Ver solicitud | Requiere red |
| `pasajeros` | Listado pasajeros | Requiere red |
| `habitaciones` | Disponibles para asignar | Requiere red |
| `plantilla` | Descarga Excel | Requiere red |
| `crear` / `editar` | Guardar solicitud | Encolar |
| `anular` | Anular | Encolar |
| `cupos` | Agregar cupos | Encolar |
| `pasajero` / `eliminar` | Pasajeros | Encolar |
| `asignar` / `desasignar` | Habitación | Encolar |
| `generar` | Generar reservas | Encolar |
| `notificar` | Correo | Encolar (fallará en servidor si correo no disponible) |
| `cargar` | Importar planilla pasajeros | Requiere red (archivo + POST) |

---

## Reserva (`MidReservas.cs`)

| Lectura (red) | Mutación (encolar) |
|---------------|-------------------|
| `listar`, `catalogo`, `plantilla` | `crear`, `editar`, `movimiento`, `movimientosmasivo`, `anular`, `finalizar`, `finalizarmasivo`, `reversar`, `importar` |

---

## Censo (`MidCenso.cs`)

| Lectura (red) | Mutación (encolar) |
|---------------|-------------------|
| `listar`, `listarrango`, `miscensos*`, `catalogo`, `obtenerhabitacionqr` | `guardar`, `guardarqr` |

---

## Habitación (`MidHabitaciones.cs`)

| Lectura (red) | Mutación (encolar) |
|---------------|-------------------|
| `listar`, `catalogo`, `obtener`, `listarbanos`, `listarcamas`, `listartiposcama`, `plantillacamas` | `crear`, `editar`, `inactivar`, baños/camas/tipos `crear*` / `editar*` / `activar*` / `inactivar*`, `cargarcamas` |

---

## Informes censo (`MidInformesCenso.cs`)

Todas las opciones actuales son consulta/descarga → **requieren red** (no encolan).

---

## Pendiente de confirmación contigo

1. ¿Alguna **mutación** de la tabla anterior debería **bloquearse** offline (no encolar), por ejemplo `generar` reservas o `notificar`?
2. ¿Offline debería permitir **ver** solicitudes ya cargadas en pantalla (caché de último `listar`) en una fase posterior?
3. ¿`importar` / `cargar` con archivo deben intentar encolar el JSON del formulario sin el archivo binario? (hoy el archivo no se encola.)

Tras tu confirmación, ajustamos la whitelist/blacklist en `colaOffline.js` (`esOpcionSoloLectura` / `debeEncolarOpcion`).