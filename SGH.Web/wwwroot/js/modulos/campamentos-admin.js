import { renderizadorCeldaTruncada } from "../core/celda-truncada.js";

var RUTA_MID = "/Configuracion/Mid/MidCampamentos.cs";
var catalogoMandantes = null;

export function crearCampamentosAdmin(dependencias) {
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
        return { empresaMandanteId: "", nombre: "", incluirInactivas: false };
    }

    function filtros() {
        return [];
    }

    function comoLista(resp) {
        return Array.isArray(resp) ? resp : [];
    }

    function cargarMandantes() {
        if (catalogoMandantes) return Promise.resolve(catalogoMandantes);
        return mid("catalogo").then(function (mandantes) {
            catalogoMandantes = comoLista(mandantes);
            return catalogoMandantes;
        });
    }

    function opcionesMandante(detalle) {
        var filas = (catalogoMandantes || []).slice();
        if (detalle && detalle.empresaMandanteId > 0) {
            var idMandante = detalle.empresaMandanteId;
            if (!filas.some(function (m) { return Number(m.id) === Number(idMandante); })) {
                filas.push({
                    id: idMandante,
                    nombre: detalle.empresaMandanteNombre || ("Mandante " + idMandante)
                });
            }
        }
        return dependencias.aOpcion(filas.map(function (m) {
            return { id: m.id, etiqueta: m.nombre };
        }));
    }

    function fusionarDetalle(obtener, filaLista) {
        return Object.assign({}, filaLista || {}, obtener || {});
    }

    function buscar(filtro, enviarMid) {
        var mandante = filtro.empresaMandanteId ? parseInt(filtro.empresaMandanteId, 10) : null;
        return mid("listar", {
            empresaMandanteId: mandante,
            nombre: filtro.nombre || "",
            incluirInactivas: !!filtro.incluirInactivas
        }, enviarMid).then(function (resp) {
            return Array.isArray(resp) ? resp : (resp && resp.filas) || resp || [];
        });
    }

    function fila(origen) {
        return {
            acciones: origen,
            nombre: origen.nombre || "",
            mandante: origen.empresaMandanteNombre || "",
            email: origen.email || "",
            activo: origen.isActive === false ? "No" : "Sí",
            _fila: origen
        };
    }

    function columnas() {
        return ["acciones", "nombre", "mandante", "email", "activo"].map(function (clave) {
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
                        if (registro && registro.id != null) desactivarCampamento(registro.id, registro.nombre);
                    });
                    contenedor.append(editar, eliminar);
                    td.replaceChildren(contenedor);
                }
            };
        });
    }

    function enlazarFiltrosModulo(form) {
        return cargarMandantes().then(function () {
            var selMandante = form.querySelector("[name='empresaMandanteId']");
            if (selMandante) {
                poblarSelect(selMandante, opcionesMandante(), "Todas");
            }
            dependencias.inicializarSelectores(form);
        }).catch(function (err) {
            dependencias.mostrarAviso(err && err.message ? err.message : "No se pudieron cargar los filtros.", "error");
            throw err;
        });
    }

    function abrirFormulario(detalle) {
        var esEdicion = !!detalle;
        cargarMandantes().then(function () {
            var secciones = [
                dependencias.seccion("Datos", [
                    dependencias.campo("id", "", "hidden", [], {
                        valor: esEdicion && detalle.id != null ? String(detalle.id) : ""
                    }),
                    dependencias.campo("empresaMandanteId", "Empresa mandante", "select", opcionesMandante(esEdicion ? detalle : null), {
                        requerido: true,
                        sinVacio: true,
                        busqueda: true,
                        valor: esEdicion && detalle.empresaMandanteId > 0 ? String(detalle.empresaMandanteId) : ""
                    }),
                    dependencias.campo("nombre", "Nombre", "text", [], {
                        requerido: true,
                        valor: esEdicion ? detalle.nombre || "" : ""
                    }),
                    dependencias.campo("email", "Correo", "email", [], {
                        valor: esEdicion ? detalle.email || "" : ""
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
                    empresaMandanteId: parseInt(datos.empresaMandanteId, 10),
                    email: datos.email || "",
                    observacion: datos.observacion || "",
                    inactivo: datos.inactivo === true
                }).then(function () {
                    dependencias.mostrarAviso(esEdicion ? "Campamento actualizado." : "Campamento creado.", "success");
                    return dependencias.cargar("campamentos", { bloquearPantalla: false, avisarConteoFilas: false });
                });
            });
            dependencias.inicializarSelectores(form);
            dependencias.abrirPanel(esEdicion ? "Editar campamento" : "Nuevo campamento", form);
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

    function desactivarCampamento(id, nombre) {
        var etiqueta = nombre ? String(nombre).trim() : "este campamento";
        if (!window.confirm("¿Desactivar " + etiqueta + "?")) return;
        mid("eliminar", { id: id }).then(function () {
            dependencias.mostrarAviso("Campamento desactivado.", "success");
            return dependencias.cargar("campamentos", { bloquearPantalla: false, avisarConteoFilas: false });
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