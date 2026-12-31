var jsQrCarga = null;

function rutaLib(relativa) {
    var meta = document.querySelector('meta[name="sgh-app-base"]');
    var base = (meta && meta.getAttribute("content")) || "/";
    if (!base.endsWith("/")) base += "/";
    return base + String(relativa || "").replace(/^\//, "");
}

function finalizarCargaJsQr(resolver, rechazar) {
    if (typeof window.jsQR === "function") resolver(window.jsQR);
    else rechazar(new Error("jsQR no disponible"));
}

function cargarJsQr() {
    if (typeof window.jsQR === "function") return Promise.resolve(window.jsQR);
    if (jsQrCarga) return jsQrCarga;
    jsQrCarga = new Promise(function (resolver, rechazar) {
        var existente = document.querySelector("script[data-jsqr]");
        if (existente) {
            if (typeof window.jsQR === "function") {
                resolver(window.jsQR);
                return;
            }
            var estado = existente.getAttribute("data-jsqr-estado");
            if (estado === "error") {
                rechazar(new Error("No se pudo cargar el lector QR."));
                return;
            }
            if (estado === "ok") {
                finalizarCargaJsQr(resolver, rechazar);
                return;
            }
            existente.addEventListener("load", function () {
                existente.setAttribute("data-jsqr-estado", "ok");
                finalizarCargaJsQr(resolver, rechazar);
            });
            existente.addEventListener("error", function () {
                existente.setAttribute("data-jsqr-estado", "error");
                rechazar(new Error("No se pudo cargar el lector QR."));
            });
            return;
        }
        var script = document.createElement("script");
        script.src = rutaLib("lib/jsqr/jsQR.min.js");
        script.async = true;
        script.dataset.jsqr = "1";
        script.onload = function () {
            script.setAttribute("data-jsqr-estado", "ok");
            finalizarCargaJsQr(resolver, rechazar);
        };
        script.onerror = function () {
            script.setAttribute("data-jsqr-estado", "error");
            rechazar(new Error("No se pudo cargar el lector QR."));
        };
        document.head.append(script);
    });
    return jsQrCarga;
}

export function detenerEscaner(envoltorio) {
    if (!envoltorio) return;
    if (envoltorio._detenerLectura) {
        envoltorio._detenerLectura();
        envoltorio._detenerLectura = null;
    }
    var video = envoltorio.querySelector("video");
    if (video && video.srcObject) {
        video.srcObject.getTracks().forEach(function (track) { track.stop(); });
    }
    envoltorio.remove();
}

function construirVisor(contenedor) {
    var previo = contenedor.querySelector(".lector-qr-envoltorio");
    if (previo) detenerEscaner(previo);

    var envoltorio = document.createElement("div");
    envoltorio.className = "lector-qr-envoltorio censo-qr-wizard-visor";
    var video = document.createElement("video");
    video.autoplay = true;
    video.playsInline = true;
    video.muted = true;
    video.className = "lector-qr";
    video.setAttribute("aria-label", "Vista previa de cámara para leer código QR");
    var marco = document.createElement("div");
    marco.className = "censo-qr-marco-escaneo";
    marco.setAttribute("aria-hidden", "true");
    envoltorio.append(video, marco);
    contenedor.append(envoltorio);
    return { envoltorio: envoltorio, video: video };
}

function constraintsVideo() {
    var esMovil = window.matchMedia("(max-width: 768px)").matches;
    return {
        video: {
            facingMode: { ideal: "environment" },
            width: { ideal: esMovil ? 480 : 960 },
            height: { ideal: esMovil ? 360 : 540 }
        }
    };
}

function iniciarLecturaBarcodeDetector(video, envoltorio, alLeer) {
    var detector = new BarcodeDetector({ formats: ["qr_code"] });
    var activo = true;
    envoltorio._detenerLectura = function () { activo = false; };
    var leer = function () {
        if (!activo || !envoltorio.isConnected) return;
        if (video.readyState < 2) return requestAnimationFrame(leer);
        detector.detect(video).then(function (codigos) {
            if (!activo) return;
            if (codigos.length) {
                detenerEscaner(envoltorio);
                alLeer(codigos[0].rawValue);
                return;
            }
            requestAnimationFrame(leer);
        }).catch(function () { requestAnimationFrame(leer); });
    };
    leer();
}

function iniciarLecturaJsQr(video, envoltorio, alLeer, jsQR) {
    var canvas = document.createElement("canvas");
    var ctx = canvas.getContext("2d", { willReadFrequently: true });
    var activo = true;
    envoltorio._detenerLectura = function () { activo = false; };
    var leer = function () {
        if (!activo || !envoltorio.isConnected) return;
        if (video.readyState >= 2 && video.videoWidth > 0) {
            var ancho = video.videoWidth;
            var alto = video.videoHeight;
            if (canvas.width !== ancho) canvas.width = ancho;
            if (canvas.height !== alto) canvas.height = alto;
            ctx.drawImage(video, 0, 0, ancho, alto);
            var imagen = ctx.getImageData(0, 0, ancho, alto);
            var codigo = jsQR(imagen.data, imagen.width, imagen.height, { inversionAttempts: "dontInvert" });
            if (!codigo) {
                codigo = jsQR(imagen.data, imagen.width, imagen.height, { inversionAttempts: "attemptBoth" });
            }
            if (codigo && codigo.data) {
                detenerEscaner(envoltorio);
                alLeer(codigo.data);
                return;
            }
        }
        requestAnimationFrame(leer);
    };
    leer();
}

function falloInicializarLector(envoltorio, mostrarAviso) {
    detenerEscaner(envoltorio);
    if (mostrarAviso) mostrarAviso("No se pudo inicializar el lector QR.", "error");
}

function iniciarLecturaJsQrAsync(video, envoltorio, alLeer, mostrarAviso) {
    return cargarJsQr().then(function (jsQR) {
        iniciarLecturaJsQr(video, envoltorio, alLeer, jsQR);
    }).catch(function () {
        falloInicializarLector(envoltorio, mostrarAviso);
    });
}

export function iniciarEscaner(contenedor, alLeer, mostrarAviso) {
    if (!navigator.mediaDevices || !navigator.mediaDevices.getUserMedia) {
        if (mostrarAviso) mostrarAviso("Este navegador no permite acceder a la cámara.", "error");
        return null;
    }
    if (!window.isSecureContext && location.protocol !== "https:" && location.hostname !== "localhost") {
        if (mostrarAviso) mostrarAviso("La cámara requiere HTTPS (o localhost).", "error");
        return null;
    }

    var visor = construirVisor(contenedor);
    var envoltorio = visor.envoltorio;
    var video = visor.video;

    navigator.mediaDevices.getUserMedia(constraintsVideo()).then(function (stream) {
        video.srcObject = stream;
        if (typeof window.BarcodeDetector === "function") {
            try {
                iniciarLecturaBarcodeDetector(video, envoltorio, alLeer);
                return;
            } catch (error) {
                /* fallback a jsQR si BarcodeDetector no admite QR en este navegador */
            }
        }
        iniciarLecturaJsQrAsync(video, envoltorio, alLeer, mostrarAviso);
    }).catch(function () {
        detenerEscaner(envoltorio);
        if (mostrarAviso) mostrarAviso("No fue posible acceder a la cámara.", "error");
    });

    return envoltorio;
}