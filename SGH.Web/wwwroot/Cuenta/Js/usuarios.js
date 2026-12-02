import { crearApi } from "/js/core/api.js";
import { crearTablas } from "/js/core/tablas.js";
import { cargarCatalogo, inicializarSelect2, poblarSelect } from "/Seguridad/Js/catalogos-seguridad.js";

var api = crearApi();
var rutaMid = "/Cuenta/Mid/MidUsuarios.cs";
var nodo = document.querySelector('.modulo[data-id="usuarios"]');
var mapaPerfiles = {};
var filtroActual = { texto: "", rut: "", incluirInactivos: false };
var tablaDt = null;
var tablas = crearTablas();

function traducir(texto) {
    return window.SGHI18n ? window.SGHI18n.traducir(texto) : texto;
}

function mostrarAviso(mensaje, esError) {
    var contenedor = document.getElementById("avisos-escritorio");
    if (!contenedor || !mensaje) return;
    contenedor.textContent = mensaje;
    contenedor.className = "avisos-escritorio" + (esError ? " aviso-error" : " aviso-exito");
    contenedor.hidden = false;
    window.setTimeout(function () { contenedor.hidden = true; }, esError ? 8000 : 4000);
}

function nombrePerfil(id) {
    return mapaPerfiles[id] || String(id);
}

function abrirPanelFiltros() {
    var form = nodo.querySelector(".formulario-filtros-modulo");
    var panel = document.getElementById("panel-lateral");
    var cuerpo = document.getElementById("panel-cuerpo");
    var titulo = document.getElementById("panel-titulo");
    var velo = document.getElementById("velo");
    if (!panel || !cuerpo) {
        form.hidden = !form.hidden;
        form.setAttribute("aria-hidden", form.hidden ? "true" : "false");
        return;
    }
    titulo.textContent = "Filtros — Usuarios";
    cuerpo.replaceChildren(form.cloneNode(true));
    var clon = cuerpo.firstElementChild;
    clon.hidden = false;
    clon.removeAttribute("aria-hidden");
    clon.addEventListener("submit", function (ev) {
        ev.preventDefault();
        aplicarFiltrosDesdeForm(clon);
        cerrarPanel();
    });
    clon.querySelector('[data-accion="cerrar-panel"]')?.addEventListener("click", cerrarPanel);
    panel.hidden = false;
    velo.hidden = false;
}

function cerrarPanel() {
    var panel = document.getElementById("panel-lateral");
    var velo = document.getElementById("velo");
    if (panel) panel.hidden = true;
    if (velo) velo.hidden = true;
}

function aplicarFiltrosDesdeForm(form) {
    filtroActual.texto = form.querySelector("[name=texto]")?.value || "";
    filtroActual.rut = form.querySelector("[name=rut]")?.value || "";
    filtroActual.incluirInactivos = !!form.querySelector("[name=incluirInactivos]")?.checked;
    nodo._filtro = Object.assign({}, filtroActual);
    if (tablaDt) tablaDt.ajax.reload();
}

function columnasDataTables() {
    return [
        {
            data: "id",
            orderable: false,
            searchable: false,
            render: function (id) {
                var boton = document.createElement("button");
                boton.type = "button";
                boton.className = "boton-secundario";
                boton.textContent = "Editar";
                boton.addEventListener("click", function () { abrirEdicion(id); });
                return boton;
            }
        },
        { data: "rut", defaultContent: "" },
        { data: "nombre", defaultContent: "" },
        { data: "apellidos", defaultContent: "" },
        { data: "perfil", defaultContent: "" },
        { data: "activo", defaultContent: "" }
    ];
}

function inicializarTabla() {
    if (!nodo) return;
    var opcionesDt = {
        columns: columnasDataTables(),
        serverSide: true,
        processing: true,
        pageLength: 25,
        lengthMenu: [10, 25, 50, 100],
        order: [[2, "asc"]],
        language: {
            emptyTable: traducir("No hay registros para mostrar"),
            search: traducir("Buscar:"),
            lengthMenu: traducir("Mostrar _MENU_"),
            info: traducir("_START_ a _END_ de _TOTAL_"),
            infoEmpty: traducir("0 registros"),
            processing: traducir("Cargando…"),
            zeroRecords: traducir("Sin resultados"),
            paginate: { previous: traducir("Anterior"), next: traducir("Siguiente") }
        },
        ajax: function (_data, callback) {
            var pagina = Math.floor(_data.start / _data.length) + 1;
            var busquedaDt = _data.search && _data.search.value ? _data.search.value.trim() : "";
            api.enviar(rutaMid, {
                opcion: "listar",
                texto: busquedaDt || filtroActual.texto,
                rut: filtroActual.rut,
                incluirInactivos: filtroActual.incluirInactivos,
                pagina: pagina,
                tamanoPagina: _data.length
            }).then(function (resp) {
                var filas = (resp.filas || []).map(function (u) {
                    return {
                        id: u.id,
                        rut: u.rut,
                        nombre: u.nombre,
                        apellidos: u.apellidos,
                        perfil: nombrePerfil(u.perfilId),
                        activo: u.isActive ? "Sí" : "No"
                    };
                });
                callback({
                    draw: _data.draw,
                    recordsTotal: resp.totalRegistros || 0,
                    recordsFiltered: resp.totalRegistros || 0,
                    data: filas
                });
            }).catch(function (err) {
                mostrarAviso(err.message, true);
                callback({
                    draw: _data.draw,
                    recordsTotal: 0,
                    recordsFiltered: 0,
                    data: []
                });
            });
        }
    };
    tablaDt = tablas.inicializar(nodo, columnasDataTables(), null, function (op) {
        Object.assign(op, opcionesDt);
        op.searching = true;
    });
}

function cargarPerfiles() {
    return cargarCatalogo(rutaMid, "catalogoperfiles").then(function (filas) {
        mapaPerfiles = {};
        (filas || []).forEach(function (f) { mapaPerfiles[f.id] = f.etiqueta; });
        poblarSelect(document.getElementById("usuario-perfil-id"), filas);
        inicializarSelect2(document.getElementById("usuario-perfil-id"), { placeholder: "Elegir perfil…" });
    });
}

var modal = document.getElementById("modal-usuario");
var form = document.getElementById("form-usuario");
var selectPerfil = document.getElementById("usuario-perfil-id");

function abrirNuevo() {
    document.getElementById("modal-usuario-titulo").textContent = "Nuevo usuario";
    document.getElementById("usuario-opcion").value = "crear";
    document.getElementById("usuario-id").value = "";
    form.reset();
    document.getElementById("usuario-clave-wrap").hidden = false;
    document.getElementById("usuario-contrasena").required = true;
    cargarPerfiles().then(function () { modal.showModal(); });
}

function abrirEdicion(id) {
    Promise.all([cargarPerfiles(), api.enviar(rutaMid, { opcion: "obtener", id: id })]).then(function (res) {
        var u = res[1];
        document.getElementById("modal-usuario-titulo").textContent = "Editar usuario";
        document.getElementById("usuario-opcion").value = "editar";
        document.getElementById("usuario-id").value = u.id;
        document.getElementById("usuario-rut").value = u.rut;
        document.getElementById("usuario-nombre").value = u.nombre;
        document.getElementById("usuario-apellidos").value = u.apellidos;
        selectPerfil.value = String(u.perfilId);
        window.jQuery(selectPerfil).trigger("change");
        document.getElementById("usuario-inactivo").checked = !u.isActive;
        document.getElementById("usuario-contrasena").required = false;
        document.getElementById("usuario-contrasena").value = "";
        modal.showModal();
    }).catch(function (err) { mostrarAviso(err.message, true); });
}

form.addEventListener("submit", function (evento) {
    evento.preventDefault();
    var opcion = document.getElementById("usuario-opcion").value;
    api.enviar(rutaMid, {
        opcion: opcion,
        id: parseInt(document.getElementById("usuario-id").value, 10) || undefined,
        rut: document.getElementById("usuario-rut").value,
        nombre: document.getElementById("usuario-nombre").value,
        apellidos: document.getElementById("usuario-apellidos").value,
        perfilId: parseInt(selectPerfil.value, 10),
        inactivo: document.getElementById("usuario-inactivo").checked,
        contrasena: document.getElementById("usuario-contrasena").value
    }).then(function (res) {
        modal.close();
        mostrarAviso(res.mensaje || "Guardado.", false);
        if (tablaDt) tablaDt.ajax.reload();
    }).catch(function (err) { mostrarAviso(err.message, true); });
});

nodo.querySelector('[data-accion="actualizar"]')?.addEventListener("click", function () {
    if (tablaDt) tablaDt.ajax.reload();
});
nodo.querySelector('[data-accion="filtros"]')?.addEventListener("click", abrirPanelFiltros);
nodo.querySelector('[data-accion="nuevo-usuario"]')?.addEventListener("click", abrirNuevo);

document.getElementById("panel-cerrar")?.addEventListener("click", cerrarPanel);
document.getElementById("velo")?.addEventListener("click", cerrarPanel);

document.addEventListener("DOMContentLoaded", function () {
    cargarPerfiles().then(inicializarTabla).catch(function (err) {
        mostrarAviso(err.message, true);
        inicializarTabla();
    });
});