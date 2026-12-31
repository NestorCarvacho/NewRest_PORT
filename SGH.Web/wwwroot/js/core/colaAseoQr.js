import { actualizarBannerOffline } from "./colaOffline.js";

var CLAVE_COLA = "sgh.offline.cola";
var URL_MID = "/Aseo/Mid/MidAseo.cs";
var EVENTO = "sgh-aseo-qr-pendientes";

function leerCola() {
    try {
        return JSON.parse(localStorage.getItem(CLAVE_COLA) || "[]");
    } catch (_) {
        return [];
    }
}

function esPendienteAseo(item) {
    return item
        && item.url === URL_MID
        && item.cuerpo
        && item.cuerpo.opcion === "guardarqr";
}

export function listarPendientesAseoQr() {
    return leerCola().filter(esPendienteAseo);
}

export function encolarAseoQr(cuerpo, meta) {
    var pendientes = leerCola();
    var entrada = {
        id: Date.now() + "-" + Math.random().toString(16).slice(2),
        url: URL_MID,
        cuerpo: Object.assign({}, cuerpo),
        meta: Object.assign({
            creadoEn: new Date().toISOString()
        }, meta || {})
    };
    pendientes.push(entrada);
    localStorage.setItem(CLAVE_COLA, JSON.stringify(pendientes));
    actualizarBannerOffline();
    window.dispatchEvent(new CustomEvent(EVENTO));
    return entrada.id;
}

export function nombreEventoPendientesAseoQr() {
    return EVENTO;
}