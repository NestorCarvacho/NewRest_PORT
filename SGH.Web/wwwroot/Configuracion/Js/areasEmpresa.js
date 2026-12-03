import { crearApi } from "/js/core/api.js";

var panel = document.querySelector(".seguridad-panel[data-mid]");
if (!panel) throw new Error("Panel áreas no encontrado.");

var api = crearApi();
var rutaMid = panel.dataset.mid;
var tabla = panel.querySelector("[data-tabla-lista] tbody");
var modal = document.querySelector("[data-modal-form]");
var form = modal?.querySelector("form");
var titulo = modal?.querySelector("[data-modal-titulo]");
var filtroEmpresa = panel.querySelector("[data-filtro-empresa]");
var filtroNombre = panel.querySelector("[data-filtro-nombre]");
var selectEmpresa = form?.querySelector("[data-select-empresa]");
var selectTurno = form?.querySelector("[data-select-turno]");
var opcionActual = "crear";
var empresasMap = {};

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

function rellenarEmpresas(empresas) {
    empresasMap = {};
    [filtroEmpresa, selectEmpresa].forEach(function (sel) {
        if (!sel) return;
        while (sel.options.length > 1) sel.remove(1);
    });
    (empresas || []).forEach(function (e) {
        empresasMap[e.id] = e.nombre;
        var etiqueta = e.rut ? e.nombre + " (" + e.rut + ")" : e.nombre;
        if (filtroEmpresa) {
            var optF = document.createElement("option");
            optF.value = e.id;
            optF.textContent = etiqueta;
            filtroEmpresa.appendChild(optF);
        }
        if (selectEmpresa) {
            var opt = document.createElement("option");
            opt.value = e.id;
            opt.textContent = etiqueta;
            selectEmpresa.appendChild(opt);
        }
    });
}

function rellenarTurnos(turnos) {
    if (!selectTurno) return;
    while (selectTurno.options.length > 1) selectTurno.remove(1);
    (turnos || []).forEach(function (t) {
        var opt = document.createElement("option");
        opt.value = t.id;
        opt.textContent = t.nombre;
        selectTurno.appendChild(opt);
    });
}

function cargarCatalogo() {
    return api.enviar(rutaMid, { opcion: "catalogo" }).then(function (data) {
        rellenarEmpresas(data.empresas);
        rellenarTurnos(data.turnos);
    });
}

function listar() {
    var empresa = filtroEmpresa?.value || "";
    return api.enviar(rutaMid, {
        opcion: "listar",
        empresaId: empresa ? parseInt(empresa, 10) : null,
        nombre: filtroNombre?.value || ""
    }).then(function (filas) {
        tabla.replaceChildren();
        (filas || []).forEach(function (f) {
            var empresaNombre = f.empresaNombre || empresasMap[f.empresaId] || f.empresaId;
            var tr = document.createElement("tr");
            tr.innerHTML =
                "<td>" + f.id + "</td>" +
                "<td>" + escapeHtml(f.nombre) + "</td>" +
                "<td>" + escapeHtml(empresaNombre) + "</td>" +
                "<td>" + escapeHtml(f.turnoNombre || "—") + "</td>" +
                "<td>" + (f.asociadaMandanteSesion ? "Sí" : "No") + "</td>" +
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
    titulo.textContent = "Nueva área";
    cargarCatalogo().then(function () {
        form.reset();
        form.querySelector("[name=id]").value = "0";
        form.querySelector("[name=asociarMandante]").checked = true;
        modal.showModal();
    }).catch(function (e) { aviso(e.message, true); });
}

function abrirEditar(id) {
    opcionActual = "editar";
    titulo.textContent = "Editar área";
    Promise.all([cargarCatalogo(), api.enviar(rutaMid, { opcion: "obtener", id: id })]).then(function (res) {
        var item = res[1];
        form.querySelector("[name=id]").value = item.id;
        form.querySelector("[name=nombre]").value = item.nombre || "";
        form.querySelector("[name=empresaId]").value = item.empresaId;
        form.querySelector("[name=turnoId]").value = item.turnoId || "";
        form.querySelector("[name=inactivo]").checked = item.isActive === false;
        form.querySelector("[name=asociarMandante]").checked = item.asociadaMandanteSesion !== false;
        modal.showModal();
    }).catch(function (e) { aviso(e.message, true); });
}

function eliminar(id) {
    if (!window.confirm("¿Eliminar área " + id + "?")) return;
    api.enviar(rutaMid, { opcion: "eliminar", id: id }).then(function () {
        aviso("Área eliminada.");
        listar().catch(function (e) { aviso(e.message, true); });
    }).catch(function (e) { aviso(e.message, true); });
}

function guardar(evt) {
    evt.preventDefault();
    var turnoVal = form.querySelector("[name=turnoId]").value;
    api.enviar(rutaMid, {
        opcion: opcionActual,
        id: parseInt(form.querySelector("[name=id]").value || "0", 10),
        nombre: form.querySelector("[name=nombre]").value,
        empresaId: parseInt(form.querySelector("[name=empresaId]").value, 10),
        turnoId: turnoVal ? parseInt(turnoVal, 10) : null,
        inactivo: form.querySelector("[name=inactivo]").checked,
        sinAsociarMandante: !form.querySelector("[name=asociarMandante]").checked
    }).then(function () {
        modal.close();
        aviso(opcionActual === "crear" ? "Área creada." : "Área actualizada.");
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