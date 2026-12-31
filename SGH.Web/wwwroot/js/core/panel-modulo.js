import { bloquearBotonSegundos } from "./boton-espera.js";

export function crearPanelModulo(dependencias) {
    function enlazarExportar(barra, nodo, tituloModulo) {
        var envoltorio = barra.querySelector(".exportar-desplegable");
        if (!envoltorio || envoltorio.dataset.enlazado) return;
        envoltorio.dataset.enlazado = "1";
        var dispara = envoltorio.querySelector(".exportar-desplegable-dispara");
        dispara.addEventListener("click", function (evento) {
            evento.stopPropagation();
            var abierto = envoltorio.classList.toggle("abierto");
            dispara.setAttribute("aria-expanded", abierto ? "true" : "false");
        });
        document.addEventListener("click", function (evento) {
            if (!envoltorio.classList.contains("abierto")) return;
            if (!envoltorio.contains(evento.target)) {
                envoltorio.classList.remove("abierto");
                dispara.setAttribute("aria-expanded", "false");
            }
        });
        envoltorio.querySelectorAll("[data-exportar]").forEach(function (boton) {
            boton.addEventListener("click", function () {
                envoltorio.classList.remove("abierto");
                dispara.setAttribute("aria-expanded", "false");
                if (!nodo._tabla) {
                    dependencias.mostrarAviso("No hay datos para exportar.", "warning");
                    return;
                }
                var avisoVacio = function () { dependencias.mostrarAviso("No hay datos para exportar.", "warning"); };
                var tipo = boton.getAttribute("data-exportar");
                if (tipo === "excel") dependencias.exportarTabla.exportarExcel(nodo, tituloModulo, avisoVacio);
                else dependencias.exportarTabla.exportarCsv(nodo, tituloModulo, avisoVacio);
            });
        });
    }

    function enlazarBarra(nodo, id, modulo) {
        var barra = nodo.querySelector(".modulo-barra");
        if (!barra || barra.dataset.enlazado) return;
        barra.dataset.enlazado = "1";

        var ultimaActualizacion = 0;
        var intervaloMinimoMs = 5000;
        var btnActualizar = barra.querySelector("[data-accion='actualizar']");
        if (btnActualizar) {
            btnActualizar.addEventListener("click", function () {
                if (btnActualizar.disabled) return;
                var ahora = Date.now();
                var transcurrido = ahora - ultimaActualizacion;
                if (transcurrido < intervaloMinimoMs) {
                    bloquearBotonSegundos(btnActualizar, Math.ceil((intervaloMinimoMs - transcurrido) / 1000));
                    return;
                }
                ultimaActualizacion = ahora;
                bloquearBotonSegundos(btnActualizar, Math.ceil(intervaloMinimoMs / 1000));
                dependencias.cargar(id, { bloquearPantalla: false, avisarConteoFilas: false }).catch(function (error) {
                    dependencias.mostrarEstado(nodo, error.message);
                });
            });
        }

        enlazarExportar(barra, nodo, modulo.titulo);

        var btnFiltros = barra.querySelector("[data-accion='filtros']");
        if (btnFiltros && dependencias.abrirFiltrosModulo) {
            btnFiltros.addEventListener("click", function () {
                dependencias.abrirFiltrosModulo(nodo, id, modulo);
            });
        }

        var acciones = {
            "nueva-solicitud": function () { dependencias.solicitud.abrirNueva(); },
            "censo-qr": function () {
                if (dependencias.abrirFlujoCensoQrDesdeNodo) {
                    dependencias.abrirFlujoCensoQrDesdeNodo(nodo);
                    return;
                }
                if (dependencias.censoQrFlujo) dependencias.censoQrFlujo.abrir({ fechaCenso: dependencias.fechaActual && dependencias.fechaActual() });
            },
            "aseo-qr": function () {
                if (dependencias.abrirFlujoAseoQrDesdeNodo) {
                    dependencias.abrirFlujoAseoQrDesdeNodo(nodo);
                    return;
                }
                if (dependencias.aseoQrFlujo) dependencias.aseoQrFlujo.abrir({ fechaAseo: dependencias.fechaActual && dependencias.fechaActual() });
            },
            "guardar-censo": function () { dependencias.censo.guardar(nodo); },
            "nueva-habitacion": function () { dependencias.habitacion.abrirNuevaHabitacion(); },
            "nuevo-bano": function () { dependencias.habitacion.abrirNuevoBano(); },
            "nuevo-tipo-cama": function () { dependencias.habitacion.abrirNuevoTipoCama(); },
            "cargar-camas": function () { dependencias.habitacion.abrirImportacionCamas(); },
            "movimiento-masivo": function () {
                if (!dependencias.movimientosReserva || !dependencias.movimientosReserva.movimientoMasivo) return;
                dependencias.movimientosReserva.movimientoMasivo(nodo);
            },
            "nuevo-usuario": function () {
                if (dependencias.usuarios && dependencias.usuarios.abrirNuevo) dependencias.usuarios.abrirNuevo();
            },
            "nueva-empresa": function () {
                if (dependencias.empresas && dependencias.empresas.abrirNuevo) dependencias.empresas.abrirNuevo();
            },
            "nuevo-item-lista": function () {
                if (dependencias.listas && dependencias.listas.abrirNuevo) dependencias.listas.abrirNuevo();
            },
            "nueva-unidad-negocio": function () {
                if (dependencias.unidadesNegocio && dependencias.unidadesNegocio.abrirNuevo) dependencias.unidadesNegocio.abrirNuevo();
            },
            "nueva-division": function () {
                if (dependencias.divisiones && dependencias.divisiones.abrirNuevo) dependencias.divisiones.abrirNuevo();
            },
            "nuevo-departamento": function () {
                if (dependencias.departamentos && dependencias.departamentos.abrirNuevo) dependencias.departamentos.abrirNuevo();
            },
            "nueva-area-empresa": function () {
                if (dependencias.areasEmpresa && dependencias.areasEmpresa.abrirNuevo) dependencias.areasEmpresa.abrirNuevo();
            },
            "nuevo-campamento": function () {
                if (dependencias.campamentos && dependencias.campamentos.abrirNuevo) dependencias.campamentos.abrirNuevo();
            },
            "nuevo-pabellon": function () {
                if (dependencias.pabellones && dependencias.pabellones.abrirNuevo) dependencias.pabellones.abrirNuevo();
            },
            "nuevo-tipo-modulo": function () {
                if (dependencias.tiposModulo && dependencias.tiposModulo.abrirNuevo) dependencias.tiposModulo.abrirNuevo();
            },
            "nuevo-standard-habitacion": function () {
                if (dependencias.standardsHabitacion && dependencias.standardsHabitacion.abrirNuevo) {
                    dependencias.standardsHabitacion.abrirNuevo();
                }
            },
            "nuevo-modulo": function () {
                if (dependencias.modulosFisicos && dependencias.modulosFisicos.abrirNuevo) {
                    dependencias.modulosFisicos.abrirNuevo();
                }
            },
            "nuevo-perfil": function () {
                if (dependencias.perfilesAdmin && dependencias.perfilesAdmin.abrirNuevo) {
                    dependencias.perfilesAdmin.abrirNuevo();
                }
            },
            "anular-masivo": function () {
                if (!dependencias.movimientosReserva || !dependencias.movimientosReserva.anularMasivo) return;
                dependencias.movimientosReserva.anularMasivo(nodo);
            }
        };
        Object.keys(acciones).forEach(function (clave) {
            var boton = barra.querySelector("[data-accion='" + clave + "']");
            if (boton) boton.addEventListener("click", acciones[clave]);
        });

        var guardarCenso = barra.querySelector("[data-rol='guardar-censo']");
        if (guardarCenso) nodo._guardar = guardarCenso;

        if (id === "reserva" && dependencias.movimientosReserva && dependencias.movimientosReserva.enlazarBotonMovimientoMasivo) {
            dependencias.movimientosReserva.enlazarBotonMovimientoMasivo(nodo);
        }
    }

    function obtenerPanel(id) {
        var nodo = document.querySelector('.modulo-anclado[data-id="' + id + '"]');
        if (nodo) return nodo;
        var plantilla = document.getElementById("plantilla-modulo-" + id);
        if (!plantilla || !plantilla.content) return null;
        var dentro = plantilla.content.querySelector(".modulo-anclado");
        return dentro ? dentro.cloneNode(true) : null;
    }

    function crear(id, modulo) {
        var nodo = obtenerPanel(id);
        if (!nodo) {
            throw new Error("No hay markup Razor para el módulo '" + id + "'. Agregue partial en la página o plantilla.");
        }

        nodo.classList.add("modulo", "modulo-" + id);
        nodo.dataset.id = id;
        nodo.hidden = true;
        nodo._filtro = modulo.filtroInicial();
        enlazarBarra(nodo, id, modulo);
        if (id === "listasmaestras" && dependencias.listas && dependencias.listas.alMontarPanel) {
            dependencias.listas.alMontarPanel(nodo);
        }
        if (id === "listasmaestras" && nodo._filtro && nodo._filtro.idTabla == null) {
            var idInicial = parseInt(nodo.dataset.idTablaInicial || "2", 10);
            nodo._filtro.idTabla = idInicial > 0 ? idInicial : 2;
        }
        if (id === "perfilesadmin") {
            import("/Seguridad/Js/menus-perfil-editor.js").then(function (mod) {
                if (mod.iniciarMenusPerfilEditor) mod.iniciarMenusPerfilEditor(nodo);
            }).catch(function () { });
        }
        if (id === "misCensos" && typeof dependencias.enlazarVistaMisCensosQr === "function") {
            dependencias.enlazarVistaMisCensosQr(nodo, {
                recargarModulo: function () {
                    var fechaInp = nodo.querySelector("[name='fechaCenso']");
                    if (fechaInp && fechaInp.value) {
                        nodo._filtro = Object.assign({}, nodo._filtro || {}, {
                            desde: fechaInp.value,
                            hasta: fechaInp.value,
                            periodoPorRango: false
                        });
                    }
                    return dependencias.cargar(id, { bloquearPantalla: false, avisarConteo: false });
                }
            });
        }
        if (id === "misAseos" && typeof dependencias.enlazarVistaMisAseosQr === "function") {
            dependencias.enlazarVistaMisAseosQr(nodo, {
                recargarModulo: function () {
                    var fechaInp = nodo.querySelector("[name='fechaAseo']");
                    if (fechaInp && fechaInp.value) {
                        nodo._filtro = Object.assign({}, nodo._filtro || {}, {
                            desde: fechaInp.value,
                            hasta: fechaInp.value,
                            periodoPorRango: false
                        });
                    }
                    return dependencias.cargar(id, { bloquearPantalla: false, avisarConteo: false });
                }
            });
        }
        return nodo;
    }

    return crear;
}