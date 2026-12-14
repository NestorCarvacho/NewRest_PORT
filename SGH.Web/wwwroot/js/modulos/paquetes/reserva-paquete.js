import { numero } from "../../core/numeros.js";
import { crearReserva } from "../reserva.js";
import { crearMovimientosReserva } from "../movimientos-reserva.js";
import { definirPantallasReserva } from "../definicion-pantallas.js";

export function instalarReserva(base) {
    var reserva = crearReserva({
        obtenerCatalogo: base.catalogos.obtenerReserva,
        campo: base.campo,
        campoIdCreacion: base.campoIdCreacion,
        aOpcion: base.aOpcion,
        seccion: base.seccion,
        momentoLocal: base.momentoLocal,
        rangoReservaInicial: base.rangoReservaInicial,
        presetsPeriodo: base.presetsPeriodo,
        aplicarPresetPeriodo: base.aplicarPresetPeriodo,
        normalizarFiltroPeriodo: base.normalizarFiltroPeriodo,
        camposPeriodoFiltro: base.camposPeriodoFiltro,
        filtroInicialPeriodo: base.filtroInicialPeriodo,
        fechaListadoAInput: base.fechaListadoAInput,
        fechaListadoADatetimeLocal: base.fechaListadoADatetimeLocal,
        campoIdCreacion: base.campoIdCreacion,
        formulario: base.formulario,
        numero: numero,
        enviar: base.enviar,
        abrirPanel: base.abrirPanel,
        cargar: base.cargar,
        mostrarAviso: base.mostrarAviso,
        consulta: base.consulta
    });
    var movimientosReserva = crearMovimientosReserva({
        elegibleCheckInMasivo: reserva.elegibleCheckInMasivo,
        elegibleCheckOutMasivo: reserva.elegibleCheckOutMasivo,
        elegibleAnularReserva: reserva.elegibleAnularReserva,
        refrescarFilaReserva: reserva.refrescarFilaEnListado.bind(reserva),
        cerrarPanel: base.cerrarPanel,
        boton: base.boton,
        prepararCatalogo: base.prepararCatalogo,
        abrirEdicion: reserva.abrirEdicion,
        mostrarAviso: base.mostrarAviso,
        abrirPanel: base.abrirPanel,
        formulario: base.formulario,
        seccion: base.seccion,
        campo: base.campo,
        momentoLocal: base.momentoLocal,
        fechaListadoADatetimeLocal: base.fechaListadoADatetimeLocal,
        enviar: base.enviar,
        cargar: base.cargar
    });
    return {
        reserva: reserva,
        movimientosReserva: movimientosReserva,
        definiciones: definirPantallasReserva(reserva)
    };
}
