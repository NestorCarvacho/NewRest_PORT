import { crearApi } from "/js/core/api.js";

var panel = document.querySelector(".seguridad-panel[data-mid]");
if (!panel) throw new Error("Panel empresas no encontrado.");

var api = crearApi();
var rutaMid = panel.dataset.mid;
var tabla = panel.querySelector("[data-tabla-lista] tbody");
var modal = document.querySelector("[data-modal-form]");
var form = modal?.querySelector("form");
var titulo = modal?.querySelector("[data-modal-titulo]");
var selectTipo = form?.querySelector("[data-select-tipo]");
var selectUnidad = form?.querySelector("[data-select-unidad]");
var opcionActual = "crear";
var catalogoCargado = false;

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
        rut: panel.querySelector("[data-filtro-rut]")?.value || "",
        nombre: panel.querySelector("[data-filtro-nombre]")?.value || "",
        email: panel.querySelector("[data-filtro-email]")?.value || "",
        incluirInactivas: panel.querySelector("[data-filtro-inactivas]")?.checked || false
    }).then(function (filas) {
        tabla.replaceChildren();
        (filas || []).forEach(function (f) {
            var tr = document.createElement("tr");
            tr.innerHTML =
                "<td>" + f.id + "</td>" +
                "<td>" + escapeHtml(f.rut) + "</td>" +
                "<td>" + escapeHtml(f.nombre) + "</td>" +
                "<td>" + escapeHtml(f.tipoNombre || f.tipoEmpresa) + "</td>" +
                "<td>" + escapeHtml(f.unidadNegocioNombre || "") + "</td>" +
                "<td>" + (f.isActive === false ? "No" : "Sí") + "</td>" +
                '<td><button type="button" class="boton" data-editar="' + f.id + '">Editar</button> ' +
                '<button type="button" class="boton" data-eliminar="' + f.id + '">Desactivar</button></td>';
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

panel.querySelector("[data-accion=nuevo]")?.addEventListener("click", abrirNuevo);
panel.querySelector("[data-accion=buscar]")?.addEventListener("click", function () {
    listar().catch(function (e) { aviso(e.message, true); });
});
form?.addEventListener("submit", guardar);
modal?.querySelector("[value=cancel]")?.addEventListener("click", function () { modal.close(); });

listar().catch(function (e) { aviso(e.message, true); });