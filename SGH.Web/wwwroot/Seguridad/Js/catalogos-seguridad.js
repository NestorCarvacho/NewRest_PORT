import { crearApi } from "/js/core/api.js";
import {
    montarCombo,
    destruirCombo,
    repoblarOpcionesIdEtiqueta
} from "/js/core/combo-buscable.js";

var api = crearApi();

/** @deprecated use montarCombo */
export function inicializarSelect2(el, opciones) {
    montarCombo(el, opciones);
}

export { destruirCombo as destruirSelect2 };

export function poblarSelect(select, filas, valorSeleccionado) {
    repoblarOpcionesIdEtiqueta(select, filas, valorSeleccionado);
}

export function cargarCatalogo(rutaMid, opcion, extra) {
    return api.enviar(rutaMid, Object.assign({ opcion: opcion }, extra || {}));
}

export { api as apiSeguridad };