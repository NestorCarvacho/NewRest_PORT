import { renderizadorCeldaTruncada } from "../core/celda-truncada.js";

var RUTA_MID = "/Configuracion/Mid/MidDivisiones.cs";
var catalogoUnidades = null;

export function crearDivisionesAdmin(dependencias) {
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
        return { unidadNegocioId: "", nombre: "", incluirInactivas: false };
    }

    function filtros() {
        return [];
    }

    function cargarUnidades() {
        if (catalogoUnidades) return Promise.resolve(catalogoUnidades);
        return mid("catalogo").then(function (unidades) {
            catalogoUnidades = Array.isArray(unidades) ? unidades : [];
            return catalogoUnidades;
        });
    }

    function opcionesUnidad(detalle) {
        var filas = (catalogoUnidades || []).slice();
        if (detalle && detalle.unidadNegocioId > 0) {
            var idUnidad = detalle.unidadNegocioId;
            if (!filas.some(function (u) { return Number(u.id) === Number(idUnidad); })) {
                filas.push({ id: idUnidad, nombre: detalle.unidadNegocioNombre || ("Unidad " + idUnidad) });
            }
        }
        return dependencias.aOpcion(filas.map(function (u) {
            return { id: u.id, etiqueta: u.nombre };
        }));
    }

    function buscar(filtro, enviarMid) {
        var unidad = filtro.unidadNegocioId ? parseInt(filtro.unidadNegocioId, 10) : null;
        return mid("listar", {
            unidadNegocioId: unidad,
            nombre: filtro.nombre || "",
            incluirInactivas: !!filtro.incluirInactivas
        }, enviarMid).then(function (resp) {
            return Array.isArray(resp) ? resp : (resp && resp.filas) || resp || [];
        });
    }

    function fila(origen) {
        return {
            acciones: origen,
            id: origen.id,
            nombre: origen.nombre || "",
            unidad: origen.unidadNegocioNombre || origen.unidadNegocioId || "",
            activa: origen.isActive === false ? "No" : "Sí",
            _fila: origen
        };
    }

    function columnas() {
        return ["acciones", "id", "nombre", "unidad", "activa"].map(function (clave) {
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
                    eliminar.textContent = "Eliminar";
                    eliminar.addEventListener("click", function () {
                        if (registro && registro.id != null) eliminarDivision(registro.id);
                    });
                    contenedor.append(editar, eliminar);
                    td.replaceChildren(contenedor);
                }
            };
        });
    }

    function enlazarFiltrosModulo(form) {
        return cargarUnidades().then(function (unidades) {
            var sel = form.querySelector("[name='unidadNegocioId']");
            if (!sel) return;
            poblarSelect(sel, dependencias.aOpcion((unidades || []).map(function (u) {
                return { id: u.id, etiqueta: u.nombre };
            })), "Todas");
            dependencias.inicializarSelectores(form);
        }).catch(function (err) {
            dependencias.mostrarAviso(err && err.message ? err.message : "No se pudieron cargar los filtros.", "error");
            throw err;
        });
    }

    function abrirFormulario(detalle) {
        var esEdicion = !!detalle;
        cargarUnidades().then(function () {
            var unidades = opcionesUnidad(esEdicion ? detalle : null);
            var secciones = [
                dependencias.seccion("Datos", [
                    dependencias.campo("id", "", "hidden", [], {
                        valor: esEdicion && detalle.id != null ? String(detalle.id) : ""
                    }),
                    dependencias.campo("unidadNegocioId", "Unidad de negocio", "select", unidades, {
                        requerido: true,
                        sinVacio: true,
                        busqueda: true,
                        valor: esEdicion ? String(detalle.unidadNegocioId || "") : ""
                    }),
                    dependencias.campo("nombre", "Nombre", "text", [], {
                        requerido: true,
                        valor: esEdicion ? detalle.nombre || "" : ""
                    }),
                    dependencias.campo("inactivo", "Inactiva", "checkbox", [], {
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
                    unidadNegocioId: parseInt(datos.unidadNegocioId, 10),
                    inactivo: datos.inactivo === true
                }).then(function () {
                    dependencias.mostrarAviso(esEdicion ? "División actualizada." : "División creada.", "success");
                    return dependencias.cargar("divisiones", { bloquearPantalla: false, avisarConteoFilas: false });
                });
            });
            dependencias.inicializarSelectores(form);
            dependencias.abrirPanel(esEdicion ? "Editar división" : "Nueva división", form);
        }).catch(function (err) {
            dependencias.mostrarAviso(err.message, "error");
        });
    }

    function fusionarDetalle(obtener, filaLista) {
        return Object.assign({}, filaLista || {}, obtener || {});
    }

    function abrirEdicion(id, filaLista) {
        mid("obtener", { id: id }).then(function (obtener) {
            abrirFormulario(fusionarDetalle(obtener, filaLista));
        }).catch(function (err) {
            dependencias.mostrarAviso(err.message, "error");
        });
    }

    function eliminarDivision(id) {
        if (!window.confirm("¿Eliminar división " + id + "?")) return;
        mid("eliminar", { id: id }).then(function () {
            dependencias.mostrarAviso("División eliminada.", "success");
            return dependencias.cargar("divisiones", { bloquearPantalla: false, avisarConteoFilas: false });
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