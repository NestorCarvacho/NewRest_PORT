import { encabezadosModulo } from "../../core/encabezados-tabla.js";
import { crearPerfilesAdmin } from "../perfiles-admin.js";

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

export function instalarSeguridad(base) {
    var deps = {
        enviar: base.enviar,
        mostrarAviso: base.mostrarAviso,
        abrirPanel: base.abrirPanel,
        formulario: base.formulario,
        campo: base.campo,
        seccion: base.seccion,
        inicializarSelectores: base.inicializarSelectores,
        cargar: base.cargar
    };
    var perfilesAdmin = crearPerfilesAdmin(deps);

    var definiciones = {
        perfilesadmin: pantalla(
            "Perfiles",
            encabezadosModulo("perfilesadmin"),
            perfilesAdmin,
            "perfilesadmin",
            { boton: "Nuevo perfil" }
        )
    };

    return {
        definiciones: definiciones,
        perfilesAdmin: perfilesAdmin
    };
}