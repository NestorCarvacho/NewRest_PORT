# T2 — Fraccionamiento por turno (pruebas en HOTELDB local)

QA espera que con **Sistema de turno = sí**, la habitación solo quede **bloqueada** en los días de trabajo del patrón (`DiasTrabajados` + `DiasLibres` en `dbo.Turnos`), no en el rango calendario completo.

Ejemplos:

| Patrón | Bloqueado | Libre (otra asignación posible) |
|--------|-----------|----------------------------------|
| **4×3** | 4 días desde check-in | 3 días siguientes |
| **10×10** | 10 días | 10 días |

---

## Dónde vive la lógica hoy

| Capa | Artefacto | Rol en T2 |
|------|-----------|-----------|
| Solicitud | `he_sp_solicitud_asegurar_periodo` | Si hay turno, solo usa `DiasTrabajados` para inferir **checkout** inicial (un tramo). |
| Solicitud | `he_sp_solicitud_habitaciones_disponibles` → **`HAB_ObtieneHabitacionesDisponiblesV2`** | Disponibilidad al **asignar** habitación (rango `FechaCheckIn`–`FechaCheckOut`). |
| Solicitud | **`RES_CreaReserva`** (legado, solo en BD) | **Genera** reservas fraccionadas; hay que contrastar su definición en tu HOTELDB. |
| Reserva | `he_sp_reserva_actualizar` | Cupo por solapamiento **continuo** (no turno) → gap T2 + R8. |
| Dominio | `ReglasTurno.DiaEnTramoBloqueado` | Misma regla 4×3 / 10×10 para pruebas unitarias y alinear SP. |

---

## Paso 1 — Inventario en tu SQL local

Ejecutá `SGH.Infrastructure/Scripts/T2_investigacion_local.sql` en **HOTELDB**.

Guardá el resultado de:

1. `OBJECT_DEFINITION` de **`RES_CreaReserva`**, **`HAB_ObtieneHabitacionesDisponiblesV2`**, **`HAB_ValidaCreacionReserva_Solicitud`**.
2. Parámetros de `HAB_ObtieneHabitacionesDisponiblesV2` (`sys.parameters`).

Si el legado ya fracciona en `RES_CreaReserva` pero disponibilidad usa rango continuo, el fix T2 suele ser **alinear V2 y `he_sp_reserva_actualizar`** con la misma función de día bloqueado.

---

## Paso 2 — Desplegar función + validación de cupo (borrador)

En local, ejecutá:

`SGH.Infrastructure/Reserva/Persistence/010_sp_turno_disponibilidad.sql`

Incluye:

- `dbo.he_fn_turno_dia_en_bloqueo`
- `dbo.he_sp_reserva_validar_cupo_habitacion`
- `dbo.he_sp_reserva_actualizar` (usa la validación cuando hay habitación)

La regla SQL replica `ReglasTurno` en C#: ancla = `FechaLlegada` de cada reserva; ciclo = `DiasTrabajados + DiasLibres`.

---

## Paso 3 — Casos manuales sugeridos

1. **Turno 4×3**, solicitud con `ConSistemaTurno = 1`, check-in D0, checkout calculado o extendido ≥ 14 días.
2. Generar reservas (`he_sp_solicitud_generar_reservas` o UI).
3. Listar `dbo.Reservas` por pasajero/habitación: ¿varias reservas o una con huecos? Comparar con legacy.
4. En **días libres** del ciclo, otra solicitud debería ver camas en `he_sp_solicitud_habitaciones_disponibles` para esa habitación.
5. **Alargar** `FechaSalida` en `he_sp_reserva_actualizar`: debe fallar con **51024** si el nuevo tramo agota cupo en días bloqueados.

---

## Paso 4 — Cierre T2 en NewRest_PORT

Cuando los casos locales coincidan con QA:

1. Marcar **T2** en `PROMPT-OBSERVACIONES-QA-2026-12-10.md`.
2. Si `HAB_ObtieneHabitacionesDisponiblesV2` exige parámetros de turno, extender `he_sp_solicitud_habitaciones_disponibles` (sin tocar el legado si no es necesario).
3. Opcional: Mid `editar` reserva ya pasa por `he_sp_reserva_actualizar`; no duplicar reglas en JS.

---

## App local

```bash
git checkout fix/observaciones-qa-2026-12-10
# appsettings.Development.json → tu HOTELDB local
cd SGH.Web && ASPNETCORE_ENVIRONMENT=Development dotnet run
```

Tras cada cambio de SP, **re-ejecutá** solo el archivo `.sql` modificado en SSMS/Azure Data Studio.