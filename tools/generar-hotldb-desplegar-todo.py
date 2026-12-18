#!/usr/bin/env python3
"""
Concatena los scripts modulares de SGH.Infrastructure en un solo .sql para HOTELDB.

Uso (desde la raíz del repo):
  python3 tools/generar-hotldb-desplegar-todo.py

Salida:
  SGH.Infrastructure/Scripts/HOTELDB_desplegar_todo.sql
"""

from __future__ import annotations

from datetime import date
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
INFRA = ROOT / "SGH.Infrastructure"
OUT = INFRA / "Scripts" / "HOTELDB_desplegar_todo.sql"
OUT_LIMPIO = INFRA / "Scripts" / "ejecucionLimpia20261218.sql"

# Orden de despliegue (sin 20261120_* ni borradores; idempotente con CREATE OR ALTER).
MANIFEST = [
    "Cuenta/Persistence/001_sp_login.sql",
    "Cuenta/Persistence/002_sp_login_passwordv2_dual.sql",
    "Navegacion/Persistence/001_sp_menu.sql",
    "Navegacion/Persistence/002_menu_config_habitacion_bano.sql",
    "Navegacion/Persistence/003_menusperfil_habitacion_bano_por_perfil.sql",
    "Navegacion/Persistence/004_menu_config_tipos_cama.sql",
    "Navegacion/Persistence/005_menusperfil_tipos_cama_por_perfil.sql",
    "Censo/Persistence/001_sp_censo.sql",
    "Censo/Persistence/005_sp_censo_qr.sql",
    "Habitacion/Persistence/001_sp_habitacion.sql",
    "Habitacion/Persistence/000_sp_crear_indice_si_no_existe.sql",
    "Habitacion/Persistence/002_hotldb_cu_hab_extension.sql",
    "Habitacion/Persistence/003_sp_bano_cama.sql",
    "Habitacion/Persistence/004_banos_isactive_estado.sql",
    "Habitacion/Persistence/005_hotldb_tipo_cama_inventario.sql",
    "Habitacion/Persistence/006_sp_tipo_cama_inventario.sql",
    "Habitacion/Persistence/007_sp_habitacion_resolver_nombre.sql",
    "Reserva/Persistence/001_sp_reserva.sql",
    "Reserva/Persistence/002_sp_reserva_buscar_rango_top.sql",
    "Reserva/Persistence/003_sp_reserva_anular.sql",
    "Reserva/Persistence/004_sp_reserva_reversar_movimiento.sql",
    "Reserva/Persistence/005_sp_reserva_masivo_finalizar.sql",
    "Reserva/Persistence/010_sp_turno_disponibilidad.sql",
    "Solicitud/Persistence/001_sp_solicitud.sql",
    "Solicitud/Persistence/002_sp_pasajeros_solicitud.sql",
    "Solicitud/Persistence/002_sp_solicitud_catalogo_grupo_etiqueta.sql",
    "Solicitud/Persistence/003_sp_guardar_pasajero.sql",
    "Solicitud/Persistence/004_sp_generar_reservas.sql",
    "Solicitud/Persistence/005_sp_habitaciones_solicitud.sql",
    "Solicitud/Persistence/006_sp_cargar_pasajero.sql",
    "Solicitud/Persistence/007_sp_solicitud_asegurar_periodo.sql",
    "Solicitud/Persistence/008_sp_reserva_finalizar_checkout.sql",
    "Solicitud/Persistence/009_sp_solicitud_buscar_listado.sql",
]


def normalizar_lotes(contenido: str) -> str:
    texto = contenido.replace("\r\n", "\n").strip()
    if not texto.endswith("\nGO") and not texto.endswith("\nGO\n"):
        if not texto.rstrip().endswith("GO"):
            texto += "\nGO\n"
    return texto + "\n"


def _encabezado(titulo: str, nombre_archivo: str, hoy: str) -> list[str]:
    return [
        "/*",
        f"  {titulo}",
        f"  Generado: {hoy} — tools/generar-hotldb-desplegar-todo.py",
        "  Base: HOTELDB (legado + procedimientos he_sp_*)",
        "",
        "  SSMS: abrir este archivo, USE HOTELDB, ejecutar todo.",
        f"  sqlcmd: sqlcmd -S <servidor> -d HOTELDB -i SGH.Infrastructure/Scripts/{nombre_archivo}",
        "",
        "  Idempotente: CREATE OR ALTER. Solo scripts modulares en Persistence/ (sin bundles 20261120_*).",
        "  No incluye: login borrador, T2_investigacion_local.sql, solicitud_diagnostico_*.sql.",
        "  Parches puntuales (opcionales): PATCH_anular_reserva_finalizada_51025.sql,",
        "  PATCH_reserva_catalogo_habitaciones_historial.sql",
        "*/",
        "",
        "USE HOTELDB;",
        "GO",
        "",
    ]


def main() -> None:
    hoy = date.today().isoformat()
    cuerpos: list[str] = []

    for rel in MANIFEST:
        ruta = INFRA / rel
        if not ruta.is_file():
            raise SystemExit(f"Falta archivo del manifiesto: {rel}")
        cuerpo = ruta.read_text(encoding="utf-8")
        cuerpos.append(f"/******************************************************************************")
        cuerpos.append(f" * {rel}")
        cuerpos.append(f" ******************************************************************************/")
        cuerpos.append(normalizar_lotes(cuerpo))

    salidas = [
        (
            OUT,
            _encabezado(
                "HOTELDB — despliegue SGH (un solo archivo)",
                "HOTELDB_desplegar_todo.sql",
                hoy,
            ),
        ),
        (
            OUT_LIMPIO,
            _encabezado(
                "HOTELDB — ejecución limpia QA 2026-12-18 (conglomerado único)",
                "ejecucionLimpia20261218.sql",
                hoy,
            ),
        ),
    ]

    OUT.parent.mkdir(parents=True, exist_ok=True)
    for ruta, encabezado in salidas:
        texto = "\n".join(encabezado + cuerpos)
        ruta.write_text(texto, encoding="utf-8")
        print(
            f"Escrito: {ruta.relative_to(ROOT)} "
            f"({ruta.stat().st_size // 1024} KiB, {len(MANIFEST)} archivos)"
        )


if __name__ == "__main__":
    main()