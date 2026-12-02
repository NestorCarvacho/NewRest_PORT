import { cargarCatalogo } from "/Seguridad/Js/catalogos-seguridad.js";
import { enlazarCampoRut, formatearRut, validarRut } from "../core/rut-chileno.js";

var RUTA_MID = "/Cuenta/Mid/MidUsuarios.cs";

export function crearUsuariosAdmin(dependencias) {
    var mapaPerfiles = {};
    var catalogoPerfiles = Promise.resolve();

    function traducir(texto) {
        return window.SGHI18n ? window.SGHI18n.traducir(texto) : texto;
    }

    function nombrePerfil(id, nombreServidor) {
        if (nombreServidor) return nombreServidor;
        if (id != null && mapaPerfiles[id]) return mapaPerfiles[id];
        return id != null ? String(id) : "";
    }

    function filtros() {
        return [{
            titulo: "Criterios",
            campos: [
                { nombre: "usuarioId", etiqueta: "Usuario (nombre, apellido o RUT)", tipo: "select" },
                { nombre: "perfilId", etiqueta: "Perfil", tipo: "select" },
                { nombre: "incluirInactivos", etiqueta: "Incluir inactivos", tipo: "checkbox" }
            ]
        }];
    }

    function filtroInicial() {
        return { usuarioId: "", perfilId: "", incluirInactivos: false };
    }

    function enlazarFiltrosModulo(form) {
        if (!form) return;
        var selectUsuario = form.querySelector("[name='usuarioId'][data-select2-ajax='1']");
        if (!selectUsuario || !window.jQuery || !window.jQuery.fn.select2) return;
        var $ = window.jQuery;
        var $el = $(selectUsuario);
        if ($el.hasClass("select2-hidden-accessible")) $el.select2("destroy");
        $el.select2({
            width: "100%",
            allowClear: true,
            placeholder: "Todos — buscar por nombre, apellido o RUT",
            minimumInputLength: 2,
            dropdownParent: $("#panel-lateral"),
            language: {
                inputTooShort: function () { return "Escriba al menos 2 caracteres"; },
                searching: function () { return "Buscando…"; },
                noResults: function () { return "Sin resultados"; }
            },
            ajax: {
                delay: 350,
                data: function (params) {
                    return { term: params.term };
                },
                transport: function (params, success, failure) {
                    var termino = (params.data && params.data.term) ? String(params.data.term).trim() : "";
                    dependencias.enviar(RUTA_MID, { opcion: "catalogousuarios", texto: termino })
                        .then(function (filas) {
                            success({
                                results: (filas || []).map(function (f) {
                                    return {
                                        id: String(f.id),
                                        text: f.etiqueta || String(f.id)
                                    };
                                })
                            });
                        })
                        .catch(failure);
                },
                processResults: function (data) {
                    return data;
                }
            }
        });
        var filtro = form._contenedorPadre && form._contenedorPadre._filtro;
        var idPrevio = filtro && filtro.usuarioId ? String(filtro.usuarioId) : "";
        if (idPrevio && dependencias.enviar) {
            dependencias.enviar(RUTA_MID, { opcion: "obtener", id: parseInt(idPrevio, 10) })
                .then(function (u) {
                    var etiqueta = (u.rut ? u.rut + " — " : "") + (u.nombre || "") + " " + (u.apellidos || "");
                    var opcion = new Option(etiqueta.trim(), idPrevio, true, true);
                    $el.append(opcion).trigger("change");
                })
                .catch(function () { /* sin selección previa */ });
        }
    }

    function buscar() {
        return Promise.resolve({ filas: [], serverSide: true });
    }

    function opcionesPerfil(filas) {
        mapaPerfiles = {};
        (filas || []).forEach(function (f) { mapaPerfiles[f.id] = f.etiqueta; });
        return dependencias.aOpcion((filas || []).map(function (f) {
            return { id: f.id, etiqueta: f.etiqueta };
        }));
    }

    function etiquetaPerfil(fila) {
        return nombrePerfil(fila.perfilId, fila.perfilNombre);
    }

    catalogoPerfiles = cargarCatalogo(RUTA_MID, "catalogoperfiles")
        .then(opcionesPerfil)
        .catch(function () { });

    function abrirFormulario(detalle) {
        var esEdicion = !!detalle;
        cargarCatalogo(RUTA_MID, "catalogoperfiles").then(function (filas) {
            var opciones = opcionesPerfil(filas);
            var secciones = [
                dependencias.seccion("Datos", [
                    dependencias.campo("id", "", "hidden", [], {
                        valor: esEdicion && detalle.id != null ? String(detalle.id) : ""
                    }),
                    dependencias.campo("rut", "RUT", "text", [], {
                        requerido: true,
                        valor: esEdicion ? detalle.rut || "" : ""
                    }),
                    dependencias.campo("nombre", "Nombre", "text", [], {
                        requerido: true,
                        valor: esEdicion ? detalle.nombre || "" : ""
                    }),
                    dependencias.campo("apellidos", "Apellidos", "text", [], {
                        requerido: true,
                        valor: esEdicion ? detalle.apellidos || "" : ""
                    }),
                    dependencias.campo("perfilId", "Perfil", "select", opciones, {
                        requerido: true,
                        sinVacio: true,
                        busqueda: true,
                        valor: esEdicion && detalle.perfilId != null ? String(detalle.perfilId) : ""
                    }),
                    dependencias.campo("contrasena", esEdicion ? "Contraseña (opcional)" : "Contraseña", "password", [], {
                        requerido: !esEdicion
                    }),
                    dependencias.campo("inactivo", "Inactivo", "checkbox", [], {
                        interruptor: true,
                        valor: esEdicion ? !detalle.isActive : false
                    })
                ])
            ];
            var form = dependencias.formulario(secciones, "Guardar", !esEdicion, function (datos) {
                var reglaRut = validarRut(datos.rut);
                if (reglaRut) {
                    dependencias.mostrarAviso(reglaRut, "warning");
                    return Promise.reject(new Error(reglaRut));
                }
                var id = datos.id ? parseInt(datos.id, 10) : 0;
                return dependencias.enviar(RUTA_MID, {
                    opcion: esEdicion ? "editar" : "crear",
                    id: esEdicion ? id : undefined,
                    rut: datos.rut,
                    nombre: datos.nombre,
                    apellidos: datos.apellidos,
                    perfilId: parseInt(datos.perfilId, 10),
                    inactivo: datos.inactivo === true,
                    contrasena: datos.contrasena || ""
                }).then(function (res) {
                    dependencias.mostrarAviso(res.mensaje || "Guardado.", "success");
                    return dependencias.cargar("usuarios", { bloquearPantalla: false, avisarConteoFilas: false });
                });
            });
            dependencias.inicializarSelectores(form);
            enlazarCampoRut(form.querySelector("[name='rut']"), dependencias.mostrarAviso);
            dependencias.abrirPanel(esEdicion ? "Editar usuario" : "Nuevo usuario", form);
        }).catch(function (err) {
            dependencias.mostrarAviso(err.message, "error");
        });
    }

    function abrirEdicion(id) {
        dependencias.enviar(RUTA_MID, { opcion: "obtener", id: id })
            .then(function (u) { abrirFormulario(u); })
            .catch(function (err) { dependencias.mostrarAviso(err.message, "error"); });
    }

    function abrirNuevo() {
        abrirFormulario(null);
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
        opciones.pageLength = 10;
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
            var usuarioId = parseInt(filtro.usuarioId, 10);
            var perfilId = parseInt(filtro.perfilId, 10);
            dependencias.enviar(RUTA_MID, {
                opcion: "listar",
                texto: busquedaDt || "",
                usuarioId: usuarioId > 0 ? usuarioId : undefined,
                perfilId: perfilId > 0 ? perfilId : undefined,
                incluirInactivos: !!filtro.incluirInactivos,
                pagina: pagina,
                tamanoPagina: _data.length
            }).then(function (resp) {
                return catalogoPerfiles.then(function () {
                    var filas = (resp.filas || []).map(function (u) {
                        return {
                            id: u.id,
                            rut: formatearRut(u.rut),
                            nombre: u.nombre,
                            apellidos: u.apellidos,
                            perfil: etiquetaPerfil(u),
                            activo: u.isActive ? "Sí" : "No"
                        };
                    });
                    callback({
                        draw: _data.draw,
                        recordsTotal: resp.totalRegistros || 0,
                        recordsFiltered: resp.totalRegistros || 0,
                        data: filas
                    });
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

    return {
        filtros: filtros,
        filtroInicial: filtroInicial,
        buscar: buscar,
        columnas: columnas,
        configurarOpcionesTabla: configurarOpcionesTabla,
        abrirNuevo: abrirNuevo,
        enlazarFiltrosModulo: enlazarFiltrosModulo
    };
}