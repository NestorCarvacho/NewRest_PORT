#!/usr/bin/env bash
# Sincroniza NewRest_PORT -> francisco-palacios-newrest/SGH_new (misma logica que .bat).
set -euo pipefail

SOURCE_BRANCH="${SYNC_SOURCE_BRANCH:-cursor/observaciones-qa-2026-12-22-45b2}"
DEST_BRANCH="${SYNC_DEST_BRANCH:-fix/observaciones-qa-2026-12-22}"
DEST_REMOTE="${SYNC_DEST_REMOTE:-https://github.com/francisco-palacios-newrest/SGH_new.git}"
COMMIT_MSG_PREFIX="${SYNC_COMMIT_MSG_PREFIX:-fix(qa): sync desde NewRest_PORT}"

SYNC_SOURCE_DIR="${SYNC_SOURCE_DIR:-$(cd "$(dirname "$0")/.." && pwd)}"
SYNC_DEST_DIR="${SYNC_DEST_DIR:-${SYNC_WORK_DIR:-$HOME/source/repos}/SGH_new}"

echo ""
echo "=== Sync QA: NewRest_PORT -> SGH_new ==="
echo "Origen:  $SYNC_SOURCE_DIR  rama $SOURCE_BRANCH"
echo "Destino: $SYNC_DEST_DIR  rama $DEST_BRANCH"
echo ""

cd "$SYNC_SOURCE_DIR"
echo "[1/7] Actualizando rama fuente..."
git fetch origin "$SOURCE_BRANCH" 2>/dev/null || echo "[AVISO] git fetch origin fallo; se usa el commit local."
git checkout "$SOURCE_BRANCH" 2>/dev/null || true
git pull origin "$SOURCE_BRANCH" 2>/dev/null || true

if [[ -n "${SYNC_COMMIT_PIN:-}" ]]; then
  COMMIT_SHA=$(git rev-parse --verify "$SYNC_COMMIT_PIN")
elif git rev-parse --verify "origin/$SOURCE_BRANCH" &>/dev/null; then
  COMMIT_SHA=$(git rev-parse "origin/$SOURCE_BRANCH")
elif git rev-parse --verify "$SOURCE_BRANCH" &>/dev/null; then
  COMMIT_SHA=$(git rev-parse "$SOURCE_BRANCH")
else
  COMMIT_SHA=$(git rev-parse HEAD)
fi

COMMIT_SHORT=$(git rev-parse --short "$COMMIT_SHA")
COMMIT_SUBJECT=$(git log -1 --format=%s "$COMMIT_SHA")
COMMIT_MSG="$COMMIT_MSG_PREFIX $COMMIT_SHORT: $COMMIT_SUBJECT"
echo "      Commit a volcar: $COMMIT_SHA ($COMMIT_SHORT)"
echo "      $COMMIT_SUBJECT"

DEST_DIR="$SYNC_DEST_DIR"
if [[ -d "$DEST_DIR/.git" ]]; then
  echo "[2/7] Actualizando clon destino..."
  cd "$DEST_DIR"
  git fetch origin "$DEST_BRANCH"
  git checkout "$DEST_BRANCH"
  git pull origin "$DEST_BRANCH"
else
  echo "[2/7] Clonando SGH_new..."
  git clone -b "$DEST_BRANCH" "$DEST_REMOTE" "$DEST_DIR"
fi

SYNC_TEMP_DIR="$DEST_DIR/.qa-sync-temp"
BACKUP_DIR="$SYNC_TEMP_DIR/backup-appsettings"
mkdir -p "$BACKUP_DIR"

echo "[3/7] Respaldando appsettings del destino si existen..."
if [[ -f "$DEST_DIR/SGH.Web/appsettings.Development.json" ]]; then
  cp "$DEST_DIR/SGH.Web/appsettings.Development.json" "$BACKUP_DIR/"
fi
if [[ -f "$DEST_DIR/SGH.Web/appsettings.json" ]]; then
  cp "$DEST_DIR/SGH.Web/appsettings.json" "$BACKUP_DIR/appsettings.json.dest"
fi

echo "[4/7] Volcando arbol git archive desde origen..."
mkdir -p "$SYNC_TEMP_DIR"
ARCHIVE="$SYNC_TEMP_DIR/qa-archive.tar"
rm -f "$ARCHIVE"
cd "$SYNC_SOURCE_DIR"
git archive "$COMMIT_SHA" -o "$ARCHIVE"
cd "$DEST_DIR"
tar -xf "$ARCHIVE"
rm -rf .cursor .vs 2>/dev/null || true
rm -f "$ARCHIVE"

echo "[5/7] Restaurando appsettings de QA si habia backup..."
if [[ -f "$BACKUP_DIR/appsettings.Development.json" ]]; then
  cp "$BACKUP_DIR/appsettings.Development.json" "$DEST_DIR/SGH.Web/"
  echo "      Restaurado appsettings.Development.json"
fi

echo "[6/7] Commit en SGH_new..."
cd "$DEST_DIR"
git add -A
if git diff --cached --quiet; then
  echo "      Sin cambios respecto al indice; nada que commitear."
else
  git commit -m "$COMMIT_MSG"
fi

if [[ -n "${SYNC_SKIP_PUSH:-}" ]]; then
  echo "[7/7] Push omitido (SYNC_SKIP_PUSH)."
else
  echo "[7/7] Push a origin/$DEST_BRANCH..."
  if [[ -n "${SYNC_AUTO_PUSH:-}" ]]; then
    git push origin "$DEST_BRANCH"
  else
    read -r -p "Desea hacer git push ahora? [s/N] " ans
    if [[ "$ans" =~ ^[sS]$ ]]; then
      git push origin "$DEST_BRANCH"
    fi
  fi
fi

if [[ -n "${SYNC_RUN_PUBLISH:-}" ]]; then
  SYNC_RUN_BUILD=1
fi
if [[ -n "${SYNC_RUN_BUILD:-}" ]]; then
  echo ""
  echo "=== dotnet build ==="
  dotnet build || echo "[AVISO] dotnet build fallo."
fi
if [[ -n "${SYNC_RUN_PUBLISH:-}" ]]; then
  echo "=== dotnet publish ==="
  dotnet publish SGH.Web/SGH.Web.csproj -c Release -o ./publish
  echo "Publicacion en: $DEST_DIR/publish"
fi

echo ""
echo "=== Listo ==="
echo "Siguiente en el servidor QA:"
echo "  - Ejecutar SQL: SGH.Infrastructure/Scripts/HOTELDB_desplegar_todo.sql"
echo "  - Desplegar carpeta publish si corresponde"
echo "  - Ctrl+F5 en el navegador"
echo ""