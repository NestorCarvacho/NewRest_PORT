/** @typedef {"D" | "N" | "A"} TurnoCenso */

export var MAX_CAMAS_ABSOLUTO = 4;

export function capacidadEfectiva(capacidadTotal) {
    var n = parseInt(String(capacidadTotal), 10);
    if (!Number.isFinite(n) || n < 0) return 0;
    return Math.min(MAX_CAMAS_ABSOLUTO, n);
}

/** Turno solo Día/Noche: valor deshabilitado si i > capacidadHabitacion */
export function radioDiaDeshabilitado(valor, capacidadTotal) {
    return valor > capacidadEfectiva(capacidadTotal);
}

/** Turno «Ambos»: día deshabilitado si i > (capacidadHabitacion - camasNoche) */
export function radioDiaDeshabilitadoAmbos(valor, capacidadTotal, camasNoche) {
    var noche = parseInt(String(camasNoche), 10) || 0;
    return valor > Math.max(0, capacidadEfectiva(capacidadTotal) - noche);
}

/** Turno «Ambos»: noche deshabilitado si i > (capacidadHabitacion - camasDia) */
export function radioNocheDeshabilitado(valor, capacidadTotal, camasDia) {
    var dia = parseInt(String(camasDia), 10) || 0;
    return valor > Math.max(0, capacidadEfectiva(capacidadTotal) - dia);
}

export function ajustarCamasNoche(camasNoche, capacidadTotal, camasDia) {
    var noche = parseInt(String(camasNoche), 10) || 0;
    var dia = parseInt(String(camasDia), 10) || 0;
    var maxNoche = Math.max(0, capacidadEfectiva(capacidadTotal) - dia);
    return Math.min(noche, maxNoche);
}

export function ajustarCamasDia(camasDia, capacidadTotal, camasNoche) {
    var dia = parseInt(String(camasDia), 10) || 0;
    var noche = parseInt(String(camasNoche), 10) || 0;
    var maxDia = Math.max(0, capacidadEfectiva(capacidadTotal) - noche);
    return Math.min(dia, maxDia);
}

/**
 * @param {TurnoCenso | string} turno
 */
export function validarOcupacionCamas(capacidadTotal, turno, camasDia, camasNoche) {
    var cap = capacidadEfectiva(capacidadTotal);
    var dia = parseInt(String(camasDia), 10) || 0;
    var noche = parseInt(String(camasNoche), 10) || 0;

    if (turno === "D") {
        if (dia < 0 || dia > cap) return "Las camas ocupadas de día deben estar entre 0 y " + cap + ".";
        return null;
    }
    if (turno === "N") {
        if (noche < 0 || noche > cap) return "Las camas ocupadas de noche deben estar entre 0 y " + cap + ".";
        return null;
    }
    if (turno === "A") {
        if (radioDiaDeshabilitadoAmbos(dia, capacidadTotal, noche))
            return "Las camas ocupadas de día deben estar entre 0 y " + Math.max(0, cap - noche) + ".";
        if (radioNocheDeshabilitado(noche, capacidadTotal, dia))
            return "La suma de camas día y noche no puede superar la capacidad de la habitación.";
        if (dia + noche > cap)
            return "La suma de camas día y noche no puede superar la capacidad de la habitación.";
        return null;
    }
    return "Seleccione un turno válido.";
}