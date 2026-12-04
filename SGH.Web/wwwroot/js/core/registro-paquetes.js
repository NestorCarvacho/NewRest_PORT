import { instalarReserva } from "../modulos/paquetes/reserva-paquete.js";
import { instalarCenso } from "../modulos/paquetes/censo-paquete.js";
import { instalarSolicitud } from "../modulos/paquetes/solicitud-paquete.js";
import { instalarHabitacion } from "../modulos/paquetes/habitacion-paquete.js";
import { instalarUsuarios } from "../modulos/paquetes/usuarios-paquete.js";
import { instalarMaestros } from "../modulos/paquetes/maestros-paquete.js";
import { instalarEstructuraFisica } from "../modulos/paquetes/estructura-fisica-paquete.js";
import { instalarSeguridad } from "../modulos/paquetes/seguridad-paquete.js";

/**
 * Pantallas del escritorio (solapas en Index).
 * Al agregar módulo: registrar en PANTALLA_A_PAQUETE e INSTALADORES.
 */
export var PANTALLAS_ESCRITORIO = [
    "reserva", "censo", "misCensos", "solicitud", "habitaciones", "banos", "tiposcama", "usuarios",
    "empresas", "listasmaestras", "unidadesnegocio", "divisiones", "departamentos", "areasempresa",
    "campamentos", "pabellones", "tiposmodulo", "standardshabitacion", "modulos", "perfilesadmin"
];

export var PANTALLA_A_PAQUETE = {
    reserva: "reserva",
    censo: "censo",
    misCensos: "censo",
    solicitud: "solicitud",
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
    campamentos: "estructurafisica",
    pabellones: "estructurafisica",
    tiposmodulo: "estructurafisica",
    standardshabitacion: "estructurafisica",
    modulos: "estructurafisica",
    perfilesadmin: "seguridad"
};

/** Nombre de paquete → función instalar(base) que devuelve APIs y definiciones. */
export var INSTALADORES = {
    reserva: instalarReserva,
    censo: instalarCenso,
    solicitud: instalarSolicitud,
    habitacion: instalarHabitacion,
    usuarios: instalarUsuarios,
    maestros: instalarMaestros,
    estructurafisica: instalarEstructuraFisica,
    seguridad: instalarSeguridad
};

export var PROPIEDADES_PAQUETE = [
    "reserva", "movimientosReserva", "censo", "censoQrFlujo", "abrirFlujoCensoQr", "abrirFlujoCensoQrDesdeNodo",
    "enlazarVistaMisCensosQr", "solicitud", "habitacion", "movimientosHabitacion", "usuarios", "empresas", "listas",
    "unidadesNegocio", "divisiones", "departamentos", "areasEmpresa", "campamentos", "pabellones",
    "tiposModulo", "standardsHabitacion", "modulosFisicos", "perfilesAdmin"
];

export function paquetesParaPantallas(idsPantalla) {
    var paquetes = new Set();
    idsPantalla.forEach(function (id) {
        var paquete = PANTALLA_A_PAQUETE[id];
        if (paquete) paquetes.add(paquete);
    });
    return Array.from(paquetes);
}