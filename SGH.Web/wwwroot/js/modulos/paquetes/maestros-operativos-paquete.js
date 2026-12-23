import { configuraciones, inicializarMaestroOperativo } from "../maestros-operativos.js";

export function instalarMaestrosOperativos() {
    var definiciones = {};
    Object.keys(configuraciones).forEach(function (id) {
        definiciones[id] = {
            titulo: configuraciones[id].nombre,
            columnas: [],
            filtros: function () { return []; },
            filtroInicial: function () { return {}; },
            modo: "maestrosOperativos"
        };
    });

    return {
        maestrosOperativos: {
            inicializar: inicializarMaestroOperativo,
            destruir: function (nodo) {
                if (nodo && nodo._destruirMaestroOperativo) nodo._destruirMaestroOperativo();
            }
        },
        definiciones: definiciones
    };
}
