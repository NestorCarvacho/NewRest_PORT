import { crearApi } from "/js/core/api.js";

var panel = document.querySelector(".listas-maestras[data-mid]");
if (!panel) throw new Error("Panel de listas no encontrado.");

var api = crearApi();
var rutaMid = panel.dataset.mid;
var idTablaInicial = parseInt(panel.dataset.idTabla || "5", 10);
var selectCatalogo = panel.querySelector("[data-catalogo-lista]");
var tabla = panel.querySelector("[data-tabla-lista] tbody");
var modal = document.querySelector("[data-modal-form]");
var form = modal?.querySelector("form");
var titulo = modal?.querySelector("[data-modal-titulo]");
var btnNuevo = panel.querySelector("[data-accion=nuevo]");
var campoValor1 = form?.querySelector("[data-valor1]");
var opcionActual = "crear";
var idTablaActual = idTablaInicial;
var catalogoEditable = false;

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

function catalogoPermiteEdicion(cabecera) {
    if (!cabecera) return false;
    return String(cabecera.tipo || "").toLowerCase() !== "cabecera" || cabecera.isEditable !== false;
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
        tabla.replaceChildren();
        var algunoEditable = false;
        (filas || []).forEach(function (f) {
            if (f.isEditable) algunoEditable = true;
            var tr = document.createElement("tr");
            tr.innerHTML =
                "<td>" + escapeHtml(f.valor1) + "</td>" +
                "<td>" + escapeHtml(f.descripcion) + "</td>" +
                "<td>" + (f.orden != null ? f.orden : "") + "</td>" +
                "<td>" + (f.isEditable ? "Sí" : "No") + "</td>" +
                '<td class="listas-maestras__acciones"></td>';
            var tdAcc = tr.querySelector(".listas-maestras__acciones");
            if (f.isEditable) {
                var editar = document.createElement("button");
                editar.type = "button";
                editar.className = "boton";
                editar.textContent = "Editar";
                editar.dataset.editar = f.valor1;
                editar.dataset.tipo = f.tipo || "Detalle";
                tdAcc.appendChild(editar);
                var eliminar = document.createElement("button");
                eliminar.type = "button";
                eliminar.className = "boton";
                eliminar.textContent = "Eliminar";
                eliminar.dataset.eliminar = f.valor1;
                eliminar.dataset.tipo = f.tipo || "Detalle";
                tdAcc.appendChild(eliminar);
            }
            tabla.appendChild(tr);
        });
        catalogoEditable = algunoEditable;
        if (btnNuevo) {
            btnNuevo.hidden = !catalogoEditable;
        }
        tabla.querySelectorAll("[data-editar]").forEach(function (btn) {
            btn.addEventListener("click", function () {
                abrirEditar(btn.dataset.editar, btn.dataset.tipo);
            });
        });
        tabla.querySelectorAll("[data-eliminar]").forEach(function (btn) {
            btn.addEventListener("click", function () {
                eliminarItem(btn.dataset.eliminar, btn.dataset.tipo);
            });
        });
    });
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

btnNuevo?.addEventListener("click", abrirNuevo);
selectCatalogo?.addEventListener("change", function () {
    listarItems().catch(function (e) { aviso(e.message, true); });
});
form?.addEventListener("submit", guardar);
modal?.querySelector("[value=cancel]")?.addEventListener("click", function () { modal.close(); });

cargarCatalogos()
    .then(function () { return listarItems(); })
    .catch(function (e) { aviso(e.message, true); });