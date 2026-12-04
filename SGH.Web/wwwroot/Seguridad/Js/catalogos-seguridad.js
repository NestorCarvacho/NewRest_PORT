import { crearApi } from "/js/core/api.js";

var api = crearApi();

function limpiarContenedorSelect2(select) {
    var hermano = select.nextElementSibling;
    while (hermano && hermano.classList && hermano.classList.contains("select2-container")) {
        var eliminar = hermano;
        hermano = hermano.nextElementSibling;
        eliminar.remove();
    }
}

function enlazarBloqueosSelectNativo(select) {
    if (select._sghSelect2Mousedown) return;
    function bloquear(evento) {
        evento.preventDefault();
        evento.stopPropagation();
    }
    select._sghSelect2Mousedown = bloquear;
    select.addEventListener("mousedown", bloquear, true);
    select.addEventListener("click", bloquear, true);
    select.addEventListener("pointerdown", bloquear, true);
    select.setAttribute("tabindex", "-1");
    select.setAttribute("aria-hidden", "true");
}

function padreDesplegableSelect2(select) {
    if (typeof window.jQuery === "undefined") return null;
    var $ = window.jQuery;
    var panel = document.getElementById("panel-lateral");
    if (panel && panel.contains(select)) return $(panel);
    var padre = $(select).closest(".seguridad-menus-perfil__selector, .campo, .modulo, form");
    if (!padre.length) padre = $("#panel-cuerpo");
    if (!padre.length) padre = $(document.body);
    return padre;
}

export function destruirSelect2(el) {
    if (!el || typeof window.jQuery === "undefined" || !window.jQuery.fn.select2) return;
    var $el = window.jQuery(el);
    if ($el.hasClass("select2-hidden-accessible")) {
        try { $el.select2("close"); } catch (ignorar) { /* sin instancia */ }
        try { $el.select2("destroy"); } catch (ignorar) { /* inconsistente */ }
    }
    limpiarContenedorSelect2(el);
    if (el._sghSelect2Mousedown) {
        el.removeEventListener("mousedown", el._sghSelect2Mousedown, true);
        el.removeEventListener("click", el._sghSelect2Mousedown, true);
        el.removeEventListener("pointerdown", el._sghSelect2Mousedown, true);
        el._sghSelect2Mousedown = null;
    }
    el.removeAttribute("aria-hidden");
}

export function inicializarSelect2(el, opciones) {
    if (!el || typeof window.jQuery === "undefined" || !window.jQuery.fn.select2) return;
    var $ = window.jQuery;
    var $el = $(el);
  destruirSelect2(el);
    el.setAttribute("data-select2", "1");
    el.classList.add("selector-buscable");
    var config = Object.assign({
        width: "100%",
        minimumResultsForSearch: 0,
        placeholder: opciones?.placeholder || "Seleccione…",
        allowClear: !!opciones?.allowClear,
        dropdownParent: padreDesplegableSelect2(el)
    }, opciones || {});
    delete config.placeholder;
    if (opciones && opciones.placeholder) {
        config.placeholder = opciones.placeholder;
    }
    $el.select2(config);
    $el.off("select2:select.sghSeg select2:open.sghSeg");
    $el.on("select2:select.sghSeg", function () {
        el.dispatchEvent(new Event("change", { bubbles: true }));
    });
    $el.on("select2:open.sghSeg", function () {
        el.blur();
        window.setTimeout(function () {
            var instancia = $el.data("select2");
            if (!instancia || !instancia.$dropdown) return;
            var busqueda = instancia.$dropdown.find(".select2-search__field");
            if (busqueda.length) busqueda.trigger("focus");
        }, 0);
    });
    enlazarBloqueosSelectNativo(el);
}

export function poblarSelect(select, filas, valorSeleccionado) {
    if (!select) return;
    destruirSelect2(select);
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