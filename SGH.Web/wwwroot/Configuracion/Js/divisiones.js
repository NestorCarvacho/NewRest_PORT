import { crearApi } from "/js/core/api.js";

var panel = document.querySelector(".seguridad-panel[data-mid]");
if (!panel) throw new Error("Panel divisiones no encontrado.");

var api = crearApi();
var rutaMid = panel.dataset.mid;
var tabla = panel.querySelector("[data-tabla-lista] tbody");
var modal = document.querySelector("[data-modal-form]");
var form = modal?.querySelector("form");
var titulo = modal?.querySelector("[data-modal-titulo]");
var filtroUnidad = panel.querySelector("[data-filtro-unidad]");
var selectUnidad = form?.querySelector("[data-select-unidad]");
var filtroNombre = panel.querySelector("[data-filtro-nombre]");
var opcionActual = "crear";
var unidadesMap = {};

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

function rellenarUnidades(unidades) {
    unidadesMap = {};
    [filtroUnidad, selectUnidad].forEach(function (sel) {
        if (!sel) return;
        var vacias = sel === selectUnidad ? 1 : 1;
        while (sel.options.length > vacias) sel.remove(vacias);
    });
    (unidades || []).forEach(function (u) {
        unidadesMap[u.id] = u.nombre;
        if (filtroUnidad) {
            var optF = document.createElement("option");
            optF.value = u.id;
            optF.textContent = u.nombre;
            filtroUnidad.appendChild(optF);
        }
        if (selectUnidad) {
            var opt = document.createElement("option");
            opt.value = u.id;
            opt.textContent = u.nombre;
            selectUnidad.appendChild(opt);
        }
    });
}

function cargarCatalogo() {
    return api.enviar(rutaMid, { opcion: "catalogo" }).then(function (unidades) {
        rellenarUnidades(unidades);
    });
}

function listar() {
    var unidad = filtroUnidad?.value || "";
    return api.enviar(rutaMid, {
        opcion: "listar",
        unidadNegocioId: unidad ? parseInt(unidad, 10) : null,
        nombre: filtroNombre?.value || ""
    }).then(function (filas) {
        tabla.replaceChildren();
        (filas || []).forEach(function (f) {
            var unidadNombre = f.unidadNegocioNombre || unidadesMap[f.unidadNegocioId] || f.unidadNegocioId;
            var tr = document.createElement("tr");
            tr.innerHTML =
                "<td>" + f.id + "</td>" +
                "<td>" + escapeHtml(f.nombre) + "</td>" +
                "<td>" + escapeHtml(unidadNombre) + "</td>" +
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
    titulo.textContent = "Nueva división";
    cargarCatalogo().then(function () {
        form.reset();
        form.querySelector("[name=id]").value = "0";
        modal.showModal();
    }).catch(function (e) { aviso(e.message, true); });
}

function abrirEditar(id) {
    opcionActual = "editar";
    titulo.textContent = "Editar división";
    Promise.all([cargarCatalogo(), api.enviar(rutaMid, { opcion: "obtener", id: id })]).then(function (res) {
        var item = res[1];
        form.querySelector("[name=id]").value = item.id;
        form.querySelector("[name=nombre]").value = item.nombre || "";
        form.querySelector("[name=unidadNegocioId]").value = item.unidadNegocioId;
        form.querySelector("[name=inactivo]").checked = item.isActive === false;
        modal.showModal();
    }).catch(function (e) { aviso(e.message, true); });
}

function eliminar(id) {
    if (!window.confirm("¿Eliminar división " + id + "?")) return;
    api.enviar(rutaMid, { opcion: "eliminar", id: id }).then(function () {
        aviso("División eliminada.");
        listar().catch(function (e) { aviso(e.message, true); });
    }).catch(function (e) { aviso(e.message, true); });
}

function guardar(evt) {
    evt.preventDefault();
    api.enviar(rutaMid, {
        opcion: opcionActual,
        id: parseInt(form.querySelector("[name=id]").value || "0", 10),
        nombre: form.querySelector("[name=nombre]").value,
        unidadNegocioId: parseInt(form.querySelector("[name=unidadNegocioId]").value, 10),
        inactivo: form.querySelector("[name=inactivo]").checked
    }).then(function () {
        modal.close();
        aviso(opcionActual === "crear" ? "División creada." : "División actualizada.");
        listar().catch(function (e) { aviso(e.message, true); });
    }).catch(function (e) { aviso(e.message, true); });
}

panel.querySelector("[data-accion=nuevo]")?.addEventListener("click", abrirNuevo);
panel.querySelector("[data-accion=buscar]")?.addEventListener("click", function () {
    listar().catch(function (e) { aviso(e.message, true); });
});
form?.addEventListener("submit", guardar);
modal?.querySelector("[value=cancel]")?.addEventListener("click", function () { modal.close(); });

cargarCatalogo().then(function () {
    return listar();
}).catch(function (e) { aviso(e.message, true); });