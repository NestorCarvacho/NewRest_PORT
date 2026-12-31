/** Listado de tabla «Mis aseos» (mínimo; datos vía misaseos). */
export function crearAseoListado(dependencias) {
    function normalizarFilas(resp) {
        if (!resp) return [];
        if (Array.isArray(resp)) return resp;
        if (Array.isArray(resp.filas)) return resp.filas;
        if (resp.registros && Array.isArray(resp.registros.filas)) return resp.registros.filas;
        return [];
    }

    function fechaUnicaAseo(filtro) {
        if (!filtro) return "";
        if (filtro.periodoPorRango === false && filtro.desde) return String(filtro.desde).slice(0, 10);
        if (filtro.desde && filtro.hasta && filtro.desde === filtro.hasta) return String(filtro.desde).slice(0, 10);
        return "";
    }

    function filtrosMisAseos() {
        return dependencias.camposPeriodoFiltro(dependencias.campo, { etiquetaPeriodo: "Período (fecha aseo)" });
    }

    function filtroInicial() {
        return dependencias.filtroInicialPeriodo({ periodoDefault: "0" });
    }

    function buscarMiosRango(filtro, enviar) {
        var fecha = fechaUnicaAseo(filtro) || dependencias.fechaActual();
        return enviar("/Aseo/Mid/MidAseo.cs", { opcion: "misaseos", fecha: fecha }).then(function (resp) {
            return { filas: normalizarFilas(resp) };
        });
    }

    function filaMisAseos(fila) {
        return {
            habitacion: fila.habitacion,
            modulo: fila.modulo,
            piso: fila.piso,
            grupoServicio: fila.grupoServicio,
            fecha: fila.fecha,
            hora: fila.hora,
            _fila: fila
        };
    }

    function columnas(modo) {
        if (modo !== "misAseos") return [];
        return ["habitacion", "modulo", "piso", "grupoServicio", "fecha", "hora"].map(function (clave) {
            return { data: clave };
        });
    }

    return {
        filtrosMisAseos: filtrosMisAseos,
        filtroInicial: filtroInicial,
        buscarMiosRango: buscarMiosRango,
        filaMisAseos: filaMisAseos,
        columnas: columnas,
        fechaUnicaAseo: fechaUnicaAseo
    };
}