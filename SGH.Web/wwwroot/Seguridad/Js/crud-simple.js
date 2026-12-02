import { crearApi } from "/js/core/api.js";

var panel = document.querySelector(".seguridad-panel[data-mid]");
if (!panel) throw new Error("Panel de seguridad no encontrado.");

var api = crearApi();
var rutaMid = panel.dataset.mid;
var tabla = panel.querySelector("[data-tabla-lista] tbody");
var modal = document.querySelector("[data-modal-form]");
var form = modal?.querySelector("form");
var titulo = modal?.querySelector("[data-modal-titulo]");
var opcionActual = "crear";

function aviso(mensaje, error) {
    var el = document.querySelector(".avisos-modulo");
    if (!el) return;
    el.textContent = mensaje || "";
    el.classList.toggle("avisos-modulo--error", !!error);
    el.hidden = !mensaje;
}

function listar() {
    return api.enviar(rutaMid, { opcion: "listar" }).then(function (filas) {
        tabla.replaceChildren();
        (filas || []).forEach(function (f) {
            var tr = document.createElement("tr");
            var nombre = f.nombre || f.menuNombre || f.usuarioNombre && (f.usuarioNombre + " " + (f.usuarioApellidos || "")) || f.link || f.version || "";
            var id = f.id != null ? f.id : f.menuId;
            tr.innerHTML =
                "<td>" + id + "</td>" +
                "<td>" + nombre + "</td>" +
                "<td>" + (f.isActive === false ? "No" : "Sí") + "</td>" +
                '<td><button type="button" class="boton" data-editar="' + id + '">Editar</button></td>';
            tabla.appendChild(tr);
        });
        tabla.querySelectorAll("[data-editar]").forEach(function (btn) {
            btn.addEventListener("click", function () { abrirEditar(parseInt(btn.dataset.editar, 10)); });
        });
    }).catch(function (e) { aviso(e.message, true); });
}

function abrirNuevo() {
    opcionActual = "crear";
    titulo.textContent = "Nuevo";
    form.reset();
    form.querySelector("[name=id]").value = "";
    modal.showModal();
}

function abrirEditar(id) {
    opcionActual = "editar";
    api.enviar(rutaMid, { opcion: "obtener", id: id }).then(function (f) {
        titulo.textContent = "Editar";
        form.querySelector("[name=id]").value = f.id;
        var nombre = form.querySelector("[name=nombre]");
        if (nombre) nombre.value = f.nombre || "";
        var desc = form.querySelector("[name=descripcion]");
        if (desc) desc.value = f.descripcion || "";
        var texto = form.querySelector("[name=texto]");
        if (texto) texto.value = f.texto || "";
        var version = form.querySelector("[name=version]");
        if (version) version.value = f.version || "";
        var inactivo = form.querySelector("[name=inactivo]");
        if (inactivo) inactivo.checked = f.isActive === false;
        modal.showModal();
    }).catch(function (e) { aviso(e.message, true); });
}

form?.addEventListener("submit", function (ev) {
    ev.preventDefault();
    var payload = { opcion: opcionActual };
    new FormData(form).forEach(function (valor, clave) {
        if (clave === "id" && !valor) return;
        if (clave === "inactivo") { payload.inactivo = true; return; }
        payload[clave] = valor;
    });
    if (opcionActual === "editar") payload.id = parseInt(form.querySelector("[name=id]").value, 10);
    api.enviar(rutaMid, payload).then(function (res) {
        modal.close();
        aviso(res.mensaje || "Guardado.", false);
        listar();
    }).catch(function (e) { aviso(e.message, true); });
});

panel.querySelector("[data-accion=nuevo]")?.addEventListener("click", abrirNuevo);
listar();