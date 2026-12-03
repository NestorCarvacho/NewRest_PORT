import { renderizadorCeldaTruncada } from "../core/celda-truncada.js";

var RUTA_MID = "/Configuracion/Mid/MidAreasEmpresa.cs";
var catalogoFormulario = null;

export function crearAreasEmpresaAdmin(dependencias) {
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
        return { empresaId: "", nombre: "", incluirInactivas: false };
    }

    function filtros() {
        return [];
    }

    function cargarCatalogoFormulario() {
        if (catalogoFormulario) return Promise.resolve(catalogoFormulario);
        return mid("catalogo").then(function (data) {
            catalogoFormulario = data;
            return data;
        });
    }

    function opcionesEmpresa(catalogo, detalle) {
        var filas = (catalogo.empresas || []).slice();
        if (detalle && detalle.empresaId > 0) {
            var idEmp = detalle.empresaId;
            if (!filas.some(function (e) { return Number(e.id) === Number(idEmp); })) {
                filas.push({
                    id: idEmp,
                    nombre: detalle.empresaNombre || ("Empresa " + idEmp)
                });
            }
        }
        return dependencias.aOpcion(filas.map(function (e) {
            var etiqueta = e.rut ? e.nombre + " (" + e.rut + ")" : e.nombre;
            return { id: e.id, etiqueta: etiqueta };
        }));
    }

    function opcionesTurno(catalogo, detalle) {
        var filas = (catalogo.turnos || []).slice();
        if (detalle && detalle.turnoId > 0) {
            var idTurno = detalle.turnoId;
            if (!filas.some(function (t) { return Number(t.id) === Number(idTurno); })) {
                filas.push({ id: idTurno, nombre: detalle.turnoNombre || ("Turno " + idTurno) });
            }
        }
        return dependencias.aOpcion(filas.map(function (t) {
            return { id: t.id, etiqueta: t.nombre };
        }));
    }

    function buscar(filtro, enviarMid) {
        var empresa = filtro.empresaId ? parseInt(filtro.empresaId, 10) : null;
        return mid("listar", {
            empresaId: empresa,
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
            empresa: origen.empresaNombre || origen.empresaId || "",
            turno: origen.turnoNombre || "—",
            mandante: origen.asociadaMandanteSesion ? "Sí" : "No",
            activa: origen.isActive === false ? "No" : "Sí",
            _fila: origen
        };
    }

    function columnas() {
        return ["acciones", "id", "nombre", "empresa", "turno", "mandante", "activa"].map(function (clave) {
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
                        if (registro && registro.id != null) eliminarArea(registro.id);
                    });
                    contenedor.append(editar, eliminar);
                    td.replaceChildren(contenedor);
                }
            };
        });
    }

    function enlazarFiltrosModulo(form) {
        return cargarCatalogoFormulario().then(function (catalogo) {
            var sel = form.querySelector("[name='empresaId']");
            if (!sel) return;
            poblarSelect(sel, opcionesEmpresa(catalogo, null), "Todas");
            dependencias.inicializarSelectores(form);
        }).catch(function (err) {
            dependencias.mostrarAviso(err && err.message ? err.message : "No se pudieron cargar los filtros.", "error");
            throw err;
        });
    }

    function abrirFormulario(detalle) {
        var esEdicion = !!detalle;
        cargarCatalogoFormulario().then(function (catalogo) {
            var empresas = opcionesEmpresa(catalogo, esEdicion ? detalle : null);
            var turnos = opcionesTurno(catalogo, esEdicion ? detalle : null);
            var secciones = [
                dependencias.seccion("Datos", [
                    dependencias.campo("id", "", "hidden", [], {
                        valor: esEdicion && detalle.id != null ? String(detalle.id) : ""
                    }),
                    dependencias.campo("empresaId", "Empresa contratista", "select", empresas, {
                        requerido: true,
                        sinVacio: true,
                        busqueda: true,
                        valor: esEdicion ? String(detalle.empresaId || "") : ""
                    }),
                    dependencias.campo("turnoId", "Turno por defecto", "select", turnos, {
                        busqueda: true,
                        valor: esEdicion && detalle.turnoId ? String(detalle.turnoId) : ""
                    }),
                    dependencias.campo("nombre", "Nombre", "text", [], {
                        requerido: true,
                        valor: esEdicion ? detalle.nombre || "" : ""
                    }),
                    dependencias.campo("asociarMandante", "Disponible para el mandante de sesión", "checkbox", [], {
                        interruptor: true,
                        valor: esEdicion ? detalle.asociadaMandanteSesion !== false : true
                    }),
                    dependencias.campo("inactivo", "Inactiva", "checkbox", [], {
                        interruptor: true,
                        valor: esEdicion ? detalle.isActive === false : false
                    })
                ])
            ];
            var form = dependencias.formulario(secciones, "Guardar", !esEdicion, function (datos) {
                var id = datos.id ? parseInt(datos.id, 10) : 0;
                var turno = datos.turnoId ? parseInt(datos.turnoId, 10) : null;
                return mid(esEdicion ? "editar" : "crear", {
                    id: esEdicion ? id : undefined,
                    nombre: datos.nombre,
                    empresaId: parseInt(datos.empresaId, 10),
                    turnoId: turno,
                    inactivo: datos.inactivo === true,
                    sinAsociarMandante: datos.asociarMandante !== true
                }).then(function () {
                    dependencias.mostrarAviso(esEdicion ? "Área actualizada." : "Área creada.", "success");
                    catalogoFormulario = null;
                    return dependencias.cargar("areasempresa", { bloquearPantalla: false, avisarConteoFilas: false });
                });
            });
            dependencias.inicializarSelectores(form);
            dependencias.abrirPanel(esEdicion ? "Editar área" : "Nueva área", form);
        }).catch(function (err) {
            dependencias.mostrarAviso(err.message, "error");
        });
    }

    function abrirEdicion(id, filaLista) {
        mid("obtener", { id: id }).then(function (obtener) {
            abrirFormulario(Object.assign({}, filaLista || {}, obtener || {}));
        }).catch(function (err) {
            dependencias.mostrarAviso(err.message, "error");
        });
    }

    function eliminarArea(id) {
        if (!window.confirm("¿Eliminar área " + id + "?")) return;
        mid("eliminar", { id: id }).then(function () {
            dependencias.mostrarAviso("Área eliminada.", "success");
            return dependencias.cargar("areasempresa", { bloquearPantalla: false, avisarConteoFilas: false });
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