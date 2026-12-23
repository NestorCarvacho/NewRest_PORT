import { renderizadorCeldaTruncada } from "../core/celda-truncada.js";

var RUTA_MID = "/Configuracion/Mid/MidPabellones.cs";
var catalogoFormulario = null;

export function crearPabellonesAdmin(dependencias) {
    function poblarSelect(select, opciones, vacio) {
        if (!select) return;
        if (dependencias.llenarSelect) dependencias.llenarSelect(select, opciones, vacio);
        else dependencias.actualizarSelector(select, opciones, vacio);
        dependencias.actualizarSelector(select);
    }

    function mid(opcion, datos, enviarMid) {
        var enviar = enviarMid || dependencias.enviar;
        return enviar(RUTA_MID, Object.assign({ opcion: opcion }, datos || {}));
    }

    function filtroInicial() {
        return { campamentoId: "", tipoModuloId: "", nombre: "", incluirInactivas: false };
    }

    function filtros() {
        return [];
    }

    function cargarCatalogo() {
        if (catalogoFormulario) return Promise.resolve(catalogoFormulario);
        return mid("catalogo").then(function (data) {
            catalogoFormulario = data || { campamentos: [], tiposModulo: [] };
            return catalogoFormulario;
        });
    }

    function opcionesCampamento(detalle) {
        var filas = (catalogoFormulario && catalogoFormulario.campamentos || []).slice();
        if (detalle && detalle.campamentoId > 0) {
            var idCamp = detalle.campamentoId;
            if (!filas.some(function (c) { return Number(c.id) === Number(idCamp); })) {
                filas.push({
                    id: idCamp,
                    nombre: detalle.campamentoNombre || ("Campamento " + idCamp)
                });
            }
        }
        return dependencias.aOpcion(filas.map(function (c) {
            return { id: c.id, etiqueta: c.nombre };
        }));
    }

    function opcionesTipoModulo(detalle) {
        var filas = (catalogoFormulario && catalogoFormulario.tiposModulo || []).slice();
        if (detalle && detalle.tipoModuloId > 0) {
            var idTipo = detalle.tipoModuloId;
            if (!filas.some(function (t) { return Number(t.id) === Number(idTipo); })) {
                filas.push({
                    id: idTipo,
                    nombre: detalle.tipoModuloNombre || ("Tipo " + idTipo)
                });
            }
        }
        return dependencias.aOpcion(filas.map(function (t) {
            return { id: t.id, etiqueta: t.nombre };
        }));
    }

    function payloadCampamento(filtro) {
        if (filtro.campamentoId === "0") return { todosCampamentos: true };
        if (filtro.campamentoId) {
            return { campamentoId: parseInt(filtro.campamentoId, 10) };
        }
        return {};
    }

    function buscar(filtro, enviarMid) {
        var tipo = filtro.tipoModuloId ? parseInt(filtro.tipoModuloId, 10) : null;
        return mid("listar", Object.assign({
            nombre: filtro.nombre || "",
            tipoModuloId: tipo,
            incluirInactivas: !!filtro.incluirInactivas
        }, payloadCampamento(filtro)), enviarMid).then(function (resp) {
            return Array.isArray(resp) ? resp : (resp && resp.filas) || resp || [];
        });
    }

    function fusionarDetalle(obtener, filaLista) {
        return Object.assign({}, filaLista || {}, obtener || {});
    }

    function fila(origen) {
        return {
            acciones: origen,
            nombre: origen.nombre || "",
            campamento: origen.campamentoNombre || "",
            tipo: origen.tipoModuloNombre || "",
            activo: origen.isActive === false ? "No" : "Sí",
            _fila: origen
        };
    }

    function columnas() {
        return ["acciones", "nombre", "campamento", "tipo", "activo"].map(function (clave) {
            if (clave !== "acciones") return { data: clave, render: renderizadorCeldaTruncada() };
            return {
                data: "acciones",
                orderable: false,
                defaultContent: "",
                render: function () { return ""; },
                createdCell: function (td, _cell, rowData) {
                    var registro = rowData && rowData._fila != null ? rowData._fila : rowData;
                    var contenedor = document.createElement("div");
                    contenedor.className = "celda-acciones";
                    var editar = document.createElement("button");
                    editar.type = "button";
                    editar.className = "boton-secundario";
                    editar.textContent = "Editar";
                    editar.addEventListener("click", function () {
                        if (registro && registro.id != null) abrirEdicion(registro.id, registro);
                    });
                    var eliminar = document.createElement("button");
                    eliminar.type = "button";
                    eliminar.className = "boton-secundario";
                    eliminar.textContent = "Desactivar";
                    eliminar.addEventListener("click", function () {
                        if (registro && registro.id != null) desactivarPabellon(registro.id, registro.nombre);
                    });
                    contenedor.append(editar, eliminar);
                    td.replaceChildren(contenedor);
                }
            };
        });
    }

    function opcionesCampamentoFiltro() {
        var extras = dependencias.aOpcion([
            { id: "", etiqueta: "Campamento en sesión" },
            { id: "0", etiqueta: "Todos (minera)" }
        ]);
        return extras.concat(opcionesCampamento());
    }

    function enlazarFiltrosModulo(form) {
        return cargarCatalogo().then(function () {
            var selCamp = form.querySelector("[name='campamentoId']");
            var selTipo = form.querySelector("[name='tipoModuloId']");
            if (selCamp) poblarSelect(selCamp, opcionesCampamentoFiltro(), false);
            if (selTipo) poblarSelect(selTipo, opcionesTipoModulo(), "Todos");
            dependencias.inicializarSelectores(form);
        }).catch(function (err) {
            dependencias.mostrarAviso(err && err.message ? err.message : "No se pudieron cargar los filtros.", "error");
            throw err;
        });
    }

    function abrirFormulario(detalle) {
        var esEdicion = !!detalle;
        cargarCatalogo().then(function () {
            var secciones = [
                dependencias.seccion("Datos", [
                    dependencias.campo("id", "", "hidden", [], {
                        valor: esEdicion && detalle.id != null ? String(detalle.id) : ""
                    }),
                    dependencias.campo("campamentoId", "Campamento", "select", opcionesCampamento(esEdicion ? detalle : null), {
                        requerido: true,
                        sinVacio: true,
                        busqueda: true,
                        valor: esEdicion && detalle.campamentoId > 0 ? String(detalle.campamentoId) : ""
                    }),
                    dependencias.campo("tipoModuloId", "Tipo de módulo", "select", opcionesTipoModulo(esEdicion ? detalle : null), {
                        requerido: true,
                        sinVacio: true,
                        busqueda: true,
                        valor: esEdicion && detalle.tipoModuloId > 0 ? String(detalle.tipoModuloId) : ""
                    }),
                    dependencias.campo("nombre", "Nombre", "text", [], {
                        requerido: true,
                        valor: esEdicion ? detalle.nombre || "" : ""
                    }),
                    dependencias.campo("observacion", "Observación", "textarea", [], {
                        valor: esEdicion ? detalle.observacion || "" : ""
                    }),
                    dependencias.campo("inactivo", "Inactivo", "checkbox", [], {
                        interruptor: true,
                        valor: esEdicion ? detalle.isActive === false : false
                    })
                ])
            ];
            var form = dependencias.formulario(secciones, "Guardar", !esEdicion, function (datos) {
                var id = datos.id ? parseInt(datos.id, 10) : 0;
                return mid(esEdicion ? "editar" : "crear", {
                    id: esEdicion ? id : undefined,
                    nombre: datos.nombre,
                    campamentoId: parseInt(datos.campamentoId, 10),
                    tipoModuloId: parseInt(datos.tipoModuloId, 10),
                    observacion: datos.observacion || "",
                    inactivo: datos.inactivo === true
                }).then(function () {
                    dependencias.mostrarAviso(esEdicion ? "Pabellón actualizado." : "Pabellón creado.", "success");
                    return dependencias.cargar("pabellones", { bloquearPantalla: false, avisarConteoFilas: false });
                });
            });
            dependencias.inicializarSelectores(form);
            dependencias.abrirPanel(esEdicion ? "Editar pabellón" : "Nuevo pabellón", form);
        }).catch(function (err) {
            dependencias.mostrarAviso(err.message, "error");
        });
    }

    function abrirEdicion(id, filaLista) {
        mid("obtener", { id: id }).then(function (obtener) {
            abrirFormulario(fusionarDetalle(obtener, filaLista));
        }).catch(function (err) {
            dependencias.mostrarAviso(err.message, "error");
        });
    }

    function desactivarPabellon(id, nombre) {
        var etiqueta = nombre ? String(nombre).trim() : "este pabellón";
        if (!window.confirm("¿Desactivar " + etiqueta + "?")) return;
        mid("eliminar", { id: id }).then(function () {
            dependencias.mostrarAviso("Pabellón desactivado.", "success");
            return dependencias.cargar("pabellones", { bloquearPantalla: false, avisarConteoFilas: false });
        }).catch(function (err) {
            dependencias.mostrarAviso(err.message, "error");
        });
    }

    function abrirNuevo() {
        abrirFormulario(null);
    }

    return {
        filtros: filtros,
        filtroInicial: filtroInicial,
        buscar: buscar,
        fila: fila,
        columnas: columnas,
        abrirNuevo: abrirNuevo,
        enlazarFiltrosModulo: enlazarFiltrosModulo
    };
}