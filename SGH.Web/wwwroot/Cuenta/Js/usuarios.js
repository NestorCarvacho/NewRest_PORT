import { crearApi } from "/js/core/api.js";
import { cargarCatalogo, inicializarSelect2, poblarSelect } from "/Seguridad/Js/catalogos-seguridad.js";

var api = crearApi();
var rutaMid = document.querySelector("[data-mid]")?.dataset.mid || "/Cuenta/Mid/MidUsuarios.cs";
var paginaActual = 1;
var tamanoPagina = 25;
var mapaPerfiles = {};

function mostrarAviso(mensaje, esError) {
    var contenedor = document.querySelector(".avisos-modulo");
    if (!contenedor) return;
    contenedor.textContent = mensaje || "";
    contenedor.classList.toggle("avisos-modulo--error", !!esError);
    contenedor.hidden = !mensaje;
}

function nombrePerfil(id) {
    return mapaPerfiles[id] || String(id);
}

function pintarTabla(filas) {
    var cuerpo = document.querySelector("#tabla-usuarios tbody");
    if (!cuerpo) return;
    cuerpo.replaceChildren();
    (filas || []).forEach(function (fila) {
        var tr = document.createElement("tr");
        tr.innerHTML =
            "<td>" + escapeHtml(fila.rut) + "</td>" +
            "<td>" + escapeHtml(fila.nombre) + "</td>" +
            "<td>" + escapeHtml(fila.apellidos) + "</td>" +
            "<td>" + escapeHtml(nombrePerfil(fila.perfilId)) + "</td>" +
            "<td>" + (fila.isActive ? "Sí" : "No") + "</td>" +
            '<td><button type="button" class="boton boton-secundario btn-editar" data-id="' + fila.id + '">Editar</button></td>';
        cuerpo.appendChild(tr);
    });
    cuerpo.querySelectorAll(".btn-editar").forEach(function (btn) {
        btn.addEventListener("click", function () { abrirEdicion(parseInt(btn.dataset.id, 10)); });
    });
}

function escapeHtml(texto) {
    var div = document.createElement("div");
    div.textContent = texto == null ? "" : String(texto);
    return div.innerHTML;
}

function pintarPaginacion(total, pagina, tamano) {
    var info = document.querySelector("#usuarios-paginacion-info");
    var nav = document.querySelector("#usuarios-paginacion");
    if (info) {
        var desde = total === 0 ? 0 : (pagina - 1) * tamano + 1;
        var hasta = Math.min(pagina * tamano, total);
        info.textContent = "Mostrando " + desde + "–" + hasta + " de " + total;
    }
    if (!nav) return;
    nav.replaceChildren();
    var ultima = Math.max(1, Math.ceil(total / tamano));
    if (pagina > 1) nav.appendChild(crearBotonPagina("Anterior", pagina - 1));
    nav.appendChild(document.createTextNode(" Página " + pagina + " / " + ultima + " "));
    if (pagina < ultima) nav.appendChild(crearBotonPagina("Siguiente", pagina + 1));
}

function crearBotonPagina(etiqueta, pagina) {
    var btn = document.createElement("button");
    btn.type = "button";
    btn.className = "boton";
    btn.textContent = etiqueta;
    btn.addEventListener("click", function () {
        paginaActual = pagina;
        cargarListado();
    });
    return btn;
}

function leerFiltros() {
    var form = document.querySelector("#filtros-usuarios");
    var datos = new FormData(form);
    return {
        texto: datos.get("texto") || "",
        rut: datos.get("rut") || "",
        incluirInactivos: !!form.querySelector("[name=incluirInactivos]").checked
    };
}

function cargarListado() {
    var filtros = leerFiltros();
    return api.enviar(rutaMid, {
        opcion: "listar",
        texto: filtros.texto,
        rut: filtros.rut,
        incluirInactivos: filtros.incluirInactivos,
        pagina: paginaActual,
        tamanoPagina: tamanoPagina
    }).then(function (data) {
        pintarTabla(data.filas);
        pintarPaginacion(data.totalRegistros || 0, data.pagina || 1, data.tamanoPagina || tamanoPagina);
    }).catch(function (err) {
        mostrarAviso(err.message, true);
    });
}

var modal = document.getElementById("modal-usuario");
var form = document.getElementById("form-usuario");
var selectPerfil = document.getElementById("usuario-perfil-id");

function cargarPerfiles() {
    return cargarCatalogo(rutaMid, "catalogoperfiles").then(function (filas) {
        mapaPerfiles = {};
        (filas || []).forEach(function (f) { mapaPerfiles[f.id] = f.etiqueta; });
        poblarSelect(selectPerfil, filas);
        inicializarSelect2(selectPerfil, { placeholder: "Elegir perfil…" });
    });
}

function abrirNuevo() {
    document.getElementById("modal-usuario-titulo").textContent = "Nuevo usuario";
    document.getElementById("usuario-opcion").value = "crear";
    document.getElementById("usuario-id").value = "";
    form.reset();
    document.getElementById("usuario-clave-wrap").hidden = false;
    document.getElementById("usuario-contrasena").required = true;
    cargarPerfiles().then(function () { modal.showModal(); }).catch(function (e) { mostrarAviso(e.message, true); });
}

function abrirEdicion(id) {
    Promise.all([
        cargarPerfiles(),
        api.enviar(rutaMid, { opcion: "obtener", id: id })
    ]).then(function (resultados) {
        var u = resultados[1];
        document.getElementById("modal-usuario-titulo").textContent = "Editar usuario";
        document.getElementById("usuario-opcion").value = "editar";
        document.getElementById("usuario-id").value = u.id;
        document.getElementById("usuario-rut").value = u.rut;
        document.getElementById("usuario-nombre").value = u.nombre;
        document.getElementById("usuario-apellidos").value = u.apellidos;
        selectPerfil.value = String(u.perfilId);
        window.jQuery(selectPerfil).trigger("change");
        document.getElementById("usuario-inactivo").checked = !u.isActive;
        document.getElementById("usuario-contrasena").required = false;
        document.getElementById("usuario-contrasena").value = "";
        modal.showModal();
    }).catch(function (err) { mostrarAviso(err.message, true); });
}

form.addEventListener("submit", function (evento) {
    evento.preventDefault();
    var opcion = document.getElementById("usuario-opcion").value;
    var payload = {
        opcion: opcion,
        id: parseInt(document.getElementById("usuario-id").value, 10) || undefined,
        rut: document.getElementById("usuario-rut").value,
        nombre: document.getElementById("usuario-nombre").value,
        apellidos: document.getElementById("usuario-apellidos").value,
        perfilId: parseInt(selectPerfil.value, 10),
        inactivo: document.getElementById("usuario-inactivo").checked,
        contrasena: document.getElementById("usuario-contrasena").value
    };
    api.enviar(rutaMid, payload).then(function (res) {
        modal.close();
        mostrarAviso(res.mensaje || "Guardado.", false);
        cargarListado();
    }).catch(function (err) { mostrarAviso(err.message, true); });
});

document.getElementById("btn-usuario-nuevo")?.addEventListener("click", abrirNuevo);
document.getElementById("filtros-usuarios")?.addEventListener("submit", function (e) {
    e.preventDefault();
    paginaActual = 1;
    cargarListado();
});

cargarPerfiles().then(cargarListado).catch(function () { cargarListado(); });