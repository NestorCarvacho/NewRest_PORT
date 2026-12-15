import { inicializarCodigosQr } from "../codigos-qr.js";

export function instalarCodigosQr() {
    return {
        codigosQr: {
            inicializar: inicializarCodigosQr
        },
        definiciones: {
            codigosQr: {
                titulo: "Códigos QR",
                columnas: [],
                filtros: function () { return []; },
                filtroInicial: function () { return {}; },
                modo: "codigosQr"
            }
        }
    };
}