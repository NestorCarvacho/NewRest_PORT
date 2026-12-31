import { encolarAseoQr } from "../core/colaAseoQr.js";
import { actualizarBannerOffline } from "../core/colaOffline.js";
import { iniciarEscaner, detenerEscaner } from "./censo-qr-escaner.js";

var URL_MID = "/Aseo/Mid/MidAseo.cs";

export function crearAseoQrFlujo(dependencias) {
    var raiz = null;
    var panelCierraEnlazado = false;

    function detenerEscanerEnRaiz() {
        if (!raiz) return;
        var visor = raiz.querySelector(".lector-qr-envoltorio");
        if (visor) detenerEscaner(visor);
    }

    function enlazarCierrePanel() {
        if (panelCierraEnlazado) return;
        panelCierraEnlazado = true;
        ["panel-cerrar", "velo"].forEach(function (id) {
            var nodo = document.getElementById(id);
            if (nodo) nodo.addEventListener("click", detenerEscanerEnRaiz);
        });
    }

    function cerrar() {
        detenerEscanerEnRaiz();
        raiz = null;
        if (dependencias.cerrarPanel) dependencias.cerrarPanel();
    }

    function tituloPanel(paso) {
        var titulos = {
            escanear: "Aseo QR — Escanear habitación",
            manual: "Aseo QR — Seleccionar habitación",
            grupoServicio: "Aseo QR — Grupo de servicio",
            checklist: "Aseo QR — Checklist",
            confirmar: "Aseo QR — Confirmación"
        };
        var el = document.getElementById("panel-titulo");
        if (el) el.textContent = titulos[paso] || "Aseo QR";
    }

    function marcarRequerido(control, completo) {
        if (!control) return;
        var campo = control.closest(".campo");
        if (campo) campo.classList.toggle("campo-error", !completo);
        control.setAttribute("aria-invalid", completo ? "false" : "true");
    }

    function valorCompleto(control) {
        return control && String(control.value || "").trim() !== "";
    }

    function prepararRaiz() {
        detenerEscanerEnRaiz();
        raiz = document.createElement("div");
        raiz.className = "censo-qr-wizard";
        raiz.innerHTML =
            '<div class="censo-qr-wizard-paso" data-pasos></div>' +
            '<div class="censo-qr-wizard-contenido" data-contenido></div>' +
            '<div class="censo-qr-wizard-pie" data-pie></div>';
        return raiz;
    }

    function pintarPasos(contenedor, activo) {
        var pasos = [
            { n: 1, etiqueta: "Escanear" },
            { n: 2, etiqueta: "Grupo" },
            { n: 3, etiqueta: "Checklist" },
            { n: 4, etiqueta: "Confirmación" }
        ];
        contenedor.replaceChildren();
        pasos.forEach(function (p) {
            var item = document.createElement("div");
            item.className = "censo-qr-paso" + (p.n === activo ? " censo-qr-paso-activo" : "");
            item.innerHTML = '<span class="censo-qr-paso-numero">' + p.n + '</span><span class="censo-qr-paso-etiqueta">' + p.etiqueta + "</span>";
            contenedor.append(item);
        });
    }

    function consultarHabitacionQr(habitacionId) {
        return dependencias.enviar(URL_MID, {
            opcion: "obtenerhabitacionqr",
            habitacionId: String(habitacionId)
        });
    }

    function aplicarDetalleHabitacion(estado, detalle, textoQr) {
        estado.habitacionId = String(detalle.habitacionId);
        estado.habitacion = detalle.habitacion || ("Habitación " + detalle.habitacionId);
        estado.moduloEtiqueta = detalle.modulo || "";
        estado.pisoEtiqueta = detalle.piso || "";
        estado.tipoInstalacionId = detalle.tipoInstalacionId;
        estado.gruposServicio = detalle.gruposServicio || [];
        estado.plantillaChecklist = detalle.checklist || [];
        estado.grupoServicioId = detalle.grupoServicioPorDefectoId != null
            ? String(detalle.grupoServicioPorDefectoId)
            : "";
        estado.respuestasChecklist = {};
        if (textoQr) estado.qrJson = textoQr;
    }

    function cargarHabitacionDesdeId(estado, habitacionId, textoQr) {
        return consultarHabitacionQr(habitacionId).then(function (detalle) {
            aplicarDetalleHabitacion(estado, detalle, textoQr);
            return true;
        }).catch(function () {
            dependencias.mostrarAviso("No se pudo obtener el detalle de la habitación.", "error");
            return false;
        });
    }

    function aplicarHabitacionDesdeQr(estado, textoQr) {
        var qr;
        try {
            qr = JSON.parse(textoQr);
        } catch (_) {
            dependencias.mostrarAviso("El código QR no es un JSON válido.", "error");
            return Promise.resolve(false);
        }
        if (!qr || qr.h == null) {
            dependencias.mostrarAviso("El código QR no contiene una habitación.", "error");
            return Promise.resolve(false);
        }
        return cargarHabitacionDesdeId(estado, qr.h, textoQr);
    }

    function nombreGrupoServicio(estado) {
        var id = estado.grupoServicioId;
        var grupo = (estado.gruposServicio || []).find(function (g) { return String(g.id) === String(id); });
        return grupo ? grupo.nombre : "";
    }

    function construirPayloadChecklist(estado) {
        return (estado.plantillaChecklist || []).map(function (item) {
            var id = String(item.itemCheckListAseoId);
            var resp = estado.respuestasChecklist[id] || { valor: false, cantidad: "" };
            return {
                itemCheckListAseoId: item.itemCheckListAseoId,
                valor: !!resp.valor,
                cantidad: resp.cantidad !== "" && resp.cantidad != null ? Number(resp.cantidad) : null
            };
        });
    }

    function validarChecklistCompleto(estado) {
        var incompletos = (estado.plantillaChecklist || []).filter(function (item) {
            var id = String(item.itemCheckListAseoId);
            var resp = estado.respuestasChecklist[id];
            if (!resp || !resp.valor) return true;
            if (item.permiteCantidad) {
                var n = Number(resp.cantidad);
                return !Number.isFinite(n) || n < 0;
            }
            return false;
        });
        return incompletos.length === 0;
    }

    function fechaInicioIso(estado) {
        if (estado.fechaInicio) return estado.fechaInicio;
        var base = estado.fecha || dependencias.fechaActual();
        var ahora = new Date();
        var hora = String(ahora.getHours()).padStart(2, "0");
        var min = String(ahora.getMinutes()).padStart(2, "0");
        var seg = String(ahora.getSeconds()).padStart(2, "0");
        return base + "T" + hora + ":" + min + ":" + seg;
    }

    function guardar(estado, alTerminar) {
        if (!estado.habitacionId) {
            dependencias.mostrarAviso("Seleccione una habitación.", "error");
            return Promise.resolve();
        }
        if (!estado.grupoServicioId) {
            dependencias.mostrarAviso("Seleccione un grupo de servicio.", "error");
            return Promise.resolve();
        }
        if (!validarChecklistCompleto(estado)) {
            dependencias.mostrarAviso("Complete todos los ítems del checklist.", "error");
            return Promise.resolve();
        }
        var inicio = fechaInicioIso(estado);
        var payload = {
            opcion: "guardarqr",
            habitacionId: estado.habitacionId,
            grupoServicioId: estado.grupoServicioId,
            fechaInicio: inicio,
            checklist: construirPayloadChecklist(estado)
        };
        var meta = {
            habitacion: estado.habitacion,
            modulo: estado.moduloEtiqueta,
            piso: estado.pisoEtiqueta,
            grupoServicio: nombreGrupoServicio(estado)
        };
        return dependencias.enviar(URL_MID, payload).then(function () {
            dependencias.mostrarAviso("Aseo QR guardado correctamente.", "success");
            cerrar();
            if (alTerminar) alTerminar(estado.fecha);
        }).catch(function (error) {
            encolarAseoQr(payload, meta);
            actualizarBannerOffline();
            dependencias.mostrarAviso(error.message + " El aseo quedó pendiente para sincronizar.", "warning");
            cerrar();
            if (alTerminar) alTerminar(estado.fecha);
        });
    }

    function pasoEscanear(estado, navegar) {
        var cont = raiz.querySelector("[data-contenido]");
        var pie = raiz.querySelector("[data-pie]");
        cont.replaceChildren();
        pie.replaceChildren();
        var titulo = document.createElement("h3");
        titulo.className = "censo-qr-wizard-titulo";
        titulo.textContent = "Escanee o elija la habitación";
        var visorAncla = document.createElement("div");
        visorAncla.className = "censo-qr-wizard-visor-ancla";
        var btnManual = document.createElement("button");
        btnManual.type = "button";
        btnManual.className = "censo-qr-boton-habitacion-manual";
        btnManual.title = "Seleccionar habitación manualmente";
        btnManual.setAttribute("aria-label", "Seleccionar habitación manualmente");
        btnManual.textContent = "⌂";
        btnManual.addEventListener("click", function () { navegar("manual"); });
        visorAncla.append(btnManual);
        cont.append(titulo, visorAncla);
        var btnCerrar = dependencias.boton("Cancelar", "boton-secundario", cerrar);
        pie.append(btnCerrar);
        iniciarEscaner(visorAncla, function (texto) {
            aplicarHabitacionDesdeQr(estado, texto).then(function (ok) {
                if (ok) navegar("grupoServicio");
            });
        }, dependencias.mostrarAviso);
    }

    function llenarSelect(select, opciones, etiquetaVacia) {
        if (dependencias.destruirSelector) dependencias.destruirSelector(select);
        select.replaceChildren();
        var vacio = document.createElement("option");
        vacio.value = "";
        vacio.textContent = etiquetaVacia;
        select.append(vacio);
        (opciones || []).forEach(function (op) {
            var item = document.createElement("option");
            item.value = String(op.id != null ? op.id : op.value);
            item.textContent = op.etiqueta || op.nombre || op.text;
            if (op.padreId != null) item.dataset.padre = String(op.padreId);
            select.append(item);
        });
        if (dependencias.actualizarSelector) dependencias.actualizarSelector(select);
    }

    function habitacionesQrCatalogo(catalogo) {
        var qr = catalogo.habitacionesQr || [];
        if (qr.length) return qr;
        return (catalogo.habitaciones || []).map(function (h) {
            return {
                id: h.id,
                etiqueta: h.etiqueta,
                padreId: h.padreId,
                tipoInstalacionId: 0
            };
        });
    }

    function coincideTipoInstalacion(habitacion, idTipo) {
        if (!idTipo) return true;
        var tipoHab = habitacion.tipoInstalacionId;
        if (tipoHab == null || tipoHab === 0 || tipoHab === "") return true;
        return String(tipoHab) === String(idTipo);
    }

    function pasoManual(estado, navegar) {
        var cont = raiz.querySelector("[data-contenido]");
        var pie = raiz.querySelector("[data-pie]");
        cont.replaceChildren();
        pie.replaceChildren();
        detenerEscanerEnRaiz();
        var titulo = document.createElement("h3");
        titulo.className = "censo-qr-wizard-titulo";
        titulo.textContent = "Seleccione habitación";
        var form = document.createElement("form");
        form.className = "censo-qr-habitacion-selector formulario";
        form.noValidate = true;
        var selModulo = document.createElement("select");
        selModulo.name = "modulo";
        selModulo.className = "selector-buscable";
        selModulo.required = true;
        var selPiso = document.createElement("select");
        selPiso.name = "piso";
        selPiso.required = true;
        selPiso.setAttribute("data-select2", "0");
        var selTipo = document.createElement("select");
        selTipo.name = "tipoInstalacion";
        selTipo.required = true;
        selTipo.setAttribute("data-select2", "0");
        var selHab = document.createElement("select");
        selHab.name = "habitacion";
        selHab.required = true;
        selHab.setAttribute("data-select2", "0");
        form.append(
            dependencias.etiquetaCampo("Módulo", selModulo),
            dependencias.etiquetaCampo("Piso", selPiso),
            dependencias.etiquetaCampo("Tipo de instalación", selTipo),
            dependencias.etiquetaCampo("Habitación", selHab)
        );
        cont.append(titulo, form);

        var catalogo = { modulos: [], pisos: [], habitaciones: [], tiposInstalacion: [], habitacionesQr: [] };
        dependencias.obtenerCatalogo().then(function (cat) {
            catalogo = cat || catalogo;
            llenarSelect(selModulo, catalogo.modulos, "Seleccione Módulo");
            llenarSelect(selTipo, catalogo.tiposInstalacion, "Seleccione Tipo");
        });

        function pisosFiltrados(idModulo) {
            return (catalogo.pisos || []).filter(function (p) { return String(p.padreId) === String(idModulo); });
        }
        function habitacionesEnPiso(idPiso) {
            if (!idPiso) return [];
            return habitacionesQrCatalogo(catalogo).filter(function (h) {
                return String(h.padreId) === String(idPiso);
            });
        }
        function tiposInstalacionEnPiso(idPiso) {
            var enPiso = habitacionesEnPiso(idPiso);
            var idsTipo = {};
            enPiso.forEach(function (h) {
                var t = h.tipoInstalacionId;
                if (t != null && t !== 0 && t !== "") idsTipo[String(t)] = true;
            });
            var todos = catalogo.tiposInstalacion || [];
            if (!Object.keys(idsTipo).length) return todos;
            return todos.filter(function (t) { return idsTipo[String(t.id)]; });
        }
        function inferirTipoInstalacion(idPiso) {
            var enPiso = habitacionesEnPiso(idPiso);
            var vistos = {};
            enPiso.forEach(function (h) {
                var t = h.tipoInstalacionId;
                if (t != null && t !== 0 && t !== "") vistos[String(t)] = true;
            });
            var ids = Object.keys(vistos);
            if (ids.length === 1) return ids[0];
            if (!ids.length) {
                var tipos = catalogo.tiposInstalacion || [];
                if (tipos.length === 1) return String(tipos[0].id);
            }
            return "";
        }
        function habitacionesQrFiltradas(idPiso, idTipo) {
            if (!idPiso || !idTipo) return [];
            return habitacionesQrCatalogo(catalogo).filter(function (h) {
                return String(h.padreId) === String(idPiso) && coincideTipoInstalacion(h, idTipo);
            });
        }
        function refrescarHabitacionesManual() {
            llenarSelect(selHab, habitacionesQrFiltradas(selPiso.value, selTipo.value), "Seleccione Habitación");
        }
        function validarManual() {
            form.classList.add("validar");
            var ok = true;
            [selModulo, selPiso, selTipo, selHab].forEach(function (sel) {
                var completo = valorCompleto(sel);
                marcarRequerido(sel, completo);
                if (!completo) ok = false;
            });
            if (!ok) dependencias.mostrarAviso("Complete módulo, piso, tipo y habitación.", "error");
            return ok;
        }
        selModulo.addEventListener("change", function () {
            llenarSelect(selPiso, pisosFiltrados(selModulo.value), "Seleccione Piso");
            llenarSelect(selTipo, catalogo.tiposInstalacion, "Seleccione Tipo");
            llenarSelect(selHab, [], "Seleccione Habitación");
        });
        selPiso.addEventListener("change", function () {
            var idPiso = selPiso.value;
            llenarSelect(selHab, [], "Seleccione Habitación");
            if (!idPiso) {
                llenarSelect(selTipo, catalogo.tiposInstalacion, "Seleccione Tipo");
                return;
            }
            var tiposPiso = tiposInstalacionEnPiso(idPiso);
            llenarSelect(selTipo, tiposPiso.length ? tiposPiso : catalogo.tiposInstalacion, "Seleccione Tipo");
            var tipoInferido = inferirTipoInstalacion(idPiso);
            if (tipoInferido) {
                selTipo.value = tipoInferido;
                refrescarHabitacionesManual();
            }
        });
        selTipo.addEventListener("change", refrescarHabitacionesManual);

        var btnAtras = dependencias.boton("Regresar", "boton-secundario", function () { navegar("escanear"); });
        var btnOk = dependencias.boton("Seleccionar Habitación", "boton-primario", function () {
            if (!validarManual()) return;
            cargarHabitacionDesdeId(estado, selHab.value, null).then(function (ok) {
                if (ok) navegar("grupoServicio");
            });
        });
        pie.append(btnAtras, btnOk);
    }

    function pasoGrupoServicio(estado, navegar) {
        var cont = raiz.querySelector("[data-contenido]");
        var pie = raiz.querySelector("[data-pie]");
        cont.replaceChildren();
        pie.replaceChildren();
        if (!estado.habitacionId) {
            navegar("escanear");
            return;
        }
        var titulo = document.createElement("h3");
        titulo.className = "censo-qr-wizard-titulo";
        titulo.textContent = estado.habitacion || "Aseo";
        var detalle = document.createElement("p");
        detalle.className = "censo-qr-wizard-detalle";
        detalle.textContent = [estado.moduloEtiqueta, estado.pisoEtiqueta].filter(Boolean).join(" | ");
        var form = document.createElement("form");
        form.className = "formulario";
        form.noValidate = true;
        var selGrupo = document.createElement("select");
        selGrupo.name = "grupoServicio";
        selGrupo.required = true;
        llenarSelect(selGrupo, estado.gruposServicio || [], "Seleccione grupo de servicio");
        if (estado.grupoServicioId) selGrupo.value = estado.grupoServicioId;
        form.append(dependencias.etiquetaCampo("Grupo de servicio", selGrupo));
        cont.append(titulo, detalle, form);

        var btnAtras = dependencias.boton("Regresar", "boton-secundario", function () { navegar("escanear"); });
        var btnSig = dependencias.boton("Continuar", "boton-primario", function () {
            if (!valorCompleto(selGrupo)) {
                marcarRequerido(selGrupo, false);
                dependencias.mostrarAviso("Seleccione un grupo de servicio.", "error");
                return;
            }
            estado.grupoServicioId = selGrupo.value;
            navegar("checklist");
        });
        pie.append(btnAtras, btnSig);
    }

    function pasoChecklist(estado, navegar) {
        var cont = raiz.querySelector("[data-contenido]");
        var pie = raiz.querySelector("[data-pie]");
        cont.replaceChildren();
        pie.replaceChildren();
        var titulo = document.createElement("h3");
        titulo.className = "censo-qr-wizard-titulo";
        titulo.textContent = "Checklist de aseo";
        var form = document.createElement("form");
        form.className = "censo-qr-form-censo formulario";
        form.noValidate = true;
        var lista = document.createElement("div");
        lista.className = "censo-qr-resumen";
        (estado.plantillaChecklist || []).forEach(function (item) {
            var id = String(item.itemCheckListAseoId);
            if (!estado.respuestasChecklist[id]) {
                estado.respuestasChecklist[id] = { valor: false, cantidad: "" };
            }
            var fila = document.createElement("label");
            fila.className = "campo";
            var check = document.createElement("input");
            check.type = "checkbox";
            check.checked = !!estado.respuestasChecklist[id].valor;
            check.addEventListener("change", function () {
                estado.respuestasChecklist[id].valor = check.checked;
            });
            var texto = document.createElement("span");
            texto.textContent = item.nombre || ("Ítem " + id);
            fila.append(check, texto);
            if (item.permiteCantidad) {
                var cant = document.createElement("input");
                cant.type = "number";
                cant.min = "0";
                cant.step = "1";
                cant.className = "censo-qr-cantidad-checklist";
                cant.value = estado.respuestasChecklist[id].cantidad;
                cant.addEventListener("input", function () {
                    estado.respuestasChecklist[id].cantidad = cant.value;
                });
                fila.append(cant);
            }
            lista.append(fila);
        });
        if (!(estado.plantillaChecklist || []).length) {
            var vacio = document.createElement("p");
            vacio.textContent = "No hay ítems de checklist para esta habitación.";
            lista.append(vacio);
        }
        form.append(lista);
        cont.append(titulo, form);

        var btnAtras = dependencias.boton("Regresar", "boton-secundario", function () { navegar("grupoServicio"); });
        var btnSig = dependencias.boton("Continuar", "boton-primario", function () {
            if (!(estado.plantillaChecklist || []).length) {
                navegar("confirmar");
                return;
            }
            if (!validarChecklistCompleto(estado)) {
                dependencias.mostrarAviso("Marque todos los ítems y complete las cantidades requeridas.", "error");
                return;
            }
            navegar("confirmar");
        });
        pie.append(btnAtras, btnSig);
    }

    function pasoConfirmar(estado, alTerminar) {
        var cont = raiz.querySelector("[data-contenido]");
        var pie = raiz.querySelector("[data-pie]");
        cont.replaceChildren();
        pie.replaceChildren();
        var titulo = document.createElement("h3");
        titulo.className = "censo-qr-wizard-titulo";
        titulo.textContent = "Confirmación";
        var lista = document.createElement("ul");
        lista.className = "censo-qr-resumen";
        var itemsCheck = (estado.plantillaChecklist || []).filter(function (item) {
            var id = String(item.itemCheckListAseoId);
            return estado.respuestasChecklist[id] && estado.respuestasChecklist[id].valor;
        }).length;
        [
            ["Habitación", estado.habitacion],
            ["Grupo de servicio", nombreGrupoServicio(estado)],
            ["Fecha", estado.fecha || dependencias.fechaActual()],
            ["Ítems checklist", String(itemsCheck) + " / " + (estado.plantillaChecklist || []).length]
        ].forEach(function (par) {
            var li = document.createElement("li");
            li.textContent = par[0] + ": " + par[1];
            lista.append(li);
        });
        cont.append(titulo, lista);
        var btnAtras = dependencias.boton("Regresar", "boton-secundario", function () { navegarInterno("checklist"); });
        var btnGuardar = dependencias.boton("Guardar", "boton-primario", function () {
            guardar(estado, alTerminar);
        });
        pie.append(btnAtras, btnGuardar);
    }

    var navegarInterno = null;

    function abrir(opciones) {
        if (!dependencias.abrirPanel) {
            dependencias.mostrarAviso("No se pudo abrir el panel lateral.", "error");
            return;
        }
        opciones = opciones || {};
        enlazarCierrePanel();
        var fechaAseo = (opciones.fechaAseo && String(opciones.fechaAseo).trim())
            ? String(opciones.fechaAseo).slice(0, 10)
            : dependencias.fechaActual();
        var estado = {
            fecha: fechaAseo,
            gruposServicio: [],
            plantillaChecklist: [],
            respuestasChecklist: {}
        };
        prepararRaiz();
        dependencias.abrirPanel("Aseo QR", raiz);
        var pasosEl = raiz.querySelector("[data-pasos]");
        var indicePaso = {
            escanear: 1,
            manual: 1,
            grupoServicio: 2,
            checklist: 3,
            confirmar: 4
        };

        function navegar(destino) {
            tituloPanel(destino);
            pintarPasos(pasosEl, indicePaso[destino] || 1);
            if (destino === "escanear") pasoEscanear(estado, navegar);
            else if (destino === "manual") pasoManual(estado, navegar);
            else if (destino === "grupoServicio") pasoGrupoServicio(estado, navegar);
            else if (destino === "checklist") pasoChecklist(estado, navegar);
            else if (destino === "confirmar") pasoConfirmar(estado, opciones.alCerrar);
        }
        navegarInterno = navegar;
        navegar("escanear");
    }

    return { abrir: abrir, cerrar: cerrar };
}