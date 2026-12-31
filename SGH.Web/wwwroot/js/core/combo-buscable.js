/**
 * Combo buscable único de la aplicación (Select2 encapsulado).
 * Todo <select> con opciones que requiera búsqueda debe usar este módulo.
 */

(function bloquearPickerNativoCombo() {
    if (typeof window === "undefined" || window._sghBloqueoPickerCombo) return;
    window._sghBloqueoPickerCombo = true;
    if (typeof HTMLSelectElement === "undefined" || !HTMLSelectElement.prototype.showPicker) return;
    var original = HTMLSelectElement.prototype.showPicker;
    HTMLSelectElement.prototype.showPicker = function () {
        if (this.classList && this.classList.contains("select2-hidden-accessible")) return;
        return original.call(this);
    };
})();

function textoCombo(texto) {
    return window.SGHI18n ? window.SGHI18n.traducir(texto) : texto;
}

function limpiarContenedorSelect2(select) {
    var hermano = select.nextElementSibling;
    while (hermano && hermano.classList && hermano.classList.contains("select2-container")) {
        var eliminar = hermano;
        hermano = hermano.nextElementSibling;
        eliminar.remove();
    }
}

function padreDesplegable(select) {
    if (typeof window.jQuery === "undefined") return null;
    var $ = window.jQuery;
    var panel = document.getElementById("panel-lateral");
    if (panel && panel.contains(select)) return $(panel);
    var padre = $(select).closest(
        ".seguridad-menus-perfil__selector, .campo, .modulo, .censo-qr-habitacion-selector, form"
    );
    if (!padre.length) padre = $("#panel-cuerpo");
    if (!padre.length) padre = $("#panel-lateral");
    if (!padre.length) padre = $(document.body);
    return padre;
}

function enlazarBloqueosSelectNativo(select) {
    if (select._sghComboBloqueoNativo) return;
    function bloquear(evento) {
        evento.preventDefault();
        evento.stopPropagation();
    }
    select._sghComboBloqueoNativo = bloquear;
    select.addEventListener("mousedown", bloquear, true);
    select.addEventListener("click", bloquear, true);
    select.addEventListener("pointerdown", bloquear, true);
    select.setAttribute("tabindex", "-1");
    select.setAttribute("aria-hidden", "true");
}

function quitarBloqueosSelectNativo(select) {
    if (select._sghComboBloqueoNativo) {
        select.removeEventListener("mousedown", select._sghComboBloqueoNativo, true);
        select.removeEventListener("click", select._sghComboBloqueoNativo, true);
        select.removeEventListener("pointerdown", select._sghComboBloqueoNativo, true);
        select._sghComboBloqueoNativo = null;
    }
    select.removeAttribute("aria-hidden");
}

export function marcarComboBuscable(select) {
    if (!select) return;
    select.classList.add("selector-buscable");
    select.setAttribute("data-sgh-combo", "1");
}

/** @deprecated use debeUsarCombo */
export function selectUsaSelect2(select) {
    return debeUsarCombo(select);
}

export function debeUsarCombo(select) {
    if (!select || select.tagName !== "SELECT") return false;
    if (select.dataset.select2Ajax === "1") return false;
    return select.classList.contains("selector-buscable")
        || select.getAttribute("data-sgh-combo") === "1";
}

export function destruirCombo(select) {
    if (!select || typeof window.jQuery === "undefined" || !window.jQuery.fn.select2) return;
    var $el = window.jQuery(select);
    if ($el.hasClass("select2-hidden-accessible")) {
        try { $el.select2("close"); } catch (ignorar) { /* sin instancia */ }
        try { $el.select2("destroy"); } catch (ignorar) { /* inconsistente */ }
    }
    limpiarContenedorSelect2(select);
    quitarBloqueosSelectNativo(select);
}

function enlazarEventosCombo($el, select) {
    $el.off("select2:select.sghCombo select2:unselect.sghCombo select2:open.sghCombo");
    $el.on("select2:select.sghCombo select2:unselect.sghCombo", function () {
        select.dispatchEvent(new Event("change", { bubbles: true }));
    });
    $el.on("select2:open.sghCombo", function () {
        select.blur();
        window.setTimeout(function () {
            var instancia = $el.data("select2");
            if (!instancia || !instancia.$dropdown) return;
            var busqueda = instancia.$dropdown.find(".select2-search__field");
            if (busqueda.length) busqueda.trigger("focus");
        }, 0);
    });
}

export function montarCombo(select, opciones) {
    if (!select || typeof window.jQuery === "undefined" || !window.jQuery.fn.select2) return;
    if (!debeUsarCombo(select)) return;
    marcarComboBuscable(select);
    var valor = select.value;
    destruirCombo(select);
    var $el = window.jQuery(select);
    var extra = opciones || {};
    $el.select2(Object.assign({
        width: "100%",
        minimumResultsForSearch: 0,
        placeholder: textoCombo(extra.placeholder || "Seleccione…"),
        allowClear: extra.allowClear === true,
        dropdownParent: padreDesplegable(select),
        language: {
            noResults: function () { return textoCombo("Sin resultados"); },
            searching: function () { return textoCombo("Buscando..."); }
        }
    }, extra));
    enlazarEventosCombo($el, select);
    enlazarBloqueosSelectNativo(select);
    if (valor != null && valor !== "") select.value = valor;
    $el.trigger("change.select2");
}

/**
 * Select2 con carga remota (filtro usuarios, etc.).
 * config: placeholder, minimumInputLength, allowClear, dropdownParent, ajax.transport(params, ok, fail)
 */
export function montarComboAjax(select, config) {
    if (!select || typeof window.jQuery === "undefined" || !window.jQuery.fn.select2) return;
    marcarComboBuscable(select);
    select.dataset.select2Ajax = "1";
    destruirCombo(select);
    var cfg = config || {};
    var $el = window.jQuery(select);
    $el.select2({
        width: "100%",
        allowClear: cfg.allowClear !== false,
        placeholder: textoCombo(cfg.placeholder || "Buscar…"),
        minimumInputLength: cfg.minimumInputLength != null ? cfg.minimumInputLength : 2,
        dropdownParent: cfg.dropdownParent || padreDesplegable(select),
        language: Object.assign({
            inputTooShort: function (args) {
                var min = args.minimum != null ? args.minimum : (cfg.minimumInputLength || 0);
                return min > 0
                    ? textoCombo("Escriba al menos " + min + " caracteres")
                    : textoCombo("Escriba para buscar");
            },
            searching: function () { return textoCombo("Buscando…"); },
            noResults: function () { return textoCombo("Sin resultados"); }
        }, cfg.language || {}),
        ajax: Object.assign({
            delay: cfg.delay || 350,
            data: cfg.ajaxData || function (params) {
                return { term: params.term || "", page: params.page || 1 };
            },
            transport: cfg.transport,
            processResults: cfg.processResults || function (data) { return data; }
        }, cfg.paginacion ? { pagination: true } : {})
    });
    enlazarEventosCombo($el, select);
    enlazarBloqueosSelectNativo(select);
}

export function llenarOpciones(select, opciones, vacio) {
    if (!select) return;
    var valorPrevio = select.value;
    destruirCombo(select);
    select.replaceChildren();
    if (vacio !== false) {
        var todos = document.createElement("option");
        todos.value = "";
        if (vacio === true) todos.textContent = "Todos";
        else if (typeof vacio === "string") todos.textContent = vacio;
        else todos.textContent = "Seleccione";
        select.append(todos);
    }
    (opciones || []).forEach(function (op) {
        var item = document.createElement("option");
        item.value = String(op.value);
        item.textContent = op.text;
        if (op.padre != null && op.padre !== "") item.dataset.padre = String(op.padre);
        select.append(item);
    });
    select._opciones = opciones || [];
    if (valorPrevio && Array.from(select.options).some(function (o) { return o.value === valorPrevio; })) {
        select.value = valorPrevio;
    }
}

export function actualizarCombo(select, opciones, vacio) {
    if (!select) return;
    if (opciones !== undefined) llenarOpciones(select, opciones, vacio === undefined ? false : vacio);
    if (debeUsarCombo(select)) montarCombo(select);
    else if (select.classList.contains("selector-buscable")) montarCombo(select);
}

export function repoblarOpcionesIdEtiqueta(select, filas, valorSeleccionado, configMontar) {
    if (!select) return;
    marcarComboBuscable(select);
    destruirCombo(select);
    select.replaceChildren();
    var vacio = document.createElement("option");
    vacio.value = "";
    vacio.textContent = (configMontar && configMontar.textoVacio) || "Seleccione…";
    select.appendChild(vacio);
    (filas || []).forEach(function (f) {
        var op = document.createElement("option");
        op.value = String(f.id);
        op.textContent = f.etiqueta || f.nombre || String(f.id);
        select.appendChild(op);
    });
    if (valorSeleccionado) select.value = String(valorSeleccionado);
    montarCombo(select, configMontar);
}

export function destruirCombosEn(contenedor) {
    if (!contenedor) return;
    contenedor.querySelectorAll("select.selector-buscable, select[data-sgh-combo='1']").forEach(destruirCombo);
}

export function inicializarCombosEn(contenedor) {
    if (!contenedor) return;
    destruirCombosEn(contenedor);
    contenedor.querySelectorAll("select.selector-buscable, select[data-sgh-combo='1']").forEach(function (select) {
        if (select.dataset.select2Ajax === "1") return;
        montarCombo(select);
    });
}

export function sincronizarComboHabilitado(select, habilitado) {
    if (!select) return;
    if (typeof window.jQuery !== "undefined" && window.jQuery.fn.select2) {
        var elemento = window.jQuery(select);
        if (elemento.hasClass("select2-hidden-accessible")) {
            elemento.prop("disabled", !habilitado).trigger("change.select2");
            return;
        }
    }
    select.disabled = !habilitado;
}