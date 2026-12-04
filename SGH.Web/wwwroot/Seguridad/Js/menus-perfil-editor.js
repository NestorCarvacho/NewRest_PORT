import { apiSeguridad, inicializarSelect2, poblarSelect } from "./catalogos-seguridad.js";

var rutaPerfiles = "/Seguridad/Mid/MidPerfilesAdmin.cs";
var rutaMenus = "/Seguridad/Mid/MidMenusAdmin.cs";
var instancias = new WeakSet();

export function iniciarMenusPerfilEditor(nodoModulo) {
    if (!nodoModulo || instancias.has(nodoModulo)) return;
    var seccion = nodoModulo.querySelector(".seguridad-menus-perfil");
    var selectPerfil = nodoModulo.querySelector("#perfil-menus-id");
    var listaDisponibles = nodoModulo.querySelector("#menus-disponibles");
    var listaAsignados = nodoModulo.querySelector("#menus-asignados");
    if (!seccion || !selectPerfil) return;
    instancias.add(nodoModulo);

    var todosMenus = [];
    var perfilSeleccionado = null;

    function mensaje(texto, error) {
        if (typeof window.__mostrarAvisoEscritorio === "function" && texto) {
            window.__mostrarAvisoEscritorio(texto, error ? "error" : "info");
        }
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
                var perfilId = parseInt(selectPerfil.value, 10);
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

    function perfilesDesdeFilas(filas) {
        return (filas || []).map(function (p) {
            return { id: p.id, etiqueta: p.nombre };
        });
    }

    function cargarSelectorPerfiles(filas) {
        var opciones = perfilesDesdeFilas(filas);
        var valorPrevio = perfilSeleccionado || parseInt(selectPerfil.value, 10);
        poblarSelect(selectPerfil, opciones, valorPrevio > 0 ? valorPrevio : null);
        inicializarSelect2(selectPerfil, { placeholder: "Elegir perfil…", allowClear: false });
        if (opciones.length) {
            var idValido = opciones.some(function (o) { return Number(o.id) === Number(valorPrevio); })
                ? valorPrevio : opciones[0].id;
            selectPerfil.value = String(idValido);
            perfilSeleccionado = idValido;
            if (typeof window.jQuery !== "undefined") window.jQuery(selectPerfil).trigger("change");
        }
    }

    function cargarSelectorDesdeMid() {
        return apiSeguridad.enviar(rutaPerfiles, { opcion: "listar", incluirInactivos: true }).then(function (perfiles) {
            cargarSelectorPerfiles(perfiles || []);
        });
    }

    cargarSelectorDesdeMid().catch(function (e) { mensaje(e.message, true); });

    document.addEventListener("perfiles-catalogo-actualizado", function (evento) {
        var filas = evento.detail && evento.detail.filas;
        if (filas) cargarSelectorPerfiles(filas);
    });

    if (typeof window.jQuery !== "undefined") {
        window.jQuery(selectPerfil).on("change", function () {
            var id = parseInt(selectPerfil.value, 10);
            perfilSeleccionado = id;
            if (id > 0) refrescarAsignacion(id).catch(function (e) { mensaje(e.message, true); });
        });
    } else {
        selectPerfil.addEventListener("change", function () {
            var id = parseInt(selectPerfil.value, 10);
            perfilSeleccionado = id;
            if (id > 0) refrescarAsignacion(id).catch(function (e) { mensaje(e.message, true); });
        });
    }
}

function enlazarMenusPerfilAlMontar(nodo) {
    import("/Seguridad/Js/menus-perfil-editor.js").then(function (mod) {
        if (mod.iniciarMenusPerfilEditor) mod.iniciarMenusPerfilEditor(nodo);
    }).catch(function () { /* sin bloqueo de tabla */ });
}

export { enlazarMenusPerfilAlMontar };