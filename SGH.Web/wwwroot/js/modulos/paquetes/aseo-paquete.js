import { sincronizarTodo } from "../../core/colaOffline.js";
import { crearAseoQrFlujo } from "../aseo-qr-flujo.js";
import { montarVistaMisAseosQr } from "../mis-aseos-qr-vista.js";
import { crearAseoListado } from "../aseo-listado.js";
import { definirPantallasAseo } from "../definicion-pantallas.js";

function etiquetaCampoSimple(etiqueta, control) {
    var label = document.createElement("label");
    label.className = "campo";
    var texto = document.createElement("span");
    texto.textContent = etiqueta;
    label.append(texto, control);
    return label;
}

export function instalarAseo(base) {
    var listado = crearAseoListado({
        campo: base.campo,
        fechaActual: base.fechaActual,
        camposPeriodoFiltro: base.camposPeriodoFiltro,
        filtroInicialPeriodo: base.filtroInicialPeriodo
    });

    var aseoQrFlujo = crearAseoQrFlujo({
        fechaActual: base.fechaActual,
        enviar: base.enviar,
        mostrarAviso: base.mostrarAviso,
        boton: base.boton,
        etiquetaCampo: etiquetaCampoSimple,
        abrirPanel: base.abrirPanel,
        cerrarPanel: base.cerrarPanel,
        obtenerCatalogo: function () { return base.catalogos.preparar("aseo"); },
        actualizarSelector: base.actualizarSelector,
        destruirSelector: base.destruirSelector
    });

    function fechaAseoDesdeFiltro(filtro) {
        return listado.fechaUnicaAseo(filtro) || base.fechaActual();
    }

    function refrescarTrasQr(fechaGuardada, nodoOrigen) {
        var mis = document.querySelector('.modulo-anclado[data-id="misAseos"]');
        if (mis && mis._refrescarVistaAseoQr) mis._refrescarVistaAseoQr(fechaGuardada);
        if (nodoOrigen && nodoOrigen.dataset.id === "misAseos" && base.cargar) {
            base.cargar("misAseos", { bloquearPantalla: false, avisarConteo: false }).catch(function () { });
        }
    }

    function abrirFlujoAseoQr(opciones) {
        opciones = opciones || {};
        var alCerrarUsuario = opciones.alCerrar;
        var nodoOrigen = opciones.nodoOrigen;
        aseoQrFlujo.abrir({
            fechaAseo: opciones.fechaAseo || base.fechaActual(),
            alCerrar: function (fechaGuardada) {
                refrescarTrasQr(fechaGuardada, nodoOrigen);
                if (typeof alCerrarUsuario === "function") alCerrarUsuario(fechaGuardada);
            }
        });
    }

    function abrirFlujoAseoQrDesdeNodo(nodo) {
        var filtro = (nodo && nodo._filtro) || {};
        abrirFlujoAseoQr({
            fechaAseo: fechaAseoDesdeFiltro(filtro),
            nodoOrigen: nodo
        });
    }

    function enlazarVistaMisAseosQr(nodo, extra) {
        extra = extra || {};
        montarVistaMisAseosQr({
            enviar: base.enviar,
            fechaActual: base.fechaActual,
            sincronizar: function () { return sincronizarTodo(base.enviar); },
            recargarModulo: extra.recargarModulo,
            abrirPanel: base.abrirPanel,
            cerrarPanel: base.cerrarPanel,
            boton: base.boton,
            abrirFlujoAseoQr: function (opts) {
                abrirFlujoAseoQr(Object.assign({ nodoOrigen: nodo }, opts || {}));
            }
        }, nodo);
        var fecha = nodo.querySelector("[name='fechaAseo']");
        if (fecha && !fecha.value) fecha.value = base.fechaActual();
    }

    return {
        aseoListado: listado,
        aseoQrFlujo: aseoQrFlujo,
        abrirFlujoAseoQr: abrirFlujoAseoQr,
        abrirFlujoAseoQrDesdeNodo: abrirFlujoAseoQrDesdeNodo,
        enlazarVistaMisAseosQr: enlazarVistaMisAseosQr,
        definiciones: definirPantallasAseo(listado)
    };
}