/** RUT chileno: formato visual y validación en el campo (sin avisos globales). */

var MENSAJE_VACIO = "Ingrese el RUT.";
var MENSAJE_INVALIDO = "Ingrese un RUT válido.";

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
    var t = (valor || "").trim();
    if (!t) return MENSAJE_VACIO;
    var partes = dividirRut(t);
    if (!partes || partes.cuerpo.length < 7 || partes.cuerpo.length > 9) return MENSAJE_INVALIDO;
    if (calcularDv(partes.cuerpo) !== partes.dv) return MENSAJE_INVALIDO;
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

function campoRutDe(input) {
    return input && input.closest("label.campo");
}

export function pintarErrorRut(input, mensaje) {
    if (!input) return;
    var campo = campoRutDe(input);
    if (!campo) return;
    var ayuda = campo.querySelector(".campo-rut-validacion");
    if (!ayuda) {
        ayuda = document.createElement("small");
        ayuda.className = "campo-rut-validacion";
        campo.append(ayuda);
    }
    var texto = (mensaje || "").trim();
    ayuda.textContent = texto;
    ayuda.hidden = texto.length === 0;
    campo.classList.toggle("campo-error", texto.length > 0);
    input.setAttribute("aria-invalid", texto.length > 0 ? "true" : "false");
}

export function limpiarErrorRut(input) {
    pintarErrorRut(input, "");
}

export function enlazarCampoRut(input) {
    if (!input) return;
    input.setAttribute("inputmode", "text");
    input.setAttribute("autocomplete", "off");

    input.addEventListener("input", function () {
        if (!(input.value || "").trim()) limpiarErrorRut(input);
    });

    input.addEventListener("blur", function () {
        var t = (input.value || "").trim();
        if (!t) {
            limpiarErrorRut(input);
            return;
        }
        var err = validarRut(t);
        if (err) {
            pintarErrorRut(input, err);
            return;
        }
        limpiarErrorRut(input);
        input.value = formatearRut(t);
    });
}

/** Devuelve false si el RUT no es válido (ya pinta el error bajo el input). */
export function rutValidoEnFormulario(form) {
    var input = form && form.querySelector("[name='rut']");
    if (!input) return true;
    var err = validarRut(input.value);
    if (err) {
        pintarErrorRut(input, err);
        input.focus();
        return false;
    }
    limpiarErrorRut(input);
    return true;
}