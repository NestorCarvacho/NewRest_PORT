#!/usr/bin/env bash
# Sincroniza NewRest_PORT -> francisco-palacios-newrest/SGH_new (misma rama QA).
# Equivalente a sync-qa-a-SGH_new.bat; no incluye .cursor ni .vs en el destino.
set -euo pipefail

SOURCE_BRANCH="${SYNC_SOURCE_BRANCH:-fix/observaciones-qa-2026-12-16}"
DEST_BRANCH="${SYNC_DEST_BRANCH:-fix/observaciones-qa-2026-12-16}"
DEST_REMOTE="${SYNC_DEST_REMOTE:-https://github.com/francisco-palacios-newrest/SGH_new.git}"
COMMIT_MSG_PREFIX="${SYNC_COMMIT_MSG_PREFIX:-fix(qa): sync desde NewRest_PORT}"

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
DEST_DIR="${SYNC_DEST_DIR:-$(dirname "$ROOT")/SGH_new}"
TEMP_DIR="${SYNC_TEMP_DIR:-$DEST_DIR/.qa-sync-temp}"
ARCHIVE="$TEMP_DIR/qa-archive.tar"
BACKUP_DIR="$TEMP_DIR/backup-appsettings"

COMMIT_SHA="${SYNC_COMMIT_PIN:-}"
if [[ -z "$COMMIT_SHA" ]]; then
  cd "$ROOT"
  git fetch origin "$SOURCE_BRANCH" 2>/dev/null || true
  COMMIT_SHA="$(git rev-parse "origin/$SOURCE_BRANCH" 2>/dev/null || git rev-parse "$SOURCE_BRANCH")"
fi
COMMIT_SHORT="$(git -C "$ROOT" rev-parse --short "$COMMIT_SHA")"
COMMIT_SUBJECT="$(git -C "$ROOT" log -1 --format=%s "$COMMIT_SHA")"
COMMIT_MSG="$COMMIT_MSG_PREFIX $COMMIT_SHORT: $COMMIT_SUBJECT"

echo "=== Sync QA: NewRest_PORT -> SGH_new ==="
echo "Origen:  $ROOT @ $COMMIT_SHA ($COMMIT_SHORT)"
echo "Destino: $DEST_DIR rama $DEST_BRANCH"
echo

mkdir -p "$TEMP_DIR" "$BACKUP_DIR"

if [[ -d "$DEST_DIR/.git" ]]; then
  git -C "$DEST_DIR" fetch origin "$DEST_BRANCH"
  git -C "$DEST_DIR" checkout "$DEST_BRANCH"
  git -C "$DEST_DIR" pull origin "$DEST_BRANCH"
else
  git clone -b "$DEST_BRANCH" "$DEST_REMOTE" "$DEST_DIR"
fi

for f in appsettings.Development.json appsettings.json; do
  if [[ -f "$DEST_DIR/SGH.Web/$f" ]]; then
    cp -a "$DEST_DIR/SGH.Web/$f" "$BACKUP_DIR/${f}.dest" 2>/dev/null || cp -a "$DEST_DIR/SGH.Web/$f" "$BACKUP_DIR/$f"
  fi
done

git -C "$ROOT" archive "$COMMIT_SHA" -o "$ARCHIVE"
tar -xf "$ARCHIVE" -C "$DEST_DIR"
rm -f "$ARCHIVE"

rm -rf "$DEST_DIR/.cursor" "$DEST_DIR/.vs"

if [[ -f "$BACKUP_DIR/appsettings.Development.json" ]]; then
  cp -a "$BACKUP_DIR/appsettings.Development.json" "$DEST_DIR/SGH.Web/"
fi

cd "$DEST_DIR"
git add -A
if git diff --cached --quiet; then
  echo "Sin cambios respecto al índice."
else
  git commit -m "$COMMIT_MSG"
fi

if [[ "${SYNC_SKIP_PUSH:-}" != "1" ]]; then
  git push origin "$DEST_BRANCH"
fi

if [[ "${SYNC_RUN_BUILD:-}" == "1" || "${SYNC_RUN_PUBLISH:-}" == "1" ]]; then
  dotnet build
fi
if [[ "${SYNC_RUN_PUBLISH:-}" == "1" ]]; then
  dotnet publish SGH.Web/SGH.Web.csproj -c Release -o ./publish
fi

echo "=== Listo ==="