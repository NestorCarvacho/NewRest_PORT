import { crearApi } from "/js/core/api.js";
import {
    botonesFilaAcciones,
    crearDataTableMaestros,
    enlazarAccionesTabla,
    enlazarBarraMaestros
} from "/js/core/maestros-pagina.js";

var panel = document.querySelector(".modulo-maestros[data-mid]");
if (!panel) throw new Error("Panel empresas no encontrado.");

var api = crearApi();
var rutaMid = panel.dataset.mid;
var tablaEl = panel.querySelector("[data-tabla-lista]");
var formFiltros = panel.querySelector("form.formulario-filtros-modulo");
var modal = document.querySelector("[data-modal-form]");
var form = modal?.querySelector("form");
var titulo = modal?.querySelector("[data-modal-titulo]");
var selectTipo = form?.querySelector("[data-select-tipo]");
var selectUnidad = form?.querySelector("[data-select-unidad]");
var opcionActual = "crear";
var catalogoCargado = false;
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

function valorFiltro(nombre, selector) {
    var enForm = formFiltros?.querySelector(selector);
    if (!enForm) return "";
    if (enForm.type === "checkbox") return enForm.checked;
    return enForm.value || "";
}

function cargarCatalogo() {
    if (catalogoCargado) return Promise.resolve();
    return api.enviar(rutaMid, { opcion: "catalogo" }).then(function (data) {
        if (selectTipo) {
            selectTipo.querySelectorAll("option:not([value=''])").forEach(function (o) { o.remove(); });
            (data.tipos || []).forEach(function (t) {
                var opt = document.createElement("option");
                opt.value = t.valor1;
                opt.textContent = t.descripcion || t.valor1;
                selectTipo.appendChild(opt);
            });
        }
        if (selectUnidad) {
            selectUnidad.querySelectorAll("option:not([value=''])").forEach(function (o) { o.remove(); });
            (data.unidades || []).forEach(function (u) {
                var opt = document.createElement("option");
                opt.value = u.id;
                opt.textContent = u.nombre;
                selectUnidad.appendChild(opt);
            });
        }
        catalogoCargado = true;
    });
}

function listar() {
  return api.enviar(rutaMid, {
        opcion: "listar",
        rut: valorFiltro("rut", "[data-filtro-rut]"),
        nombre: valorFiltro("nombre", "[data-filtro-nombre]"),
        email: valorFiltro("email", "[data-filtro-email]"),
        incluirInactivas: valorFiltro("inactivas", "[data-filtro-inactivas]")
    }).then(function (filas) {
        if (!dataTable) {
            (filas || []).forEach(function (f) {
                var tr = document.createElement("tr");
                tr.innerHTML = filaHtml(f);
                tablaEl.querySelector("tbody").appendChild(tr);
            });
            return;
        }
        dataTable.clear();
        (filas || []).forEach(function (f) {
            dataTable.row.add([
                botonesFilaAcciones(
                    { valor: f.id, texto: "Editar" },
                    { valor: f.id, texto: "Desactivar" }
                ),
                f.id,
                escapeHtml(f.rut),
                escapeHtml(f.nombre),
                escapeHtml(f.tipoNombre || f.tipoEmpresa),
                escapeHtml(f.unidadNegocioNombre || ""),
                f.isActive === false ? "No" : "Sí"
            ]);
        });
        dataTable.draw();
    });
}

function filaHtml(f) {
    return (
        "<td>" + botonesFilaAcciones(
            { valor: f.id, texto: "Editar" },
            { valor: f.id, texto: "Desactivar" }
        ) + "</td>" +
        "<td>" + f.id + "</td>" +
        "<td>" + escapeHtml(f.rut) + "</td>" +
        "<td>" + escapeHtml(f.nombre) + "</td>" +
        "<td>" + escapeHtml(f.tipoNombre || f.tipoEmpresa) + "</td>" +
        "<td>" + escapeHtml(f.unidadNegocioNombre || "") + "</td>" +
        "<td>" + (f.isActive === false ? "No" : "Sí") + "</td>"
    );
}

function abrirNuevo() {
    opcionActual = "crear";
    titulo.textContent = "Nueva empresa";
    cargarCatalogo().then(function () {
        form.reset();
        form.querySelector("[name=id]").value = "0";
        modal.showModal();
    }).catch(function (e) { aviso(e.message, true); });
}

function abrirEditar(id) {
    opcionActual = "editar";
    titulo.textContent = "Editar empresa";
    Promise.all([cargarCatalogo(), api.enviar(rutaMid, { opcion: "obtener", id: id })]).then(function (res) {
        var item = res[1];
        form.querySelector("[name=id]").value = item.id;
        form.querySelector("[name=rut]").value = item.rut || "";
        form.querySelector("[name=nombre]").value = item.nombre || "";
        form.querySelector("[name=tipoEmpresa]").value = item.tipoEmpresa || "";
        form.querySelector("[name=unidadNegocioId]").value = item.unidadNegocioId || "";
        form.querySelector("[name=email]").value = item.email || "";
        form.querySelector("[name=telefono]").value = item.telefono || "";
        form.querySelector("[name=contrato]").value = item.contrato || "";
        form.querySelector("[name=inactivo]").checked = item.isActive === false;
        modal.showModal();
    }).catch(function (e) { aviso(e.message, true); });
}

function eliminar(id) {
    if (!window.confirm("¿Desactivar empresa " + id + "?")) return;
    api.enviar(rutaMid, { opcion: "eliminar", id: id }).then(function () {
        aviso("Empresa desactivada.");
        listar().catch(function (e) { aviso(e.message, true); });
    }).catch(function (e) { aviso(e.message, true); });
}

function guardar(evt) {
    evt.preventDefault();
    var unidad = form.querySelector("[name=unidadNegocioId]").value;
    api.enviar(rutaMid, {
        opcion: opcionActual,
        id: parseInt(form.querySelector("[name=id]").value || "0", 10),
        rut: form.querySelector("[name=rut]").value,
        nombre: form.querySelector("[name=nombre]").value,
        tipoEmpresa: form.querySelector("[name=tipoEmpresa]").value,
        unidadNegocioId: unidad ? parseInt(unidad, 10) : null,
        email: form.querySelector("[name=email]").value,
        telefono: form.querySelector("[name=telefono]").value,
        contrato: form.querySelector("[name=contrato]").value,
        inactivo: form.querySelector("[name=inactivo]").checked
    }).then(function () {
        modal.close();
        aviso(opcionActual === "crear" ? "Empresa creada." : "Empresa actualizada.");
        listar().catch(function (e) { aviso(e.message, true); });
    }).catch(function (e) { aviso(e.message, true); });
}

enlazarBarraMaestros(panel, {
    actualizar: listar,
    aplicarFiltros: listar,
    nuevo: abrirNuevo,
    aviso: aviso
});

enlazarAccionesTabla(tablaEl, {
    editar: function (btn) {
        abrirEditar(parseInt(btn.dataset.editar, 10));
    },
    eliminar: function (btn) {
        eliminar(parseInt(btn.dataset.eliminar, 10));
    }
});

form?.addEventListener("submit", guardar);
modal?.querySelector("[value=cancel]")?.addEventListener("click", function () { modal.close(); });

listar().catch(function (e) { aviso(e.message, true); });