#!/usr/bin/env python3
"""
Genera un único script HOTELDB: DDL (CREATE/ALTER, FK) + SP del repo,
sin comentarios salvo bloques de auditoría (-- author / date / description).

Requisito: HOTELDB legado (tablas Campamentos, Habitaciones, SOL_*, HAB_*, etc.).
Orden: Docs/datos/hoteldb-scripts-orden-ejecucion.md §1 + SP anexos del repo.

Uso:
  python3 tools/generar-conglomerado-hoteldb.py
  # escribe Docs/datos/migracion/hoteldb_conglomerado_desde_cero.sql
"""
from __future__ import annotations

import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / "Docs/datos/migracion/hoteldb_conglomerado_desde_cero.sql"

# Lista maestra §1 + Censo QR + reserva anular/reversar/masivo (instalación nueva).
ARCHIVOS = [
    "SGH.Infrastructure/Cuenta/Persistence/001_sp_login.sql",
    "SGH.Infrastructure/Navegacion/Persistence/001_sp_menu.sql",
    "SGH.Infrastructure/Censo/Persistence/001_sp_censo.sql",
    "SGH.Infrastructure/Censo/Persistence/005_sp_censo_qr.sql",
    "SGH.Infrastructure/Reserva/Persistence/001_sp_reserva.sql",
    "SGH.Infrastructure/Reserva/Persistence/003_sp_reserva_anular.sql",
    "SGH.Infrastructure/Reserva/Persistence/004_sp_reserva_reversar_movimiento.sql",
    "SGH.Infrastructure/Reserva/Persistence/005_sp_reserva_masivo_finalizar.sql",
    "SGH.Infrastructure/Habitacion/Persistence/002_hotldb_cu_hab_extension.sql",
    "SGH.Infrastructure/Habitacion/Persistence/003_sp_bano_cama.sql",
    "SGH.Infrastructure/Habitacion/Persistence/005_hotldb_tipo_cama_inventario.sql",
    "SGH.Infrastructure/Habitacion/Persistence/006_sp_tipo_cama_inventario.sql",
    "SGH.Infrastructure/Habitacion/Persistence/007_sp_habitacion_resolver_nombre.sql",
    "SGH.Infrastructure/Habitacion/Persistence/001_sp_habitacion.sql",
    "SGH.Infrastructure/Habitacion/Persistence/004_banos_isactive_estado.sql",
    "SGH.Infrastructure/Solicitud/Persistence/001_sp_solicitud.sql",
    "SGH.Infrastructure/Solicitud/Persistence/002_sp_pasajeros_solicitud.sql",
    "SGH.Infrastructure/Solicitud/Persistence/003_sp_guardar_pasajero.sql",
    "SGH.Infrastructure/Solicitud/Persistence/005_sp_habitaciones_solicitud.sql",
    "SGH.Infrastructure/Solicitud/Persistence/004_sp_generar_reservas.sql",
    "SGH.Infrastructure/Solicitud/Persistence/007_sp_solicitud_asegurar_periodo.sql",
    "SGH.Infrastructure/Solicitud/Persistence/008_sp_reserva_finalizar_checkout.sql",
    "SGH.Infrastructure/Solicitud/Persistence/006_sp_cargar_pasajero.sql",
    "SGH.Infrastructure/Solicitud/Persistence/009_sp_solicitud_buscar_listado.sql",
    "SGH.Infrastructure/Navegacion/Persistence/002_menu_config_habitacion_bano.sql",
    "SGH.Infrastructure/Navegacion/Persistence/003_menusperfil_habitacion_bano_por_perfil.sql",
    "SGH.Infrastructure/Navegacion/Persistence/004_menu_config_tipos_cama.sql",
    "SGH.Infrastructure/Navegacion/Persistence/005_menusperfil_tipos_cama_por_perfil.sql",
]

AUDIT_LINE = re.compile(
    r"^\s*--\s*(=+|author\s*:|date\s*:|description\s*:)",
    re.IGNORECASE,
)


def _es_auditoria(linea: str) -> bool:
    return bool(AUDIT_LINE.match(linea))


def limpiar_comentarios(texto: str) -> str:
    lineas_out: list[str] = []
    en_bloque = False

    for linea in texto.splitlines():
        trozo = linea.strip()

        if en_bloque:
            if "*/" in trozo:
                en_bloque = False
            continue

        if trozo.startswith("/*"):
            if "*/" not in trozo[2:]:
                en_bloque = True
            continue

        if trozo.startswith("--"):
            if _es_auditoria(linea):
                lineas_out.append(linea.rstrip())
            continue

        lineas_out.append(linea.rstrip())

    cuerpo = "\n".join(lineas_out)
    cuerpo = re.sub(r"\n{3,}", "\n\n", cuerpo)
    return cuerpo.strip()


def normalizar_lote(contenido: str) -> str:
    contenido = limpiar_comentarios(contenido)
    contenido = re.sub(r"(?i)^\s*SET\s+ANSI_NULLS\s+ON\s*;\s*", "", contenido)
    contenido = re.sub(r"(?i)^\s*SET\s+QUOTED_IDENTIFIER\s+ON\s*;\s*", "", contenido)
    contenido = re.sub(r"(?i)^\s*GO\s*", "", contenido, count=1)
    return contenido.strip()


def main() -> None:
    partes: list[str] = [
        "SET ANSI_NULLS ON;",
        "SET QUOTED_IDENTIFIER ON;",
        "GO",
        "",
    ]
    faltantes: list[str] = []

    for rel in ARCHIVOS:
        ruta = ROOT / rel
        if not ruta.is_file():
            faltantes.append(rel)
            continue
        crudo = ruta.read_text(encoding="utf-8")
        lote = normalizar_lote(crudo)
        if not lote:
            continue
        partes.append(lote)
        partes.append("GO")
        partes.append("")

    if faltantes:
        raise SystemExit("Archivos no encontrados:\n  " + "\n  ".join(faltantes))

    salida = "\n".join(partes).strip() + "\n"
    OUT.parent.mkdir(parents=True, exist_ok=True)
    OUT.write_text(salida, encoding="utf-8")
    print(f"Escrito {OUT} ({len(salida):,} caracteres, {len(ARCHIVOS)} lotes)")


if __name__ == "__main__":
    main()