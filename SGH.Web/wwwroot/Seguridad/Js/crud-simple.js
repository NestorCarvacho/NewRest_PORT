import { crearApi } from "/js/core/api.js";
import { cargarCatalogo, inicializarSelect2, poblarSelect } from "./catalogos-seguridad.js";

var panel = document.querySelector(".seguridad-panel[data-mid]");
if (!panel) throw new Error("Panel de seguridad no encontrado.");

var api = crearApi();
var rutaMid = panel.dataset.mid;
var usaCatalogos = panel.dataset.usaCatalogos === "1";
var tabla = panel.querySelector("[data-tabla-lista] tbody");
var modal = document.querySelector("[data-modal-form]");
var form = modal?.querySelector("form");
var titulo = modal?.querySelector("[data-modal-titulo]");
var opcionActual = "crear";

function aviso(mensaje, error) {
    var el = document.querySelector(".avisos-modulo");
    if (!el) return;
    el.textContent = mensaje || "";
    el.classList.toggle("avisos-modulo--error", !!error);
    el.hidden = !mensaje;
}

function escapeHtml(t) {
    var d = document.createElement("div");
    d.textContent = t == null ? "" : String(t);
    return d.innerHTML;
}

function filaAsignacion(f) {
    var tr = document.createElement("tr");
    var usuario = escapeHtml((f.usuarioNombre || "") + " " + (f.usuarioApellidos || ""));
    tr.innerHTML =
        "<td>" + usuario + "<br><small>" + escapeHtml(f.usuarioRut) + "</small></td>" +
        "<td>" + escapeHtml(f.perfilNombre || f.perfilId) + "</td>" +
        "<td>" + f.campamentoId + "</td>" +
        "<td>" + (f.isActive === false ? "No" : "Sí") + "</td>" +
        '<td><button type="button" class="boton" data-editar="' + f.id + '">Editar</button></td>';
    return tr;
}

function filaMenu(f) {
    var tr = document.createElement("tr");
    tr.innerHTML =
        "<td>" + f.id + "</td>" +
        "<td>" + escapeHtml(f.nombre) + "</td>" +
        "<td>" + escapeHtml(f.link) + "</td>" +
        "<td>" + escapeHtml(f.ubicacion) + "</td>" +
        '<td><button type="button" class="boton" data-editar="' + f.id + '">Editar</button></td>';
    return tr;
}

function filaPolitica(f) {
    var tr = document.createElement("tr");
    tr.innerHTML =
        "<td>" + f.id + "</td>" +
        "<td>" + escapeHtml(f.nombre) + "</td>" +
        "<td>" + escapeHtml(f.version) + "</td>" +
        '<td><button type="button" class="boton" data-editar="' + f.id + '">Editar</button></td>';
    return tr;
}

function filaGenerica(f) {
    var tr = document.createElement("tr");
    var nombre = f.nombre || f.descripcion || "";
    var id = f.id;
    tr.innerHTML =
        "<td>" + id + "</td>" +
        "<td>" + escapeHtml(nombre) + "</td>" +
        "<td>" + (f.isActive === false ? "No" : "Sí") + "</td>" +
        '<td><button type="button" class="boton" data-editar="' + id + '">Editar</button></td>';
    return tr;
}

function listar() {
    return api.enviar(rutaMid, { opcion: "listar" }).then(function (filas) {
        tabla.replaceChildren();
        var entidad = panel.dataset.entidad;
        (filas || []).forEach(function (f) {
            if (usaCatalogos) tabla.appendChild(filaAsignacion(f));
            else if (entidad === "menu") tabla.appendChild(filaMenu(f));
            else if (entidad === "politica") tabla.appendChild(filaPolitica(f));
            else tabla.appendChild(filaGenerica(f));
        });
        tabla.querySelectorAll("[data-editar]").forEach(function (btn) {
            btn.addEventListener("click", function () { abrirEditar(parseInt(btn.dataset.editar, 10)); });
        });
    }).catch(function (e) { aviso(e.message, true); });
}

function cargarSelectCatalogo(select) {
    var op = select.dataset.catalogo;
    if (!op) return Promise.resolve();
    var extra = op === "catalogousuarios"
        ? { texto: document.getElementById("pu-buscar-usuario")?.value || "" }
        : {};
    return cargarCatalogo(rutaMid, op, extra).then(function (filas) {
        var valor = select.value;
        poblarSelect(select, filas, valor);
        inicializarSelect2(select, { placeholder: "Seleccione…" });
    });
}

function cargarCombos() {
    if (!usaCatalogos || !form) return Promise.resolve();
  return Promise.all(
        Array.from(form.querySelectorAll("[data-catalogo]")).map(cargarSelectCatalogo)
    );
}

function abrirNuevo() {
    opcionActual = "crear";
    titulo.textContent = "Nuevo";
    form.reset();
    form.querySelector("[name=id]").value = "";
    cargarCombos().then(function () { modal.showModal(); }).catch(function (e) { aviso(e.message, true); });
}

function abrirEditar(id) {
    opcionActual = "editar";
    Promise.all([
        cargarCombos(),
        api.enviar(rutaMid, { opcion: "obtener", id: id })
    ]).then(function (resultados) {
        var f = resultados[1];
        titulo.textContent = "Editar";
        form.querySelector("[name=id]").value = f.id;
        var nombre = form.querySelector("[name=nombre]");
        if (nombre) nombre.value = f.nombre || "";
        var desc = form.querySelector("[name=descripcion]");
        if (desc) desc.value = f.descripcion || "";
        var texto = form.querySelector("[name=texto]");
        if (texto) texto.value = f.texto || "";
        var version = form.querySelector("[name=version]");
        if (version) version.value = f.version || "";
        var link = form.querySelector("[name=link]");
        if (link) link.value = f.link || "";
        var padre = form.querySelector("[name=padreId]");
        if (padre) padre.value = f.padreId || "";
        var ubicacion = form.querySelector("[name=ubicacion]");
        if (ubicacion) ubicacion.value = f.ubicacion || "";
        var orden = form.querySelector("[name=orden]");
        if (orden) orden.value = f.orden != null ? f.orden : "";
        var u = form.querySelector("[name=usuarioId]");
        if (u) { u.value = String(f.usuarioId); window.jQuery(u).trigger("change"); }
        var p = form.querySelector("[name=perfilId]");
        if (p) { p.value = String(f.perfilId); window.jQuery(p).trigger("change"); }
        var c = form.querySelector("[name=campamentoId]");
        if (c) { c.value = String(f.campamentoId); window.jQuery(c).trigger("change"); }
        var inactivo = form.querySelector("[name=inactivo]");
        if (inactivo) inactivo.checked = f.isActive === false;
        modal.showModal();
    }).catch(function (e) { aviso(e.message, true); });
}

document.getElementById("pu-buscar-usuario")?.addEventListener("input", function () {
    var select = document.getElementById("pu-usuario-id");
    if (!select) return;
    cargarSelectCatalogo(select).catch(function (e) { aviso(e.message, true); });
});

form?.addEventListener("submit", function (ev) {
    ev.preventDefault();
    var payload = { opcion: opcionActual };
    new FormData(form).forEach(function (valor, clave) {
        if (clave === "id" && !valor) return;
        if (clave === "inactivo") { payload.inactivo = true; return; }
        payload[clave] = valor;
    });
    if (opcionActual === "editar") payload.id = parseInt(form.querySelector("[name=id]").value, 10);
    api.enviar(rutaMid, payload).then(function (res) {
        modal.close();
        aviso(res.mensaje || "Guardado.", false);
        listar();
    }).catch(function (e) { aviso(e.message, true); });
});

panel.querySelector("[data-accion=nuevo]")?.addEventListener("click", abrirNuevo);
listar();