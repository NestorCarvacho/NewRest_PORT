import { configuracionesInventario, inicializarModuloInventario, destruirModuloInventario } from "../inventario.js";

export function instalarInventario() {
    var definiciones = {};
    Object.keys(configuracionesInventario).forEach(function (id) {
        definiciones[id] = {
            titulo: configuracionesInventario[id].titulo,
            columnas: [],
            filtros: function () { return []; },
            filtroInicial: function () { return {}; },
            modo: "inventario"
        };
    });

    return {
        inventario: {
            inicializar: inicializarModuloInventario,
            destruir: destruirModuloInventario
        },
        definiciones: definiciones
    };
}