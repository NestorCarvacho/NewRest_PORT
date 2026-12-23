/**
 * Cierra sesión tras inactividad del usuario (ver data-sgh-inactividad-minutos en body).
 */
(function iniciarControlInactividad() {
    if (typeof document === "undefined" || !document.body) return;

    var minutos = parseInt(document.body.getAttribute("data-sgh-inactividad-minutos") || "", 10);
    if (!minutos || minutos < 1) return;

    var ms = minutos * 60 * 1000;
    var temporizador = null;
    var destino = "/Cuenta/Salir?motivo=inactividad";

    function reiniciar() {
        if (temporizador) window.clearTimeout(temporizador);
        temporizador = window.setTimeout(function () {
            window.location.assign(destino);
        }, ms);
    }

    var eventos = ["mousedown", "keydown", "touchstart", "scroll", "click", "wheel"];
    eventos.forEach(function (nombre) {
        document.addEventListener(nombre, reiniciar, { passive: true, capture: true });
    });

    document.addEventListener("visibilitychange", function () {
        if (document.visibilityState === "visible") reiniciar();
    });

    document.addEventListener("sgh:actividad", reiniciar);

    reiniciar();
})();