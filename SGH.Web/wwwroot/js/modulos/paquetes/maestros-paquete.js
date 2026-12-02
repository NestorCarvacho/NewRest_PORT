import { encabezadosModulo } from "../../core/encabezados-tabla.js";
import { crearEmpresasAdmin } from "../empresas-admin.js";
import { crearListasAdmin } from "../listas-admin.js";

function pantalla(titulo, columnas, admin, modo, accionNuevo) {
    return {
        titulo: titulo,
        columnas: columnas,
        filtros: function () { return admin.filtros(); },
        filtroInicial: admin.filtroInicial,
        modo: modo,
        accion: accionNuevo
    };
}

export function instalarMaestros(base) {
    var deps = {
        enviar: base.enviar,
        mostrarAviso: base.mostrarAviso,
        abrirPanel: base.abrirPanel,
        formulario: base.formulario,
        campo: base.campo,
        seccion: base.seccion,
        aOpcion: base.aOpcion,
        inicializarSelectores: base.inicializarSelectores,
        cargar: base.cargar,
        actualizarSelector: base.actualizarSelector
    };
    var empresas = crearEmpresasAdmin(deps);
    var listas = crearListasAdmin(deps);

    var definiciones = {
        empresas: pantalla(
            "Empresas",
            encabezadosModulo("empresas"),
            empresas,
            "empresas",
            { boton: "Nueva empresa" }
        ),
        listasmaestras: pantalla(
            "Listas maestras",
            encabezadosModulo("listasmaestras"),
            listas,
            "listasmaestras",
            { boton: "Nuevo ítem" }
        )
    };
    definiciones.empresas.ordenInicial = [[1, "asc"]];
    definiciones.listasmaestras.ordenInicial = [[1, "asc"]];

    return {
        empresas: empresas,
        listas: listas,
        definiciones: definiciones
    };
}