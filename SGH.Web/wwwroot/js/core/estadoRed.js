var CLAVE_FORZAR = "sgh.offline.forzar";
var oyentes = [];

function leerForzar() {
    try {
        return sessionStorage.getItem(CLAVE_FORZAR) === "1";
    } catch (_) {
        return false;
    }
}

function escribirForzar(valor) {
    try {
        if (valor) sessionStorage.setItem(CLAVE_FORZAR, "1");
        else sessionStorage.removeItem(CLAVE_FORZAR);
    } catch (_) { /* ignore */ }
}

export function forzarOfflineActivo() {
    return leerForzar();
}

export function enLineaEfectiva() {
    return typeof navigator !== "undefined" && navigator.onLine === true && !leerForzar();
}

export function setForzarOffline(forzar) {
    var antes = leerForzar();
    escribirForzar(!!forzar);
    notificarOyentes();
    if (forzar && !antes) {
        import("./avisoOffline.js").then(function (m) {
            m.notificarPerdidaRed();
        }).catch(function () { });
    }
}

export function suscribirEstadoRed(callback) {
    if (typeof callback !== "function") return function () { };
    oyentes.push(callback);
    return function () {
        oyentes = oyentes.filter(function (x) { return x !== callback; });
    };
}

function notificarOyentes() {
    oyentes.forEach(function (fn) {
        try { fn(); } catch (_) { /* ignore */ }
    });
}

export function instalarEstadoRed() {
    window.addEventListener("online", notificarOyentes);
    window.addEventListener("offline", function () {
        notificarOyentes();
        import("./avisoOffline.js").then(function (m) {
            m.notificarPerdidaRed();
        }).catch(function () { });
    });
    notificarOyentes();
}