export function crearCatalogos(enviar) {
    var ttlMs = 300000;
    var reserva = null;
    var reservaObtenidaEn = 0;
    var reservaPendiente = null;
    var censo = null;
    var censoObtenidaEn = 0;
    var censoPendiente = null;
    var solicitud = null;
    var solicitudObtenidaEn = 0;
    var solicitudEmpresa = null;
    var solicitudEmpresaObtenidaEn = 0;
    var habitacion = null;
    var habitacionObtenidaEn = 0;
    var usuariosFiltro = null;
    var usuariosFiltroEn = 0;

    function vigente(marca) {
        return marca > 0 && (Date.now() - marca) < ttlMs;
    }

    function cargarReserva() {
        if (reserva && vigente(reservaObtenidaEn)) return Promise.resolve(reserva);
        if (reservaPendiente) return reservaPendiente;
        reservaPendiente = enviar("/Reserva/Mid/MidReservas.cs", { opcion: "catalogo" }).then(function (datos) {
            reserva = datos;
            reservaObtenidaEn = Date.now();
            return datos;
        }).catch(function (error) {
            reservaPendiente = null;
            throw error;
        });
        return reservaPendiente;
    }

    function cargarCenso() {
        if (censo && vigente(censoObtenidaEn)) return Promise.resolve(censo);
        if (censoPendiente) return censoPendiente;
        censoPendiente = enviar("/Censo/Mid/MidCenso.cs", { opcion: "catalogo" }).then(function (datos) {
            censo = datos;
            censoObtenidaEn = Date.now();
            return datos;
        }).catch(function (error) {
            censoPendiente = null;
            throw error;
        });
        return censoPendiente;
    }

    function cargarHabitacion() {
        if (habitacion && vigente(habitacionObtenidaEn)) return Promise.resolve(habitacion);
        return enviar("/Habitacion/Mid/MidHabitaciones.cs", { opcion: "catalogo" }).then(function (datos) {
            habitacion = datos;
            habitacionObtenidaEn = Date.now();
            return datos;
        });
    }

    function cargarCatalogosUsuarios() {
        return enviar("/Cuenta/Mid/MidUsuarios.cs", { opcion: "catalogoperfiles" }).then(function (perfiles) {
            usuariosFiltro = { catalogoperfiles: perfiles, catalogousuarios: [] };
            usuariosFiltroEn = Date.now();
            return usuariosFiltro;
        });
    }

    function preparar(modo) {
        if (modo === "solicitud") {
            if (solicitud && vigente(solicitudObtenidaEn)) return Promise.resolve(solicitud);
            return enviar("/Solicitud/Mid/MidSolicitudes.cs", { opcion: "catalogo" }).then(function (datos) {
                solicitud = datos;
                solicitudObtenidaEn = Date.now();
                return datos;
            });
        }
        if (modo === "solicitudEmpresa") {
            if (solicitudEmpresa && vigente(solicitudEmpresaObtenidaEn)) return Promise.resolve(solicitudEmpresa);
            return enviar("/SolicitudEmpresa/Mid/MidSolicitudEmpresa.cs", { opcion: "catalogo" }).then(function (datos) {
                solicitudEmpresa = datos;
                solicitudEmpresaObtenidaEn = Date.now();
                return datos;
            });
        }
        if (modo === "habitaciones" || modo === "banos" || modo === "tiposcama") return cargarHabitacion();
        if (modo === "misCensos") return Promise.resolve(null);
        if (modo === "censo") return cargarCenso();
        if (modo === "usuarios") return cargarCatalogosUsuarios();
        if (modo === "empresas") return Promise.resolve(null);
        if (modo === "unidadesnegocio" || modo === "divisiones" || modo === "departamentos" || modo === "areasempresa" || modo === "matrizempresas" || modo === "campamentos" || modo === "pabellones") {
            return Promise.resolve(null);
        }
        if (modo === "listasmaestras") {
            return enviar("/Configuracion/Mid/MidListas.cs", { opcion: "listarCatalogos" }).then(function (filas) {
                return { listascatalogo: filas || [] };
            });
        }
        return cargarReserva();
    }

    return {
        preparar: preparar,
        obtenerUsuarios: function () { return usuariosFiltro; },
        recargarCatalogoUsuarios: function (texto) { return cargarCatalogosUsuarios(texto); },
        obtenerReserva: function () { return reserva; },
        obtenerSolicitud: function () { return solicitud; },
        obtenerSolicitudEmpresa: function () { return solicitudEmpresa; },
        obtenerCenso: function () { return censo; },
        obtenerHabitacion: function () { return habitacion; },
        invalidarHabitacion: function () { habitacion = null; habitacionObtenidaEn = 0; },
        invalidarReserva: function () { reserva = null; reservaObtenidaEn = 0; reservaPendiente = null; },
        invalidarCenso: function () { censo = null; censoObtenidaEn = 0; censoPendiente = null; },
        invalidarSolicitud: function () { solicitud = null; solicitudObtenidaEn = 0; },
        invalidarSolicitudEmpresa: function () { solicitudEmpresa = null; solicitudEmpresaObtenidaEn = 0; }
    };
}