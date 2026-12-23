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
        var valor = parseInt(ancla.dataset.idTablaInicial || "2", 10);
        return valor > 0 ? valor : 2;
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

    function etiquetaCatalogo(c) {
        var id = c.idTabla != null ? c.idTabla : c.id;
        return (c.descripcion || c.valor1 || "Catálogo " + id).trim();
    }

    function ordenarCatalogos(filas) {
        return (filas || []).slice().sort(function (a, b) {
            return parseInt(a.idTabla, 10) - parseInt(b.idTabla, 10);
        });
    }

    function marcarCatalogoActivo(nodo, idTabla) {
        if (!nodo) return;
        nodo.querySelectorAll("[data-id-tabla-catalogo]").forEach(function (btn) {
            var activo = parseInt(btn.dataset.idTablaCatalogo, 10) === idTabla;
            btn.classList.toggle("maestros-lote-activo", activo);
        });
    }

    function actualizarTituloCatalogo(nodo, idTabla) {
        var titulo = nodo && nodo.querySelector("[data-listas-catalogo-titulo]");
        if (!titulo || !catalogosLista) return;
        var cat = catalogosLista.find(function (c) { return parseInt(c.idTabla, 10) === idTabla; });
        if (!cat) {
            titulo.hidden = true;
            titulo.textContent = "";
            return;
        }
        titulo.textContent = (cat.descripcion || etiquetaCatalogo(cat)).trim();
        titulo.hidden = false;
    }

    function seleccionarCatalogo(nodo, idTabla) {
        if (!nodo || !idTabla) return;
        nodo._filtro = Object.assign({}, nodo._filtro || filtroInicial(), { idTabla: idTabla });
        marcarCatalogoActivo(nodo, idTabla);
        actualizarTituloCatalogo(nodo, idTabla);
        return dependencias.cargar("listasmaestras", { bloquearPantalla: false, avisarConteoFilas: false });
    }

    function crearBotonCatalogo(nodo, c) {
        var id = parseInt(c.idTabla, 10);
        var btn = document.createElement("button");
        btn.type = "button";
        btn.className = "boton-secundario";
        btn.dataset.idTablaCatalogo = String(id);
        btn.textContent = etiquetaCatalogo(c);
        btn.title = (c.descripcion || "").trim() + " (Id " + id + ")";
        btn.addEventListener("click", function () {
            seleccionarCatalogo(nodo, id).catch(function (err) {
                dependencias.mostrarAviso(err.message, "error");
            });
        });
        return btn;
    }

    function pintarCatalogoNav(nodo, filas) {
        var nav = nodo.querySelector("[data-listas-catalogo-nav]");
        if (!nav) return;
        nav.replaceChildren();

        if (!filas || !filas.length) {
            var vacio = document.createElement("p");
            vacio.className = "listas-catalogo-grupo-titulo";
            vacio.textContent = "No hay catálogos editables para esta minera.";
            nav.append(vacio);
            return;
        }

        var grupo = document.createElement("div");
        grupo.className = "listas-catalogo-grupo";
        var titulo = document.createElement("p");
        titulo.className = "listas-catalogo-grupo-titulo";
        titulo.textContent = "Catálogos editables";
        grupo.append(titulo);
        ordenarCatalogos(filas).forEach(function (c) { grupo.append(crearBotonCatalogo(nodo, c)); });
        nav.append(grupo);
    }

    function primerIdTablaEditable(nodo) {
        var btn = nodo && nodo.querySelector("[data-id-tabla-catalogo]");
        return btn ? parseInt(btn.dataset.idTablaCatalogo, 10) : idTablaInicialDesdeDom();
    }

    function enlazarCatalogoNav(nodo) {
        if (!nodo || nodo.dataset.catalogoNavEnlazado) return;
        nodo.dataset.catalogoNavEnlazado = "1";
        return cargarCatalogosLista().then(function (filas) {
            pintarCatalogoNav(nodo, filas);
            var idSolicitado = (nodo._filtro && nodo._filtro.idTabla) || idTablaInicialDesdeDom();
            var ids = (filas || []).map(function (c) { return parseInt(c.idTabla, 10); });
            var idActivo = ids.indexOf(idSolicitado) >= 0 ? idSolicitado : primerIdTablaEditable(nodo);
            if (idActivo && idActivo !== idSolicitado) {
                nodo._filtro = Object.assign({}, nodo._filtro || filtroInicial(), { idTabla: idActivo });
                return seleccionarCatalogo(nodo, idActivo);
            }
            marcarCatalogoActivo(nodo, idActivo);
            actualizarTituloCatalogo(nodo, idActivo);
        }).catch(function (err) {
            dependencias.mostrarAviso(err.message, "error");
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
            _fila: origen
        };
    }

    function columnaDatos(clave) {
        return { data: clave, render: renderizadorCeldaTruncada() };
    }

    function columnas() {
        return ["acciones", "valor1", "descripcion", "orden"].map(function (clave) {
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
        enlazarCatalogoNav(nodo);
    }

    function despuesDePintar(nodo, filas) {
        actualizarBotonNuevo(nodo, filas);
        var idTabla = (nodo._filtro && nodo._filtro.idTabla) || idTablaInicialDesdeDom();
        marcarCatalogoActivo(nodo, idTabla);
        actualizarTituloCatalogo(nodo, idTabla);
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
        enlazarFiltrosModulo: function () { /* catálogo lateral; sin panel de filtros */ },
        alMontarPanel: alMontarPanel,
        despuesDePintar: despuesDePintar,
        prepararCatalogo: prepararCatalogo
    };
}