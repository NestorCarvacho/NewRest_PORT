import { encabezadosModulo } from "../../core/encabezados-tabla.js";
import { crearCampamentosAdmin } from "../campamentos-admin.js";
import { crearPabellonesAdmin } from "../pabellones-admin.js";
import { crearTiposModuloAdmin } from "../tipos-modulo-admin.js";
import { crearStandardsHabitacionAdmin } from "../standards-habitacion-admin.js";
import { crearModulosAdmin } from "../modulos-admin.js";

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

export function instalarEstructuraFisica(base) {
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
        actualizarSelector: base.actualizarSelector,
        llenarSelect: base.llenarSelect
    };
    var campamentos = crearCampamentosAdmin(deps);
    var pabellones = crearPabellonesAdmin(deps);
    var tiposModulo = crearTiposModuloAdmin(deps);
    var standardsHabitacion = crearStandardsHabitacionAdmin(deps);
    var modulos = crearModulosAdmin(deps);

    var definiciones = {
        campamentos: pantalla(
            "Campamentos",
            encabezadosModulo("campamentos"),
            campamentos,
            "campamentos",
            { boton: "Nuevo campamento" }
        ),
        pabellones: pantalla(
            "Pabellones",
            encabezadosModulo("pabellones"),
            pabellones,
            "pabellones",
            { boton: "Nuevo pabellón" }
        ),
        tiposmodulo: pantalla(
            "Tipos de módulo",
            encabezadosModulo("tiposmodulo"),
            tiposModulo,
            "tiposmodulo",
            { boton: "Nuevo tipo de módulo" }
        ),
        standardshabitacion: pantalla(
            "Estándares de habitación",
            encabezadosModulo("standardshabitacion"),
            standardsHabitacion,
            "standardshabitacion",
            { boton: "Nuevo estándar" }
        ),
        modulos: pantalla(
            "Módulos",
            encabezadosModulo("modulos"),
            modulos,
            "modulos",
            { boton: "Nuevo módulo" }
        )
    };

    return {
        definiciones: definiciones,
        campamentos: campamentos,
        pabellones: pabellones,
        tiposModulo: tiposModulo,
        standardsHabitacion: standardsHabitacion,
        modulosFisicos: modulos
    };
}