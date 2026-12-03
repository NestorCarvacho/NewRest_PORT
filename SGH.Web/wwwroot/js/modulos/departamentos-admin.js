import { renderizadorCeldaTruncada } from "../core/celda-truncada.js";

var RUTA_MID = "/Configuracion/Mid/MidDepartamentos.cs";
var catalogoUnidades = null;

export function crearDepartamentosAdmin(dependencias) {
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
        return { unidadNegocioId: "", divisionId: "", incluirInactivas: false };
    }

    function filtros() {
        return [];
    }

    function comoLista(resp) {
        return Array.isArray(resp) ? resp : [];
    }

    function cargarUnidades() {
        if (catalogoUnidades) return Promise.resolve(catalogoUnidades);
        return mid("catalogo").then(function (unidades) {
            catalogoUnidades = comoLista(unidades);
            return catalogoUnidades;
        });
    }

    function cargarDivisiones(unidadId, incluirInactivas) {
        var id = unidadId ? parseInt(unidadId, 10) : null;
        if (id != null && (isNaN(id) || id <= 0)) id = null;
        var payload = { unidadNegocioId: id };
        if (incluirInactivas) payload.incluirInactivas = true;
        return mid("divisiones", payload).then(comoLista);
    }

    function fusionarDetalle(obtener, filaLista) {
        var base = Object.assign({}, filaLista || {}, obtener || {});
        if (obtener && obtener.divisionId != null) base.divisionId = obtener.divisionId;
        if (obtener && obtener.unidadNegocioId != null) base.unidadNegocioId = obtener.unidadNegocioId;
        if (obtener && obtener.nombre != null) base.nombre = obtener.nombre;
        if (obtener && Object.prototype.hasOwnProperty.call(obtener, "isActive")) base.isActive = obtener.isActive;
        return base;
    }

    function opcionesUnidad(detalle) {
        var filas = (catalogoUnidades || []).slice();
        if (detalle && detalle.unidadNegocioId > 0) {
            var idUnidad = detalle.unidadNegocioId;
            if (!filas.some(function (u) { return Number(u.id) === Number(idUnidad); })) {
                filas.push({
                    id: idUnidad,
                    nombre: detalle.unidadNegocioNombre || ("Unidad " + idUnidad)
                });
            }
        }
        return dependencias.aOpcion(filas.map(function (u) {
            return { id: u.id, etiqueta: u.nombre };
        }));
    }

    function opcionesDivision(divisiones, detalle) {
        var filas = (divisiones || []).slice();
        if (detalle && detalle.divisionId > 0) {
            var idDiv = detalle.divisionId;
            if (!filas.some(function (d) { return Number(d.id) === Number(idDiv); })) {
                filas.push({
                    id: idDiv,
                    nombre: detalle.divisionNombre || ("División " + idDiv)
                });
            }
        }
        return dependencias.aOpcion(filas.map(function (d) {
            return { id: d.id, etiqueta: d.nombre };
        }));
    }

    function buscar(filtro, enviarMid) {
        var unidad = filtro.unidadNegocioId ? parseInt(filtro.unidadNegocioId, 10) : null;
        var division = filtro.divisionId ? parseInt(filtro.divisionId, 10) : null;
        return mid("listar", {
            unidadNegocioId: unidad,
            divisionId: division,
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
            division: origen.divisionNombre || origen.divisionId || "",
            unidad: origen.unidadNegocioNombre || origen.unidadNegocioId || "",
            activo: origen.isActive === false ? "No" : "Sí",
            _fila: origen
        };
    }

    function columnas() {
        return ["acciones", "id", "nombre", "division", "unidad", "activo"].map(function (clave) {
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
                        if (registro && registro.id != null) eliminarDepartamento(registro.id);
                    });
                    contenedor.append(editar, eliminar);
                    td.replaceChildren(contenedor);
                }
            };
        });
    }

    function enlazarCascadaUnidadDivision(form) {
        var selUnidad = form.querySelector("[name='unidadNegocioId']");
        var selDivision = form.querySelector("[name='divisionId']");
        if (!selUnidad || !selDivision) return;
        selUnidad.addEventListener("change", function () {
            cargarDivisiones(selUnidad.value).then(function (divisiones) {
                poblarSelect(selDivision, dependencias.aOpcion((divisiones || []).map(function (d) {
                    return { id: d.id, etiqueta: d.nombre };
                })), false);
                dependencias.inicializarSelectores(form);
            }).catch(function (err) {
                dependencias.mostrarAviso(err.message, "error");
            });
        });
    }

    function enlazarFiltrosModulo(form) {
        return cargarUnidades().then(function () {
            var selUnidad = form.querySelector("[name='unidadNegocioId']");
            var selDivision = form.querySelector("[name='divisionId']");
            if (selUnidad) {
                poblarSelect(selUnidad, opcionesUnidad(), "Todas");
            }
            return cargarDivisiones(selUnidad && selUnidad.value).then(function (divisiones) {
                if (selDivision) {
                    poblarSelect(selDivision, dependencias.aOpcion((divisiones || []).map(function (d) {
                        return { id: d.id, etiqueta: d.nombre };
                    })), "Todas");
                }
                dependencias.inicializarSelectores(form);
                enlazarCascadaUnidadDivision(form);
            });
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
                        valor: esEdicion && detalle.unidadNegocioId > 0 ? String(detalle.unidadNegocioId) : ""
                    }),
                    dependencias.campo("divisionId", "División", "select", [], {
                        requerido: true,
                        sinVacio: true,
                        busqueda: true,
                        valor: ""
                    }),
                    dependencias.campo("nombre", "Nombre", "text", [], {
                        requerido: true,
                        valor: esEdicion ? detalle.nombre || "" : ""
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
                    divisionId: parseInt(datos.divisionId, 10),
                    inactivo: datos.inactivo === true
                }).then(function () {
                    dependencias.mostrarAviso(esEdicion ? "Departamento actualizado." : "Departamento creado.", "success");
                    return dependencias.cargar("departamentos", { bloquearPantalla: false, avisarConteoFilas: false });
                });
            });
            enlazarCascadaUnidadDivision(form);
            if (!esEdicion) {
                dependencias.inicializarSelectores(form);
                dependencias.abrirPanel("Nuevo departamento", form);
                return;
            }
            var selUnidad = form.querySelector("[name='unidadNegocioId']");
            var selDivision = form.querySelector("[name='divisionId']");
            var unidadId = detalle.unidadNegocioId > 0 ? detalle.unidadNegocioId : null;
            var divisionesPromise = unidadId
                ? cargarDivisiones(unidadId, true)
                : cargarDivisiones(null, true).then(function (todas) {
                    var filaDiv = (todas || []).find(function (d) {
                        return Number(d.id) === Number(detalle.divisionId);
                    });
                    if (filaDiv && filaDiv.unidadNegocioId > 0 && selUnidad) {
                        unidadId = filaDiv.unidadNegocioId;
                        selUnidad.value = String(unidadId);
                        return cargarDivisiones(unidadId, true);
                    }
                    return todas;
                });
            return divisionesPromise.then(function (divisiones) {
                if (unidadId && selUnidad) selUnidad.value = String(unidadId);
                if (selDivision) {
                    poblarSelect(selDivision, opcionesDivision(divisiones, detalle), false);
                    if (detalle.divisionId > 0) selDivision.value = String(detalle.divisionId);
                }
                dependencias.inicializarSelectores(form);
                dependencias.abrirPanel("Editar departamento", form);
            });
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

    function eliminarDepartamento(id) {
        if (!window.confirm("¿Eliminar departamento " + id + "?")) return;
        mid("eliminar", { id: id }).then(function () {
            dependencias.mostrarAviso("Departamento eliminado.", "success");
            return dependencias.cargar("departamentos", { bloquearPantalla: false, avisarConteoFilas: false });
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