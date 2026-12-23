import { renderizadorCeldaTruncada } from "../core/celda-truncada.js";

var RUTA_MID = "/Configuracion/Mid/MidUnidadesNegocio.cs";

export function crearUnidadesNegocioAdmin(dependencias) {
    function mid(opcion, datos, enviarMid) {
        var enviar = enviarMid || dependencias.enviar;
        return enviar(RUTA_MID, Object.assign({ opcion: opcion }, datos || {}));
    }

    function filtroInicial() {
        return { nombre: "", incluirInactivas: false };
    }

    function filtros() {
        return [];
    }

    function buscar(filtro, enviarMid) {
        var payload = { nombre: filtro.nombre || "" };
        if (!filtro.incluirInactivas) payload.soloActivos = true;
        return mid("listar", payload, enviarMid).then(function (resp) {
            return Array.isArray(resp) ? resp : (resp && resp.filas) || resp || [];
        });
    }

    function fila(origen) {
        return {
            acciones: origen,
            id: origen.id,
            nombre: origen.nombre || "",
            activa: origen.isActive === false ? "No" : "Sí",
            _fila: origen
        };
    }

    function columnas() {
        return ["acciones", "id", "nombre", "activa"].map(function (clave) {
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
                        if (registro && registro.id != null) eliminarUnidad(registro.id);
                    });
                    contenedor.append(editar, eliminar);
                    td.replaceChildren(contenedor);
                }
            };
        });
    }

    function abrirFormulario(detalle) {
        var esEdicion = !!detalle;
        var secciones = [
            dependencias.seccion("Datos", [
                dependencias.campo("id", "", "hidden", [], {
                    valor: esEdicion && detalle.id != null ? String(detalle.id) : ""
                }),
                dependencias.campo("nombre", "Nombre (máx. 9)", "text", [], {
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
                inactivo: datos.inactivo === true
            }).then(function () {
                dependencias.mostrarAviso(esEdicion ? "Unidad de negocio actualizada." : "Unidad de negocio creada.", "success");
                return dependencias.cargar("unidadesnegocio", { bloquearPantalla: false, avisarConteoFilas: false });
            });
        });
        dependencias.abrirPanel(esEdicion ? "Editar unidad de negocio" : "Nueva unidad de negocio", form);
    }

    function abrirEdicion(id, filaLista) {
        mid("obtener", { id: id }).then(function (obtener) {
            abrirFormulario(Object.assign({}, filaLista || {}, obtener || {}));
        }).catch(function (err) {
            dependencias.mostrarAviso(err.message, "error");
        });
    }

    function eliminarUnidad(id) {
        if (!window.confirm("¿Eliminar unidad de negocio " + id + "?")) return;
        mid("eliminar", { id: id }).then(function () {
            dependencias.mostrarAviso("Unidad de negocio eliminada.", "success");
            return dependencias.cargar("unidadesnegocio", { bloquearPantalla: false, avisarConteoFilas: false });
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