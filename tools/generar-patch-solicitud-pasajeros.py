#!/usr/bin/env python3
"""
Parche SQL incremental: importación / eliminación bulk de pasajeros (solo Solicitud).
Fuente de verdad: SGH.Infrastructure/Solicitud/Persistence/*.sql

  python3 tools/generar-patch-solicitud-pasajeros.py
  → SGH.Infrastructure/Scripts/PATCH_solicitud_pasajeros_bulk.sql
"""

from __future__ import annotations

from datetime import date
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
INFRA = ROOT / "SGH.Infrastructure"
OUT = INFRA / "Scripts" / "PATCH_solicitud_pasajeros_bulk.sql"

MANIFEST = [
    "Solicitud/Persistence/007_sp_solicitud_asegurar_periodo.sql",
    "Solicitud/Persistence/008_sp_reserva_finalizar_checkout.sql",
    "Solicitud/Persistence/009_sp_cargar_pasajero_masivo_core.sql",
    "Solicitud/Persistence/006_sp_cargar_pasajero.sql",
    "Solicitud/Persistence/010_tvp_cargar_pasajeros_bulk.sql",
    "Solicitud/Persistence/011_indexes_importacion_pasajeros.sql",
    "Solicitud/Persistence/012_sp_eliminar_pasajeros_bulk.sql",
]


def normalizar_lotes(contenido: str) -> str:
    texto = contenido.replace("\r\n", "\n").strip()
    if not texto.rstrip().endswith("GO"):
        texto += "\nGO\n"
    return texto + "\n"


def main() -> None:
    partes = [
        "/*",
        f"  PATCH HOTELDB — solicitud pasajeros (import TVP + eliminar lote)",
        f"  Generado: {date.today().isoformat()} — tools/generar-patch-solicitud-pasajeros.py",
        "",
        "  Ejecutar en bases que ya tienen el módulo solicitud; no sustituye instalación inicial.",
        "  Orden interno: 007 → 008 → core → 006 → 010 → 011 → 012.",
        "  Evidencia modular: ver rutas en Solicitud/Persistence/.",
        "*/",
        "SET NOCOUNT ON;",
        "GO",
        "",
    ]
    for rel in MANIFEST:
        ruta = INFRA / rel
        if not ruta.is_file():
            raise SystemExit(f"Falta: {rel}")
        partes.append(f"/****** {rel} ******/")
        partes.append(normalizar_lotes(ruta.read_text(encoding="utf-8")))

    partes.extend(
        [
            "PRINT N'PATCH_solicitud_pasajeros_bulk: listo.';",
            "GO",
            "",
        ]
    )
    OUT.write_text("\n".join(partes), encoding="utf-8")
    print(f"Escrito: {OUT.relative_to(ROOT)} ({OUT.stat().st_size // 1024} KiB)")


if __name__ == "__main__":
    main()