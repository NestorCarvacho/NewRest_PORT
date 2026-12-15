export function crearFechas() {
    function fechaActual() {
        var hoy = new Date();
        return hoy.getFullYear() + "-" + String(hoy.getMonth() + 1).padStart(2, "0") + "-" + String(hoy.getDate()).padStart(2, "0");
    }

    function dosDigitos(numero) {
        return String(numero).padStart(2, "0");
    }

    function momentoLocal(conHora) {
        var ahora = new Date();
        var fecha = ahora.getFullYear() + "-" + dosDigitos(ahora.getMonth() + 1) + "-" + dosDigitos(ahora.getDate());
        if (!conHora) return fecha;
        return fecha + "T" + dosDigitos(ahora.getHours()) + ":" + dosDigitos(ahora.getMinutes());
    }

    /** Convierte dd/MM/yyyy o dd/MM/yyyy HH:mm (p. ej. listado) a yyyy-MM-dd para input[type=date]. */
    function fechaListadoAInput(valor) {
        if (!valor || typeof valor !== "string") return "";
        var texto = valor.trim();
        if (texto.indexOf("<") >= 0) return "";
        var partes = /^(\d{2})\/(\d{2})\/(\d{4})/.exec(texto);
        if (!partes) return "";
        return partes[3] + "-" + partes[2] + "-" + partes[1];
    }

    /**
     * Tope de check-in/out según fecha de salida de la estadía: el día de salida cuenta
     * completo hasta 23:59, aunque el listado traiga hora 00:00.
     */
    function fechaListadoTopeFinEstadia(valor) {
        var dateOnly = fechaListadoAInput(valor);
        return dateOnly ? dateOnly + "T23:59" : "";
    }

    /** Convierte dd/MM/yyyy o dd/MM/yyyy HH:mm a valor de input datetime-local. */
    function fechaListadoADatetimeLocal(valor) {
        if (valor == null || valor === "") return "";
        var texto = String(valor).trim();
        if (texto.indexOf("<") >= 0) return "";
        var partes = /^(\d{2})\/(\d{2})\/(\d{4})(?:\s+(\d{2}):(\d{2}))?/.exec(texto);
        if (!partes) {
            var soloFecha = fechaListadoAInput(texto);
            return soloFecha ? soloFecha + "T00:00" : "";
        }
        var iso = partes[3] + "-" + partes[2] + "-" + partes[1];
        if (partes[4] != null) return iso + "T" + partes[4] + ":" + (partes[5] || "00");
        return iso + "T23:59";
    }

    function rangoHoy() {
        var h = fechaActual();
        return { desde: h, hasta: h, reservaDesde: h, reservaHasta: h };
    }

    function rangoDesdeDias(dias) {
        if (dias === 0 || dias === "0" || dias === "hoy") {
            return rangoHoy();
        }
        var hoy = new Date();
        var hasta = fechaActual();
        var inicio = new Date(hoy);
        var diasAtras = parseInt(String(dias), 10);
        if (!diasAtras || diasAtras < 0) diasAtras = 30;
        inicio.setDate(inicio.getDate() - diasAtras);
        var desde = inicio.getFullYear() + "-" + String(inicio.getMonth() + 1).padStart(2, "0") + "-" + String(inicio.getDate()).padStart(2, "0");
        return { desde: desde, hasta: hasta, reservaDesde: desde, reservaHasta: hasta };
    }

    function rangoReservaInicial() {
        return rangoDesdeDias(30);
    }

    var periodoDefault = "30";

    var presetsPeriodo = [
        { value: "30", text: "Último mes" },
        { value: "90", text: "Últimos 3 meses" },
        { value: "180", text: "Últimos 6 meses" },
        { value: "365", text: "Último año" }
    ];

    function ultimoDiaDelMes(anioMes) {
        if (!anioMes || anioMes.length < 7) return anioMes;
        var partes = anioMes.split("-");
        var anio = parseInt(partes[0], 10);
        var mes = parseInt(partes[1], 10);
        if (!anio || !mes) return anioMes;
        var ultimo = new Date(anio, mes, 0);
        return anio + "-" + dosDigitos(mes) + "-" + dosDigitos(ultimo.getDate());
    }

    function primerDiaDelMes(anioMes) {
        if (!anioMes || anioMes.length < 7) return anioMes;
        var partes = anioMes.split("-");
        return partes[0] + "-" + partes[1] + "-01";
    }

    function esPeriodoPorRango(datos) {
        if (!datos) return true;
        if (datos.periodoPorRango === false) return false;
        if (datos.periodoPorRango === "false" || datos.periodoPorRango === "0") return false;
        return true;
    }

    /** Con rango ON usa preset; OFF usa desde/hasta (yyyy-MM-dd) del calendario. */
    function normalizarFiltroPeriodo(datos) {
        if (!datos) return datos;
        if (!esPeriodoPorRango(datos)) {
            var desde = (datos.desde || datos.reservaDesde || "").slice(0, 10);
            var hasta = (datos.hasta || datos.reservaHasta || "").slice(0, 10);
            return Object.assign({}, datos, {
                periodo: "manual",
                desde: desde,
                hasta: hasta,
                reservaDesde: desde,
                reservaHasta: hasta
            });
        }
        var periodo = datos.periodo || periodoDefault;
        return aplicarPresetPeriodo(datos, periodo);
    }

    function fechasEntre(desde, hasta) {
        if (!desde || !hasta) return [];
        var lista = [];
        var actual = new Date(desde.slice(0, 10) + "T12:00:00");
        var fin = new Date(hasta.slice(0, 10) + "T12:00:00");
        if (isNaN(actual.getTime()) || isNaN(fin.getTime()) || actual > fin) return [];
        while (actual <= fin) {
            lista.push(actual.getFullYear() + "-" + dosDigitos(actual.getMonth() + 1) + "-" + dosDigitos(actual.getDate()));
            actual.setDate(actual.getDate() + 1);
        }
        return lista;
    }

    function aplicarPresetPeriodo(datos, dias) {
        if (!datos || dias === "custom") return datos;
        if (dias === "0" || dias === "hoy") {
            var soloHoy = rangoHoy();
            return Object.assign({}, datos, {
                periodo: "0",
                desde: soloHoy.desde,
                hasta: soloHoy.hasta,
                reservaDesde: soloHoy.reservaDesde,
                reservaHasta: soloHoy.reservaHasta
            });
        }
        var n = parseInt(dias, 10);
        if (!n) return datos;
        var rango = rangoDesdeDias(n);
        return Object.assign({}, datos, {
            periodo: String(dias),
            desde: rango.desde,
            hasta: rango.hasta,
            reservaDesde: rango.reservaDesde,
            reservaHasta: rango.reservaHasta
        });
    }

    return {
        fechaActual: fechaActual,
        momentoLocal: momentoLocal,
        rangoHoy: rangoHoy,
        rangoReservaInicial: rangoReservaInicial,
        rangoDesdeDias: rangoDesdeDias,
        periodoDefault: periodoDefault,
        presetsPeriodo: presetsPeriodo,
        fechasEntre: fechasEntre,
        aplicarPresetPeriodo: aplicarPresetPeriodo,
        normalizarFiltroPeriodo: normalizarFiltroPeriodo,
        fechaListadoAInput: fechaListadoAInput,
        fechaListadoADatetimeLocal: fechaListadoADatetimeLocal,
        fechaListadoTopeFinEstadia: fechaListadoTopeFinEstadia
    };
}
