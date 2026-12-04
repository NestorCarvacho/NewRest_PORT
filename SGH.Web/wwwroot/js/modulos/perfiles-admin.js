import { renderizadorCeldaTruncada } from "../core/celda-truncada.js";

var RUTA_MID = "/Seguridad/Mid/MidPerfilesAdmin.cs";

export function crearPerfilesAdmin(dependencias) {
    function mid(opcion, datos, enviarMid) {
        var enviar = enviarMid || dependencias.enviar;
        return enviar(RUTA_MID, Object.assign({ opcion: opcion }, datos || {}));
    }

    function filtroInicial() {
        return { incluirInactivos: false };
    }

    function filtros() {
        return [];
    }

    function fusionarDetalle(obtener, filaLista) {
        return Object.assign({}, filaLista || {}, obtener || {});
    }

    function buscar(filtro, enviarMid) {
        return mid("listar", {
            incluirInactivos: !!filtro.incluirInactivos
        }, enviarMid).then(function (resp) {
            return Array.isArray(resp) ? resp : (resp && resp.filas) || resp || [];
        });
    }

    function fila(origen) {
        return {
            acciones: origen,
            nombre: origen.nombre || "",
            descripcion: origen.descripcion || "",
            activo: origen.isActive === false ? "No" : "Sí",
            _fila: origen
        };
    }

    function columnas() {
        return ["acciones", "nombre", "descripcion", "activo"].map(function (clave) {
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
                    contenedor.append(editar);
                    td.replaceChildren(contenedor);
                }
            };
        });
    }

    function enlazarFiltrosModulo(form) {
        dependencias.inicializarSelectores(form);
        return Promise.resolve();
    }

    function abrirFormulario(detalle) {
        var esEdicion = !!detalle;
        var secciones = [
            dependencias.seccion("Datos", [
                dependencias.campo("id", "", "hidden", [], {
                    valor: esEdicion && detalle.id != null ? String(detalle.id) : ""
                }),
                dependencias.campo("nombre", "Nombre", "text", [], {
                    requerido: true,
                    maxlength: 100,
                    valor: esEdicion ? detalle.nombre || "" : ""
                }),
                dependencias.campo("descripcion", "Descripción", "textarea", [], {
                    maxlength: 400,
                    valor: esEdicion ? detalle.descripcion || "" : ""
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
                descripcion: datos.descripcion || "",
                inactivo: datos.inactivo === true
            }).then(function () {
                dependencias.mostrarAviso(esEdicion ? "Perfil actualizado." : "Perfil creado.", "success");
                return dependencias.cargar("perfilesadmin", { bloquearPantalla: false, avisarConteoFilas: false });
            });
        });
        dependencias.inicializarSelectores(form);
        dependencias.abrirPanel(esEdicion ? "Editar perfil" : "Nuevo perfil", form);
    }

    function abrirEdicion(id, filaLista) {
        mid("obtener", { id: id }).then(function (obtener) {
            abrirFormulario(fusionarDetalle(obtener, filaLista));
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