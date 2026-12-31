import { crearEntornoBase } from "./entorno-base.js";
import { crearCargador } from "./cargador.js";
import { crearPanelModulo } from "./panel-modulo.js";
import { crearFiltrosModulo } from "./filtros-modulo.js";
import { crearRenderizadorModulos } from "./renderizador-modulos.js";
import { paquetesParaPantallas, INSTALADORES, PROPIEDADES_PAQUETE } from "./registro-paquetes.js";

function elegirDefiniciones(idsPantalla, definiciones) {
    var modulos = {};
    idsPantalla.forEach(function (id) {
        if (definiciones[id]) modulos[id] = definiciones[id];
    });
    return modulos;
}

function volcarPaqueteEnInstancia(instancia, paquete) {
    PROPIEDADES_PAQUETE.forEach(function (propiedad) {
        if (paquete[propiedad]) instancia[propiedad] = paquete[propiedad];
    });
}

export function ensamblarEntorno(idsPantalla) {
    var base = crearEntornoBase();
    var paquetes = paquetesParaPantallas(idsPantalla);
    var instancia = {
        reserva: null,
        censo: null,
        solicitud: null,
        movimientosReserva: null,
        habitacion: null,
        movimientosHabitacion: null,
        usuarios: null,
        empresas: null,
        listas: null,
        unidadesNegocio: null,
        divisiones: null,
        departamentos: null,
        areasEmpresa: null,
        matrizEmpresas: null,
        campamentos: null,
        pabellones: null,
        tiposModulo: null,
        standardsHabitacion: null,
        modulosFisicos: null,
        perfilesAdmin: null
    };
    var modulos = {};

    paquetes.forEach(function (nombre) {
        var instalar = INSTALADORES[nombre];
        if (!instalar) return;
        var paquete = instalar(base);
        volcarPaqueteEnInstancia(instancia, paquete);
        Object.assign(modulos, elegirDefiniciones(idsPantalla, paquete.definiciones));
    });

    var renderizador = crearRenderizadorModulos({
        tablas: base.tablas,
        censo: instancia.censo,
        aseoListado: instancia.aseoListado,
        reserva: instancia.reserva,
        solicitud: instancia.solicitud,
        movimientosReserva: instancia.movimientosReserva,
        habitacion: instancia.habitacion,
        movimientosHabitacion: instancia.movimientosHabitacion,
        usuarios: instancia.usuarios,
        empresas: instancia.empresas,
        listas: instancia.listas,
        unidadesNegocio: instancia.unidadesNegocio,
        divisiones: instancia.divisiones,
        departamentos: instancia.departamentos,
        areasEmpresa: instancia.areasEmpresa,
        matrizEmpresas: instancia.matrizEmpresas,
        campamentos: instancia.campamentos,
        pabellones: instancia.pabellones,
        tiposModulo: instancia.tiposModulo,
        standardsHabitacion: instancia.standardsHabitacion,
        modulosFisicos: instancia.modulosFisicos,
        perfilesAdmin: instancia.perfilesAdmin
    });
    var abrirFiltrosModulo = crearFiltrosModulo({
        prepararCatalogo: base.prepararCatalogo,
        abrirPanel: base.abrirPanel,
        cerrarPanel: base.cerrarPanel,
        formulario: base.formulario,
        contenido: base.contenido,
        cargar: base.cargar,
        mostrarEstado: base.mostrarEstado,
        normalizarFiltroPeriodo: base.normalizarFiltroPeriodo,
        aOpcion: base.aOpcion,
        leerFormulario: base.leerFormulario,
        enlazarPeriodoFiltro: base.enlazarPeriodoFiltro,
        inicializarSelectores: base.inicializarSelectores,
        obtenerCatalogoHabitacion: base.catalogos.obtenerHabitacion,
        obtenerCatalogoReserva: base.catalogos.obtenerReserva,
        obtenerCatalogoCenso: base.catalogos.obtenerCenso,
        obtenerCatalogoSolicitud: base.catalogos.obtenerSolicitud,
        obtenerCatalogoUsuarios: base.catalogos.obtenerUsuarios,
        enlazarFiltrosUsuarios: instancia.usuarios && instancia.usuarios.enlazarFiltrosModulo
            ? instancia.usuarios.enlazarFiltrosModulo.bind(instancia.usuarios) : null,
        enlazarFiltrosListas: instancia.listas && instancia.listas.enlazarFiltrosModulo
            ? instancia.listas.enlazarFiltrosModulo.bind(instancia.listas) : null,
        enlazarFiltrosDivisiones: instancia.divisiones && instancia.divisiones.enlazarFiltrosModulo
            ? instancia.divisiones.enlazarFiltrosModulo.bind(instancia.divisiones) : null,
        enlazarFiltrosDepartamentos: instancia.departamentos && instancia.departamentos.enlazarFiltrosModulo
            ? instancia.departamentos.enlazarFiltrosModulo.bind(instancia.departamentos) : null,
        enlazarFiltrosAreasEmpresa: instancia.areasEmpresa && instancia.areasEmpresa.enlazarFiltrosModulo
            ? instancia.areasEmpresa.enlazarFiltrosModulo.bind(instancia.areasEmpresa) : null,
        enlazarFiltrosMatrizEmpresas: instancia.matrizEmpresas && instancia.matrizEmpresas.enlazarFiltrosModulo
            ? instancia.matrizEmpresas.enlazarFiltrosModulo.bind(instancia.matrizEmpresas) : null,
        enlazarFiltrosCampamentos: instancia.campamentos && instancia.campamentos.enlazarFiltrosModulo
            ? instancia.campamentos.enlazarFiltrosModulo.bind(instancia.campamentos) : null,
        enlazarFiltrosPabellones: instancia.pabellones && instancia.pabellones.enlazarFiltrosModulo
            ? instancia.pabellones.enlazarFiltrosModulo.bind(instancia.pabellones) : null,
        enlazarFiltrosTiposModulo: instancia.tiposModulo && instancia.tiposModulo.enlazarFiltrosModulo
            ? instancia.tiposModulo.enlazarFiltrosModulo.bind(instancia.tiposModulo) : null,
        enlazarFiltrosStandardsHabitacion: instancia.standardsHabitacion && instancia.standardsHabitacion.enlazarFiltrosModulo
            ? instancia.standardsHabitacion.enlazarFiltrosModulo.bind(instancia.standardsHabitacion) : null,
        enlazarFiltrosModulos: instancia.modulosFisicos && instancia.modulosFisicos.enlazarFiltrosModulo
            ? instancia.modulosFisicos.enlazarFiltrosModulo.bind(instancia.modulosFisicos) : null,
        enlazarFiltrosPerfilesAdmin: instancia.perfilesAdmin && instancia.perfilesAdmin.enlazarFiltrosModulo
            ? instancia.perfilesAdmin.enlazarFiltrosModulo.bind(instancia.perfilesAdmin) : null,
        enlazarFiltrosCenso: instancia.censo ? instancia.censo.enlazar.bind(instancia.censo) : null,
        sincronizarFiltrosCenso: instancia.censo ? instancia.censo.sincronizarFiltros.bind(instancia.censo) : null,
        enlazarFiltrosSolicitud: instancia.solicitud ? instancia.solicitud.enlazarFiltros.bind(instancia.solicitud) : null,
        sincronizarFiltrosSolicitud: instancia.solicitud ? instancia.solicitud.sincronizarFiltros.bind(instancia.solicitud) : null,
        enlazarFiltrosHabitaciones: instancia.habitacion && instancia.habitacion.enlazarFiltros
            ? instancia.habitacion.enlazarFiltros.bind(instancia.habitacion) : null,
        sincronizarFiltrosHabitaciones: instancia.habitacion && instancia.habitacion.sincronizarFiltros
            ? instancia.habitacion.sincronizarFiltros.bind(instancia.habitacion) : null,
        enlazarPeriodoCenso: instancia.censo ? instancia.censo.enlazarPeriodoCenso.bind(instancia.censo) : null,
        sincronizarPeriodoCenso: instancia.censo ? instancia.censo.sincronizarPeriodoCenso.bind(instancia.censo) : null,
        actualizarBotonGuardarCenso: instancia.censo ? instancia.censo.actualizarBotonGuardar.bind(instancia.censo) : null,
        refrescarPeriodoFiltro: base.refrescarPeriodoFiltro,
        actualizarSelector: base.actualizarSelector,
        llenarSelect: base.llenarSelect
    }).abrir;

    var crearPanel = crearPanelModulo({
        prepararCatalogo: base.prepararCatalogo,
        abrirPanel: base.abrirPanel,
        cargar: base.cargar,
        mostrarEstado: base.mostrarEstado,
        mostrarAviso: base.mostrarAviso,
        exportarTabla: base.exportarTabla,
        solicitud: instancia.solicitud,
        censo: instancia.censo,
        censoQrFlujo: instancia.censoQrFlujo,
        abrirFlujoCensoQrDesdeNodo: instancia.abrirFlujoCensoQrDesdeNodo,
        fechaActual: base.fechaActual,
        enlazarVistaMisCensosQr: instancia.enlazarVistaMisCensosQr,
        aseoQrFlujo: instancia.aseoQrFlujo,
        abrirFlujoAseoQrDesdeNodo: instancia.abrirFlujoAseoQrDesdeNodo,
        enlazarVistaMisAseosQr: instancia.enlazarVistaMisAseosQr,
        habitacion: instancia.habitacion,
        movimientosReserva: instancia.movimientosReserva,
        usuarios: instancia.usuarios,
        empresas: instancia.empresas,
        listas: instancia.listas,
        unidadesNegocio: instancia.unidadesNegocio,
        divisiones: instancia.divisiones,
        departamentos: instancia.departamentos,
        areasEmpresa: instancia.areasEmpresa,
        matrizEmpresas: instancia.matrizEmpresas,
        campamentos: instancia.campamentos,
        pabellones: instancia.pabellones,
        tiposModulo: instancia.tiposModulo,
        standardsHabitacion: instancia.standardsHabitacion,
        modulosFisicos: instancia.modulosFisicos,
        perfilesAdmin: instancia.perfilesAdmin,
        abrirFiltrosModulo: abrirFiltrosModulo
    });

    function enlazarCargador(obtenerNodo) {
        var cargador = crearCargador({
            obtenerNodo: obtenerNodo,
            obtenerModulo: function (id) { return modulos[id]; },
            enviar: base.enviar,
            pedir: base.pedir,
            censo: instancia.censo,
            aseoListado: instancia.aseoListado,
            reserva: instancia.reserva,
            solicitud: instancia.solicitud,
            habitacion: instancia.habitacion,
        usuarios: instancia.usuarios,
        empresas: instancia.empresas,
        listas: instancia.listas,
        unidadesNegocio: instancia.unidadesNegocio,
        divisiones: instancia.divisiones,
        departamentos: instancia.departamentos,
        areasEmpresa: instancia.areasEmpresa,
        matrizEmpresas: instancia.matrizEmpresas,
        campamentos: instancia.campamentos,
        pabellones: instancia.pabellones,
        tiposModulo: instancia.tiposModulo,
        standardsHabitacion: instancia.standardsHabitacion,
        modulosFisicos: instancia.modulosFisicos,
        perfilesAdmin: instancia.perfilesAdmin,
        mostrarEstado: base.mostrarEstado,
            mostrarAviso: base.mostrarAviso,
            bloquearPantalla: base.bloquearPantalla,
            desbloquearPantalla: base.desbloquearPantalla,
            pintar: renderizador.pintar
        });
        base.cargarDeferido.enlazar(function (id) { return cargador.cargar(id); });
        return cargador;
    }

    function enlazarPanelesLaterales() {
        var cerrar = document.getElementById("panel-cerrar");
        var velo = base.panelLateral.velo;
        if (cerrar) cerrar.addEventListener("click", base.cerrarPanel);
        if (velo) velo.addEventListener("click", base.cerrarPanel);
    }

    var cancelarCargaNodo = function () { };

    var enlazarSincronizacion = {
        sincronizarFila: renderizador.sincronizarFila.bind(renderizador),
        quitarFila: renderizador.quitarFila.bind(renderizador)
    };
    if (instancia.habitacion && typeof instancia.habitacion.enlazarSincronizacionListado === "function") {
        instancia.habitacion.enlazarSincronizacionListado(enlazarSincronizacion);
    }
    if (instancia.reserva && typeof instancia.reserva.enlazarSincronizacionListado === "function") {
        instancia.reserva.enlazarSincronizacionListado(enlazarSincronizacion);
    }

    function inicializarTablaModulo(nodo, columnas, ordenInicial) {
        var ajustarOpciones = null;
        if (nodo.dataset.id === "reserva" && instancia.reserva) {
            ajustarOpciones = instancia.reserva.configurarOpcionesTabla;
        } else if ((nodo.dataset.id === "censo" || nodo.dataset.id === "misCensos") && instancia.censo) {
            ajustarOpciones = instancia.censo.configurarOpcionesTabla;
        } else if (nodo.dataset.id === "usuarios" && instancia.usuarios) {
            ajustarOpciones = instancia.usuarios.configurarOpcionesTabla;
        }
        var api = base.tablas.inicializar(nodo, columnas, ordenInicial, ajustarOpciones);
        if (nodo && nodo.dataset && nodo.dataset.id === "reserva"
            && instancia.reserva && typeof instancia.reserva.enlazarTablaDraw === "function"
            && instancia.movimientosReserva) {
            instancia.reserva.enlazarTablaDraw(nodo, api, {
                nodoCeldaDatos: base.tablas.nodoCeldaDatos,
                crearAcciones: instancia.movimientosReserva.crearAcciones
            });
            if (instancia.movimientosReserva.enlazarBotonMovimientoMasivo) {
                instancia.movimientosReserva.enlazarBotonMovimientoMasivo(nodo);
            }
        }
        if (nodo && nodo.dataset
            && (nodo.dataset.id === "censo" || nodo.dataset.id === "misCensos")
            && instancia.censo && typeof instancia.censo.enlazarTablaResponsiveCenso === "function") {
            instancia.censo.enlazarTablaResponsiveCenso(nodo, api);
        }
        return api;
    }

    var tablas = Object.assign({}, base.tablas, {
        inicializar: inicializarTablaModulo
    });

    return Object.assign(instancia, {
        modulos: modulos,
        renderizador: renderizador,
        crearPanel: crearPanel,
        tablas: tablas,
        prepararCatalogo: base.prepararCatalogo,
        cargar: base.cargar,
        enlazarCargador: function (obtenerNodo) {
            var cargador = enlazarCargador(obtenerNodo);
            cancelarCargaNodo = cargador.cancelarCargaNodo;
        },
        cancelarCargaNodo: function (nodo) { cancelarCargaNodo(nodo); },
        mostrarEstado: base.mostrarEstado,
        cerrarPanel: base.cerrarPanel,
        panelLateral: base.panelLateral,
        enlazarPanelesLaterales: enlazarPanelesLaterales
    });
}
