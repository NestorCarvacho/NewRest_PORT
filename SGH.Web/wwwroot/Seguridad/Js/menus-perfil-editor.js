import { apiSeguridad, cargarCatalogo, inicializarSelect2, poblarSelect } from "./catalogos-seguridad.js";

var rutaPerfiles = "/Seguridad/Mid/MidPerfilesAdmin.cs";
var rutaMenus = "/Seguridad/Mid/MidMenusAdmin.cs";
var selectPerfil = document.getElementById("perfil-menus-id");
var listaDisponibles = document.getElementById("menus-disponibles");
var listaAsignados = document.getElementById("menus-asignados");
var aviso = document.querySelector(".avisos-modulo");

var todosMenus = [];

function mensaje(texto, error) {
    if (!aviso) return;
    aviso.textContent = texto || "";
    aviso.classList.toggle("avisos-modulo--error", !!error);
    aviso.hidden = !texto;
}

function escapeHtml(t) {
    var d = document.createElement("div");
    d.textContent = t == null ? "" : String(t);
    return d.innerHTML;
}

function pintarLista(ul, items, modo) {
    if (!ul) return;
    ul.replaceChildren();
    items.forEach(function (m) {
        var li = document.createElement("li");
        var accion = modo === "disponible" ? "agregar" : "quitar";
        var etiqueta = modo === "disponible" ? "+" : "−";
        li.innerHTML =
            "<span><strong>" + escapeHtml(m.nombre) + "</strong><small>" + escapeHtml(m.link) + "</small></span>" +
            '<button type="button" class="boton boton-secundario" data-accion="' + accion + '" data-menu-id="' + m.id + '">' + etiqueta + "</button>";
        ul.appendChild(li);
    });
    ul.querySelectorAll("[data-accion]").forEach(function (btn) {
        btn.addEventListener("click", function () {
            var perfilId = parseInt(selectPerfil?.value, 10);
            var menuId = parseInt(btn.dataset.menuId, 10);
            if (!perfilId || !menuId) return;
            var opc = btn.dataset.accion === "agregar" ? "agregarperfil" : "quitarperfil";
            apiSeguridad.enviar(rutaMenus, { opcion: opc, perfilId: perfilId, menuId: menuId })
                .then(function () { refrescarAsignacion(perfilId); })
                .catch(function (e) { mensaje(e.message, true); });
        });
    });
}

function refrescarAsignacion(perfilId) {
    return Promise.all([
        apiSeguridad.enviar(rutaMenus, { opcion: "listar" }),
        apiSeguridad.enviar(rutaMenus, { opcion: "listarperfil", perfilId: perfilId })
    ]).then(function (resultados) {
        todosMenus = resultados[0] || [];
        var asignados = resultados[1] || [];
        var idsAsignados = {};
        asignados.forEach(function (a) { idsAsignados[a.menuId] = true; });
        var disponibles = todosMenus.filter(function (m) { return !idsAsignados[m.id]; });
        var asignadosDetalle = asignados.map(function (a) {
            return { id: a.menuId, nombre: a.menuNombre, link: a.link };
        });
        pintarLista(listaDisponibles, disponibles, "disponible");
        pintarLista(listaAsignados, asignadosDetalle, "asignado");
    });
}

function iniciar() {
    var seccion = document.querySelector(".seguridad-menus-perfil");
    if (!seccion || !selectPerfil) return;

    cargarCatalogo(rutaPerfiles, "listar").then(function (perfiles) {
        var opciones = (perfiles || []).map(function (p) { return { id: p.id, etiqueta: p.nombre }; });
        poblarSelect(selectPerfil, opciones);
        inicializarSelect2(selectPerfil, { placeholder: "Elegir perfil…" });
        if (opciones.length) {
            selectPerfil.value = String(opciones[0].id);
            window.jQuery(selectPerfil).trigger("change");
        }
    }).catch(function (e) { mensaje(e.message, true); });

    window.jQuery(selectPerfil).on("change", function () {
        var id = parseInt(selectPerfil.value, 10);
        if (id > 0) refrescarAsignacion(id).catch(function (e) { mensaje(e.message, true); });
    });
}

iniciar();