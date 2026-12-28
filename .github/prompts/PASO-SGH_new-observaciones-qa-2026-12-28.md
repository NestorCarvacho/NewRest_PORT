# Paso: NewRest_PORT → SGH_new (QA 2026-12-28)

Volcar el trabajo de **observaciones QA 2026-12-23** desde NewRest_PORT hacia el repo de despliegue QA [`francisco-palacios-newrest/SGH_new`](https://github.com/francisco-palacios-newrest/SGH_new), rama **`fix/observaciones-qa-2026-12-28`**.

## Ramas y commit de referencia

| Rol | Valor |
|-----|--------|
| Repo origen | `NewRest_PORT` |
| Rama origen | `fix/observaciones-qa-2026-12-23` |
| Repo destino | `https://github.com/francisco-palacios-newrest/SGH_new.git` |
| Rama destino | `fix/observaciones-qa-2026-12-28` |
| Commit punta (al preparar este paso) | `361e1bd` — *fix(qa): observaciones solicitud, habitación y censo (2026-12-23/24)* |

Antes de sincronizar, en origen:

```bash
cd NewRest_PORT
git fetch origin fix/observaciones-qa-2026-12-23
git checkout fix/observaciones-qa-2026-12-23
git pull origin fix/observaciones-qa-2026-12-23
git log -1 --oneline   # debe coincidir con la punta publicada
```

## Preparar la rama en SGH_new (solo la primera vez)

El script de sync hace `git clone -b <rama>` o `checkout` de la rama destino; **la rama debe existir en `origin`**.

En un clon local de `SGH_new` (con permiso de push):

```bash
git fetch origin
# Base sugerida: la rama QA anterior o la que use el servidor hoy
git checkout -b fix/observaciones-qa-2026-12-28 origin/fix/observaciones-qa-2026-12-22
# Alternativa si QA ya está en otra rama: crear desde esa rama o desde main según acuerdo del equipo
git push -u origin fix/observaciones-qa-2026-12-28
```

Mantener **`appsettings.Development.json`** (y secretos de conexión) solo en el clon QA; el script los respalda y restaura tras el `git archive`.

## Ejecutar la sincronización

### Linux / macOS / Git Bash

```bash
cd NewRest_PORT
# Opcional: fijar commit sin mover la rama
# export SYNC_COMMIT_PIN=361e1bd
export SYNC_AUTO_PUSH=1          # o omitir y confirmar push interactivo
# export SYNC_SKIP_PUSH=1        # solo commit local en SGH_new (ensayo)
# export SYNC_RUN_BUILD=1
# export SYNC_RUN_PUBLISH=1
./tools/sync-qa-a-SGH_new.sh
```

### Windows (cmd)

```bat
cd NewRest_PORT
set SYNC_AUTO_PUSH=1
tools\sync-qa-a-SGH_new.bat
```

Variables útiles (origen y destino por defecto en `tools/sync-qa-a-SGH_new.*`):

| Variable | Uso |
|----------|-----|
| `SYNC_SOURCE_BRANCH` | Rama en NewRest_PORT (default `fix/observaciones-qa-2026-12-23`) |
| `SYNC_DEST_BRANCH` | Rama en SGH_new (default `fix/observaciones-qa-2026-12-28`) |
| `SYNC_DEST_DIR` | Ruta del clon `SGH_new` |
| `SYNC_COMMIT_PIN` | SHA concreto en lugar de la punta de la rama origen |
| `SYNC_SKIP_PUSH` | Commit local sin push |
| `SYNC_RUN_PUBLISH` | `dotnet publish` al final en el clon destino |

## Qué hace el sync (resumen)

1. Actualiza la rama fuente en NewRest_PORT.
2. Actualiza o clona `SGH_new` en la rama destino.
3. Respalda `appsettings` del destino.
4. **`git archive`** del commit origen → extrae el árbol completo sobre el clon (sustituye código de aplicación, no historial git del destino).
5. Restaura `appsettings.Development.json` del servidor QA.
6. Commit con mensaje `fix(qa): sync desde NewRest_PORT <short>: <subject>`.
7. Push opcional a `origin/fix/observaciones-qa-2026-12-28`.

**No** copia el historial de NewRest_PORT a SGH_new; cada sync es un snapshot commiteado en la rama QA.

## Después del push — servidor QA

1. **Base de datos:** ejecutar `SGH.Infrastructure/Scripts/HOTELDB_desplegar_todo.sql` en **HOTELDB** (o los parches `.sql` bajo `Persistence/` que cambiaron en esta tanda: censo, habitación, solicitud).
2. **Aplicación:** publicar y desplegar (p. ej. carpeta `publish` si usaste `SYNC_RUN_PUBLISH=1`).
3. **Navegador:** recarga forzada (Ctrl+F5).

## Checklist funcional (observaciones 2026-12-23)

Validar en el entorno que consume `SGH_new`:

- [ ] Solicitud: empresa del grupo; género en cascada al agregar pasajero; alta rápida de pasajero en asignación (RUT + empresa del grupo).
- [ ] Habitación: 1–4 camas (UI estilo censo); bloquear/desbloquear con **comentario obligatorio** al bloquear (máx. 255 caracteres).
- [ ] Censo: filas de habitaciones **inactivas** (`IsActive`) no editables; filtros en cascada **Pabellón → Piso → habitación** (etiqueta Piso en UI donde antes decía Módulo).
- [ ] Tests de regresión local en origen (opcional antes del volcado): `dotnet test` en NewRest_PORT en la misma commit.

## Acceso GitHub / Cursor

Si el agente o CI no ven `francisco-palacios-newrest/SGH_new`, hay que **conceder el repo a la GitHub App de Cursor** o ejecutar el sync desde la máquina del desarrollador que ya tenga push al remoto.