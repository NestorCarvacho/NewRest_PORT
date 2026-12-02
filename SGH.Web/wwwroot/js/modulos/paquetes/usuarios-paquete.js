import { crearUsuariosAdmin } from "../usuarios-admin.js";
import { definirPantallasUsuarios } from "../definicion-pantallas.js";

export function instalarUsuarios(base) {
    var usuarios = crearUsuariosAdmin({
        enviar: base.enviar,
        mostrarAviso: base.mostrarAviso,
        abrirPanel: base.abrirPanel,
        formulario: base.formulario,
        campo: base.campo,
        seccion: base.seccion,
        aOpcion: base.aOpcion,
        inicializarSelectores: base.inicializarSelectores,
        cargar: base.cargar
    });
    return {
        usuarios: usuarios,
        definiciones: definirPantallasUsuarios(usuarios)
    };
}