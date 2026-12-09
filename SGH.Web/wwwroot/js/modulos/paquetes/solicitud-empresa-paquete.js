import { crearSolicitudEmpresa } from "../solicitud-empresa.js";
import { definirPantallasSolicitudEmpresa } from "../definicion-pantallas.js";

export function instalarSolicitudEmpresa(base) {
    var solicitudEmpresa = crearSolicitudEmpresa({
        pedir: base.pedir,
        enviar: base.enviar,
        enviarArchivo: base.api.enviarArchivo,
        consulta: base.consulta,
        campo: base.campo,
        inicializarSelectores: base.inicializarSelectores,
        actualizarSelector: base.actualizarSelector,
        obtenerCatalogo: base.catalogos.obtenerSolicitudEmpresa,
        prepararCatalogo: base.prepararCatalogo,
        abrirPanel: base.abrirPanel,
        cerrarPanel: base.cerrarPanel,
        cargar: base.cargar,
        mostrarAviso: base.mostrarAviso,
        fechaActual: base.fechaActual,
        rangoInicial: base.rangoReservaInicial,
        presetsPeriodo: base.presetsPeriodo,
        aplicarPresetPeriodo: base.aplicarPresetPeriodo,
        normalizarFiltroPeriodo: base.normalizarFiltroPeriodo,
        camposPeriodoFiltro: base.camposPeriodoFiltro,
        filtroInicialPeriodo: base.filtroInicialPeriodo
    });
    return {
        solicitudEmpresa: solicitudEmpresa,
        definiciones: definirPantallasSolicitudEmpresa(solicitudEmpresa)
    };
}