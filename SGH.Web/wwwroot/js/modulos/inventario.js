import { iniciarEscaner, detenerEscaner } from "./censo-qr-escaner.js";
import { actualizarCombo, llenarOpciones, marcarComboBuscable } from "../core/combo-buscable.js";
import { crearAvisos } from "../core/avisos.js";
import { crearPanelLateral } from "../core/panel-lateral.js";
import { crearTablas } from "../core/tablas.js";

export const configuracionesInventario = {
    inventariocaptura: { titulo: "Captura QR", vista: "captura" },
    inventariohistorial: { titulo: "Inventario QR", vista: "historial", listar: "listar" },
    inventariomis: { titulo: "Mis inventarios", vista: "historial", listar: "miscinventarios" },
    inventarioexportacion: { titulo: "Exportación", vista: "exportacion" },
    inventariocatalogo: { titulo: "Ítems de inventario", vista: "catalogo" }
};

const endpoint = "/Inventario/Mid/MidInventarios.cs";
const colaKey = "sgh.inventario.pendientes.v1";
const el = (id) => document.getElementById(id);
const avisos = crearAvisos();
const panel = crearPanelLateral();
const tablas = crearTablas();
let catalogo = null;
let items = [];
let habitacion = null;
let fechaInventario = "";
let inventarioEnEdicion = null;
let escaner = null;
let almacenamientoDisponible = true;

function pendientes() {
    const raw = localStorage.getItem(colaKey);
    if (raw === null) return [];
    const dato = JSON.parse(raw);
    if (!Array.isArray(dato)) throw new Error("La cola de inventarios del dispositivo no es válida; no se modificó para proteger los datos.");
    return dato;
}

function guardarCola(filas) {
    localStorage.setItem(colaKey, JSON.stringify(filas));
    document.querySelectorAll("[data-inventario-pendientes]").forEach(function (nodo) {
        nodo.textContent = String(filas.length);
    });
}

function mensaje(texto, error = false) {
    const partes = Array.isArray(texto) ? texto : [texto];
    const traducido = partes.map(parte =>
        window.SGHI18n ? window.SGHI18n.traducir(parte) : parte
    ).join("");
    avisos.mostrarAviso(traducido, error ? "error" : "success");
}

async function post(datos) {
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
    const respuesta = await fetch(endpoint, {
        method: "POST",
        headers: { "Content-Type": "application/json", "RequestVerificationToken": token || "" },
        body: JSON.stringify(datos)
    });
    const cuerpo = await respuesta.json();
    const registro = cuerpo.registros;
    if (!respuesta.ok || !registro) {
        const error = new Error(registro?.mensaje || "No se pudo completar la operación.");
        error.status = respuesta.status;
        throw error;
    }
    if (registro.resultado === false) {
        const error = new Error(registro.mensaje || "No se pudo completar la operación.");
        error.status = 400;
        error.esFalloNegocio = true;
        throw error;
    }
    return registro;
}

async function cargarCatalogo() {
    if (!catalogo) catalogo = await post({ opcion: "catalogo" });
    return catalogo;
}

function cerrarPanel() {
    if (escaner) detenerEscaner(escaner);
    escaner = null;
    panel.cerrar();
}

function abrirPanel(titulo, contenido) {
    panel.abrir(titulo, contenido);
}

function crearPanel(contenido) {
    const raiz = document.createElement("section");
    raiz.className = "inventario-panel-lateral";
    raiz.innerHTML = contenido;
    return raiz;
}

function crearCombo(select, opciones, vacio) {
    marcarComboBuscable(select);
    llenarOpciones(select, opciones, vacio || "Seleccione");
    actualizarCombo(select);
}

function opcionesCombo(opciones) {
    return (opciones || []).map(opcion => ({
        value: opcion.id,
        text: opcion.etiqueta || opcion.nombre,
        padre: opcion.padreId
    }));
}

function leerHabitacionQr(texto) {
    try {
        const qr = JSON.parse(texto);
        const id = Number(qr?.h);
        return Number.isInteger(id) && id > 0 ? id : 0;
    } catch (_) {
        return Number(texto) || 0;
    }
}

function nombreHabitacion(id) {
    const fila = catalogo?.habitaciones?.find(h => Number(h.id) === Number(id));
    return fila?.etiqueta || `Habitación ${id}`;
}

function pasos(contenedor, activo) {
    const raiz = contenedor.querySelector("[data-pasos]");
    raiz.replaceChildren();
    ["Escanear", "Inventario", "Confirmación"].forEach((etiqueta, indice) => {
        const item = document.createElement("div");
        item.className = `inventario-paso${indice + 1 === activo ? " inventario-paso-activo" : ""}`;
        const numero = document.createElement("span");
        numero.textContent = String(indice + 1);
        const texto = document.createElement("span");
        texto.textContent = etiqueta;
        item.append(numero, texto);
        raiz.append(item);
    });
}

function crearCaptura() {
    const raiz = crearPanel(
        '<div class="inventario-pasos" data-pasos></div>' +
        '<div class="inventario-panel-contenido" data-contenido></div>' +
        '<div class="inventario-panel-acciones" data-acciones></div>'
    );
    return raiz;
}

function mostrarPaso(raiz, numero, dibujar) {
    pasos(raiz, numero);
    const contenido = raiz.querySelector("[data-contenido]");
    const acciones = raiz.querySelector("[data-acciones]");
    contenido.replaceChildren();
    acciones.replaceChildren();
    if (escaner) detenerEscaner(escaner);
    escaner = null;
    dibujar(contenido, acciones);
}

function boton(texto, clase, accion) {
    const control = document.createElement("button");
    control.type = "button";
    control.className = clase;
    control.textContent = texto;
    control.addEventListener("click", accion);
    return control;
}

function pasoEscanear(raiz) {
    mostrarPaso(raiz, 1, (contenido, acciones) => {
        const titulo = document.createElement("h3");
        titulo.textContent = "Escanee el código QR de la habitación";
        const ayuda = document.createElement("p");
        ayuda.textContent = "También puede seleccionar manualmente una habitación activa del campamento.";
        const visor = document.createElement("div");
        visor.className = "inventario-lector";
        const manual = boton("Seleccionar habitación manualmente", "boton-secundario", () => pasoManual(raiz));
        contenido.append(titulo, ayuda, visor);
        acciones.append(manual, boton("Cancelar", "boton-secundario", cerrarPanel));
        escaner = iniciarEscaner(visor, texto => {
            seleccionarHabitacion(raiz, leerHabitacionQr(texto)).catch(error => mensaje(error.message, true));
        }, mensaje);
    });
}

function pasoManual(raiz) {
    const datos = catalogo;
    mostrarPaso(raiz, 1, (contenido, acciones) => {
        const titulo = document.createElement("h3");
        titulo.textContent = "Seleccionar habitación";
        const formulario = document.createElement("div");
        formulario.className = "inventario-formulario-panel";
        const modulo = document.createElement("select");
        modulo.id = "inventario-manual-modulo";
        const piso = document.createElement("select");
        piso.id = "inventario-manual-piso";
        const tipo = document.createElement("select");
        tipo.id = "inventario-manual-tipo";
        const habit = document.createElement("select");
        habit.id = "inventario-manual-habitacion";
        formulario.append(
            campoSelect("Módulo", modulo),
            campoSelect("Piso", piso),
            campoSelect("Tipo de instalación", tipo),
            campoSelect("Habitación", habit)
        );
        const error = document.createElement("p");
        error.className = "inventario-error-local";
        error.setAttribute("role", "alert");
        contenido.append(titulo, formulario, error);
        crearCombo(modulo, opcionesCombo(datos.pabellones));
        crearCombo(piso, []);
        crearCombo(tipo, opcionesCombo(datos.tiposInstalacion));
        crearCombo(habit, []);

        function llenarPisos() {
            const opciones = (datos.modulos || []).filter(x => String(x.padreId) === modulo.value);
            crearCombo(piso, opcionesCombo(opciones));
            llenarHabitaciones();
        }

        function llenarHabitaciones() {
            const habitaciones = (datos.habitaciones || []).filter(x =>
                String(x.padreId) === piso.value && String(x.tipoInstalacionId) === tipo.value);
            crearCombo(habit, opcionesCombo(habitaciones));
        }

        modulo.addEventListener("change", llenarPisos);
        piso.addEventListener("change", llenarHabitaciones);
        tipo.addEventListener("change", llenarHabitaciones);
        const alojamiento = (datos.tiposInstalacion || []).find(x =>
            String(x.etiqueta || "").toLocaleLowerCase().includes("alojamiento"));
        if (alojamiento) {
            tipo.value = String(alojamiento.id);
            actualizarCombo(tipo);
        }
        acciones.append(
            boton("Volver al escáner", "boton-secundario", () => pasoEscanear(raiz)),
            boton("Cancelar", "boton-secundario", cerrarPanel),
            boton("Cargar habitación", "boton-primario", () => {
                if (!modulo.value || !piso.value || !tipo.value || !habit.value) {
                    error.textContent = "Seleccione módulo, piso, tipo de instalación y habitación.";
                    return;
                }
                seleccionarHabitacion(raiz, Number(habit.value)).catch(e => { error.textContent = e.message; });
            })
        );
    });
}

function campoSelect(etiqueta, select) {
    const campo = document.createElement("label");
    campo.className = "campo inventario-campo";
    const texto = document.createElement("span");
    texto.textContent = etiqueta;
    campo.append(texto, select);
    return campo;
}

async function seleccionarHabitacion(raiz, id, detalle = null) {
    if (!id) throw new Error("El código QR no contiene una habitación válida.");
    const qr = await post({ opcion: "habitacionqr", habitacionId: id });
    const habitacionId = Number(qr.habitacionId ?? id);
    if (!Number.isInteger(habitacionId) || habitacionId <= 0) {
        throw new Error("No se pudo resolver la habitación del QR.");
    }
    habitacion = {
        id: habitacionId,
        standardId: qr.standardHabitacionId,
        nombre: qr.habitacion || detalle?.habitacion || nombreHabitacion(habitacionId)
    };
    inventarioEnEdicion = detalle?.id || null;
    fechaInventario = detalle?.fecha
        ? String(detalle.fecha).slice(0, 10)
        : new Date().toISOString().slice(0, 10);
    await cargarItems(habitacion.standardId, detalle?.items || []);
    pasoChecklist(raiz);
}

async function cargarItems(standardId, seleccionados = []) {
    const catalogoItems = await post({
        opcion: "catalogoitems",
        standardHabitacionId: standardId,
        incluirInactivos: seleccionados.length > 0
    });
    const porId = new Map(seleccionados.map(item => [item.itemInventarioId, item]));
    items = catalogoItems
        .filter(item => item.isActive !== false || porId.has(item.id))
        .map(item => {
            const seleccionado = porId.get(item.id);
            return {
                ...item,
                valor: Boolean(seleccionado?.valor),
                observacion: seleccionado?.observacion || ""
            };
        });
    if (!items.length) throw new Error("Este estándar no tiene ítems de inventario activos.");
}

function pasoChecklist(raiz) {
    mostrarPaso(raiz, 2, (contenido, acciones) => {
        const titulo = document.createElement("h3");
        titulo.textContent = habitacion.nombre;
        const fechaCampo = document.createElement("label");
        fechaCampo.className = "campo inventario-campo";
        const fechaTexto = document.createElement("span");
        fechaTexto.textContent = "Fecha del inventario";
        const fecha = document.createElement("input");
        fecha.type = "date";
        fecha.value = fechaInventario;
        fechaCampo.append(fechaTexto, fecha);
        fecha.addEventListener("change", () => { fechaInventario = fecha.value; });
        const lista = document.createElement("div");
        lista.className = "inventario-lista-checklist";
        items.forEach(item => {
            const fila = document.createElement("div");
            fila.className = "inventario-item";
            const etiqueta = document.createElement("label");
            etiqueta.className = "inventario-item-etiqueta";
            const check = document.createElement("input");
            check.type = "checkbox";
            check.checked = item.valor;
            check.dataset.itemId = String(item.id);
            check.addEventListener("change", () => { item.valor = check.checked; });
            etiqueta.append(check, document.createTextNode(item.nombre));
            const observacion = document.createElement("input");
            observacion.type = "text";
            observacion.className = "inventario-control";
            observacion.maxLength = 200;
            observacion.placeholder = "Observación (opcional)";
            observacion.value = item.observacion;
            observacion.addEventListener("input", () => { item.observacion = observacion.value; });
            fila.append(etiqueta, observacion);
            lista.append(fila);
        });
        contenido.append(titulo, fechaCampo, lista);
        acciones.append(
            boton("Volver", "boton-secundario", () => pasoEscanear(raiz)),
            boton("Continuar", "boton-primario", () => {
                if (!fechaInventario) {
                    mensaje("Seleccione la fecha del inventario.", true);
                    return;
                }
                pasoConfirmacion(raiz);
            })
        );
    });
}

function pasoConfirmacion(raiz) {
    mostrarPaso(raiz, 3, (contenido, acciones) => {
        const titulo = document.createElement("h3");
        titulo.textContent = "Confirmar inventario";
        const resumen = document.createElement("p");
        resumen.textContent = `${habitacion.nombre} · ${fechaInventario}`;
        const lista = document.createElement("ul");
        items.forEach(item => {
            const fila = document.createElement("li");
            fila.append(document.createTextNode(`${item.nombre}: `), document.createTextNode(item.valor ? "Sí" : "No"));
            if (item.observacion) fila.append(document.createTextNode(` — ${item.observacion}`));
            lista.append(fila);
        });
        contenido.append(titulo, resumen, lista);
        acciones.append(
            boton("Volver al inventario", "boton-secundario", () => pasoChecklist(raiz)),
            boton("Guardar inventario", "boton-primario", () => guardar().catch(e => mensaje(e.message, true)))
        );
    });
}

function captura() {
    if (!habitacion) throw new Error("Cargue una habitación antes de guardar.");
    return {
        opcion: inventarioEnEdicion ? "actualizar" : "guardar",
        ...(inventarioEnEdicion ? { id: inventarioEnEdicion } : {}),
        habitacionId: habitacion.id,
        fecha: fechaInventario,
        detalle: items.map(item => ({
            itemInventarioId: item.id,
            valor: Boolean(item.valor),
            observacion: item.observacion || ""
        }))
    };
}

async function guardar() {
    const registro = captura();
    if (!registro.fecha) throw new Error("Seleccione la fecha del inventario.");
    try {
        await post(registro);
        mensaje(inventarioEnEdicion ? "Inventario actualizado." : "Inventario guardado.");
        habitacion = null;
        items = [];
        inventarioEnEdicion = null;
        cerrarPanel();
        await listar(listadoActual);
    } catch (error) {
        if (error.esFalloNegocio || (error.status >= 400 && error.status < 500)) {
            mensaje(error.message, true);
            return;
        }
        if (!almacenamientoDisponible) {
            mensaje(`${error.message} No se pudo guardar como pendiente; mantenga esta página abierta y copie los datos antes de salir.`, true);
            return;
        }
        try {
            const cola = pendientes();
            cola.push({
                idLocal: window.crypto?.randomUUID ? window.crypto.randomUUID() : `${Date.now()}-${Math.random()}`,
                registro,
                error: error.message,
                creado: new Date().toISOString()
            });
            guardarCola(cola);
            mensaje(`${error.message} El inventario se conservó como pendiente en este dispositivo.`, true);
            habitacion = null;
            items = [];
            inventarioEnEdicion = null;
            cerrarPanel();
        } catch (persistencia) {
            almacenamientoDisponible = false;
            mensaje(`${error.message} No se pudo persistir el pendiente (${persistencia.message}); mantenga esta página abierta y copie los datos antes de salir.`, true);
        }
    }
}

function inicializarTabla(raiz) {
    const contenedor = raiz.querySelector("[data-inventario-tabla]");
    if (!contenedor || contenedor.dataset.inventarioTablaLista) return;
    contenedor.append(tablas.crear(null, "inventario"));
    const tablaInventarios = tablas.inicializar(contenedor, [
        { data: "fecha", responsivePriority: 1 },
        { data: "habitacion", responsivePriority: 2 },
        { data: "usuario", responsivePriority: 3 },
        {
            data: "acciones",
            orderable: false,
            searchable: false,
            responsivePriority: 4,
            render: (_valor, tipo, fila) => tipo !== "display" ? "" :
                `<div class="inventario-acciones-tabla"><button type="button" class="boton-secundario" data-accion="editar" data-id="${Number(fila.id)}">Editar</button><button type="button" class="boton-secundario" data-accion="detalle" data-id="${Number(fila.id)}">Detalle</button><button type="button" class="boton-peligro" data-accion="eliminar" data-id="${Number(fila.id)}">Eliminar</button></div>`
        }
    ], [[0, "desc"]]);
    contenedor._tabla = tablaInventarios;
    contenedor.dataset.inventarioTablaLista = "1";
    contenedor.addEventListener("click", evento => {
        const control = evento.target.closest("button[data-accion]");
        if (!control) return;
        const id = Number(control.dataset.id);
        const accion = control.dataset.accion;
        const moduloRaiz = contenedor.closest(".modulo-inventario");
        if (accion === "editar") editarInventario(id).catch(e => mensaje(e.message, true));
        if (accion === "detalle") detalle(id).catch(e => mensaje(e.message, true));
        if (accion === "eliminar") eliminarInventario(id, moduloRaiz).catch(e => mensaje(e.message, true));
    });
    raiz._inventarioTabla = contenedor;
}

async function listar(opcion, raiz) {
    if (!raiz) return;
    raiz._inventarioListadoActual = opcion;
    const contenedor = raiz._inventarioTabla || raiz.querySelector("[data-inventario-tabla]");
    if (!contenedor) return;
    const filas = await post({ opcion });
    tablas.pintar(contenedor, filas, fila => ({
        id: fila.id,
        fecha: fila.fecha,
        habitacion: fila.habitacion,
        usuario: fila.usuario,
        acciones: fila
    }));
    raiz.dataset.inventarioHistorialCargado = "1";
}

async function eliminarInventario(id, raiz) {
    if (!confirm("¿Eliminar este inventario?")) return;
    await post({ opcion: "eliminar", id });
    const opcion = raiz?._inventarioListadoActual || raiz?.dataset?.inventarioListar || "listar";
    await listar(opcion, raiz);
    mensaje("Inventario eliminado.");
}

async function editarInventario(id) {
    const datos = await cargarCatalogo();
    const detalle = await post({ opcion: "obtener", id });
    const raiz = crearCaptura();
    await cargarItemsDesdeDetalle(detalle, datos);
    abrirPanel("Editar inventario", raiz);
    pasoChecklist(raiz);
}

async function cargarItemsDesdeDetalle(detalle, datos) {
    catalogo = datos;
    const qr = await post({ opcion: "habitacionqr", habitacionId: detalle.habitacionId });
    habitacion = {
        id: detalle.habitacionId,
        standardId: qr.standardHabitacionId,
        nombre: qr.habitacion || detalle.habitacion || nombreHabitacion(detalle.habitacionId)
    };
    fechaInventario = String(detalle.fecha).slice(0, 10);
    inventarioEnEdicion = detalle.id;
    await cargarItems(habitacion.standardId, detalle.items);
}

async function detalle(id) {
    const dato = await post({ opcion: "obtener", id });
    const raiz = crearPanel("");
    const titulo = document.createElement("h3");
    titulo.append(document.createTextNode("Inventario"), document.createTextNode(` #${dato.id} — ${dato.habitacion}`));
    const fecha = document.createElement("p");
    fecha.append(document.createTextNode("Fecha:"), document.createTextNode(` ${dato.fecha}`));
    const usuario = document.createElement("p");
    usuario.append(document.createTextNode("Usuario:"), document.createTextNode(` ${dato.usuario}`));
    const lista = document.createElement("ul");
    dato.items.forEach(item => {
        const li = document.createElement("li");
        li.append(document.createTextNode(`${item.nombre}: `), document.createTextNode(item.valor ? "Sí" : "No"));
        if (item.observacion) li.append(document.createTextNode(` — ${item.observacion}`));
        lista.append(li);
    });
    raiz.append(titulo, fecha, usuario, lista);
    abrirPanel("Detalle de inventario", raiz);
}

function esErrorAlcanceInventario(error) {
    const texto = error && error.message ? String(error.message).toLocaleLowerCase() : "";
    return texto.includes("alcance de sesión")
        || texto.includes("campamento de la sesión")
        || texto.includes("no pertenece al campamento");
}

function descartarPendientesLocales() {
    guardarCola([]);
    mensaje("Se vaciaron los inventarios pendientes de este dispositivo.");
}

async function sincronizar() {
    const cola = pendientes();
    let descartados = 0;
    for (let i = 0; i < cola.length;) {
        try {
            await post(cola[i].registro);
            cola.splice(i, 1);
            guardarCola(cola);
        } catch (error) {
            if (esErrorAlcanceInventario(error)) {
                cola.splice(i, 1);
                descartados += 1;
                guardarCola(cola);
                continue;
            }
            cola[i].error = error.message;
            guardarCola(cola);
            mensaje([
                "Quedan ",
                String(cola.length),
                " inventarios pendientes. No se eliminó ningún registro no confirmado. ",
                error.message
            ], true);
            return;
        }
    }
    if (descartados > 0) {
        mensaje(
            descartados === 1
                ? "Se descartó 1 inventario pendiente que ya no aplica a su campamento o sesión actual."
                : `Se descartaron ${descartados} inventarios pendientes que ya no aplican a su campamento o sesión actual.`,
            true
        );
        return;
    }
    mensaje("Todos los inventarios pendientes fueron confirmados.");
}

async function abrirCaptura() {
    catalogo = await cargarCatalogo();
    const raiz = crearCaptura();
    habitacion = null;
    items = [];
    inventarioEnEdicion = null;
    abrirPanel("Captura de inventario QR", raiz);
    pasoEscanear(raiz);
}

async function abrirCatalogoItems() {
    const datos = await cargarCatalogo();
    const raiz = crearPanel(
        '<label class="campo inventario-campo"><span>Estándar de habitación</span><select id="inventario-standard"></select></label>' +
        '<button type="button" class="boton-secundario" id="inventario-items-listar">Cargar ítems</button>' +
        '<div class="inventario-formulario-panel inventario-item-formulario">' +
        '<label class="campo inventario-campo"><span>Nombre del ítem</span><input id="inventario-item-nombre" maxlength="50" autocomplete="off"></label>' +
        '<label class="inventario-check-activo"><input id="inventario-item-activo" type="checkbox" checked> Activo</label>' +
        '<div class="inventario-acciones"><button type="button" class="boton-primario" id="inventario-item-guardar">Agregar ítem</button><button type="button" class="boton-secundario" id="inventario-item-cancelar" hidden>Cancelar edición</button></div>' +
        '</div><p class="inventario-error-local" id="inventario-catalogo-error" role="alert"></p>' +
        '<ul id="inventario-catalogo-items" class="inventario-lista-items"></ul>'
    );
    const standard = raiz.querySelector("#inventario-standard");
    const nombre = raiz.querySelector("#inventario-item-nombre");
    const activo = raiz.querySelector("#inventario-item-activo");
    const guardar = raiz.querySelector("#inventario-item-guardar");
    const cancelar = raiz.querySelector("#inventario-item-cancelar");
    const lista = raiz.querySelector("#inventario-catalogo-items");
    const error = raiz.querySelector("#inventario-catalogo-error");
    let editandoId = 0;
    crearCombo(standard, opcionesCombo(datos.standards));

    async function listarItemsAdmin() {
        if (!standard.value) {
            lista.replaceChildren();
            return;
        }
        const filas = await post({
            opcion: "catalogoitems",
            standardHabitacionId: Number(standard.value),
            incluirInactivos: true
        });
        lista.replaceChildren();
        filas.forEach(item => {
            const fila = document.createElement("li");
            const texto = document.createElement("span");
            texto.append(document.createTextNode(item.nombre));
            if (!item.isActive) texto.append(document.createTextNode(" (Inactivo)"));
            const botones = document.createElement("span");
            botones.className = "inventario-acciones";
            botones.append(
                boton("Editar", "boton-secundario", () => {
                    editandoId = item.id;
                    nombre.value = item.nombre;
                    activo.checked = item.isActive !== false;
                    guardar.textContent = "Guardar cambios";
                    cancelar.hidden = false;
                    nombre.focus();
                }),
                boton("Eliminar", "inventario-boton-peligro", async () => {
                    if (!confirm("¿Eliminar este ítem?")) return;
                    try {
                        await post({ opcion: "eliminaritem", id: item.id, standardHabitacionId: Number(standard.value) });
                        await listarItemsAdmin();
                        mensaje("Ítem eliminado.");
                    } catch (e) { error.textContent = e.message; }
                })
            );
            fila.append(texto, botones);
            lista.append(fila);
        });
    }

    function limpiarEdicion() {
        editandoId = 0;
        nombre.value = "";
        activo.checked = true;
        guardar.textContent = "Agregar ítem";
        cancelar.hidden = true;
    }

    standard.addEventListener("change", () => {
        limpiarEdicion();
        listarItemsAdmin().catch(e => { error.textContent = e.message; });
    });
    raiz.querySelector("#inventario-items-listar").addEventListener("click", () => {
        listarItemsAdmin().catch(e => { error.textContent = e.message; });
    });
    cancelar.addEventListener("click", limpiarEdicion);
    guardar.addEventListener("click", async () => {
        error.textContent = "";
        try {
            if (!standard.value) throw new Error("Seleccione un estándar de habitación.");
            await post({
                opcion: "guardaritem",
                id: editandoId,
                nombre: nombre.value,
                standardHabitacionId: Number(standard.value),
                isActive: activo.checked
            });
            limpiarEdicion();
            await listarItemsAdmin();
            mensaje(editandoId ? "Ítem actualizado." : "Ítem agregado.");
        } catch (e) { error.textContent = e.message; }
    });
    abrirPanel("Catálogo de ítems", raiz);
    if (standard.value) await listarItemsAdmin();
}

async function abrirInforme() {
    const datos = await cargarCatalogo();
    const raiz = crearPanel(
        '<label class="campo inventario-campo"><span>Estándar de habitación</span><select id="inventario-informe-standard"></select></label>' +
        '<label class="campo inventario-campo"><span>Fecha</span><input id="inventario-informe-fecha" type="date"></label>' +
        '<p class="inventario-error-local" id="inventario-informe-error" role="alert"></p>' +
        '<div class="inventario-acciones inventario-panel-acciones">' +
        '<button type="button" class="boton-secundario" id="inventario-informe-descargar">Descargar Excel</button>' +
        '<button type="button" class="boton-primario" id="inventario-informe-imprimir">Imprimir</button></div>'
    );
    const standard = raiz.querySelector("#inventario-informe-standard");
    const fecha = raiz.querySelector("#inventario-informe-fecha");
    const error = raiz.querySelector("#inventario-informe-error");
    crearCombo(standard, opcionesCombo(datos.standards));
    fecha.value = new Date().toISOString().slice(0, 10);

    async function obtenerInforme() {
        if (!standard.value) throw new Error("Seleccione un estándar de habitación.");
        if (!fecha.value) throw new Error("Seleccione la fecha del informe.");
        return post({
            opcion: "informe",
            standardHabitacionId: Number(standard.value),
            fecha: fecha.value
        });
    }

    raiz.querySelector("#inventario-informe-descargar").addEventListener("click", async () => {
        error.textContent = "";
        try {
            const informe = await obtenerInforme();
            const bytes = Uint8Array.from(atob(informe.contenidoBase64), caracter => caracter.charCodeAt(0));
            const archivo = new Blob([bytes], { type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" });
            const url = URL.createObjectURL(archivo);
            const enlace = document.createElement("a");
            enlace.href = url;
            enlace.download = informe.nombreArchivo;
            enlace.click();
            URL.revokeObjectURL(url);
        } catch (e) { error.textContent = e.message; }
    });
    raiz.querySelector("#inventario-informe-imprimir").addEventListener("click", async () => {
        error.textContent = "";
        try {
            const informe = await obtenerInforme();
            prepararInformeImpresion(informe.filas, standard.selectedOptions[0]?.textContent, fecha.value);
            cerrarPanel();
            window.print();
        } catch (e) { error.textContent = e.message; }
    });
    abrirPanel("Informe de inventario", raiz);
}

function prepararInformeImpresion(filas, standard, fecha) {
    const destino = el("inventario-informe-impresion");
    destino.replaceChildren();
    const titulo = document.createElement("h1");
    titulo.textContent = "Informe de inventario";
    const subtitulo = document.createElement("p");
    subtitulo.append(
        document.createTextNode("Estándar de habitación:"),
        document.createTextNode(` ${standard || ""} · `),
        document.createTextNode("Fecha:"),
        document.createTextNode(` ${fecha}`)
    );
    destino.append(titulo, subtitulo);
    if (!filas?.length) {
        const vacio = document.createElement("p");
        vacio.textContent = "No hay registros para mostrar.";
        destino.append(vacio);
    } else {
        const columnas = Object.keys(filas[0]);
        const tabla = document.createElement("table");
        const encabezado = document.createElement("thead");
        const filaCabecera = document.createElement("tr");
        columnas.forEach(columna => {
            const th = document.createElement("th");
            th.textContent = columna;
            filaCabecera.append(th);
        });
        encabezado.append(filaCabecera);
        const cuerpo = document.createElement("tbody");
        filas.forEach(fila => {
            const tr = document.createElement("tr");
            columnas.forEach(columna => {
                const td = document.createElement("td");
                td.textContent = fila[columna] == null ? "" : String(fila[columna]);
                tr.append(td);
            });
            cuerpo.append(tr);
        });
        tabla.append(encabezado, cuerpo);
        destino.append(tabla);
    }
    destino.hidden = false;
    window.addEventListener("afterprint", () => { destino.hidden = true; }, { once: true });
}

export function inicializarModuloInventario(raiz) {
    if (!raiz || raiz.dataset.inventarioListo === "1") return;
    const vista = raiz.dataset.inventarioVista || "captura";
    try { guardarCola(pendientes()); }
    catch (e) { almacenamientoDisponible = false; mensaje(e.message, true); }

    const enlazarCapturaQr = (nodo) => {
        const abrir = () => abrirCaptura().catch(e => mensaje(e.message, true));
        nodo.querySelectorAll("[data-inventario-abrir-captura]").forEach(function (boton) {
            boton.addEventListener("click", abrir);
        });
    };

    if (vista === "captura") {
        enlazarCapturaQr(raiz);
    } else if (vista === "historial") {
        inicializarTabla(raiz);
        enlazarCapturaQr(raiz);
        const listarDefecto = raiz.dataset.inventarioListar || "listar";
        raiz.querySelector("[data-inventario-listar]")
            ?.addEventListener("click", () => listar("listar", raiz).catch(e => mensaje(e.message, true)));
        raiz.querySelector("[data-inventario-mios]")
            ?.addEventListener("click", () => listar("miscinventarios", raiz).catch(e => mensaje(e.message, true)));
        raiz.querySelector("[data-inventario-sincronizar]")
            ?.addEventListener("click", () => sincronizar().catch(e => mensaje(e.message, true)));
        raiz.querySelector("[data-inventario-descartar-pendientes]")
            ?.addEventListener("click", () => {
                if (!pendientes().length) {
                    mensaje("No hay inventarios pendientes en este dispositivo.");
                    return;
                }
                if (window.confirm("¿Descartar todos los inventarios pendientes guardados en este navegador? No se subirán al servidor.")) {
                    descartarPendientesLocales();
                }
            });
        listar(listarDefecto, raiz).catch(e => mensaje(e.message, true));
    } else if (vista === "exportacion") {
        raiz.querySelector("[data-inventario-abrir-informe]")
            ?.addEventListener("click", () => abrirInforme().catch(e => mensaje(e.message, true)));
    } else if (vista === "catalogo") {
        raiz.querySelector("[data-inventario-abrir-catalogo]")
            ?.addEventListener("click", () => abrirCatalogoItems().catch(e => mensaje(e.message, true)));
    }

    raiz.dataset.inventarioListo = "1";
    raiz._destruirInventario = function () {
        detenerEscaner(escaner);
        escaner = null;
        const contenedor = raiz._inventarioTabla;
        if (contenedor && contenedor._tabla) {
            contenedor._tabla.destroy();
            contenedor._tabla = null;
        }
        delete raiz.dataset.inventarioListo;
        delete raiz.dataset.inventarioHistorialCargado;
        delete raiz._inventarioTabla;
        delete raiz._destruirInventario;
    };
}

export function destruirModuloInventario(raiz) {
    if (raiz && typeof raiz._destruirInventario === "function") raiz._destruirInventario();
}

if (!document.getElementById("solapas")) {
    window.addEventListener("beforeunload", () => detenerEscaner(escaner));
}
