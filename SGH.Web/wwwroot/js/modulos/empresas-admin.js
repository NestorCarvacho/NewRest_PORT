import { renderizadorCeldaTruncada } from "../core/celda-truncada.js";
import { enlazarCampoRut, formatearRut, validarRut } from "../core/rut-chileno.js";

var RUTA_MID = "/Empresas/Mid/MidEmpresas.cs";

export function crearEmpresasAdmin(dependencias) {
    var catalogoFormulario = null;

    function mid(opcion, datos, enviarMid) {
        var enviar = enviarMid || dependencias.enviar;
        return enviar(RUTA_MID, Object.assign({ opcion: opcion }, datos || {}));
    }

    function filtroInicial() {
        return { rut: "", nombre: "", email: "", incluirInactivas: false };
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

    function opcionesTipo(catalogo, detalle) {
        var filas = (catalogo.tipos || []).slice();
        if (detalle && detalle.tipoEmpresa) {
            var codigo = String(detalle.tipoEmpresa).trim();
            var yaExiste = filas.some(function (t) {
                return String(t.valor1 || "").toUpperCase() === codigo.toUpperCase();
            });
            if (codigo && !yaExiste) {
                filas.push({
                    valor1: codigo,
                    descripcion: detalle.tipoNombre || codigo
                });
            }
        }
        return dependencias.aOpcion(filas.map(function (t) {
            return { id: t.valor1, etiqueta: t.descripcion || t.valor1 };
        }));
    }

    function opcionesUnidad(catalogo, detalle) {
        var filas = (catalogo.unidades || []).slice();
        if (detalle && detalle.unidadNegocioId > 0) {
            var idUnidad = detalle.unidadNegocioId;
            var yaExiste = filas.some(function (u) { return Number(u.id) === Number(idUnidad); });
            if (!yaExiste) {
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

    function buscar(filtro, enviarMid) {
        return mid("listar", {
            rut: filtro.rut || "",
            nombre: filtro.nombre || "",
            email: filtro.email || "",
            incluirInactivas: !!filtro.incluirInactivas
        }, enviarMid).then(function (resp) {
            if (Array.isArray(resp)) return resp;
            return resp && resp.filas ? resp.filas : resp || [];
        });
    }

    function fila(origen) {
        return {
            acciones: origen,
            id: origen.id,
            rut: formatearRut(origen.rut || ""),
            nombre: origen.nombre || "",
            tipo: origen.tipoNombre || origen.tipoEmpresa || "",
            unidad: origen.unidadNegocioNombre || "",
            activa: origen.isActive === false ? "No" : "Sí",
            _fila: origen
        };
    }

    function columnaDatos(clave) {
        return { data: clave, render: renderizadorCeldaTruncada() };
    }

    function columnas() {
        return ["acciones", "id", "rut", "nombre", "tipo", "unidad", "activa"].map(function (clave) {
            if (clave !== "acciones") return columnaDatos(clave);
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
                        if (registro && registro.id != null) abrirEdicion(registro.id);
                    });
                    var desactivar = document.createElement("button");
                    desactivar.type = "button";
                    desactivar.className = "boton-secundario";
                    desactivar.textContent = "Desactivar";
                    desactivar.addEventListener("click", function () {
                        if (registro && registro.id != null) desactivarEmpresa(registro.id);
                    });
                    contenedor.append(editar, desactivar);
                    td.replaceChildren(contenedor);
                }
            };
        });
    }

    function abrirFormulario(detalle) {
        var esEdicion = !!detalle;
        cargarCatalogoFormulario().then(function (catalogo) {
            var tipos = opcionesTipo(catalogo, esEdicion ? detalle : null);
            var unidades = opcionesUnidad(catalogo, esEdicion ? detalle : null);
            var unidadId = "";
            if (esEdicion && detalle.unidadNegocioId > 0) {
                unidadId = String(detalle.unidadNegocioId);
            }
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
                    dependencias.campo("tipoEmpresa", "Tipo", "select", tipos, {
                        requerido: true,
                        sinVacio: true,
                        busqueda: true,
                        valor: esEdicion ? detalle.tipoEmpresa || "" : ""
                    }),
                    dependencias.campo("unidadNegocioId", "Unidad de negocio", "select", unidades, {
                        busqueda: true,
                        valor: unidadId
                    }),
                    dependencias.campo("email", "Correo", "email", [], {
                        valor: esEdicion ? detalle.email || "" : ""
                    }),
                    dependencias.campo("telefono", "Teléfono", "text", [], {
                        valor: esEdicion ? detalle.telefono || "" : ""
                    }),
                    dependencias.campo("contrato", "Contrato", "text", [], {
                        valor: esEdicion ? detalle.contrato || "" : ""
                    }),
                    dependencias.campo("inactivo", "Inactiva", "checkbox", [], {
                        interruptor: true,
                        valor: esEdicion ? detalle.isActive === false : false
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
                var unidad = datos.unidadNegocioId ? parseInt(datos.unidadNegocioId, 10) : null;
                return mid(esEdicion ? "editar" : "crear", {
                    id: esEdicion ? id : undefined,
                    rut: datos.rut,
                    nombre: datos.nombre,
                    tipoEmpresa: datos.tipoEmpresa,
                    unidadNegocioId: unidad,
                    email: datos.email,
                    telefono: datos.telefono,
                    contrato: datos.contrato,
                    inactivo: datos.inactivo === true
                }).then(function () {
                    dependencias.mostrarAviso(esEdicion ? "Empresa actualizada." : "Empresa creada.", "success");
                    catalogoFormulario = null;
                    return dependencias.cargar("empresas", { bloquearPantalla: false, avisarConteoFilas: false });
                });
            });
            dependencias.inicializarSelectores(form);
            enlazarCampoRut(form.querySelector("[name='rut']"), dependencias.mostrarAviso);
            dependencias.abrirPanel(esEdicion ? "Editar empresa" : "Nueva empresa", form);
        }).catch(function (err) {
            dependencias.mostrarAviso(err.message, "error");
        });
    }

    function abrirEdicion(id) {
        mid("obtener", { id: id }).then(function (item) {
            abrirFormulario(item);
        }).catch(function (err) {
            dependencias.mostrarAviso(err.message, "error");
        });
    }

    function desactivarEmpresa(id) {
        if (!window.confirm("¿Desactivar empresa " + id + "?")) return;
        mid("eliminar", { id: id }).then(function () {
            dependencias.mostrarAviso("Empresa desactivada.", "success");
            return dependencias.cargar("empresas", { bloquearPantalla: false, avisarConteoFilas: false });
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
        abrirNuevo: abrirNuevo
    };
}