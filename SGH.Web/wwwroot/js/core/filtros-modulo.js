import { bloquearBotonSegundos } from "./boton-espera.js";
import { actualizarCombo, llenarOpciones } from "./combo-buscable.js";

export function crearFiltrosModulo(dependencias) {
    function catalogoPara(modo) {
        if (modo === "habitaciones" || modo === "banos" || modo === "tiposcama") {
            var hab = dependencias.obtenerCatalogoHabitacion && dependencias.obtenerCatalogoHabitacion();
            return (hab && hab.registros) ? hab.registros : hab;
        }
        if (modo === "censo" || modo === "misCensos" || modo === "misAseos") {
            var cen = dependencias.obtenerCatalogoCenso && dependencias.obtenerCatalogoCenso();
            return (cen && cen.registros) ? cen.registros : cen;
        }
        if (modo === "solicitud") {
            var sol = dependencias.obtenerCatalogoSolicitud && dependencias.obtenerCatalogoSolicitud();
            return (sol && sol.registros) ? sol.registros : sol;
        }
        if (modo === "usuarios") {
            return (dependencias.obtenerCatalogoUsuarios && dependencias.obtenerCatalogoUsuarios()) || {};
        }
        var res = dependencias.obtenerCatalogoReserva && dependencias.obtenerCatalogoReserva();
        return (res && res.registros) ? res.registros : res;
    }

    function llenarSelect(select, opciones, vacio) {
        llenarOpciones(select, opciones, vacio);
        actualizarCombo(select);
    }

    function rellenarCatalogo(form, modo) {
        var catalogo = catalogoPara(modo) || {};
        form.querySelectorAll("[data-catalogo]").forEach(function (select) {
            var clave = select.getAttribute("data-catalogo");
            var lista = catalogo[clave];
            if (modo === "usuarios" && clave === "catalogousuarios" && select.dataset.select2Ajax === "1") {
                llenarSelect(select, [], true);
                return;
            }
            if (!lista) return;
            var opciones = dependencias.aOpcion(lista);
            var vacio = true;
            llenarSelect(select, opciones, vacio);
        });
    }

    function aplicarFiltro(form, filtro) {
        if (!filtro) return;
        Object.keys(filtro).forEach(function (nombre) {
            var control = form.querySelector("[name='" + nombre + "']");
            if (!control) return;
            if (control.type === "checkbox") control.checked = !!filtro[nombre];
            else control.value = filtro[nombre] == null ? "" : String(filtro[nombre]);
        });
    }

    function enlazarSubmit(form, nodo, id, modo) {
        if (form.dataset.enlazado) return;
        form.dataset.enlazado = "1";
        form.querySelectorAll("[data-accion='cerrar-panel']").forEach(function (btn) {
            btn.addEventListener("click", dependencias.cerrarPanel);
        });
        form.addEventListener("submit", function (evento) {
            evento.preventDefault();
            var datos = dependencias.leerFormulario(form);
            nodo._filtro = dependencias.normalizarFiltroPeriodo
                ? dependencias.normalizarFiltroPeriodo(datos)
                : datos;
            if (modo === "censo" && dependencias.actualizarBotonGuardarCenso) {
                dependencias.actualizarBotonGuardarCenso(nodo);
            }
            dependencias.cerrarPanel();
            dependencias.cargar(id).catch(function (error) {
                dependencias.mostrarEstado(nodo, error.message);
            });
        });
    }

    function promesasEnlazadores(form, modulo) {
        var promesas = [];
        function encolar(fn) {
            if (typeof fn === "function") promesas.push(Promise.resolve(fn(form)));
        }
        if (modulo.modo === "censo") {
            encolar(dependencias.enlazarFiltrosCenso);
            encolar(dependencias.enlazarPeriodoCenso);
        }
        encolar(modulo.modo === "solicitud" ? dependencias.enlazarFiltrosSolicitud : null);
        encolar(modulo.modo === "listasmaestras" ? dependencias.enlazarFiltrosListas : null);
        encolar(modulo.modo === "divisiones" ? dependencias.enlazarFiltrosDivisiones : null);
        encolar(modulo.modo === "departamentos" ? dependencias.enlazarFiltrosDepartamentos : null);
        encolar(modulo.modo === "areasempresa" ? dependencias.enlazarFiltrosAreasEmpresa : null);
        encolar(modulo.modo === "matrizempresas" ? dependencias.enlazarFiltrosMatrizEmpresas : null);
        encolar(modulo.modo === "campamentos" ? dependencias.enlazarFiltrosCampamentos : null);
        encolar(modulo.modo === "pabellones" ? dependencias.enlazarFiltrosPabellones : null);
        encolar(modulo.modo === "tiposmodulo" ? dependencias.enlazarFiltrosTiposModulo : null);
        encolar(modulo.modo === "standardshabitacion" ? dependencias.enlazarFiltrosStandardsHabitacion : null);
        encolar(modulo.modo === "modulos" ? dependencias.enlazarFiltrosModulos : null);
        encolar(modulo.modo === "perfilesadmin" ? dependencias.enlazarFiltrosPerfilesAdmin : null);
        return promesas.length ? Promise.all(promesas) : Promise.resolve();
    }

    function abrir(nodo, id, modulo) {
        var form = nodo.querySelector("form.formulario-filtros-modulo");
        if (!form) return abrirDinamico(nodo, id, modulo);

        return dependencias.prepararCatalogo(modulo.modo).then(function () {
            rellenarCatalogo(form, modulo.modo);
            aplicarFiltro(form, nodo._filtro);
            if (modulo.modo === "censo") {
                if (dependencias.sincronizarPeriodoCenso) dependencias.sincronizarPeriodoCenso(form);
                if (dependencias.sincronizarFiltrosCenso) dependencias.sincronizarFiltrosCenso(form);
            }
            dependencias.enlazarPeriodoFiltro(form);
            if (modulo.modo === "censo") {
                if (dependencias.sincronizarPeriodoCenso) dependencias.sincronizarPeriodoCenso(form);
            }
            return promesasEnlazadores(form, modulo);
        }).then(function () {
            var sincSolicitud = modulo.modo === "solicitud" && dependencias.sincronizarFiltrosSolicitud
                ? dependencias.sincronizarFiltrosSolicitud(form, nodo._filtro)
                : Promise.resolve();
            if (modulo.modo === "habitaciones" && dependencias.sincronizarFiltrosHabitaciones) {
                dependencias.sincronizarFiltrosHabitaciones(form);
            }
            return sincSolicitud;
        }).then(function () {
            dependencias.inicializarSelectores(form);
            if (modulo.modo === "usuarios" && typeof dependencias.enlazarFiltrosUsuarios === "function") {
                dependencias.enlazarFiltrosUsuarios(form);
            }
            enlazarSubmit(form, nodo, id, modulo.modo);
            form._contenedorPadre = nodo;
            dependencias.abrirPanel("Filtros de " + modulo.titulo, form);
        }).catch(function (error) {
            dependencias.mostrarEstado(nodo, error.message);
        });
    }

    function abrirDinamico(nodo, id, modulo) {
        return dependencias.prepararCatalogo(modulo.modo).then(function () {
            dependencias.abrirPanel("Filtros de " + modulo.titulo, dependencias.formulario(
                dependencias.contenido(modulo.filtros).map(function (grupo) {
                    return { titulo: grupo.titulo, campos: grupo.campos.map(function (campo) {
                        return Object.assign({}, campo, { valor: nodo._filtro[campo.nombre] });
                    }) };
                }),
                "Aplicar",
                false,
                function (datos) {
                    nodo._filtro = dependencias.normalizarFiltroPeriodo
                        ? dependencias.normalizarFiltroPeriodo(datos)
                        : datos;
                    return dependencias.cargar(id);
                }
            ));
        });
    }

    return { abrir: abrir };
}