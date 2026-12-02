import { crearApi } from "/js/core/api.js";

var api = crearApi();

export function inicializarSelect2(el, opciones) {
    if (!el || typeof window.jQuery === "undefined" || !window.jQuery.fn.select2) return;
    var $ = window.jQuery;
    var $el = $(el);
    if ($el.hasClass("select2-hidden-accessible")) $el.select2("destroy");
    $el.select2(Object.assign({
        width: "100%",
        placeholder: opciones?.placeholder || "Seleccione…",
        allowClear: !!opciones?.allowClear
    }, opciones || {}));
}

export function poblarSelect(select, filas, valorSeleccionado) {
    if (!select) return;
    select.replaceChildren();
    var vacio = document.createElement("option");
    vacio.value = "";
    vacio.textContent = "Seleccione…";
    select.appendChild(vacio);
    (filas || []).forEach(function (f) {
        var op = document.createElement("option");
        op.value = String(f.id);
        op.textContent = f.etiqueta || f.nombre || String(f.id);
        select.appendChild(op);
    });
    if (valorSeleccionado) select.value = String(valorSeleccionado);
}

export function cargarCatalogo(rutaMid, opcion, extra) {
    return api.enviar(rutaMid, Object.assign({ opcion: opcion }, extra || {}));
}

export { api as apiSeguridad };