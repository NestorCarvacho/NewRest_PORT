#!/usr/bin/env bash
# Gate SGH 2.7.0 — baseline técnico reproducible (sin HOTELDB).
# Uso: desde la raíz del repo: ./tools/sgh-2.7-gate.sh
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
cd "$ROOT"

echo "== SGH 2.7.0 gate (tests maestros + menú) =="
dotnet test SGH.sln -c Release \
  --filter "FullyQualifiedName~Sgh27MaestrosGateTests|FullyQualifiedName~SGH.Tests.Listas|FullyQualifiedName~SGH.Tests.Empresa|FullyQualifiedName~SGH.Tests.Organizacion|FullyQualifiedName~SGH.Tests.EstructuraFisica|FullyQualifiedName~MapeoEnlacesMenuTests"

echo ""
echo "OK: baseline técnico 2.7.0 en este entorno."
echo "Pendiente manual: HOTELDB (Docs/datos/sgh-2.7-gate-hoteldB.sql), MenusPerfil, sesiones usuarios clave."