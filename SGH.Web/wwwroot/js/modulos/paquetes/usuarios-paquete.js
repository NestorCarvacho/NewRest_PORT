import { crearUsuariosAdmin } from "../usuarios-admin.js";
import { definirPantallasUsuarios } from "../definicion-pantallas.js";

export function instalarUsuarios(base) {
    var usuarios = crearUsuariosAdmin({
        enviar: base.enviar,
        mostrarAviso: base.mostrarAviso
    });
    return {
        usuarios: usuarios,
        definiciones: definirPantallasUsuarios(usuarios)
    };
}