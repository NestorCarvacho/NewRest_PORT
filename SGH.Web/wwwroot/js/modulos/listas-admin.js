import { renderizadorCeldaTruncada } from "../core/celda-truncada.js";

var RUTA_MID = "/Configuracion/Mid/MidListas.cs";

export function crearListasAdmin(dependencias) {
    var catalogosLista = null;
    var catalogoEditable = false;

    function mid(opcion, datos, enviarMid) {
        var enviar = enviarMid || dependencias.enviar;
        return enviar(RUTA_MID, Object.assign({ opcion: opcion }, datos || {}));
    }

    function idTablaInicialDesdeDom() {
        var ancla = document.querySelector('.modulo-anclado[data-id="listasmaestras"]');
        if (!ancla) return 5;
        var valor = parseInt(ancla.dataset.idTablaInicial || "5", 10);
        return valor > 0 ? valor : 5;
    }

    function filtroInicial() {
        return { idTabla: idTablaInicialDesdeDom() };
    }

    function filtros() {
        return [];
    }

    function cargarCatalogosLista() {
        if (catalogosLista) return Promise.resolve(catalogosLista);
        return mid("listarCatalogos").then(function (filas) {
            catalogosLista = filas || [];
            return catalogosLista;
        });
    }

    function opcionesCatalogo(filas) {
        return dependencias.aOpcion((filas || []).map(function (c) {
            var texto = (c.descripcion || c.valor1 || "") + " (Id " + c.idTabla + ")";
            return { id: c.idTabla, etiqueta: texto };
        }));
    }

    function enlazarFiltrosModulo(form) {
        if (!form) return;
        cargarCatalogosLista().then(function (filas) {
            var select = form.querySelector("[name='idTabla']");
            if (!select) return;
            var opciones = opcionesCatalogo(filas);
            select.replaceChildren(new Option("Seleccione", ""));
            opciones.forEach(function (op) {
                select.append(new Option(op.text, op.value));
            });
            select._opciones = opciones;
            var filtro = form._contenedorPadre && form._contenedorPadre._filtro;
            var idPrevio = filtro && filtro.idTabla ? String(filtro.idTabla) : String(idTablaInicialDesdeDom());
            if (Array.from(select.options).some(function (o) { return o.value === idPrevio; })) {
                select.value = idPrevio;
            } else if (select.options.length > 1) {
                select.selectedIndex = 1;
            }
            dependencias.actualizarSelector(select);
        }).catch(function (err) {
            dependencias.mostrarAviso(err.message, "error");
        });
    }

    function marcarLoteActivo(nodo, idTabla) {
        if (!nodo) return;
        nodo.querySelectorAll("[data-id-tabla-lote]").forEach(function (btn) {
            var activo = parseInt(btn.dataset.idTablaLote, 10) === idTabla;
            btn.classList.toggle("maestros-lote-activo", activo);
        });
    }

    function enlazarLoteRapido(nodo) {
        if (!nodo || nodo.dataset.loteEnlazado) return;
        nodo.dataset.loteEnlazado = "1";
        nodo.querySelectorAll("[data-id-tabla-lote]").forEach(function (btn) {
            btn.addEventListener("click", function () {
                var id = parseInt(btn.dataset.idTablaLote, 10);
                if (!id) return;
                nodo._filtro = Object.assign({}, nodo._filtro || filtroInicial(), { idTabla: id });
                marcarLoteActivo(nodo, id);
                dependencias.cargar("listasmaestras", { bloquearPantalla: false, avisarConteoFilas: false })
                    .catch(function (err) { dependencias.mostrarAviso(err.message, "error"); });
            });
        });
    }

    function actualizarBotonNuevo(nodo, filas) {
        if (!nodo) return;
        var btn = nodo.querySelector("[data-accion='nuevo-item-lista']");
        if (!btn) return;
        catalogoEditable = (filas || []).some(function (f) { return f.isEditable; });
        btn.hidden = !catalogoEditable;
    }

    function buscar(filtro, enviarMid) {
        var idTabla = parseInt(filtro.idTabla, 10) || idTablaInicialDesdeDom();
        return mid("listar", { idTabla: idTabla }, enviarMid).then(function (resp) {
            var filas = Array.isArray(resp) ? resp : (resp && resp.filas ? resp.filas : resp || []);
            catalogoEditable = filas.some(function (f) { return f.isEditable; });
            return filas;
        });
    }

    function fila(origen) {
        return {
            acciones: origen,
            valor1: origen.valor1 || "",
            descripcion: origen.descripcion || "",
            orden: origen.orden != null ? origen.orden : "",
            editable: origen.isEditable ? "Sí" : "No",
            _fila: origen
        };
    }

    function columnaDatos(clave) {
        return { data: clave, render: renderizadorCeldaTruncada() };
    }

    function columnas() {
        return ["acciones", "valor1", "descripcion", "orden", "editable"].map(function (clave) {
            if (clave !== "acciones") return columnaDatos(clave);
            return {
                data: "acciones",
                orderable: false,
                defaultContent: "",
                render: function () { return ""; },
                createdCell: function (td, _cell, rowData) {
                    var registro = rowData && rowData._fila != null ? rowData._fila : rowData;
                    td.replaceChildren(document.createTextNode(""));
                    if (!registro || !registro.isEditable) return;
                    var contenedor = document.createElement("div");
                    contenedor.className = "celda-acciones";
                    var editar = document.createElement("button");
                    editar.type = "button";
                    editar.className = "boton-secundario";
                    editar.textContent = "Editar";
                    editar.addEventListener("click", function () {
                        abrirEdicion(registro);
                    });
                    var eliminar = document.createElement("button");
                    eliminar.type = "button";
                    eliminar.className = "boton-secundario";
                    eliminar.textContent = "Eliminar";
                    eliminar.addEventListener("click", function () {
                        eliminarItem(registro);
                    });
                    contenedor.append(editar, eliminar);
                    td.replaceChildren(contenedor);
                }
            };
        });
    }

    function idTablaActual() {
        var activo = document.querySelector('.modulo[data-id="listasmaestras"]:not([hidden])');
        var filtro = activo && activo._filtro;
        var id = filtro && filtro.idTabla ? parseInt(filtro.idTabla, 10) : idTablaInicialDesdeDom();
        return id > 0 ? id : idTablaInicialDesdeDom();
    }

    function abrirFormulario(detalle) {
        var esEdicion = !!detalle;
        if (!esEdicion && !catalogoEditable) {
            dependencias.mostrarAviso("Este catálogo no admite nuevos ítems editables.", "warning");
            return;
        }
        var secciones = [
            dependencias.seccion("Ítem", [
                dependencias.campo("tipo", "", "hidden", [], {
                    valor: esEdicion ? detalle.tipo || "Detalle" : "Detalle"
                }),
                dependencias.campo("valor1", "Código (Valor1)", "text", [], {
                    requerido: true,
                    soloLectura: esEdicion,
                    valor: esEdicion ? detalle.valor1 || "" : ""
                }),
                dependencias.campo("descripcion", "Descripción", "text", [], {
                    requerido: true,
                    valor: esEdicion ? detalle.descripcion || "" : ""
                }),
                dependencias.campo("orden", "Orden", "number", [], {
                    valor: esEdicion && detalle.orden != null ? String(detalle.orden) : "0"
                })
            ])
        ];
        var form = dependencias.formulario(secciones, "Guardar", !esEdicion, function (datos) {
            var idTabla = idTablaActual();
            return mid(esEdicion ? "editar" : "crear", {
                idTabla: idTabla,
                id: 0,
                tipo: datos.tipo || "Detalle",
                valor1: datos.valor1,
                descripcion: datos.descripcion,
                orden: parseInt(datos.orden || "0", 10)
            }).then(function () {
                dependencias.mostrarAviso(esEdicion ? "Ítem actualizado." : "Ítem creado.", "success");
                return dependencias.cargar("listasmaestras", { bloquearPantalla: false, avisarConteoFilas: false });
            });
        });
        dependencias.abrirPanel(esEdicion ? "Editar ítem" : "Nuevo ítem", form);
    }

    function abrirEdicion(registro) {
        var idTabla = idTablaActual();
        mid("obtener", {
            idTabla: idTabla,
            valor1: registro.valor1,
            tipo: registro.tipo || "Detalle"
        }).then(function (item) {
            abrirFormulario(item);
        }).catch(function (err) {
            dependencias.mostrarAviso(err.message, "error");
        });
    }

    function eliminarItem(registro) {
        if (!window.confirm("¿Eliminar el ítem " + registro.valor1 + "?")) return;
        var idTabla = idTablaActual();
        mid("eliminar", {
            idTabla: idTabla,
            valor1: registro.valor1,
            tipo: registro.tipo || "Detalle"
        }).then(function () {
            dependencias.mostrarAviso("Ítem eliminado.", "success");
            return dependencias.cargar("listasmaestras", { bloquearPantalla: false, avisarConteoFilas: false });
        }).catch(function (err) {
            dependencias.mostrarAviso(err.message, "error");
        });
    }

    function abrirNuevo() {
        abrirFormulario(null);
    }

    function alMontarPanel(nodo) {
        enlazarLoteRapido(nodo);
        marcarLoteActivo(nodo, (nodo._filtro && nodo._filtro.idTabla) || idTablaInicialDesdeDom());
    }

    function despuesDePintar(nodo, filas) {
        actualizarBotonNuevo(nodo, filas);
        marcarLoteActivo(nodo, (nodo._filtro && nodo._filtro.idTabla) || idTablaInicialDesdeDom());
    }

    function prepararCatalogo() {
        return cargarCatalogosLista();
    }

    return {
        filtros: filtros,
        filtroInicial: filtroInicial,
        buscar: buscar,
        fila: fila,
        columnas: columnas,
        abrirNuevo: abrirNuevo,
        enlazarFiltrosModulo: enlazarFiltrosModulo,
        alMontarPanel: alMontarPanel,
        despuesDePintar: despuesDePintar,
        prepararCatalogo: prepararCatalogo
    };
}