import { crearPanelLateral } from "./panel-lateral.js";

function traducir(texto) {
    return window.SGHI18n ? window.SGHI18n.traducir(texto) : texto;
}

export function opcionesDataTableMaestros(ordenColumna) {
    var opciones = {
        pageLength: 10,
        lengthMenu: [10, 25, 50, 100],
        autoWidth: false,
        order: ordenColumna != null ? [[ordenColumna, "asc"]] : [],
        language: {
            emptyTable: traducir("No hay registros para mostrar"),
            search: traducir("Buscar:"),
            lengthMenu: traducir("Mostrar _MENU_"),
            info: traducir("_START_ a _END_ de _TOTAL_"),
            infoEmpty: traducir("0 registros"),
            zeroRecords: traducir("Sin resultados"),
            paginate: { previous: traducir("Anterior"), next: traducir("Siguiente") }
        }
    };
    return opciones;
}

export function crearDataTableMaestros(tabla, ordenColumna) {
    if (!tabla || !window.DataTable) return null;
    var dataTable = new DataTable(tabla, opcionesDataTableMaestros(ordenColumna));

    function aplicarEstadoVacio() {
        var celdaVacia = tabla.querySelector("tbody td.dt-empty");
        if (!celdaVacia || dataTable.rows().count() > 0) return;

        var estado = celdaVacia.querySelector(".tabla-vacia");
        if (!estado) {
            estado = document.createElement("div");
            estado.className = "tabla-vacia";
            var imagen = document.createElement("img");
            imagen.src = "/img/estado/tabla-vacia.svg";
            imagen.alt = "";
            var mensaje = document.createElement("p");
            mensaje.textContent = traducir("No hay registros para mostrar");
            estado.append(imagen, mensaje);
            celdaVacia.replaceChildren(estado);
        }
        estado.style.setProperty("--filas", String(dataTable.page.len()));
        celdaVacia.closest("tr")?.classList.add("fila-vacia");
    }

    dataTable.on("draw", aplicarEstadoVacio);
    aplicarEstadoVacio();
    return dataTable;
}

export function enlazarBarraMaestros(panel, opciones) {
    var lateral = crearPanelLateral();
    var form = panel.querySelector("form.formulario-filtros-modulo");
    var enlazadoVelo = false;

    function cerrarPanelLateral() {
        lateral.cerrar();
    }

    if (!enlazadoVelo) {
        var velo = document.getElementById("velo");
        var btnCerrar = document.getElementById("panel-cerrar");
        if (velo && !velo.dataset.maestrosEnlazado) {
            velo.dataset.maestrosEnlazado = "1";
            velo.addEventListener("click", cerrarPanelLateral);
        }
        if (btnCerrar && !btnCerrar.dataset.maestrosEnlazado) {
            btnCerrar.dataset.maestrosEnlazado = "1";
            btnCerrar.addEventListener("click", cerrarPanelLateral);
        }
        enlazadoVelo = true;
    }

    panel.querySelector("[data-accion='actualizar']")?.addEventListener("click", function () {
        if (typeof opciones.actualizar === "function") {
            opciones.actualizar().catch(function (error) {
                if (typeof opciones.aviso === "function") opciones.aviso(error.message, true);
            });
        }
    });

    panel.querySelector("[data-accion='filtros']")?.addEventListener("click", function () {
        if (!form) return;
        form._contenedorPadre = panel;
        lateral.abrir("Filtros", form);
    });

    form?.querySelectorAll("[data-accion='cerrar-panel']").forEach(function (btn) {
        btn.addEventListener("click", cerrarPanelLateral);
    });

    form?.addEventListener("submit", function (evento) {
        evento.preventDefault();
        cerrarPanelLateral();
        if (typeof opciones.aplicarFiltros === "function") {
            opciones.aplicarFiltros().catch(function (error) {
                if (typeof opciones.aviso === "function") opciones.aviso(error.message, true);
            });
        }
    });

    var accionNuevo = opciones.accionNuevo || "nuevo";
    panel.querySelector("[data-accion='" + accionNuevo + "']")?.addEventListener("click", function () {
        if (typeof opciones.nuevo === "function") opciones.nuevo();
    });
}

export function enlazarAccionesTabla(tabla, manejadores) {
    if (!tabla) return;
    tabla.addEventListener("click", function (evento) {
        var editar = evento.target.closest("[data-editar]");
        if (editar && typeof manejadores.editar === "function") {
            manejadores.editar(editar);
            return;
        }
        var eliminar = evento.target.closest("[data-eliminar]");
        if (eliminar && typeof manejadores.eliminar === "function") {
            manejadores.eliminar(eliminar);
        }
    });
}

function escaparAtributo(texto) {
    return String(texto == null ? "" : texto)
        .replace(/&/g, "&amp;")
        .replace(/"/g, "&quot;")
        .replace(/</g, "&lt;");
}

export function botonesFilaAcciones(editarAttrs, eliminarAttrs, etiquetaEliminar) {
    var html = '<div class="celda-acciones">';
    if (editarAttrs) {
        html += '<button type="button" class="boton-secundario" data-editar="' + escaparAtributo(editarAttrs.valor) + '"';
        Object.keys(editarAttrs.dataset || {}).forEach(function (clave) {
            html += " data-" + clave + '="' + escaparAtributo(editarAttrs.dataset[clave]) + '"';
        });
        html += ">" + (editarAttrs.texto || "Editar") + "</button>";
    }
    if (eliminarAttrs) {
        html += '<button type="button" class="boton-secundario" data-eliminar="' + escaparAtributo(eliminarAttrs.valor) + '"';
        Object.keys(eliminarAttrs.dataset || {}).forEach(function (clave) {
            html += " data-" + clave + '="' + escaparAtributo(eliminarAttrs.dataset[clave]) + '"';
        });
        html += ">" + (eliminarAttrs.texto || etiquetaEliminar || "Eliminar") + "</button>";
    }
    html += "</div>";
    return html;
}