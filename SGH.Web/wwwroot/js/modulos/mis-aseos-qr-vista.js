import { listarPendientesAseoQr, nombreEventoPendientesAseoQr } from "../core/colaAseoQr.js";

function formatearFechaHora(iso) {
    if (!iso) return "";
    var d = new Date(iso);
    if (Number.isNaN(d.getTime())) return "";
    var dia = String(d.getDate()).padStart(2, "0");
    var mes = String(d.getMonth() + 1).padStart(2, "0");
    var anio = d.getFullYear();
    var hora = String(d.getHours()).padStart(2, "0");
    var min = String(d.getMinutes()).padStart(2, "0");
    return dia + "/" + mes + "/" + anio + " " + hora + ":" + min;
}

function crearTarjeta(opciones) {
    var li = document.createElement("li");
    li.className = "censo-qr-tarjeta" + (opciones.pendiente ? " censo-qr-tarjeta-pendiente" : "");
    var badge = document.createElement("div");
    badge.className = "censo-qr-tarjeta-badge";
    badge.textContent = String(opciones.badge != null ? opciones.badge : "•");
    var cuerpo = document.createElement("div");
    cuerpo.className = "censo-qr-tarjeta-cuerpo";
    var titulo = document.createElement("span");
    titulo.className = "censo-qr-tarjeta-titulo";
    titulo.textContent = opciones.titulo;
    var subt = document.createElement("p");
    subt.className = "censo-qr-tarjeta-subtitulo";
    subt.textContent = opciones.subtitulo || "";
    cuerpo.append(titulo, subt);
    li.append(badge, cuerpo);
    return li;
}

function normalizarFilas(resp) {
    if (!resp) return [];
    if (Array.isArray(resp)) return resp;
    if (Array.isArray(resp.filas)) return resp.filas;
    if (resp.registros && Array.isArray(resp.registros.filas)) return resp.registros.filas;
    return [];
}

function ordenarFilasMisAseos(filas) {
    return filas.slice().sort(function (a, b) {
        var hab = String(a.habitacion || "").localeCompare(String(b.habitacion || ""), undefined, { sensitivity: "base" });
        if (hab !== 0) return hab;
        var fa = String(a.fecha || "") + String(a.hora || "");
        var fb = String(b.fecha || "") + String(b.hora || "");
        return fa.localeCompare(fb);
    });
}

export function montarVistaMisAseosQr(dependencias, nodo) {
    var raiz = nodo.querySelector(".censo-qr-vista");
    if (!raiz || raiz._enlazado) return;
    raiz._enlazado = true;

    var listaPendientes = raiz.querySelector("[data-lista='pendientes']");
    var listaRegistrados = raiz.querySelector("[data-lista='registrados']");
    var inputFecha = raiz.querySelector("[name='fechaAseo']");

    function abrirNuevoAseoQr() {
        if (!dependencias.abrirFlujoAseoQr) return;
        var fecha = inputFecha && inputFecha.value ? inputFecha.value : dependencias.fechaActual();
        dependencias.abrirFlujoAseoQr({ fechaAseo: fecha, alCerrar: refrescar });
    }

    var btnSync = raiz.querySelector("[data-accion='sincronizar-aseo-qr']");

    function pintarPendientesEn(contenedorLista) {
        if (!contenedorLista) return 0;
        contenedorLista.replaceChildren();
        var items = listarPendientesAseoQr();
        if (!items.length) {
            var vacio = document.createElement("div");
            vacio.className = "censo-qr-sin-resultados";
            vacio.textContent = "Sin resultados";
            contenedorLista.append(vacio);
            return 0;
        }
        items.forEach(function (item) {
            var meta = item.meta || {};
            var partes = [];
            if (meta.creadoEn) partes.push(formatearFechaHora(meta.creadoEn));
            if (meta.habitacion) partes.push(meta.habitacion);
            if (meta.grupoServicio) partes.push(meta.grupoServicio);
            var subt = [meta.modulo, meta.piso].filter(Boolean).join(" | ");
            contenedorLista.append(crearTarjeta({
                pendiente: true,
                badge: "!",
                titulo: partes.join(" | "),
                subtitulo: subt
            }));
        });
        return items.length;
    }

    function actualizarConteoPendientes() {
        var cantidad = listarPendientesAseoQr().length;
        nodo.querySelectorAll("[data-aseo-pendientes-conteo]").forEach(function (el) {
            el.textContent = String(cantidad);
        });
        nodo.querySelectorAll("[data-accion='pendientes-aseo-qr']").forEach(function (btn) {
            btn.hidden = cantidad === 0;
        });
        if (btnSync) btnSync.hidden = cantidad === 0;
        return cantidad;
    }

    function pintarPendientes() {
        if (listaPendientes) pintarPendientesEn(listaPendientes);
        return actualizarConteoPendientes();
    }

    function ejecutarSincronizacion(alTerminar) {
        if (!dependencias.sincronizar) return Promise.resolve();
        return dependencias.sincronizar()
            .then(function () { return refrescar(); })
            .catch(function () { })
            .finally(function () {
                if (typeof alTerminar === "function") alTerminar();
            });
    }

    function abrirPanelPendientes() {
        if (!dependencias.abrirPanel || !dependencias.boton) return;
        var panel = document.createElement("div");
        panel.className = "censo-qr-pendientes-panel formulario";
        var ayuda = document.createElement("p");
        ayuda.className = "censo-qr-pendientes-ayuda";
        ayuda.textContent = "Registros guardados en este navegador que no se pudieron enviar. Sincronice cuando tenga conexión y el servicio disponible.";
        var listaModal = document.createElement("ul");
        listaModal.className = "censo-qr-lista";
        var pie = document.createElement("div");
        pie.className = "formulario-pie censo-qr-pendientes-pie";
        var btnSyncModal = dependencias.boton("Sincronizar", "boton-primario", function () {
            btnSyncModal.disabled = true;
            ejecutarSincronizacion(function () {
                pintarPendientesEn(listaModal);
                actualizarConteoPendientes();
                btnSyncModal.disabled = listarPendientesAseoQr().length === 0;
            });
        });
        var btnCerrar = dependencias.boton("Cerrar", "boton-secundario", function () {
            if (dependencias.cerrarPanel) dependencias.cerrarPanel();
        });
        pie.append(btnCerrar, btnSyncModal);
        panel.append(ayuda, listaModal, pie);
        pintarPendientesEn(listaModal);
        btnSyncModal.disabled = listarPendientesAseoQr().length === 0;
        dependencias.abrirPanel("Aseos pendientes de guardar", panel);
    }

    function pintarRegistrados(filas) {
        if (!listaRegistrados) return;
        listaRegistrados.replaceChildren();
        if (!filas || !filas.length) {
            var vacio = document.createElement("div");
            vacio.className = "censo-qr-sin-resultados";
            vacio.textContent = "Sin resultados";
            listaRegistrados.append(vacio);
            return;
        }
        ordenarFilasMisAseos(filas).forEach(function (fila) {
            var titulo = (fila.habitacion || "") + " | " + (fila.grupoServicio || "");
            if (fila.hora) titulo += " | " + fila.hora;
            var subt = [fila.modulo, fila.piso, fila.fecha].filter(Boolean).join(" | ");
            listaRegistrados.append(crearTarjeta({
                pendiente: false,
                badge: "✓",
                titulo: titulo,
                subtitulo: subt
            }));
        });
    }

    function cargarRegistrados() {
        if (!inputFecha || !dependencias.enviar) return Promise.resolve();
        var fecha = inputFecha.value;
        return dependencias.enviar("/Aseo/Mid/MidAseo.cs", { opcion: "misaseos", fecha: fecha })
            .then(function (resp) {
                var filas = normalizarFilas(resp);
                pintarRegistrados(filas);
                nodo._filasMisAseosQr = filas;
            })
            .catch(function () {
                pintarRegistrados([]);
            });
    }

    function refrescar(fechaSincronizar) {
        if (fechaSincronizar && inputFecha) inputFecha.value = fechaSincronizar;
        pintarPendientes();
        var promesaLista = cargarRegistrados();
        if (dependencias.recargarModulo) {
            return Promise.resolve(promesaLista).then(function () {
                return dependencias.recargarModulo();
            });
        }
        return promesaLista;
    }

    if (inputFecha) {
        inputFecha.addEventListener("change", function () { cargarRegistrados(); });
    }
    nodo.querySelectorAll("[data-accion='nuevo-aseo-qr']").forEach(function (boton) {
        if (boton._aseoQrNuevoEnlazado) return;
        boton._aseoQrNuevoEnlazado = true;
        boton.addEventListener("click", abrirNuevoAseoQr);
    });
    if (btnSync && dependencias.sincronizar) {
        btnSync.addEventListener("click", function () {
            btnSync.disabled = true;
            ejecutarSincronizacion(function () { btnSync.disabled = listarPendientesAseoQr().length === 0; });
        });
    }
    nodo.querySelectorAll("[data-accion='pendientes-aseo-qr']").forEach(function (boton) {
        if (boton._aseoPendientesEnlazado) return;
        boton._aseoPendientesEnlazado = true;
        boton.addEventListener("click", abrirPanelPendientes);
    });

    window.addEventListener(nombreEventoPendientesAseoQr(), function () { refrescar(); });
    window.addEventListener("online", function () { setTimeout(refrescar, 500); });

    nodo._refrescarVistaAseoQr = refrescar;
    refrescar();
}