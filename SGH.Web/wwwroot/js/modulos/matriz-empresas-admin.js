import { renderizadorCeldaTruncada } from "../core/celda-truncada.js";

var RUTA_MID = "/Configuracion/Mid/MidMatrizEmpresas.cs";
var catalogoFormulario = null;

export function crearMatrizEmpresasAdmin(dependencias) {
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
        return { empresaMandanteId: "", areaId: "" };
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

    function opcionesEmpresaMandante(catalogo, detalle) {
        var filas = (catalogo.empresasMandante || []).slice();
        if (detalle && detalle.empresaMandanteId > 0) {
            var idEmp = detalle.empresaMandanteId;
            if (!filas.some(function (e) { return Number(e.Id) === Number(idEmp); })) {
                filas.push({
                    Id: idEmp,
                    Nombre: detalle.empresaMandanteNombre || ("Empresa " + idEmp)
                });
            }
        }
        return dependencias.aOpcion(filas.map(function (e) {
            return { id: e.Id, etiqueta: e.Nombre };
        }));
    }

    function opcionesArea(catalogo, detalle) {
        var filas = (catalogo.areas || []).slice();
        if (detalle && detalle.areaEmpresaContratistaId > 0) {
            var idArea = detalle.areaEmpresaContratistaId;
            if (!filas.some(function (a) { return Number(a.Id) === Number(idArea); })) {
                filas.push({
                    Id: idArea,
                    Nombre: detalle.areaNombre || ("Área " + idArea)
                });
            }
        }
        return dependencias.aOpcion(filas.map(function (a) {
            return { id: a.Id, etiqueta: a.Nombre };
        }));
    }

    function buscar(filtro, enviarMid) {
        var empresaMandante = filtro.empresaMandanteId ? parseInt(filtro.empresaMandanteId, 10) : null;
        var area = filtro.areaId ? parseInt(filtro.areaId, 10) : null;
        return mid("listar", {
            empresaMandanteId: empresaMandante,
            areaId: area
        }, enviarMid).then(function (resp) {
            return Array.isArray(resp) ? resp : (resp && resp.filas) || resp || [];
        });
    }

    function fila(origen) {
        return {
            acciones: origen,
            id: origen.empresaMandanteId + "-" + origen.areaEmpresaContratistaId,
            empresaMandante: origen.empresaMandanteNombre || "",
            area: origen.areaNombre || "",
            empresaContratista: origen.empresaContratatista || "",
            fechaCreacion: origen.fechaCreacion ? formatearFecha(origen.fechaCreacion) : "",
            _fila: origen
        };
    }

    function formatearFecha(fecha) {
        if (!fecha) return "";
        try {
            var f = new Date(fecha);
            return f.toLocaleDateString("es-CL") + " " + f.toLocaleTimeString("es-CL", { hour: "2-digit", minute: "2-digit" });
        } catch {
            return String(fecha);
        }
    }

    function columnas() {
        return ["acciones", "empresaMandante", "area", "empresaContratista", "fechaCreacion"].map(function (clave) {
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
                        if (registro && registro.empresaMandanteId != null && registro.areaEmpresaContratistaId != null) {
                            abrirEdicion(registro.empresaMandanteId, registro.areaEmpresaContratistaId, registro);
                        }
                    });
                    var eliminar = document.createElement("button");
                    eliminar.type = "button";
                    eliminar.className = "boton-secundario";
                    eliminar.textContent = "Eliminar";
                    eliminar.addEventListener("click", function () {
                        if (registro && registro.empresaMandanteId != null && registro.areaEmpresaContratistaId != null) {
                            eliminarRelacion(registro.empresaMandanteId, registro.areaEmpresaContratistaId);
                        }
                    });
                    contenedor.append(editar, eliminar);
                    td.replaceChildren(contenedor);
                }
            };
        });
    }

    function enlazarFiltrosModulo(form) {
        return cargarCatalogoFormulario().then(function (catalogo) {
            var selMandante = form.querySelector("[name='empresaMandanteId']");
            if (selMandante) {
                poblarSelect(selMandante, opcionesEmpresaMandante(catalogo, null), "Todas");
            }
            var selArea = form.querySelector("[name='areaId']");
            if (selArea) {
                poblarSelect(selArea, opcionesArea(catalogo, null), "Todas");
            }
        }).catch(function (err) {
            dependencias.mostrarAviso(err && err.message ? err.message : "No se pudieron cargar los filtros.", "error");
            throw err;
        });
    }

    function abrirFormulario(detalle) {
        var esEdicion = !!detalle;
        cargarCatalogoFormulario().then(function (catalogo) {
            var empresas = opcionesEmpresaMandante(catalogo, esEdicion ? detalle : null);
            var areas = opcionesArea(catalogo, esEdicion ? detalle : null);
            var secciones = [
                dependencias.seccion("Datos", [
                    dependencias.campo("empresaMandanteId", "Empresa Mandante", "select", empresas, {
                        requerido: true,
                        sinVacio: true,
                        busqueda: true,
                        valor: esEdicion ? String(detalle.empresaMandanteId || "") : ""
                    }),
                    dependencias.campo("areaEmpresaContratistaId", "Área Empresa Contratista", "select", areas, {
                        requerido: true,
                        sinVacio: true,
                        busqueda: true,
                        valor: esEdicion ? String(detalle.areaEmpresaContratistaId || "") : ""
                    })
                ])
            ];
            dependencias.formulario({
                titulo: esEdicion ? "Editar Relación" : "Nueva Relación",
                secciones: secciones,
                aceptar: esEdicion ? "Guardar" : "Crear",
                aceptarHandler: esEdicion ? guardarEdicion : crearRelacion
            });
        }).catch(function (err) {
            dependencias.mostrarAviso(err && err.message ? err.message : "Error al cargar el formulario.", "error");
        });
    }

    function crearRelacion(datos) {
        var empresaMandante = parseInt(datos.empresaMandanteId, 10) || 0;
        var area = parseInt(datos.areaEmpresaContratistaId, 10) || 0;
        if (empresaMandante <= 0 || area <= 0) {
            dependencias.mostrarAviso("Debe seleccionar empresa mandante y área.", "error");
            return Promise.reject(new Error("Datos incompletos"));
        }
        return mid("crear", {
            empresaMandanteId: empresaMandante,
            areaEmpresaContratistaId: area
        }).then(function () {
            dependencias.mostrarAviso("Relación creada correctamente.", "success");
            return true;
        });
    }

    function guardarEdicion(datos) {
        return crearRelacion(datos);
    }

    function abrirEdicion(empresaMandanteId, areaId, detalle) {
        mid("obtener", {
            empresaMandanteId: empresaMandanteId,
            areaEmpresaContratistaId: areaId
        }).then(function (data) {
            var registro = data || detalle;
            abrirFormulario(registro);
        }).catch(function (err) {
            dependencias.mostrarAviso(err && err.message ? err.message : "Error al obtener detalles.", "error");
        });
    }

    function eliminarRelacion(empresaMandanteId, areaId) {
        if (!confirm("¿Desea eliminar esta relación?")) return Promise.resolve(false);
        return mid("eliminar", {
            empresaMandanteId: empresaMandanteId,
            areaEmpresaContratistaId: areaId
        }).then(function () {
            dependencias.mostrarAviso("Relación eliminada correctamente.", "success");
            return true;
        });
    }

    return {
        buscar: buscar,
        fila: fila,
        columnas: columnas,
        filtros: filtros,
        filtroInicial: filtroInicial,
        abrirFormulario: abrirFormulario,
        enlazarFiltrosModulo: enlazarFiltrosModulo
    };
}
