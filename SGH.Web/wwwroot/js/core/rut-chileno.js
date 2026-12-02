/** RUT chileno en cliente: formato visual y validación módulo 11 (cuerpo ≥ 7 dígitos). */

export function soloDigitosYK(valor) {
    if (!valor) return "";
    return String(valor).replace(/[^0-9kK]/g, "").toUpperCase();
}

export function dividirRut(valor) {
    var limpio = soloDigitosYK(valor);
    if (limpio.length < 2) return null;
    return { cuerpo: limpio.slice(0, -1), dv: limpio.slice(-1) };
}

export function calcularDv(cuerpo) {
    var suma = 0;
    var factor = 2;
    for (var i = cuerpo.length - 1; i >= 0; i--) {
        suma += parseInt(cuerpo.charAt(i), 10) * factor;
        factor = factor === 7 ? 2 : factor + 1;
    }
    var resto = 11 - (suma % 11);
    if (resto === 11) return "0";
    if (resto === 10) return "K";
    return String(resto);
}

export function validarRut(valor) {
    var partes = dividirRut(valor);
    if (!partes) return "El RUT no tiene un formato válido.";
    if (partes.cuerpo.length < 7) return "El RUT debe tener al menos 7 dígitos en el cuerpo.";
    if (partes.cuerpo.length > 9) return "El RUT excede la cantidad de dígitos permitida en el cuerpo.";
    if (calcularDv(partes.cuerpo) !== partes.dv) return "El dígito verificador no corresponde (módulo 11).";
    return null;
}

export function formatearRut(valor) {
    var partes = dividirRut(valor);
    if (!partes) return (valor || "").trim();
    var cuerpo = partes.cuerpo;
    var formateado = "";
    while (cuerpo.length > 3) {
        formateado = "." + cuerpo.slice(-3) + formateado;
        cuerpo = cuerpo.slice(0, -3);
    }
    formateado = cuerpo + formateado;
    return formateado + "-" + partes.dv;
}

export function enlazarCampoRut(input, mostrarAviso) {
    if (!input) return;
    input.addEventListener("blur", function () {
        var t = input.value.trim();
        if (!t) return;
        var err = validarRut(t);
        if (err) {
            if (mostrarAviso) mostrarAviso(err, "warning");
            return;
        }
        input.value = formatearRut(t);
    });
    input.setAttribute("inputmode", "text");
    input.setAttribute("autocomplete", "off");
}