import {
    enLineaEfectiva,
    forzarOfflineActivo,
    suscribirEstadoRed
} from "./estadoRed.js";

var CLAVE_COLA = "sgh.offline.cola";
var CLAVE_CENSO = "sgh.censos.pendientes";
var CLAVE_COLA_LEGACY = "sgh.offline.cola";
var enviarSync = null;
var sincronizando = false;
var bannerAvisoCerrado = false;

/** Opciones Mid que solo consultan (combos, listados, informes en pantalla). No se encolan offline. */
var OPCION_SOLO_LECTURA = {
    buscar: true,
    catalogo: true,
    consultar: true,
    consultarservicio: true,
    detalle: true,
    descargar: true,
    descargarservicio: true,
    gestiondiaria: true,
    habitaciones: true,
    informegeneral: true,
    listar: true,
    listarrango: true,
    obtener: true,
    obtenerhabitacionqr: true,
    ocupabilidad: true,
    organizacion: true,
    pasajeros: true,
    plantilla: true,
    plantillacamas: true
};

function almacen() {
    try {
        return sessionStorage;
    } catch (_) {
        return null;
    }
}

function migrarDesdeLocalStorage(clave) {
    var store = almacen();
    if (!store) return;
    try {
        var actual = store.getItem(clave);
        if (actual) return;
        var legado = localStorage.getItem(clave);
        if (legado) {
            store.setItem(clave, legado);
            localStorage.removeItem(clave);
        }
    } catch (_) { /* ignore */ }
}

function leerJson(clave) {
    migrarDesdeLocalStorage(clave);
    var store = almacen();
    if (!store) return [];
    try {
        return JSON.parse(store.getItem(clave) || "[]");
    } catch (_) {
        return [];
    }
}

function guardarJson(clave, lista) {
    var store = almacen();
    if (!store) return;
    try {
        store.setItem(clave, JSON.stringify(lista));
    } catch (_) { /* ignore */ }
}

export function contarPendientes() {
    return leerJson(CLAVE_COLA).length + leerJson(CLAVE_CENSO).length;
}

function normalizarOpcion(opcion) {
    return opcion && typeof opcion === "string" ? opcion.toLowerCase() : "";
}

/** true = petición de lectura o catálogo; no va a la cola de sincronización. */
export function esOpcionSoloLectura(opcion) {
    var o = normalizarOpcion(opcion);
    if (!o) return true;
    if (OPCION_SOLO_LECTURA[o]) return true;
    if (o.indexOf("listar") === 0) return true;
    if (o.indexOf("obtener") === 0) return true;
    if (o.indexOf("consultar") === 0) return true;
    if (o.indexOf("miscensos") === 0) return true;
    if (o.indexOf("descargar") === 0) return true;
    if (o.indexOf("plantilla") === 0) return true;
    return false;
}

export function debeEncolarOpcion(opcion) {
    return !esOpcionSoloLectura(opcion);
}

export function crearErrorRequiereRed() {
    return new Error("Sin conexión. Para consultar datos del servidor (listados, catálogos o combos) necesita señal. Las acciones de guardado se pueden encolar y sincronizar después.");
}

function dispararCambioPendientes() {
    window.dispatchEvent(new CustomEvent("sgh-censo-qr-pendientes"));
}

function notificarEncolado() {
    import("./avisoOffline.js").then(function (m) {
        m.notificarPerdidaRed();
    }).catch(function () { });
}

export function encolarOperacion(entrada) {
    var pendientes = leerJson(CLAVE_COLA);
    pendientes.push(Object.assign({
        id: Date.now() + "-" + Math.random().toString(16).slice(2),
        creadoEn: new Date().toISOString()
    }, entrada));
    guardarJson(CLAVE_COLA, pendientes);
    actualizarUiOffline();
    notificarEncolado();
}

export function crearErrorEncolado(mensaje) {
    var err = new Error(mensaje);
    err.sghEncolado = true;
    return err;
}

export async function sincronizarCola(enviar) {
    if (!enLineaEfectiva()) return false;
    var pendientes = leerJson(CLAVE_COLA);
    for (var i = 0; i < pendientes.length; i++) {
        var item = pendientes[i];
        try {
            await enviar(item.url, item.cuerpo, { omitirEncolado: true });
            pendientes = leerJson(CLAVE_COLA).filter(function (x) { return x.id !== item.id; });
            guardarJson(CLAVE_COLA, pendientes);
        } catch (_) {
            return false;
        }
    }
    actualizarUiOffline();
    return true;
}

export async function sincronizarCensoLegado(enviar) {
    if (!enLineaEfectiva()) return true;
    var pendientes = leerJson(CLAVE_CENSO);
    for (var i = 0; i < pendientes.length; i++) {
        var item = pendientes[i];
        try {
            await enviar("/Censo/Mid/MidCenso.cs", Object.assign({ opcion: "guardarqr" }, item.payload), { omitirEncolado: true });
            pendientes = leerJson(CLAVE_CENSO).filter(function (x) { return x.id !== item.id; });
            guardarJson(CLAVE_CENSO, pendientes);
        } catch (_) {
            return false;
        }
    }
    actualizarUiOffline();
    return true;
}

function contarCensoQrEnCola() {
    return leerJson(CLAVE_COLA).filter(function (item) {
        return item && item.cuerpo && item.cuerpo.opcion === "guardarqr";
    }).length;
}

export async function sincronizarTodo(enviar) {
    if (sincronizando) return;
    if (!enLineaEfectiva()) {
        var aviso = await import("./avisoOffline.js");
        aviso.notificarSinRedParaSync();
        return;
    }
    sincronizando = true;
    actualizarUiOffline();
    var pendientesQrAntes = contarCensoQrEnCola();
    try {
        var okCola = await sincronizarCola(enviar);
        var okLegado = await sincronizarCensoLegado(enviar);
        if (okCola && okLegado && pendientesQrAntes !== contarCensoQrEnCola()) {
            dispararCambioPendientes();
        }
        if (contarPendientes() === 0) {
            window.dispatchEvent(new CustomEvent("sgh-offline-sync-ok"));
        }
    } finally {
        sincronizando = false;
        actualizarUiOffline();
    }
}

function texto(es) {
    if (typeof window !== "undefined" && window.SGHI18n && window.SGHI18n.traducir) {
        return window.SGHI18n.traducir(es);
    }
    return es;
}

function dispararSincronizacion() {
    if (!enviarSync) return;
    sincronizarTodo(enviarSync).catch(function () { });
}

function actualizarSelectorRed() {
    var selector = document.querySelector("[data-selector-red]");
    if (!selector) return;
    var enLinea = enLineaEfectiva();
    selector.setAttribute("aria-checked", enLinea ? "true" : "false");
    selector.classList.toggle("selector-red--en-linea", enLinea);
    selector.classList.toggle("selector-red--offline", !enLinea);
    var badge = document.querySelector("[data-offline-contador]");
    if (badge) {
        var n = contarPendientes();
        badge.textContent = n > 0 ? String(n) : "";
        badge.hidden = n === 0;
    }
    var syncCromo = document.querySelector("[data-offline-sync-cromo]");
    if (syncCromo) {
        syncCromo.hidden = contarPendientes() === 0;
        syncCromo.disabled = sincronizando;
    }
}

export function actualizarBannerOffline() {
    actualizarUiOffline();
}

function mostrarBannerEnLayout(sinRedOperativo, pendientes) {
    if (pendientes > 0) return true;
    if (!sinRedOperativo) return false;
    return !bannerAvisoCerrado;
}

export function actualizarUiOffline() {
    actualizarSelectorRed();
    var existente = document.getElementById("banner-offline");
    var sinRedOperativo = !enLineaEfectiva();
    var forzado = forzarOfflineActivo();
    var pendientes = contarPendientes();
    if (enLineaEfectiva() && pendientes === 0) {
        bannerAvisoCerrado = false;
    }
    var mostrarBanner = mostrarBannerEnLayout(sinRedOperativo, pendientes);
    document.body.classList.toggle("con-banner-offline", mostrarBanner);
    if (!mostrarBanner) {
        if (existente) existente.remove();
        return;
    }
    if (!sinRedOperativo && pendientes === 0) {
        if (existente) existente.remove();
        return;
    }
    if (!existente) {
        existente = document.createElement("div");
        existente.id = "banner-offline";
        existente.className = "banner-offline";
        existente.setAttribute("role", "status");
        var cromo = document.querySelector(".app-cromo");
        if (cromo) cromo.appendChild(existente);
        else document.body.prepend(existente);
    }
    existente.replaceChildren();
    var textoBanner = document.createElement("span");
    textoBanner.className = "banner-offline-texto";
    var partes = [];
    if (sinRedOperativo) {
        partes.push(forzado
            ? texto("Modo sin conexión activado. Los cambios se guardan en esta sesión.")
            : texto("Sin conexión. Los cambios se guardan en esta sesión."));
    }
    if (pendientes > 0) {
        partes.push(texto("Pendientes de sincronizar: " + pendientes + "."));
    }
    textoBanner.textContent = partes.join(" ");
    existente.append(textoBanner);
    if (pendientes > 0) {
        var boton = document.createElement("button");
        boton.type = "button";
        boton.className = "boton-secundario banner-offline-sync";
        boton.textContent = texto("Sincronizar datos");
        boton.disabled = sincronizando;
        boton.addEventListener("click", dispararSincronizacion);
        existente.append(boton);
    }
    if (sinRedOperativo && pendientes === 0) {
        var cerrar = document.createElement("button");
        cerrar.type = "button";
        cerrar.className = "banner-offline-cerrar";
        cerrar.setAttribute("aria-label", texto("Cerrar aviso"));
        cerrar.textContent = "×";
        cerrar.addEventListener("click", function () {
            bannerAvisoCerrado = true;
            actualizarUiOffline();
        });
        existente.append(cerrar);
    }
}

export function instalarColaOffline(enviar) {
    enviarSync = enviar;
    actualizarUiOffline();
    suscribirEstadoRed(actualizarUiOffline);
    window.addEventListener("offline", actualizarUiOffline);
    window.addEventListener("online", actualizarUiOffline);
    document.addEventListener("sgh:idioma-cambiado", actualizarUiOffline);
    if (!window.sghColaOfflineInstalada) {
        window.sghColaOfflineInstalada = true;
        var syncCromo = document.querySelector("[data-offline-sync-cromo]");
        if (syncCromo) {
            syncCromo.addEventListener("click", dispararSincronizacion);
        }
        var selector = document.querySelector("[data-selector-red]");
        if (selector) {
            selector.addEventListener("click", function () {
                import("./estadoRed.js").then(function (mod) {
                    if (mod.forzarOfflineActivo()) {
                        if (typeof navigator !== "undefined" && navigator.onLine) {
                            mod.setForzarOffline(false);
                        } else {
                            import("./avisoOffline.js").then(function (m) {
                                m.notificarSinRedParaSync();
                            }).catch(function () { });
                        }
                    } else {
                        mod.setForzarOffline(true);
                    }
                }).catch(function () { });
            });
        }
    }
    return {
        encolarOperacion: encolarOperacion,
        sincronizar: function () { return sincronizarTodo(enviar); }
    };
}