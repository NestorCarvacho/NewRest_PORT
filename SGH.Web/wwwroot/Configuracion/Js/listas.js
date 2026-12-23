import { crearApi } from "/js/core/api.js";
import {
    botonesFilaAcciones,
    crearDataTableMaestros,
    enlazarAccionesTabla,
    enlazarBarraMaestros
} from "/js/core/maestros-pagina.js";

var panel = document.querySelector(".modulo-maestros[data-mid]");
if (!panel) throw new Error("Panel de listas no encontrado.");

var api = crearApi();
var rutaMid = panel.dataset.mid;
var idTablaInicial = parseInt(panel.dataset.idTabla || "5", 10);
var formFiltros = panel.querySelector("form.formulario-filtros-modulo");
var selectCatalogo = formFiltros?.querySelector("[data-catalogo-lista]");
var tablaEl = panel.querySelector("[data-tabla-lista]");
var modal = document.querySelector("[data-modal-form]");
var form = modal?.querySelector("form");
var titulo = modal?.querySelector("[data-modal-titulo]");
var btnNuevo = panel.querySelector("[data-accion=nuevo]");
var campoValor1 = form?.querySelector("[data-valor1]");
var opcionActual = "crear";
var idTablaActual = idTablaInicial;
var catalogoEditable = false;
var dataTable = crearDataTableMaestros(tablaEl, 1);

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

function idTablaSeleccionado() {
    return parseInt(selectCatalogo?.value || "0", 10);
}

function cargarCatalogos() {
    return api.enviar(rutaMid, { opcion: "listarCatalogos" }).then(function (filas) {
        if (!selectCatalogo) return;
        selectCatalogo.replaceChildren();
        (filas || []).forEach(function (c) {
            var opt = document.createElement("option");
            opt.value = c.idTabla;
            var texto = (c.descripcion || c.valor1 || "") + " (Id " + c.idTabla + ")";
            opt.textContent = texto;
            selectCatalogo.appendChild(opt);
        });
        if (selectCatalogo.options.length === 0) {
            var vacio = document.createElement("option");
            vacio.value = "";
            vacio.textContent = "Sin catálogos";
            selectCatalogo.appendChild(vacio);
            return;
        }
        var existe = Array.from(selectCatalogo.options).some(function (o) {
            return parseInt(o.value, 10) === idTablaInicial;
        });
        selectCatalogo.value = existe ? String(idTablaInicial) : selectCatalogo.options[0].value;
        idTablaActual = idTablaSeleccionado();
    });
}

function listarItems() {
    idTablaActual = idTablaSeleccionado();
    if (idTablaActual <= 0) return Promise.resolve();
    return api.enviar(rutaMid, { opcion: "listar", idTabla: idTablaActual }).then(function (filas) {
        var algunoEditable = false;
        if (!dataTable) {
            var tbody = tablaEl.querySelector("tbody");
            tbody.replaceChildren();
            (filas || []).forEach(function (f) {
                if (f.isEditable) algunoEditable = true;
                var tr = document.createElement("tr");
                tr.innerHTML = filaHtml(f);
                tbody.appendChild(tr);
            });
        } else {
            dataTable.clear();
            (filas || []).forEach(function (f) {
                if (f.isEditable) algunoEditable = true;
                var acciones = f.isEditable
                    ? botonesFilaAcciones(
                        { valor: f.valor1, texto: "Editar", dataset: { tipo: f.tipo || "Detalle" } },
                        { valor: f.valor1, texto: "Eliminar", dataset: { tipo: f.tipo || "Detalle" } }
                    )
                    : "";
                dataTable.row.add([
                    acciones,
                    escapeHtml(f.valor1),
                    escapeHtml(f.descripcion),
                    f.orden != null ? f.orden : "",
                    f.isEditable ? "Sí" : "No"
                ]);
            });
            dataTable.draw();
        }
        catalogoEditable = algunoEditable;
        if (btnNuevo) btnNuevo.hidden = !catalogoEditable;
    });
}

function filaHtml(f) {
    var acciones = "";
    if (f.isEditable) {
        acciones = botonesFilaAcciones(
            { valor: f.valor1, texto: "Editar", dataset: { tipo: f.tipo || "Detalle" } },
            { valor: f.valor1, texto: "Eliminar", dataset: { tipo: f.tipo || "Detalle" } }
        );
    }
    return (
        "<td>" + acciones + "</td>" +
        "<td>" + escapeHtml(f.valor1) + "</td>" +
        "<td>" + escapeHtml(f.descripcion) + "</td>" +
        "<td>" + (f.orden != null ? f.orden : "") + "</td>" +
        "<td>" + (f.isEditable ? "Sí" : "No") + "</td>"
    );
}

function abrirNuevo() {
    if (!catalogoEditable) {
        aviso("Este catálogo no admite nuevos ítems editables.", true);
        return;
    }
    opcionActual = "crear";
    titulo.textContent = "Nuevo ítem";
    form.reset();
    form.querySelector("[name=id]").value = "0";
    form.querySelector("[name=tipo]").value = "Detalle";
    if (campoValor1) campoValor1.readOnly = false;
    modal.showModal();
}

function abrirEditar(valor1, tipo) {
    opcionActual = "editar";
    titulo.textContent = "Editar ítem";
    api.enviar(rutaMid, {
        opcion: "obtener",
        idTabla: idTablaActual,
        valor1: valor1,
        tipo: tipo || "Detalle"
    }).then(function (item) {
        form.querySelector("[name=id]").value = "0";
        form.querySelector("[name=tipo]").value = item.tipo || "Detalle";
        form.querySelector("[name=valor1]").value = item.valor1 || "";
        form.querySelector("[name=descripcion]").value = item.descripcion || "";
        form.querySelector("[name=orden]").value = item.orden != null ? item.orden : 0;
        if (campoValor1) campoValor1.readOnly = true;
        modal.showModal();
    }).catch(function (e) { aviso(e.message, true); });
}

function eliminarItem(valor1, tipo) {
    if (!window.confirm("¿Eliminar el ítem " + valor1 + "?")) return;
    api.enviar(rutaMid, {
        opcion: "eliminar",
        idTabla: idTablaActual,
        valor1: valor1,
        tipo: tipo || "Detalle"
    }).then(function () {
        aviso("Ítem eliminado.");
        listarItems().catch(function (e) { aviso(e.message, true); });
    }).catch(function (e) { aviso(e.message, true); });
}

function guardar(evt) {
    evt.preventDefault();
    var cuerpo = {
        opcion: opcionActual,
        idTabla: idTablaActual,
        id: parseInt(form.querySelector("[name=id]").value || "0", 10),
        tipo: form.querySelector("[name=tipo]").value || "Detalle",
        valor1: form.querySelector("[name=valor1]").value,
        descripcion: form.querySelector("[name=descripcion]").value,
        orden: parseInt(form.querySelector("[name=orden]").value || "0", 10)
    };
    api.enviar(rutaMid, cuerpo).then(function () {
        modal.close();
        aviso(opcionActual === "crear" ? "Ítem creado." : "Ítem actualizado.");
        listarItems().catch(function (e) { aviso(e.message, true); });
    }).catch(function (e) { aviso(e.message, true); });
}

enlazarBarraMaestros(panel, {
    actualizar: listarItems,
    aplicarFiltros: listarItems,
    nuevo: abrirNuevo,
    aviso: aviso
});

enlazarAccionesTabla(tablaEl, {
    editar: function (btn) {
        abrirEditar(btn.dataset.editar, btn.dataset.tipo);
    },
    eliminar: function (btn) {
        eliminarItem(btn.dataset.eliminar, btn.dataset.tipo);
    }
});

selectCatalogo?.addEventListener("change", function () {
    listarItems().catch(function (e) { aviso(e.message, true); });
});

form?.addEventListener("submit", guardar);
modal?.querySelector("[value=cancel]")?.addEventListener("click", function () { modal.close(); });

cargarCatalogos()
    .then(function () { return listarItems(); })
    .catch(function (e) { aviso(e.message, true); });