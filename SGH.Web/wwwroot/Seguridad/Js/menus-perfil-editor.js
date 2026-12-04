import { apiSeguridad } from "./catalogos-seguridad.js";
import { repoblarOpcionesIdEtiqueta } from "/js/core/combo-buscable.js";

var rutaPerfiles = "/Seguridad/Mid/MidPerfilesAdmin.cs";
var rutaMenus = "/Seguridad/Mid/MidMenusAdmin.cs";
var instancias = new WeakSet();

function mensaje(texto, error) {
    if (typeof window.__mostrarAvisoEscritorio === "function" && texto) {
        window.__mostrarAvisoEscritorio(texto, error ? "error" : "info");
    }
}

export function iniciarMenusPerfilEditor(nodoModulo) {
    if (!nodoModulo || instancias.has(nodoModulo)) return;
    var panelMenus = nodoModulo.querySelector('[data-perfiles-panel="menus"]');
    var selectPerfil = nodoModulo.querySelector(".js-perfil-menus-id");
    if (!panelMenus || !selectPerfil) return;
    instancias.add(nodoModulo);

    enlazarVistasPerfiles(nodoModulo);

    var listaDisponibles = panelMenus.querySelector(".js-lista-menus-disponibles");
    var listaAsignados = panelMenus.querySelector(".js-lista-menus-asignados");
    var checkTodosDisp = panelMenus.querySelector('.js-menus-seleccion-todos[data-lista="disponibles"]');
    var checkTodosAsig = panelMenus.querySelector('.js-menus-seleccion-todos[data-lista="asignados"]');
    var btnGuardar = panelMenus.querySelector(".js-guardar-menus-perfil");
    var estadoTexto = panelMenus.querySelector(".js-menus-estado");
    var conteoDisp = panelMenus.querySelector(".js-conteo-disponibles");
    var conteoAsig = panelMenus.querySelector(".js-conteo-asignados");

    var perfilSeleccionado = null;
    var disponibles = [];
    var asignados = [];
    var asignadosInicial = new Set();
    var guardando = false;

    function escapeHtml(t) {
        var d = document.createElement("div");
        d.textContent = t == null ? "" : String(t);
        return d.innerHTML;
    }

    function idsSeleccionados(ul) {
        if (!ul) return [];
        return Array.from(ul.querySelectorAll(".seguridad-menus-item__check:checked")).map(function (cb) {
            return parseInt(cb.value, 10);
        }).filter(function (id) { return id > 0; });
    }

    function actualizarCheckTodos(ul, checkTodos) {
        if (!checkTodos || !ul) return;
        var filas = ul.querySelectorAll(".seguridad-menus-item__check");
        var total = filas.length;
        checkTodos.disabled = total === 0;
        if (total === 0) {
            checkTodos.checked = false;
            checkTodos.indeterminate = false;
            return;
        }
        var marcados = ul.querySelectorAll(".seguridad-menus-item__check:checked").length;
        checkTodos.checked = marcados === total;
        checkTodos.indeterminate = marcados > 0 && marcados < total;
    }

    function enlazarCheckTodos(checkTodos, ul) {
        if (!checkTodos || !ul) return;
        checkTodos.addEventListener("change", function () {
            var marcar = checkTodos.checked;
            ul.querySelectorAll(".seguridad-menus-item__check").forEach(function (cb) {
                cb.checked = marcar;
            });
            checkTodos.indeterminate = false;
        });
    }

    function marcarDirty() {
        var actual = new Set(asignados.map(function (m) { return m.id; }));
        var dirty = asignadosInicial.size !== actual.size;
        if (!dirty) {
            asignadosInicial.forEach(function (id) {
                if (!actual.has(id)) dirty = true;
            });
        }
        if (btnGuardar) btnGuardar.disabled = !dirty || guardando;
        if (estadoTexto) {
            estadoTexto.hidden = !dirty;
            estadoTexto.textContent = dirty ? "Hay cambios sin guardar." : "";
        }
    }

    function pintarLista(ul, items, checkTodos) {
        if (!ul) return;
        ul.replaceChildren();
        items.forEach(function (m) {
            var li = document.createElement("li");
            li.dataset.menuId = String(m.id);
            var check = document.createElement("input");
            check.type = "checkbox";
            check.value = String(m.id);
            check.className = "seguridad-menus-item__check";
            check.addEventListener("change", function () {
                actualizarCheckTodos(ul, checkTodos);
            });
            var texto = document.createElement("div");
            texto.className = "seguridad-menus-item__texto";
            texto.innerHTML = "<strong>" + escapeHtml(m.nombre) + "</strong><small>" + escapeHtml(m.link) + "</small>";
            li.append(check, texto);
            ul.appendChild(li);
        });
        actualizarCheckTodos(ul, checkTodos);
    }

    function refrescarListas() {
        pintarLista(listaDisponibles, disponibles, checkTodosDisp);
        pintarLista(listaAsignados, asignados, checkTodosAsig);
        if (conteoDisp) conteoDisp.textContent = String(disponibles.length);
        if (conteoAsig) conteoAsig.textContent = String(asignados.length);
        marcarDirty();
    }

    function moverIds(ids, desdeDisponibles) {
        if (!ids.length) return;
        var mapaDisp = {};
        disponibles.forEach(function (m) { mapaDisp[m.id] = m; });
        var mapaAsig = {};
        asignados.forEach(function (m) { mapaAsig[m.id] = m; });
        ids.forEach(function (id) {
            if (desdeDisponibles && mapaDisp[id]) {
                asignados.push(mapaDisp[id]);
                disponibles = disponibles.filter(function (m) { return m.id !== id; });
                delete mapaDisp[id];
            } else if (!desdeDisponibles && mapaAsig[id]) {
                disponibles.push(mapaAsig[id]);
                asignados = asignados.filter(function (m) { return m.id !== id; });
                delete mapaAsig[id];
            }
        });
        disponibles.sort(compararNombre);
        asignados.sort(compararNombre);
        refrescarListas();
    }

    function compararNombre(a, b) {
        return (a.nombre || "").localeCompare(b.nombre || "", "es");
    }

    function fijarSnapshotInicial() {
        asignadosInicial = new Set(asignados.map(function (m) { return m.id; }));
        marcarDirty();
    }

    function cargarAsignacionDesdeServidor(perfilId) {
        return Promise.all([
            apiSeguridad.enviar(rutaMenus, { opcion: "listar" }),
            apiSeguridad.enviar(rutaMenus, { opcion: "listarperfil", perfilId: perfilId })
        ]).then(function (resultados) {
            var todosMenus = resultados[0] || [];
            var filasAsignados = resultados[1] || [];
            var idsAsignados = {};
            filasAsignados.forEach(function (a) { idsAsignados[a.menuId] = true; });
            asignados = filasAsignados.map(function (a) {
                return { id: a.menuId, nombre: a.menuNombre, link: a.link };
            }).sort(compararNombre);
            disponibles = todosMenus.filter(function (m) { return !idsAsignados[m.id]; }).sort(compararNombre);
            fijarSnapshotInicial();
            refrescarListas();
        });
    }

    function guardarAsignacion() {
        var perfilId = parseInt(selectPerfil.value, 10);
        if (!perfilId || btnGuardar.disabled) return;
        var actual = new Set(asignados.map(function (m) { return m.id; }));
        var agregar = [];
        var quitar = [];
        actual.forEach(function (id) {
            if (!asignadosInicial.has(id)) agregar.push(id);
        });
        asignadosInicial.forEach(function (id) {
            if (!actual.has(id)) quitar.push(id);
        });
        if (!agregar.length && !quitar.length) return;

        guardando = true;
        marcarDirty();
        var cadena = Promise.resolve();
        agregar.forEach(function (menuId) {
            cadena = cadena.then(function () {
                return apiSeguridad.enviar(rutaMenus, { opcion: "agregarperfil", perfilId: perfilId, menuId: menuId });
            });
        });
        quitar.forEach(function (menuId) {
            cadena = cadena.then(function () {
                return apiSeguridad.enviar(rutaMenus, { opcion: "quitarperfil", perfilId: perfilId, menuId: menuId });
            });
        });
        cadena.then(function () {
            mensaje("Asignación de menús guardada.", false);
            return cargarAsignacionDesdeServidor(perfilId);
        }).catch(function (e) {
            mensaje(e.message, true);
        }).finally(function () {
            guardando = false;
            marcarDirty();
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
        repoblarOpcionesIdEtiqueta(selectPerfil, opciones.map(function (o) {
            return { id: o.id, etiqueta: o.etiqueta };
        }), valorPrevio > 0 ? valorPrevio : null, { placeholder: "Elegir perfil…", allowClear: false });
        if (opciones.length) {
            var idValido = opciones.some(function (o) { return Number(o.id) === Number(valorPrevio); })
                ? valorPrevio : opciones[0].id;
            selectPerfil.value = String(idValido);
            perfilSeleccionado = idValido;
            onCambioPerfil(idValido);
        }
    }

    function onCambioPerfil(id) {
        if (btnGuardar && !btnGuardar.disabled) {
            if (!window.confirm("Hay cambios sin guardar. ¿Descartarlos y cargar otro perfil?")) {
                selectPerfil.value = String(perfilSeleccionado);
                if (typeof window.jQuery !== "undefined") window.jQuery(selectPerfil).trigger("change.select2");
                return;
            }
        }
        perfilSeleccionado = id;
        if (id > 0) {
            cargarAsignacionDesdeServidor(id).catch(function (e) { mensaje(e.message, true); });
        }
    }

    enlazarCheckTodos(checkTodosDisp, listaDisponibles);
    enlazarCheckTodos(checkTodosAsig, listaAsignados);

    panelMenus.querySelectorAll("[data-mover]").forEach(function (btn) {
        btn.addEventListener("click", function () {
            var accion = btn.getAttribute("data-mover");
            if (accion === "asignar-seleccion") moverIds(idsSeleccionados(listaDisponibles), true);
            else if (accion === "asignar-todos") moverIds(disponibles.map(function (m) { return m.id; }), true);
            else if (accion === "quitar-seleccion") moverIds(idsSeleccionados(listaAsignados), false);
            else if (accion === "quitar-todos") moverIds(asignados.map(function (m) { return m.id; }), false);
        });
    });

    if (btnGuardar) btnGuardar.addEventListener("click", guardarAsignacion);

    apiSeguridad.enviar(rutaPerfiles, { opcion: "listar", incluirInactivos: true }).then(function (perfiles) {
        cargarSelectorPerfiles(perfiles || []);
    }).catch(function (e) { mensaje(e.message, true); });

    document.addEventListener("perfiles-catalogo-actualizado", function (evento) {
        var filas = evento.detail && evento.detail.filas;
        if (filas) cargarSelectorPerfiles(filas);
    });

    function escucharCambioPerfil() {
        var id = parseInt(selectPerfil.value, 10);
        onCambioPerfil(id);
    }

    if (typeof window.jQuery !== "undefined") {
        window.jQuery(selectPerfil).on("change", escucharCambioPerfil);
    } else {
        selectPerfil.addEventListener("change", escucharCambioPerfil);
    }
}

function enlazarVistasPerfiles(nodoModulo) {
    var tabs = nodoModulo.querySelectorAll(".perfiles-vistas__tab");
    var panelPerfiles = nodoModulo.querySelector('[data-perfiles-panel="perfiles"]');
    var panelMenus = nodoModulo.querySelector('[data-perfiles-panel="menus"]');
    if (!tabs.length || !panelPerfiles || !panelMenus) return;

    function activar(vista) {
        tabs.forEach(function (tab) {
            var esActiva = tab.getAttribute("data-perfiles-vista") === vista;
            tab.classList.toggle("activa", esActiva);
            tab.setAttribute("aria-selected", esActiva ? "true" : "false");
        });
        var esPerfiles = vista === "perfiles";
        panelPerfiles.hidden = !esPerfiles;
        panelMenus.hidden = esPerfiles;
    }

    tabs.forEach(function (tab) {
        tab.addEventListener("click", function () {
            activar(tab.getAttribute("data-perfiles-vista") || "perfiles");
        });
    });
    activar("perfiles");
}

export function enlazarMenusPerfilAlMontar(nodo) {
    import("/Seguridad/Js/menus-perfil-editor.js").then(function (mod) {
        if (mod.iniciarMenusPerfilEditor) mod.iniciarMenusPerfilEditor(nodo);
    }).catch(function () { });
}