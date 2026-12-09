import { instalarReserva } from "../modulos/paquetes/reserva-paquete.js";
import { instalarCenso } from "../modulos/paquetes/censo-paquete.js";
import { instalarSolicitud } from "../modulos/paquetes/solicitud-paquete.js";
import { instalarSolicitudEmpresa } from "../modulos/paquetes/solicitud-empresa-paquete.js";
import { instalarHabitacion } from "../modulos/paquetes/habitacion-paquete.js";
import { instalarUsuarios } from "../modulos/paquetes/usuarios-paquete.js";
import { instalarMaestros } from "../modulos/paquetes/maestros-paquete.js";
import { instalarEstructuraFisica } from "../modulos/paquetes/estructura-fisica-paquete.js";
import { instalarSeguridad } from "../modulos/paquetes/seguridad-paquete.js";
import { instalarMaestrosOperativos } from "../modulos/paquetes/maestros-operativos-paquete.js";

/**
 * Pantallas del escritorio (solapas en Index).
 * Al agregar módulo: registrar en PANTALLA_A_PAQUETE e INSTALADORES.
 */
export var PANTALLAS_ESCRITORIO = [
    "reserva", "censo", "misCensos", "solicitud", "solicitudEmpresa", "habitaciones", "banos", "tiposcama", "usuarios",
    "empresas", "listasmaestras", "unidadesnegocio", "divisiones", "departamentos", "areasempresa", "matrizempresas",
    "campamentos", "pabellones", "tiposmodulo", "standardshabitacion", "modulos", "perfilesadmin",
    "turnos", "precios", "plantillasubicacion", "activos"
];

export var PANTALLA_A_PAQUETE = {
    reserva: "reserva",
    censo: "censo",
    misCensos: "censo",
    solicitud: "solicitud",
    solicitudEmpresa: "solicitudEmpresa",
    habitaciones: "habitacion",
    banos: "habitacion",
    tiposcama: "habitacion",
    usuarios: "usuarios",
    empresas: "maestros",
    listasmaestras: "maestros",
    unidadesnegocio: "maestros",
    divisiones: "maestros",
    departamentos: "maestros",
    areasempresa: "maestros",
    matrizempresas: "maestros",
    campamentos: "estructurafisica",
    pabellones: "estructurafisica",
    tiposmodulo: "estructurafisica",
    standardshabitacion: "estructurafisica",
    modulos: "estructurafisica",
    perfilesadmin: "seguridad",
    turnos: "maestrosoperativos",
    precios: "maestrosoperativos",
    plantillasubicacion: "maestrosoperativos",
    activos: "maestrosoperativos"
};

/** Nombre de paquete → función instalar(base) que devuelve APIs y definiciones. */
export var INSTALADORES = {
    reserva: instalarReserva,
    censo: instalarCenso,
    solicitud: instalarSolicitud,
    solicitudEmpresa: instalarSolicitudEmpresa,
    habitacion: instalarHabitacion,
    usuarios: instalarUsuarios,
    maestros: instalarMaestros,
    estructurafisica: instalarEstructuraFisica,
    seguridad: instalarSeguridad,
    maestrosoperativos: instalarMaestrosOperativos
};

export var PROPIEDADES_PAQUETE = [
    "reserva", "movimientosReserva", "censo", "censoQrFlujo", "abrirFlujoCensoQr", "abrirFlujoCensoQrDesdeNodo",
    "enlazarVistaMisCensosQr", "solicitud", "solicitudEmpresa", "habitacion", "movimientosHabitacion", "usuarios", "empresas", "listas",
    "unidadesNegocio", "divisiones", "departamentos", "areasEmpresa", "matrizEmpresas", "campamentos", "pabellones",
    "tiposModulo", "standardsHabitacion", "modulosFisicos", "perfilesAdmin", "maestrosOperativos"
];

export function paquetesParaPantallas(idsPantalla) {
    var paquetes = new Set();
    idsPantalla.forEach(function (id) {
        var paquete = PANTALLA_A_PAQUETE[id];
        if (paquete) paquetes.add(paquete);
    });
    return Array.from(paquetes);
}