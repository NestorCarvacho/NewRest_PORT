import { crearApi } from "/js/core/api.js";

var panel = document.querySelector(".seguridad-panel[data-mid]");
if (!panel) throw new Error("Panel departamentos no encontrado.");

var api = crearApi();
var rutaMid = panel.dataset.mid;
var tabla = panel.querySelector("[data-tabla-lista] tbody");
var modal = document.querySelector("[data-modal-form]");
var form = modal?.querySelector("form");
var titulo = modal?.querySelector("[data-modal-titulo]");
var filtroUnidad = panel.querySelector("[data-filtro-unidad]");
var filtroDivision = panel.querySelector("[data-filtro-division]");
var selectUnidad = form?.querySelector("[data-select-unidad]");
var selectDivision = form?.querySelector("[data-select-division]");
var opcionActual = "crear";
var unidadesMap = {};
var divisionesMap = {};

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
        while (sel.options.length > 1) sel.remove(1);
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

function rellenarDivisionesEn(select, divisiones, conservarPrimera) {
    if (!select) return;
    var desde = conservarPrimera ? 1 : 0;
    while (select.options.length > desde) select.remove(desde);
    (divisiones || []).forEach(function (d) {
        divisionesMap[d.id] = d.nombre;
        var opt = document.createElement("option");
        opt.value = d.id;
        opt.textContent = d.nombre;
        select.appendChild(opt);
    });
}

function cargarCatalogo() {
    return api.enviar(rutaMid, { opcion: "catalogo" }).then(function (unidades) {
        rellenarUnidades(unidades);
    });
}

function cargarDivisionesFiltro(unidadId) {
    return api.enviar(rutaMid, {
        opcion: "divisiones",
        unidadNegocioId: unidadId ? parseInt(unidadId, 10) : null
    }).then(function (divisiones) {
        rellenarDivisionesEn(filtroDivision, divisiones, true);
    });
}

function cargarDivisionesForm(unidadId) {
    return api.enviar(rutaMid, {
        opcion: "divisiones",
        unidadNegocioId: unidadId ? parseInt(unidadId, 10) : null
    }).then(function (divisiones) {
        rellenarDivisionesEn(selectDivision, divisiones, true);
    });
}

function listar() {
    var unidad = filtroUnidad?.value || "";
    var division = filtroDivision?.value || "";
    return api.enviar(rutaMid, {
        opcion: "listar",
        unidadNegocioId: unidad ? parseInt(unidad, 10) : null,
        divisionId: division ? parseInt(division, 10) : null
    }).then(function (filas) {
        tabla.replaceChildren();
        (filas || []).forEach(function (f) {
            var divNombre = f.divisionNombre || divisionesMap[f.divisionId] || f.divisionId;
            var unidadNombre = f.unidadNegocioNombre || unidadesMap[f.unidadNegocioId] || f.unidadNegocioId || "";
            var tr = document.createElement("tr");
            tr.innerHTML =
                "<td>" + f.id + "</td>" +
                "<td>" + escapeHtml(f.nombre) + "</td>" +
                "<td>" + escapeHtml(divNombre) + "</td>" +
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
    titulo.textContent = "Nuevo departamento";
    cargarCatalogo().then(function () {
        form.reset();
        form.querySelector("[name=id]").value = "0";
        rellenarDivisionesEn(selectDivision, [], true);
        modal.showModal();
    }).catch(function (e) { aviso(e.message, true); });
}

function abrirEditar(id) {
    opcionActual = "editar";
    titulo.textContent = "Editar departamento";
    Promise.all([
        cargarCatalogo(),
        api.enviar(rutaMid, { opcion: "obtener", id: id })
    ]).then(function (res) {
        var item = res[1];
        form.querySelector("[name=id]").value = item.id;
        form.querySelector("[name=nombre]").value = item.nombre || "";
        form.querySelector("[name=inactivo]").checked = item.isActive === false;
        return api.enviar(rutaMid, { opcion: "divisiones" }).then(function (todas) {
            var filaDiv = (todas || []).find(function (d) { return d.id === item.divisionId; });
            var unidadId = filaDiv && filaDiv.unidadNegocioId;
            if (unidadId && selectUnidad) {
                selectUnidad.value = unidadId;
                return cargarDivisionesForm(unidadId).then(function () {
                    if (selectDivision) selectDivision.value = item.divisionId;
                });
            }
            if (selectDivision) selectDivision.value = item.divisionId;
        });
    }).then(function () {
        modal.showModal();
    }).catch(function (e) { aviso(e.message, true); });
}

function eliminar(id) {
    if (!window.confirm("¿Eliminar departamento " + id + "?")) return;
    api.enviar(rutaMid, { opcion: "eliminar", id: id }).then(function () {
        aviso("Departamento eliminado.");
        listar().catch(function (e) { aviso(e.message, true); });
    }).catch(function (e) { aviso(e.message, true); });
}

function guardar(evt) {
    evt.preventDefault();
    api.enviar(rutaMid, {
        opcion: opcionActual,
        id: parseInt(form.querySelector("[name=id]").value || "0", 10),
        nombre: form.querySelector("[name=nombre]").value,
        divisionId: parseInt(form.querySelector("[name=divisionId]").value, 10),
        inactivo: form.querySelector("[name=inactivo]").checked
    }).then(function () {
        modal.close();
        aviso(opcionActual === "crear" ? "Departamento creado." : "Departamento actualizado.");
        listar().catch(function (e) { aviso(e.message, true); });
    }).catch(function (e) { aviso(e.message, true); });
}

panel.querySelector("[data-accion=nuevo]")?.addEventListener("click", abrirNuevo);
panel.querySelector("[data-accion=buscar]")?.addEventListener("click", function () {
    listar().catch(function (e) { aviso(e.message, true); });
});
form?.addEventListener("submit", guardar);
modal?.querySelector("[value=cancel]")?.addEventListener("click", function () { modal.close(); });

filtroUnidad?.addEventListener("change", function () {
    cargarDivisionesFiltro(filtroUnidad.value).catch(function (e) { aviso(e.message, true); });
});
selectUnidad?.addEventListener("change", function () {
    cargarDivisionesForm(selectUnidad.value).catch(function (e) { aviso(e.message, true); });
});

cargarCatalogo().then(function () {
    return listar();
}).catch(function (e) { aviso(e.message, true); });