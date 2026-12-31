export function crearRenderizadorModulos(dependencias) {
    function fila(filaOrigen, modo) {
        if (modo === "solicitud") return dependencias.solicitud.fila(filaOrigen);
        if (modo === "censo") return dependencias.censo.filaCenso(filaOrigen);
        if (modo === "misCensos") return dependencias.censo.filaMisCensos(filaOrigen);
        if (modo === "misAseos" && dependencias.aseoListado) return dependencias.aseoListado.filaMisAseos(filaOrigen);
        if (modo === "habitaciones" || modo === "banos" || modo === "tiposcama") {
            return dependencias.habitacion.fila(filaOrigen, modo);
        }
        if (modo === "empresas" && dependencias.empresas) return dependencias.empresas.fila(filaOrigen);
        if (modo === "listasmaestras" && dependencias.listas) return dependencias.listas.fila(filaOrigen);
        if (modo === "unidadesnegocio" && dependencias.unidadesNegocio) return dependencias.unidadesNegocio.fila(filaOrigen);
        if (modo === "divisiones" && dependencias.divisiones) return dependencias.divisiones.fila(filaOrigen);
        if (modo === "departamentos" && dependencias.departamentos) return dependencias.departamentos.fila(filaOrigen);
        if (modo === "campamentos" && dependencias.campamentos) return dependencias.campamentos.fila(filaOrigen);
        if (modo === "pabellones" && dependencias.pabellones) return dependencias.pabellones.fila(filaOrigen);
        if (modo === "tiposmodulo" && dependencias.tiposModulo) return dependencias.tiposModulo.fila(filaOrigen);
        if (modo === "standardshabitacion" && dependencias.standardsHabitacion) {
            return dependencias.standardsHabitacion.fila(filaOrigen);
        }
        if (modo === "modulos" && dependencias.modulosFisicos) return dependencias.modulosFisicos.fila(filaOrigen);
        if (modo === "areasempresa" && dependencias.areasEmpresa) return dependencias.areasEmpresa.fila(filaOrigen);
        if (modo === "matrizempresas" && dependencias.matrizEmpresas) return dependencias.matrizEmpresas.fila(filaOrigen);
        if (modo === "perfilesadmin" && dependencias.perfilesAdmin) return dependencias.perfilesAdmin.fila(filaOrigen);
        return dependencias.reserva.fila(filaOrigen);
    }

    function columnas(modo) {
        if (modo === "solicitud") return dependencias.solicitud.columnas();
        if (modo === "censo" || modo === "misCensos") return dependencias.censo.columnas(modo);
        if (modo === "misAseos" && dependencias.aseoListado) return dependencias.aseoListado.columnas(modo);
        if (modo === "habitaciones" || modo === "banos" || modo === "tiposcama") {
            return dependencias.habitacion.columnas(modo, dependencias.movimientosHabitacion.crearAcciones);
        }
        if (modo === "usuarios" && dependencias.usuarios) return dependencias.usuarios.columnas();
        if (modo === "empresas" && dependencias.empresas) return dependencias.empresas.columnas();
        if (modo === "listasmaestras" && dependencias.listas) return dependencias.listas.columnas();
        if (modo === "unidadesnegocio" && dependencias.unidadesNegocio) return dependencias.unidadesNegocio.columnas();
        if (modo === "divisiones" && dependencias.divisiones) return dependencias.divisiones.columnas();
        if (modo === "departamentos" && dependencias.departamentos) return dependencias.departamentos.columnas();
        if (modo === "campamentos" && dependencias.campamentos) return dependencias.campamentos.columnas();
        if (modo === "pabellones" && dependencias.pabellones) return dependencias.pabellones.columnas();
        if (modo === "tiposmodulo" && dependencias.tiposModulo) return dependencias.tiposModulo.columnas();
        if (modo === "standardshabitacion" && dependencias.standardsHabitacion) {
            return dependencias.standardsHabitacion.columnas();
        }
        if (modo === "modulos" && dependencias.modulosFisicos) return dependencias.modulosFisicos.columnas();
        if (modo === "areasempresa" && dependencias.areasEmpresa) return dependencias.areasEmpresa.columnas();
        if (modo === "matrizempresas" && dependencias.matrizEmpresas) return dependencias.matrizEmpresas.columnas();
        if (modo === "perfilesadmin" && dependencias.perfilesAdmin) return dependencias.perfilesAdmin.columnas();
        return dependencias.reserva.columnas(modo, dependencias.movimientosReserva.crearAcciones);
    }

    function pintar(nodo, filas, modo) {
        if (modo === "reserva") {
            nodo._seleccionReserva = new Set();
            nodo._modoSeleccionMasiva = null;
            if (dependencias.movimientosReserva && dependencias.movimientosReserva.actualizarBotonMovimientoMasivo) {
                dependencias.movimientosReserva.actualizarBotonMovimientoMasivo(nodo);
            }
        }
        dependencias.tablas.pintar(nodo, filas, function (filaOrigen) {
            return fila(filaOrigen, modo);
        });
        if (modo === "perfilesadmin") {
            document.dispatchEvent(new CustomEvent("perfiles-catalogo-actualizado", { detail: { filas: filas } }));
        }
        if (modo === "listasmaestras" && dependencias.listas && dependencias.listas.despuesDePintar) {
            dependencias.listas.despuesDePintar(nodo, filas);
        }
        if (modo === "censo" && dependencias.censo && dependencias.censo.actualizarBotonGuardar) {
            dependencias.censo.actualizarBotonGuardar(nodo);
        } else if (nodo._guardar) {
            nodo._guardar.hidden = modo !== "censo" || filas.length === 0;
        }
    }

    function widgetAcciones(mapeada, modo) {
        if (modo === "habitaciones" || modo === "banos" || modo === "tiposcama") {
            return dependencias.movimientosHabitacion.crearAcciones(mapeada, modo);
        }
        if (modo === "reserva") {
            return dependencias.movimientosReserva.crearAcciones(mapeada._fila || mapeada, modo);
        }
        return document.createTextNode("");
    }

    function sincronizarFila(nodo, id, filaOrigen, modo) {
        dependencias.tablas.sincronizarFila(nodo, id, filaOrigen, function (origen) {
            return fila(origen, modo);
        }, function (api, indice, mapeada) {
            var celdaAcciones = dependencias.tablas.nodoCeldaDatos(api, indice, "acciones");
            if (celdaAcciones) celdaAcciones.replaceChildren(widgetAcciones(mapeada, modo));
            if (modo === "reserva" && dependencias.reserva.pintarSeleccionMasiva) {
                var celdaSel = dependencias.tablas.nodoCeldaDatos(api, indice, "seleccionMasiva");
                if (celdaSel) dependencias.reserva.pintarSeleccionMasiva(celdaSel, mapeada);
            }
        });
    }

    function quitarFila(nodo, id) {
        dependencias.tablas.quitarFila(nodo, id);
    }

    return { pintar: pintar, sincronizarFila: sincronizarFila, quitarFila: quitarFila, columnas: columnas };
}
