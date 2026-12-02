import { crearApi } from "/js/core/api.js";

var panel = document.querySelector(".seguridad-panel[data-mid]");
if (!panel) throw new Error("Panel UN no encontrado.");

var api = crearApi();
var rutaMid = panel.dataset.mid;
var tabla = panel.querySelector("[data-tabla-lista] tbody");
var modal = document.querySelector("[data-modal-form]");
var form = modal?.querySelector("form");
var titulo = modal?.querySelector("[data-modal-titulo]");
var filtroNombre = panel.querySelector("[data-filtro-nombre]");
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

function listar() {
    return api.enviar(rutaMid, {
        opcion: "listar",
        nombre: filtroNombre?.value || ""
    }).then(function (filas) {
        tabla.replaceChildren();
        (filas || []).forEach(function (f) {
            var tr = document.createElement("tr");
            tr.innerHTML =
                "<td>" + f.id + "</td>" +
                "<td>" + escapeHtml(f.nombre) + "</td>" +
                "<td>" + (f.isActive === false ? "No" : "Sí") + "</td>" +
                '<td><button type="button" class="boton" data-editar="' + f.id + '">Editar</button> ' +
                '<button type="button" class="boton" data-eliminar="' + f.id + '">Eliminar</button></td>';
            tabla.appendChild(tr);
        });
        tabla.querySelectorAll("[data-editar]").forEach(function (btn) {
            btn.addEventListener("click", function () { abrirEditar(parseInt(btn.dataset.editar, 10)); });
        });
        tabla.querySelectorAll("[data-eliminar]").forEach(function (btn) {
            btn.addEventListener("click", function () { eliminar(parseInt(btn.dataset.eliminar, 10)); });
        });
    });
}

function abrirNuevo() {
    opcionActual = "crear";
    titulo.textContent = "Nueva unidad";
    form.reset();
    form.querySelector("[name=id]").value = "0";
    modal.showModal();
}

function abrirEditar(id) {
    opcionActual = "editar";
    titulo.textContent = "Editar unidad";
    api.enviar(rutaMid, { opcion: "obtener", id: id }).then(function (item) {
        form.querySelector("[name=id]").value = item.id;
        form.querySelector("[name=nombre]").value = item.nombre || "";
        form.querySelector("[name=inactivo]").checked = item.isActive === false;
        modal.showModal();
    }).catch(function (e) { aviso(e.message, true); });
}

function eliminar(id) {
    if (!window.confirm("¿Eliminar unidad de negocio " + id + "?")) return;
    api.enviar(rutaMid, { opcion: "eliminar", id: id }).then(function () {
        aviso("Unidad eliminada.");
        listar().catch(function (e) { aviso(e.message, true); });
    }).catch(function (e) { aviso(e.message, true); });
}

function guardar(evt) {
    evt.preventDefault();
    api.enviar(rutaMid, {
        opcion: opcionActual,
        id: parseInt(form.querySelector("[name=id]").value || "0", 10),
        nombre: form.querySelector("[name=nombre]").value,
        inactivo: form.querySelector("[name=inactivo]").checked
    }).then(function () {
        modal.close();
        aviso(opcionActual === "crear" ? "Unidad creada." : "Unidad actualizada.");
        listar().catch(function (e) { aviso(e.message, true); });
    }).catch(function (e) { aviso(e.message, true); });
}

panel.querySelector("[data-accion=nuevo]")?.addEventListener("click", abrirNuevo);
panel.querySelector("[data-accion=buscar]")?.addEventListener("click", function () {
    listar().catch(function (e) { aviso(e.message, true); });
});
form?.addEventListener("submit", guardar);
modal?.querySelector("[value=cancel]")?.addEventListener("click", function () { modal.close(); });

listar().catch(function (e) { aviso(e.message, true); });