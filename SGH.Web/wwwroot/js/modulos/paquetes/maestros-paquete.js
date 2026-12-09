import { encabezadosModulo } from "../../core/encabezados-tabla.js";
import { crearEmpresasAdmin } from "../empresas-admin.js";
import { crearListasAdmin } from "../listas-admin.js";
import { crearUnidadesNegocioAdmin } from "../unidades-negocio-admin.js";
import { crearDivisionesAdmin } from "../divisiones-admin.js";
import { crearDepartamentosAdmin } from "../departamentos-admin.js";
import { crearAreasEmpresaAdmin } from "../areas-empresa-admin.js";
import { crearMatrizEmpresasAdmin } from "../matriz-empresas-admin.js";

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
        actualizarSelector: base.actualizarSelector,
        llenarSelect: base.llenarSelect
    };
    var empresas = crearEmpresasAdmin(deps);
    var listas = crearListasAdmin(deps);
    var unidadesNegocio = crearUnidadesNegocioAdmin(deps);
    var divisiones = crearDivisionesAdmin(deps);
    var departamentos = crearDepartamentosAdmin(deps);
    var areasEmpresa = crearAreasEmpresaAdmin(deps);
    var matrizEmpresas = crearMatrizEmpresasAdmin(deps);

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
        ),
        unidadesnegocio: pantalla(
            "Unidades de negocio",
            encabezadosModulo("unidadesnegocio"),
            unidadesNegocio,
            "unidadesnegocio",
            { boton: "Nueva unidad" }
        ),
        divisiones: pantalla(
            "Divisiones",
            encabezadosModulo("divisiones"),
            divisiones,
            "divisiones",
            { boton: "Nueva división" }
        ),
        departamentos: pantalla(
            "Departamentos",
            encabezadosModulo("departamentos"),
            departamentos,
            "departamentos",
            { boton: "Nuevo departamento" }
        ),
        areasempresa: pantalla(
            "Áreas de empresa",
            encabezadosModulo("areasempresa"),
            areasEmpresa,
            "areasempresa",
            { boton: "Nueva área" }
        ),
        matrizempresas: pantalla(
            "Matriz de empresas",
            encabezadosModulo("matrizEmpresas"),
            matrizEmpresas,
            "matrizempresas",
            { boton: "Nueva relación" }
        )
    };
    definiciones.empresas.ordenInicial = [[1, "asc"]];
    definiciones.listasmaestras.ordenInicial = [[1, "asc"]];
    definiciones.unidadesnegocio.ordenInicial = [[1, "asc"]];
    definiciones.divisiones.ordenInicial = [[1, "asc"]];
    definiciones.departamentos.ordenInicial = [[1, "asc"]];
    definiciones.areasempresa.ordenInicial = [[1, "asc"]];
    definiciones.matrizempresas.ordenInicial = [[1, "asc"]];

    return {
        empresas: empresas,
        listas: listas,
        unidadesNegocio: unidadesNegocio,
        divisiones: divisiones,
        departamentos: departamentos,
        areasEmpresa: areasEmpresa,
        matrizEmpresas: matrizEmpresas,
        definiciones: definiciones
    };
}