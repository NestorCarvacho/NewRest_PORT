import { cargarCatalogo, inicializarSelect2, poblarSelect } from "/Seguridad/Js/catalogos-seguridad.js";

var RUTA_MID = "/Cuenta/Mid/MidUsuarios.cs";

export function crearUsuariosAdmin(dependencias) {
    var mapaPerfiles = {};

    function traducir(texto) {
        return window.SGHI18n ? window.SGHI18n.traducir(texto) : texto;
    }

    function nombrePerfil(id) {
        return mapaPerfiles[id] || String(id);
    }

    function filtros() {
        return [{
            titulo: "Criterios",
            campos: [
                { nombre: "texto", etiqueta: "Texto (nombre o apellidos)", tipo: "search" },
                { nombre: "rut", etiqueta: "RUT", tipo: "search" },
                { nombre: "incluirInactivos", etiqueta: "Incluir inactivos", tipo: "checkbox" }
            ]
        }];
    }

    function filtroInicial() {
        return { texto: "", rut: "", incluirInactivos: false };
    }

    function buscar() {
        return Promise.resolve({ filas: [], serverSide: true });
    }

    function cargarPerfilesModal() {
        return cargarCatalogo(RUTA_MID, "catalogoperfiles").then(function (filas) {
            mapaPerfiles = {};
            (filas || []).forEach(function (f) { mapaPerfiles[f.id] = f.etiqueta; });
            var select = document.getElementById("usuario-perfil-id");
            if (select) {
                poblarSelect(select, filas);
                inicializarSelect2(select, { placeholder: "Elegir perfil…" });
            }
            return filas;
        });
    }

    function abrirEdicion(id) {
        var modal = document.getElementById("modal-usuario");
        var form = document.getElementById("form-usuario");
        var selectPerfil = document.getElementById("usuario-perfil-id");
        if (!modal || !form || !selectPerfil) return;

        Promise.all([
            cargarPerfilesModal(),
            dependencias.enviar(RUTA_MID, { opcion: "obtener", id: id })
        ]).then(function (res) {
            var u = res[1];
            document.getElementById("modal-usuario-titulo").textContent = "Editar usuario";
            document.getElementById("usuario-opcion").value = "editar";
            document.getElementById("usuario-id").value = u.id;
            document.getElementById("usuario-rut").value = u.rut;
            document.getElementById("usuario-nombre").value = u.nombre;
            document.getElementById("usuario-apellidos").value = u.apellidos;
            selectPerfil.value = String(u.perfilId);
            if (window.jQuery) window.jQuery(selectPerfil).trigger("change");
            document.getElementById("usuario-inactivo").checked = !u.isActive;
            document.getElementById("usuario-contrasena").required = false;
            document.getElementById("usuario-contrasena").value = "";
            document.getElementById("usuario-clave-wrap").hidden = false;
            modal.showModal();
        }).catch(function (err) {
            dependencias.mostrarAviso(err.message, "error");
        });
    }

    function abrirNuevo() {
        var modal = document.getElementById("modal-usuario");
        var form = document.getElementById("form-usuario");
        if (!modal || !form) {
            dependencias.mostrarAviso("No se encontró el formulario de usuario en la página.", "error");
            return;
        }
        document.getElementById("modal-usuario-titulo").textContent = "Nuevo usuario";
        document.getElementById("usuario-opcion").value = "crear";
        document.getElementById("usuario-id").value = "";
        form.reset();
        document.getElementById("usuario-clave-wrap").hidden = false;
        document.getElementById("usuario-contrasena").required = true;
        cargarPerfilesModal().then(function () { modal.showModal(); });
    }

    function enlazarModal() {
        var modal = document.getElementById("modal-usuario");
        var form = document.getElementById("form-usuario");
        var selectPerfil = document.getElementById("usuario-perfil-id");
        if (!modal || !form || form.dataset.enlazadoUsuarios) return;
        form.dataset.enlazadoUsuarios = "1";

        form.addEventListener("submit", function (evento) {
            evento.preventDefault();
            var opcion = document.getElementById("usuario-opcion").value;
            dependencias.enviar(RUTA_MID, {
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
                dependencias.mostrarAviso(res.mensaje || "Guardado.", "exito");
                var nodo = document.querySelector('.modulo[data-id="usuarios"]');
                if (nodo && nodo._tabla && nodo._tabla.ajax) nodo._tabla.ajax.reload();
            }).catch(function (err) {
                dependencias.mostrarAviso(err.message, "error");
            });
        });

        form.querySelector('[value="cancel"]')?.addEventListener("click", function () { modal.close(); });
    }

    function columnas() {
        return ["acciones", "rut", "nombre", "apellidos", "perfil", "activo"].map(function (nombre) {
            if (nombre === "acciones") {
                return {
                    data: null,
                    defaultContent: "",
                    orderable: false,
                    searchable: false,
                    createdCell: function (td, _dato, fila) {
                        var boton = document.createElement("button");
                        boton.type = "button";
                        boton.className = "boton-secundario";
                        boton.textContent = "Editar";
                        var id = fila && fila.id;
                        boton.addEventListener("click", function () { if (id != null) abrirEdicion(id); });
                        td.replaceChildren(boton);
                    }
                };
            }
            return { data: nombre, defaultContent: "", render: DataTable.render.text() };
        });
    }

    function configurarOpcionesTabla(opciones, _columnas, nodo) {
        if (!opciones) return;
        opciones.serverSide = true;
        opciones.processing = true;
        opciones.pageLength = 25;
        opciones.lengthMenu = [10, 25, 50, 100];
        opciones.searching = true;
        opciones.order = [[2, "asc"]];
        opciones.language = Object.assign({}, opciones.language, {
            processing: traducir("Cargando…")
        });
        opciones.ajax = function (_data, callback) {
            var filtro = (nodo && nodo._filtro) || filtroInicial();
            var pagina = Math.floor(_data.start / _data.length) + 1;
            var busquedaDt = _data.search && _data.search.value ? _data.search.value.trim() : "";
            dependencias.enviar(RUTA_MID, {
                opcion: "listar",
                texto: busquedaDt || filtro.texto || "",
                rut: filtro.rut || "",
                incluirInactivos: !!filtro.incluirInactivos,
                pagina: pagina,
                tamanoPagina: _data.length
            }).then(function (resp) {
                var filas = (resp.filas || []).map(function (u) {
                    return {
                        id: u.id,
                        acciones: u,
                        rut: u.rut,
                        nombre: u.nombre,
                        apellidos: u.apellidos,
                        perfil: nombrePerfil(u.perfilId),
                        activo: u.isActive ? "Sí" : "No",
                        _fila: u
                    };
                });
                callback({
                    draw: _data.draw,
                    recordsTotal: resp.totalRegistros || 0,
                    recordsFiltered: resp.totalRegistros || 0,
                    data: filas
                });
            }).catch(function (err) {
                dependencias.mostrarAviso(err.message, "error");
                callback({
                    draw: _data.draw,
                    recordsTotal: 0,
                    recordsFiltered: 0,
                    data: []
                });
            });
        };
        if (opciones.responsive) opciones.responsive.details = false;
    }

    enlazarModal();
    cargarPerfilesModal().catch(function () { });

    return {
        filtros: filtros,
        filtroInicial: filtroInicial,
        buscar: buscar,
        columnas: columnas,
        configurarOpcionesTabla: configurarOpcionesTabla,
        abrirNuevo: abrirNuevo
    };
}