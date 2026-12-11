var cierreDesplegableEnlazado = false;

function cerrarDesplegable(menu) {
    if (!menu) return;
    menu.classList.remove("abierto");
    var boton = menu.querySelector(".acciones-desplegable-dispara");
    var panel = menu.querySelector(".acciones-desplegable-panel");
    if (boton) boton.setAttribute("aria-expanded", "false");
    if (panel) {
        panel.hidden = true;
        panel.style.top = "";
        panel.style.left = "";
        panel.style.transform = "";
    }
}

function cerrarTodosDesplegables(excepto) {
    document.querySelectorAll(".acciones-desplegable.abierto").forEach(function (menu) {
        if (excepto && menu === excepto) return;
        cerrarDesplegable(menu);
    });
}

function posicionarPanel(dispara, panel) {
    var rect = dispara.getBoundingClientRect();
    var margen = 6;
    panel.style.position = "fixed";
    panel.style.top = Math.round(rect.top + rect.height / 2) + "px";
    panel.style.left = Math.round(rect.right + margen) + "px";
    panel.style.transform = "translateY(-50%)";
    panel.style.right = "auto";
    panel.style.bottom = "auto";
    var ancho = panel.offsetWidth || 160;
    if (rect.right + margen + ancho > window.innerWidth - 8) {
        panel.style.left = Math.round(rect.left - margen - ancho) + "px";
    }
}

/** Agrupa botones de fila en un desplegable para no invadir columnas vecinas. */
export function crearAccionesDesplegable(botonFactory, etiquetas) {
    var envoltorio = document.createElement("div");
    envoltorio.className = "acciones-desplegable";
    var panel = document.createElement("div");
    panel.className = "acciones-desplegable-panel";
    panel.setAttribute("role", "menu");
    panel.hidden = true;
    var dispara = botonFactory("Acciones", "accion-fila acciones-desplegable-dispara", function (evento) {
        evento.preventDefault();
        evento.stopPropagation();
        if (envoltorio.classList.contains("abierto")) {
            cerrarDesplegable(envoltorio);
            return;
        }
        cerrarTodosDesplegables(envoltorio);
        envoltorio.classList.add("abierto");
        dispara.setAttribute("aria-expanded", "true");
        panel.hidden = false;
        posicionarPanel(dispara, panel);
    });
    dispara.setAttribute("aria-haspopup", "menu");
    dispara.setAttribute("aria-expanded", "false");
    var iconoDispara = document.createElement("i");
    iconoDispara.className = "fas fa-chevron-down acciones-desplegable-icono";
    iconoDispara.setAttribute("aria-hidden", "true");
    dispara.append(iconoDispara);
    etiquetas.forEach(function (par) {
        var accion = par[1];
        var item = botonFactory(par[0], "acciones-desplegable-opcion " + (par[2] || ""), function (evento) {
            evento.stopPropagation();
            cerrarDesplegable(envoltorio);
            accion();
        });
        item.setAttribute("role", "menuitem");
        item.type = "button";
        panel.append(item);
    });
    envoltorio.append(dispara, panel);
    if (!cierreDesplegableEnlazado) {
        cierreDesplegableEnlazado = true;
        document.addEventListener("click", function (evento) {
            document.querySelectorAll(".acciones-desplegable.abierto").forEach(function (menu) {
                if (menu.contains(evento.target)) return;
                cerrarDesplegable(menu);
            });
        });
        window.addEventListener("resize", function () {
            document.querySelectorAll(".acciones-desplegable.abierto").forEach(function (menu) {
                var boton = menu.querySelector(".acciones-desplegable-dispara");
                var panelAbierto = menu.querySelector(".acciones-desplegable-panel");
                if (boton && panelAbierto && !panelAbierto.hidden) posicionarPanel(boton, panelAbierto);
            });
        });
    }
    return envoltorio;
}