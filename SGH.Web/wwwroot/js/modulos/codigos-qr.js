import { actualizarCombo, llenarOpciones, marcarComboBuscable } from "../core/combo-buscable.js";
import { crearAvisos } from "../core/avisos.js";
import { crearPanelLateral } from "../core/panel-lateral.js";
import { intentarRedirigirIngreso } from "../core/ingreso.js";

const endpoint = "/Configuracion/Mid/MidCodigosQr.cs";
const el = (id) => document.getElementById(id);
const avisos = crearAvisos();
const panel = crearPanelLateral();
let catalogo = null;

function mensaje(texto, error = false) {
    const traducido = window.SGHI18n ? window.SGHI18n.traducir(texto) : texto;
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
    if (registro && intentarRedirigirIngreso(registro)) {
        return new Promise(function () { /* redirección al login */ });
    }
    if (!respuesta.ok || !registro || registro.resultado === false) {
        throw new Error(registro?.mensaje || "No se pudo completar la operación.");
    }
    return registro;
}

async function cargarCatalogo() {
    if (!catalogo) catalogo = await post({ opcion: "catalogo" });
    return catalogo;
}

function cerrarPanel() {
    panel.cerrar();
}

function crearCombo(select, opciones, vacio) {
    marcarComboBuscable(select);
    llenarOpciones(select, opciones, vacio);
    actualizarCombo(select);
}

function opcionesCombo(opciones) {
    return (opciones || []).map(opcion => ({
        value: opcion.id,
        text: opcion.etiqueta,
        padre: opcion.padreId
    }));
}

function abrirFiltros() {
    cargarCatalogo().then(datos => {
        const raiz = document.createElement("section");
        raiz.className = "codigos-qr-panel";
        raiz.innerHTML =
            '<h2>Habitaciones para imprimir</h2>' +
            '<label class="campo"><span>Módulo</span><select id="qr-modulo"></select></label>' +
            '<label class="campo"><span>Piso</span><select id="qr-piso"></select></label>' +
            '<label class="campo"><span>Habitación</span><select id="qr-habitacion"></select></label>' +
            '<label class="campo"><span>Tamaño</span><select id="qr-tamano"><option value="128">Pequeño — 128 px</option><option value="256">Mediano — 256 px</option><option value="350">Grande — 350 px</option></select></label>' +
            '<p class="codigos-qr-error" id="qr-error" role="alert"></p>' +
            '<div class="codigos-qr-panel-acciones"><button type="button" class="boton-secundario" id="qr-cancelar">Cancelar</button><button type="button" class="boton-primario" id="qr-generar">Generar vista previa</button></div>';
        const modulo = raiz.querySelector("#qr-modulo");
        const piso = raiz.querySelector("#qr-piso");
        const habitacion = raiz.querySelector("#qr-habitacion");
        const tamano = raiz.querySelector("#qr-tamano");
        const error = raiz.querySelector("#qr-error");
        crearCombo(modulo, opcionesCombo(datos.modulos), "Seleccione");
        crearCombo(piso, [{ value: "0", text: "Todos" }], false);
        crearCombo(habitacion, [{ value: "0", text: "Todas" }], false);
        tamano.value = "256";

        function llenarPisos() {
            const opciones = (datos.pisos || []).filter(x => String(x.padreId) === modulo.value);
            crearCombo(piso, [{ value: "0", text: "Todos" }, ...opcionesCombo(opciones)], false);
            llenarHabitaciones();
        }

        function llenarHabitaciones() {
            const pisos = (datos.pisos || []).filter(x =>
                String(x.padreId) === modulo.value && (piso.value === "0" || String(x.id) === piso.value));
            const idsPiso = new Set(pisos.map(x => String(x.id)));
            const habitaciones = (datos.habitacionesQr || []).filter(x => idsPiso.has(String(x.padreId)));
            crearCombo(habitacion, [{ value: "0", text: "Todas" }, ...opcionesCombo(habitaciones)], false);
        }

        modulo.addEventListener("change", llenarPisos);
        piso.addEventListener("change", llenarHabitaciones);
        raiz.querySelector("#qr-cancelar").addEventListener("click", cerrarPanel);
        raiz.querySelector("#qr-generar").addEventListener("click", async () => {
            error.textContent = "";
            if (!modulo.value) {
                error.textContent = "Debe seleccionar un Módulo para generar los códigos.";
                return;
            }
            try {
                const resultado = await post({
                    opcion: "generar",
                    moduloId: Number(modulo.value),
                    pisoId: Number(piso.value) || 0,
                    habitacionId: Number(habitacion.value) || 0,
                    tamano: Number(tamano.value)
                });
                pintarCodigos(resultado.codigos || [], Number(tamano.value));
                cerrarPanel();
                mensaje(`Se generaron ${resultado.codigos.length} códigos QR.`);
            } catch (e) {
                error.textContent = e.message;
            }
        });
        abrirPanel("Códigos QR", raiz);
    }).catch(e => mensaje(e.message, true));
}

function abrirPanel(titulo, contenido) {
    panel.abrir(titulo, contenido);
}

function pintarCodigos(codigos, tamano) {
    const grid = el("codigos-qr-grid");
    const vacio = el("codigos-qr-vacio");
    const imprimir = el("codigos-qr-imprimir");
    grid.replaceChildren();
    grid.dataset.size = String(tamano);
    grid.style.setProperty("--qr-tamano", `${tamano}px`);
    codigos.forEach(codigo => {
        const tarjeta = document.createElement("article");
        tarjeta.className = "codigos-qr-tarjeta";
        const imagen = document.createElement("img");
        imagen.alt = `Código QR: ${codigo.pabellon} | ${codigo.modulo} | ${codigo.etiqueta}`;
        imagen.src = `data:image/png;base64,${codigo.pngBase64}`;
        imagen.style.width = `${tamano}px`;
        const etiqueta = document.createElement("p");
        etiqueta.className = "codigos-qr-etiqueta";
        etiqueta.textContent = `${codigo.pabellon} | ${codigo.modulo} | ${codigo.etiqueta}`;
        tarjeta.append(imagen, etiqueta);
        grid.append(tarjeta);
    });
    vacio.hidden = codigos.length > 0;
    imprimir.hidden = codigos.length === 0;
}

function iniciar() {
    el("codigos-qr-abrir-filtros").addEventListener("click", abrirFiltros);
    el("codigos-qr-imprimir").addEventListener("click", () => window.print());
    el("panel-cerrar").addEventListener("click", cerrarPanel);
    panel.velo.addEventListener("click", cerrarPanel);
}

iniciar();
