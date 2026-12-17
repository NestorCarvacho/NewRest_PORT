const RUTA_LOGIN = "/Cuenta/Login";

export function urlIngresoConRetorno() {
    var retorno = window.location.pathname + window.location.search;
    if (!retorno || retorno.toLowerCase().startsWith(RUTA_LOGIN.toLowerCase())) return RUTA_LOGIN;
    return RUTA_LOGIN + "?returnUrl=" + encodeURIComponent(retorno);
}

/** @returns {boolean} true si se inicia redirección al login */
export function intentarRedirigirIngreso(registros) {
    if (!registros) return false;
    if (registros.requiereIngreso === true) {
        window.location.assign(urlIngresoConRetorno());
        return true;
    }
    var mensaje = registros.mensaje;
    if (typeof mensaje === "string" && mensaje.toLowerCase().includes("debe iniciar sesión")) {
        window.location.assign(urlIngresoConRetorno());
        return true;
    }
    return false;
}

export function intentarRedirigirIngresoDesdeCuerpo(cuerpo) {
    if (!cuerpo || !Object.prototype.hasOwnProperty.call(cuerpo, "registros")) return false;
    return intentarRedirigirIngreso(cuerpo.registros);
}