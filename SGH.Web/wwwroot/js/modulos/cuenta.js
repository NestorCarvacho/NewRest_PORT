function enlazarCambioCampamento(menuUsuario) {
    var bloque = menuUsuario.querySelector(".usuario-menu-cambio-campamento");
    if (!bloque || bloque.dataset.enlazado) return;
    bloque.dataset.enlazado = "1";
    var dispara = bloque.querySelector(".usuario-menu-cambio-dispara");
    var formulario = bloque.querySelector(".usuario-menu-cambio-form");
    var select = bloque.querySelector("select.cambio-campamento-select");
    if (!dispara || !formulario || !select) return;

    dispara.addEventListener("click", function (evento) {
        evento.stopPropagation();
        var mostrar = formulario.hidden;
        formulario.hidden = !mostrar;
        dispara.setAttribute("aria-expanded", mostrar ? "true" : "false");
        if (mostrar && window.jQuery && !select.dataset.select2Inicializado) {
            var jq = window.jQuery(select);
            jq.select2({
                width: "100%",
                minimumResultsForSearch: 0,
                dropdownParent: window.jQuery(menuUsuario)
            });
            select.dataset.select2Inicializado = "1";
        }
    });

    formulario.addEventListener("click", function (evento) {
        evento.stopPropagation();
    });
}

export function inicializarCuenta() {
    var usuario = document.querySelector(".usuario-boton");
    var menuUsuario = document.querySelector(".usuario-menu");
    if (!usuario || !menuUsuario) return;
    if (usuario.dataset.cuentaEnlazado) return;
    usuario.dataset.cuentaEnlazado = "1";

    enlazarCambioCampamento(menuUsuario);

    usuario.addEventListener("click", function (evento) {
        evento.stopPropagation();
        var abierto = menuUsuario.hidden;
        if (abierto) {
            document.querySelectorAll(".menu-item.abierto").forEach(function (item) {
                item.classList.remove("abierto");
                var boton = item.querySelector(".menu-boton");
                if (boton) boton.setAttribute("aria-expanded", "false");
            });
        } else {
            var formulario = menuUsuario.querySelector(".usuario-menu-cambio-form");
            var disparaCambio = menuUsuario.querySelector(".usuario-menu-cambio-dispara");
            if (formulario) formulario.hidden = true;
            if (disparaCambio) disparaCambio.setAttribute("aria-expanded", "false");
        }
        menuUsuario.hidden = !abierto;
        usuario.setAttribute("aria-expanded", abierto ? "true" : "false");
    });

    document.addEventListener("click", function (evento) {
        if (menuUsuario.hidden) return;
        if (evento.target.closest(".usuario")) return;
        menuUsuario.hidden = true;
        usuario.setAttribute("aria-expanded", "false");
        var formulario = menuUsuario.querySelector(".usuario-menu-cambio-form");
        var disparaCambio = menuUsuario.querySelector(".usuario-menu-cambio-dispara");
        if (formulario) formulario.hidden = true;
        if (disparaCambio) disparaCambio.setAttribute("aria-expanded", "false");
    });
}