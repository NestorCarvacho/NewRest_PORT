"""Generación de candidatos para ataque de laboratorio (legacy MD5 / política corta)."""
from __future__ import annotations

import hashlib
import itertools
import string
from typing import Iterable


ALFABETO_DEMO = string.ascii_lowercase + string.digits


def md5_hex_legado(texto: str) -> str:
    """Huella MD5 minúscula (32 hex), como CryptoService.MD5Hash del legado."""
    return hashlib.md5(texto.encode("utf-8")).hexdigest().lower()


def _cumple_minimo_tipos(clave: str, minimo_tipos: int) -> bool:
    tipos = 0
    if any(c.islower() for c in clave):
        tipos += 1
    if any(c.isupper() for c in clave):
        tipos += 1
    if any(c.isdigit() for c in clave):
        tipos += 1
    if any(not c.isalnum() for c in clave):
        tipos += 1
    return tipos >= minimo_tipos


def generar_candidatos(
    cantidad: int,
    longitud_min: int = 3,
    longitud_max: int = 10,
    alfabeto: str = ALFABETO_DEMO,
    minimo_tipos: int = 0,
) -> list[str]:
    """
    Genera hasta `cantidad` claves en orden lexicográfico (3→10 caracteres por defecto).
    Si minimo_tipos >= 3 y longitud_max == 10, filtra claves de 10 chars con al menos 3 tipos.
    """
    if cantidad < 1:
        return []
    if longitud_min < 1 or longitud_max < longitud_min:
        raise ValueError("longitud_min y longitud_max inválidos")
    if not alfabeto:
        raise ValueError("alfabeto vacío")

    salida: list[str] = []
    for largo in range(longitud_min, longitud_max + 1):
        for tupla in itertools.product(alfabeto, repeat=largo):
            clave = "".join(tupla)
            if minimo_tipos > 0 and largo == longitud_max and not _cumple_minimo_tipos(clave, minimo_tipos):
                continue
            salida.append(clave)
            if len(salida) >= cantidad:
                return salida
    return salida


def iterar_md5(candidatos: Iterable[str]) -> Iterable[tuple[str, str]]:
    for clave in candidatos:
        yield clave, md5_hex_legado(clave)