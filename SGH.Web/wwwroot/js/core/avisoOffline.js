import { contarPendientes } from "./colaOffline.js";
import { enLineaEfectiva } from "./estadoRed.js";

var COOLDOWN_MS = 30000;
var ultimoPopupMs = 0;
var modalVisible = false;

function texto(es) {
    if (typeof window !== "undefined" && window.SGHI18n && window.SGHI18n.traducir) {
        return window.SGHI18n.traducir(es);
    }
    return es;
}

function crearModalSiFalta() {
    var existente = document.getElementById("modal-offline-aviso");
    if (existente) return existente;
    var velo = document.getElementById("velo");
    var modal = document.createElement("div");
    modal.id = "modal-offline-aviso";
    modal.className = "modal-offline";
    modal.setAttribute("role", "dialog");
    modal.setAttribute("aria-modal", "true");
    modal.hidden = true;
    modal.innerHTML =
        "<div class=\"modal-offline-caja\">" +
        "<h2 class=\"modal-offline-titulo\" data-offline-popup-titulo></h2>" +
        "<p class=\"modal-offline-texto\" data-offline-popup-texto></p>" +
        "<button type=\"button\" class=\"boton-primario modal-offline-ok\" data-offline-popup-ok></button>" +
        "</div>";
    document.body.append(modal);
    var cerrar = function () {
        modal.hidden = true;
        modalVisible = false;
        if (velo) velo.hidden = true;
    };
    modal.querySelector("[data-offline-popup-ok]").addEventListener("click", cerrar);
    modal.addEventListener("keydown", function (ev) {
        if (ev.key === "Escape") cerrar();
    });
    return modal;
}

function mostrarPopup() {
    var ahora = Date.now();
    if (modalVisible || ahora - ultimoPopupMs < COOLDOWN_MS) return;
    ultimoPopupMs = ahora;
    var modal = crearModalSiFalta();
    var titulo = modal.querySelector("[data-offline-popup-titulo]");
    var cuerpo = modal.querySelector("[data-offline-popup-texto]");
    var ok = modal.querySelector("[data-offline-popup-ok]");
    titulo.textContent = texto("Sin conexión");
    cuerpo.textContent = texto(
        "No hay conexión con el servidor. Los cambios se guardan en esta sesión del navegador; use Sincronizar cuando tenga señal. Si cierra el navegador o cierra sesión, se pierden los datos pendientes."
    );
    ok.textContent = texto("Entendido");
    var velo = document.getElementById("velo");
    if (velo) velo.hidden = false;
    modal.hidden = false;
    modalVisible = true;
    ok.focus();
}

export function notificarPerdidaRed() {
    if (enLineaEfectiva()) return;
    mostrarPopup();
}

export function notificarSinRedParaSync() {
    mostrarPopup();
}

function limpiarColaSesion() {
    try {
        sessionStorage.removeItem("sgh.offline.cola");
        sessionStorage.removeItem("sgh.censos.pendientes");
        sessionStorage.removeItem("sgh.offline.forzar");
    } catch (_) { /* ignore */ }
}

export function instalarAvisoOffline() {
    window.addEventListener("beforeunload", function (ev) {
        if (contarPendientes() <= 0) return;
        var msg = texto(
            "Hay cambios sin sincronizar que se perderán si sale de la página.",
            "Unsynced changes will be lost if you leave this page."
        );
        ev.preventDefault();
        ev.returnValue = msg;
        return msg;
    });

    document.querySelectorAll("form[data-accion='cerrar-sesion']").forEach(function (form) {
        form.addEventListener("submit", function (ev) {
            if (contarPendientes() <= 0) return;
            var msg = texto(
                "Hay datos sin sincronizar. Si cierra sesión se perderán. ¿Desea continuar?",
                "There is unsynced data. It will be lost if you sign out. Continue?"
            );
            if (!window.confirm(msg)) ev.preventDefault();
            else limpiarColaSesion();
        });
    });
}