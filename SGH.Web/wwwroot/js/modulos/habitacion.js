import { renderizadorCeldaTruncada } from "../core/celda-truncada.js";
import { montarCantidadCamasRadios } from "./habitacion-cantidad-camas.js";

var rutaMid = "/Habitacion/Mid/MidHabitaciones.cs";

function siNo(valor) {
    return valor ? "Sí" : "No";
}

/*
 * Documentar las funciones más complejas
    
*/
function tipoSexoBanoParaFormulario(codigo) {
    if (!codigo) return "MIXTO";
    var u = String(codigo).trim().toUpperCase();
    if (u === "M" || u === "HOMBRE") return "HOMBRE";
    if (u === "F" || u === "MUJER") return "MUJER";
    if (u === "MIXTO") return "MIXTO";
    return "MIXTO";
}

function opcionesTipoSexoBano() {
    return [
        { value: "MIXTO", text: "Mixto" },
        { value: "HOMBRE", text: "Hombre" },
        { value: "MUJER", text: "Mujer" }
    ];
}

function codigoCatalogoLista(item) {
    if (!item) return "";
    if (item.codigo != null && String(item.codigo).trim() !== "") return String(item.codigo).trim();
    if (item.id != null && String(item.id).trim() !== "") return String(item.id).trim();
    return "";
}

function normalizarCodigoSexo(codigo) {
    if (codigo == null || String(codigo).trim() === "") return "";
    var u = String(codigo).trim().toUpperCase();
    if (u === "MASCULINO" || u === "HOMBRE" || u === "M") return "M";
    if (u === "FEMENINO" || u === "MUJER" || u === "F") return "F";
    if (u === "OTROS" || u === "MIXTO" || u === "O") return "O";
    if (u === "1") return "M";
    if (u === "2") return "F";
    if (u === "3") return "O";
    return u;
}

function mapaEtiquetasSexoDesdeCatalogo(catalogo) {
    var mapa = {};
    (catalogo && catalogo.sexos ? catalogo.sexos : []).forEach(function (item) {
        var codigo = codigoCatalogoLista(item);
        var texto = item.etiqueta || item.text || codigo;
        if (!codigo) return;
        var norm = normalizarCodigoSexo(codigo);
        mapa[codigo.toUpperCase()] = texto;
        if (norm) mapa[norm] = texto;
    });
    return mapa;
}

function etiquetaGeneroDesdeCodigo(codigo, catalogo) {
    if (codigo == null || String(codigo).trim() === "") return "";
    var mapa = mapaEtiquetasSexoDesdeCatalogo(catalogo);
    var norm = normalizarCodigoSexo(codigo);
    if (norm && mapa[norm]) return mapa[norm];
    var u = String(codigo).trim().toUpperCase();
    if (mapa[u]) return mapa[u];
    if (norm === "M") return mapa.M || "Masculino";
    if (norm === "F") return mapa.F || "Femenino";
    if (norm === "O") return mapa.O || "Otros";
    if (norm === "MIXTO") return mapa.MIXTO || "Mixto";
    return String(codigo).trim();
}

function etiquetaGeneroBano(tipoSexo, catalogo) {
    return etiquetaGeneroDesdeCodigo(tipoSexo, catalogo);
}

function mapaEtiquetasEstadoDesdeCatalogo(catalogo) {
    var mapa = {};
    (catalogo && catalogo.estadosHabitacion ? catalogo.estadosHabitacion : []).forEach(function (item) {
        var codigo = codigoCatalogoLista(item);
        var texto = item.etiqueta || item.text || codigo;
        if (!codigo) return;
        mapa[String(codigo).trim().toUpperCase()] = texto;
    });
    return mapa;
}

function etiquetaEstadoOperativoPredeterminada(codigo) {
    var u = (codigo || "").trim().toUpperCase();
    if (u === "D") return "Disponible";
    if (u === "B" || u === "BL" || u.indexOf("BLOQ") >= 0) return "Bloqueado";
    return "";
}

export function etiquetaEstadoDesdeCodigo(codigo, catalogo) {
    if (codigo == null || String(codigo).trim() === "") return "";
    var mapa = mapaEtiquetasEstadoDesdeCatalogo(catalogo);
    var u = String(codigo).trim().toUpperCase();
    if (mapa[u]) return mapa[u];
    var predeterminada = etiquetaEstadoOperativoPredeterminada(codigo);
    if (predeterminada) return predeterminada;
    return String(codigo).trim();
}

export function etiquetaEstadoHabitacionParaFila(fila, catalogo) {
    var codigo = fila.estado != null ? String(fila.estado).trim() : "";
    if (codigo) return etiquetaEstadoDesdeCodigo(codigo, catalogo);
    if (fila.estadoEtiqueta && String(fila.estadoEtiqueta).trim()) {
        return String(fila.estadoEtiqueta).trim();
    }
    return "";
}


export function crearHabitacion(dependencias) {
    function mid(opcion, datos, enviarMid) {
        var enviar = enviarMid || dependencias.enviar;
        return enviar(rutaMid, Object.assign({ opcion: opcion }, datos || {}));
    }

    function obtenerCatalogo() {
        return dependencias.obtenerCatalogoHabitacion ? dependencias.obtenerCatalogoHabitacion() : null;
    }

    var recargaSinBloqueo = { bloquearPantalla: false };
    var sincronizacionListado = null;

    function enlazarSincronizacionListado(deps) {
        sincronizacionListado = deps;
    }

    function recargarModuloVisible() {
        var activo = document.querySelector(".modulo:not([hidden])");
        return activo ? dependencias.cargar(activo.dataset.id, recargaSinBloqueo) : null;
    }

    function filasDeRespuesta(respuesta) {
        if (!respuesta) return [];
        if (Array.isArray(respuesta)) return respuesta;
        if (Array.isArray(respuesta.filas)) return respuesta.filas;
        return [];
    }

    function modoDeIdModulo(idModulo) {
        if (idModulo === "banos") return "banos";
        if (idModulo === "tiposcama") return "tiposcama";
        return "habitaciones";
    }

    function contextoListadoVisible() {
        var activo = document.querySelector(".modulo:not([hidden])");
        if (!activo) return null;
        var idModulo = activo.dataset.id;
        return { nodo: activo, idModulo: idModulo, modo: modoDeIdModulo(idModulo) };
    }

    function opcionesSexo(catalogo) {
        return (catalogo.sexos || []).map(function (s) {
            return { value: codigoCatalogoLista(s), text: s.etiqueta || s.text || codigoCatalogoLista(s) };
        }).filter(function (o) { return o.value !== ""; });
    }

    function valorSexoParaFormulario(sexoAlmacenado, catalogo) {
        if (sexoAlmacenado == null || String(sexoAlmacenado).trim() === "") return "";
        var u = String(sexoAlmacenado).trim().toUpperCase();
        var opciones = opcionesSexo(catalogo);
        var directa = opciones.find(function (o) { return String(o.value).toUpperCase() === u; });
        if (directa) return directa.value;
        var porEtiqueta = opciones.find(function (o) { return String(o.text).trim().toUpperCase() === u; });
        if (porEtiqueta) return porEtiqueta.value;
        if (u === "MASCULINO" || u === "HOMBRE") {
            directa = opciones.find(function (o) { return String(o.value).toUpperCase() === "M"; });
            if (directa) return directa.value;
        }
        if (u === "FEMENINO" || u === "MUJER") {
            directa = opciones.find(function (o) { return String(o.value).toUpperCase() === "F"; });
            if (directa) return directa.value;
        }
        if (u === "OTROS" || u === "MIXTO") {
            directa = opciones.find(function (o) {
                var v = String(o.value).toUpperCase();
                return v === "O" || v === "MIXTO";
            });
            if (directa) return directa.value;
        }
        return String(sexoAlmacenado).trim();
    }

    function opcionesEstado(catalogo) {
        return (catalogo.estadosHabitacion || []).map(function (s) {
            return { value: codigoCatalogoLista(s), text: s.etiqueta || s.text || codigoCatalogoLista(s) };
        }).filter(function (o) { return o.value !== ""; });
    }

    function estadoDisponibleDefecto(catalogo) {
        var estados = catalogo.estadosHabitacion || [];
        var disponible = estados.find(function (s) {
            if (!s) return false;
            var codigo = String(s.codigo || s.id || "").toUpperCase();
            var etiqueta = String(s.etiqueta || "").toLowerCase();
            return codigo === "D" || etiqueta.indexOf("dispon") >= 0;
        });
        return disponible ? (disponible.codigo || disponible.id || "D") : "D";
    }

    function modulosDePabellon(catalogo, pabellonId) {
        return dependencias.aOpcion((catalogo.modulos || []).filter(function (m) {
            return !pabellonId || String(m.padreId) === String(pabellonId);
        }));
    }

    function llenarSelectFiltroDependiente(select, opciones, vacioTexto) {
        if (!select) return;
        var valorPrevio = select.value;
        select.replaceChildren(new Option(vacioTexto || "Todos", ""));
        (opciones || []).forEach(function (op) {
            select.add(new Option(op.text, op.value));
        });
        if (valorPrevio && Array.from(select.options).some(function (o) { return o.value === valorPrevio; })) {
            select.value = valorPrevio;
        }
        dependencias.actualizarSelector(select);
    }

    function enlazarFiltrosHabitaciones(form) {
        if (form.dataset.enlazadoFiltroHabitacion === "1") return;
        form.dataset.enlazadoFiltroHabitacion = "1";
        var catalogo = obtenerCatalogo() || { pabellones: [], modulos: [] };
        var pabellon = form.querySelector("[name='pabellonId']");
        var modulo = form.querySelector("[name='moduloId']");
        if (!pabellon || !modulo) return;
        var modulosTodos = dependencias.aOpcion(catalogo.modulos || []);
        pabellon._opcionesModulo = modulosTodos;
        function actualizarPisos() {
            var filtrados = modulosTodos.filter(function (m) {
                return !pabellon.value || String(m.padre) === String(pabellon.value) || String(m.padreId) === String(pabellon.value);
            });
            llenarSelectFiltroDependiente(modulo, filtrados, "Todos");
        }
        pabellon.addEventListener("change", actualizarPisos);
        actualizarPisos();
    }

    function sincronizarFiltrosHabitaciones(form) {
        enlazarFiltrosHabitaciones(form);
    }

    function habitacionEstaBloqueada(estado) {
        var texto = (estado || "").trim().toUpperCase();
        return texto === "B" || texto === "BL" || texto.indexOf("BLOQ") >= 0;
    }

    function actualizarCampoObservacionBloqueoEnEdicion(form, estado, textoObservacion) {
        var campo = form.querySelector("[name='observacionBloqueo']");
        if (!campo) return;
        var contenedor = campo.closest(".campo");
        if (habitacionEstaBloqueada(estado)) {
            if (contenedor) contenedor.style.display = "";
            campo.value = (textoObservacion || "").trim();
        } else {
            campo.value = "";
            if (contenedor) contenedor.style.display = "none";
        }
    }

    function alternarBloqueoHabitacion(fila) {
        if (!fila || !fila.id) return Promise.reject(new Error("Habitación no válida."));
        if (habitacionEstaBloqueada(fila.estado)) {
            return mid("alternarbloqueo", { id: fila.id }).then(function (respuesta) {
                if (dependencias.invalidarCatalogoHabitacion) dependencias.invalidarCatalogoHabitacion();
                var texto = (respuesta && respuesta.mensaje) || "Habitación desbloqueada.";
                dependencias.mostrarAviso(texto, "success");
                return refrescarFilaEnListado(fila.id, "habitaciones").catch(function () {
                    return recargarModuloVisible();
                });
            });
        }
        var form = document.createElement("form");
        form.className = "formulario formulario-bloqueo-habitacion";
        var aviso = document.createElement("p");
        aviso.textContent = "Indique el motivo del bloqueo (obligatorio, máximo 255 caracteres).";
        var label = document.createElement("label");
        label.className = "campo campo-ancho";
        var titulo = document.createElement("span");
        titulo.textContent = "Motivo de bloqueo *";
        var texto = document.createElement("textarea");
        texto.name = "observacionBloqueo";
        texto.required = true;
        texto.maxLength = 255;
        texto.rows = 4;
        var contador = document.createElement("small");
        contador.className = "bloqueo-contador-caracteres";
        function actualizarContador() {
            contador.textContent = texto.value.length + " / 255";
        }
        texto.addEventListener("input", actualizarContador);
        actualizarContador();
        label.append(titulo, texto, contador);
        var guardar = document.createElement("button");
        guardar.type = "submit";
        guardar.className = "boton-primario";
        guardar.textContent = "Bloquear habitación";
        form.append(aviso, label, guardar);
        form.addEventListener("submit", function (evento) {
            evento.preventDefault();
            if (!form.reportValidity()) return;
            guardar.disabled = true;
            mid("alternarbloqueo", { id: fila.id, observacionBloqueo: texto.value.trim() })
                .then(function (respuesta) {
                    if (dependencias.invalidarCatalogoHabitacion) dependencias.invalidarCatalogoHabitacion();
                    var aviso = (respuesta && respuesta.mensaje) || "Habitación bloqueada.";
                    dependencias.mostrarAviso(aviso, "success");
                    dependencias.cerrarPanel();
                    return refrescarFilaEnListado(fila.id, "habitaciones").catch(function () {
                        return recargarModuloVisible();
                    });
                })
                .catch(function (error) { dependencias.mostrarAviso(error.message, "error"); })
                .finally(function () { guardar.disabled = false; });
        });
        dependencias.abrirPanel("Bloquear habitación " + (fila.nombre || fila.id), form);
        return Promise.resolve();
    }

    function filtrosHabitaciones() {
        var catalogo = obtenerCatalogo() || { pabellones: [], modulos: [], estadosHabitacion: [] };
        return [
            dependencias.campo("pabellonId", "Pabellón", "select", dependencias.aOpcion(catalogo.pabellones)),
            dependencias.campo("moduloId", "Piso", "select", dependencias.aOpcion(catalogo.modulos)),
            dependencias.campo("estado", "Estado", "select", opcionesEstado(catalogo)),
            dependencias.campo("soloActivas", "Solo activas", "select", [
                { value: "1", text: "Sí" },
                { value: "0", text: "No (todas)" }
            ], { valor: "0" })
        ];
    }

    function filtrosBanos() {
        return [
            dependencias.campo("soloActivos", "Solo activos", "select", [
                { value: "1", text: "Sí" },
                { value: "0", text: "No (todos)" }
            ], { valor: "0" })
        ];
    }

    function filtrosTiposCama() {
        return [
            dependencias.campo("soloActivos", "Solo activos", "select", [
                { value: "1", text: "Sí" },
                { value: "0", text: "No (todos)" }
            ], { valor: "0" })
        ];
    }

    function filtros(modo) {
        if (modo === "banos") return filtrosBanos();
        if (modo === "tiposcama") return filtrosTiposCama();
        return filtrosHabitaciones();
    }

    function filtroInicial(modo) {
        if (modo === "banos" || modo === "tiposcama") return { soloActivos: 0 };
        return { soloActivas: 0 };
    }

    function buscarHabitaciones(filtro, enviarMid) {
        return mid("listar", {
            pabellonId: dependencias.numero(filtro.pabellonId) || null,
            moduloId: dependencias.numero(filtro.moduloId) || null,
            estado: filtro.estado || null,
            soloActivas: dependencias.numero(filtro.soloActivas) ?? 0
        }, enviarMid);
    }

    function buscarBanos(filtro, enviarMid) {
        return mid("listarbanos", {
            soloActivos: dependencias.numero(filtro.soloActivos) ?? 0
        }, enviarMid);
    }

    function buscarTiposCama(filtro, enviarMid) {
        return mid("listartiposcama", {
            soloActivos: dependencias.numero(filtro.soloActivos) ?? 0
        }, enviarMid);
    }

    function buscar(filtro, modo, enviarMid) {
        if (modo === "banos") return buscarBanos(filtro, enviarMid);
        if (modo === "tiposcama") return buscarTiposCama(filtro, enviarMid);
        return buscarHabitaciones(filtro, enviarMid);
    }

    function fechaCampo(valor) {
        if (!valor) return "";
        var s = String(valor);
        return s.length >= 10 ? s.substring(0, 10) : s;
    }

    function etiquetaTipoCama(fila) {
        return (fila.nombre || "") + " (" + (fila.anchoCm || 0) + " × " + (fila.largoCm || 0) + " cm)";
    }

    function opcionesTiposCamaDesdeFilas(filas) {
        return (filas || []).map(function (fila) {
            return { value: String(fila.id), text: etiquetaTipoCama(fila) };
        });
    }

    function opcionesTiposCama(catalogo) {
        return dependencias.aOpcion(catalogo.tiposCama || []);
    }

    /**
     * Obtiene las opciones de tipos de cama para un formulario, incluyendo la opción seleccionada aunque esté inactiva.
     * @param {Object} catalogo - El catálogo de tipos de cama.
     * @param {Object} cama - La cama seleccionada.
     * @returns {Promise<Array>} - Una promesa que resuelve con la lista de opciones de tipos de cama.
     */
    function opcionesTiposCamaParaFormulario(catalogo, cama) {
        var desdeCatalogo = opcionesTiposCama(catalogo);
        var promesa = desdeCatalogo.length
            ? Promise.resolve({ opciones: desdeCatalogo, filas: null })
            : mid("listartiposcama", { soloActivos: 1 }).then(function (resultado) {
                var filas = filasDeRespuesta(resultado);
                if (catalogo && filas.length) {
                    catalogo.tiposCama = filas.map(function (fila) {
                        return { id: fila.id, etiqueta: etiquetaTipoCama(fila), padreId: 0 };
                    });
                }
                return { opciones: opcionesTiposCamaDesdeFilas(filas), filas: filas };
            });
        return promesa.then(function (paquete) {
            var lista = paquete.opciones.slice();
            if (cama && cama.tipoCamaId && !lista.some(function (o) { return o.value === String(cama.tipoCamaId); })) {
                var texto = cama.tipoCamaNombre
                    ? cama.tipoCamaNombre + " (" + (cama.tipoCamaAnchoCm || "?") + " × " + (cama.tipoCamaLargoCm || "?") + " cm)"
                    : ("Tipo " + cama.tipoCamaId);
                lista.push({ value: String(cama.tipoCamaId), text: texto + " (inactivo)" });
            }
            return lista;
        });
    }

    function opcionesTiposInstalacion(catalogo) {
        return dependencias.aOpcion(catalogo.tiposInstalacion || []);
    }

    function filaHabitacion(fila) {
        var catalogo = obtenerCatalogo();
        return {
            acciones: fila,
            codigo: fila.nombre || "",
            grupoEmpresa: (fila.grupoEmpresa && String(fila.grupoEmpresa).trim()) ? fila.grupoEmpresa : "—",
            sexo: (fila.sexoEtiqueta && String(fila.sexoEtiqueta).trim())
                ? String(fila.sexoEtiqueta).trim()
                : etiquetaGeneroDesdeCodigo(fila.sexo, catalogo),
            bano: fila.banoNombre || "—",
            pabellon: fila.pabellonNombre || "",
            modulo: fila.moduloNombre || "",
            camas: fila.cantidadCamas,
            habilitadas: (fila.camasHabilitadas || 0) + " / " + (fila.cantidadCamas || 0),
            estadoHab: etiquetaEstadoHabitacionParaFila(fila, catalogo),
            activo: fila.isActive === false || fila.isActive === 0 ? "Inactivo" : "Activo",
            _fila: fila
        };
    }

    function filaBano(fila) {
        return {
            acciones: fila,
            id: fila.id,
            nombreFantasia: fila.codigoNombre || "",
            piso: fila.ubicacion || "",
            genero: etiquetaGeneroBano(fila.tipoSexo, obtenerCatalogo()),
            estado: fila.estado || "",
            habitaciones: fila.habitacionesVinculadas || 0,
            _fila: fila
        };
    }

    function filaTipoCama(fila) {
        var medidas = (fila.anchoCm || 0) + " × " + (fila.largoCm || 0) + " cm";
        return {
            acciones: fila,
            nombre: fila.nombre || "",
            medidas: medidas,
            camas: fila.camasVinculadas || 0,
            estado: fila.isActive ? "Activo" : "Inactivo",
            _fila: fila
        };
    }

    function fila(origen, modo) {
        if (modo === "banos") return filaBano(origen);
        if (modo === "tiposcama") return filaTipoCama(origen);
        return filaHabitacion(origen);
    }

    function columnaDatos(clave) {
        return { data: clave, render: renderizadorCeldaTruncada() };
    }

    function columnaAcciones(crearAcciones, modo) {
        return {
            data: "acciones",
            orderable: false,
            defaultContent: "",
            render: function () { return ""; },
            createdCell: function (td, cellData, rowData) {
                var registro = rowData && rowData._fila != null ? rowData : { _fila: cellData };
                td.replaceChildren(crearAcciones(registro, modo));
            }
        };
    }

    function columnas(modo, crearAcciones) {
        if (modo === "tiposcama") {
            return ["acciones", "nombre", "medidas", "camas", "estado"].map(function (clave) {
                if (clave !== "acciones") return columnaDatos(clave);
                return columnaAcciones(crearAcciones, modo);
            });
        }
        if (modo === "banos") {
            return ["acciones", "id", "nombreFantasia", "piso", "genero", "estado", "habitaciones"].map(function (clave) {
                if (clave !== "acciones") return columnaDatos(clave);
                return columnaAcciones(crearAcciones, modo);
            });
        }
        return ["acciones", "codigo", "grupoEmpresa", "sexo", "bano", "pabellon", "modulo", "camas", "habilitadas", "estadoHab", "activo"].map(function (clave) {
            if (clave !== "acciones") return columnaDatos(clave);
            return columnaAcciones(crearAcciones, modo);
        });
    }

    /**
     * Enlaza los selectores de pabellón y módulo en un formulario, actualizando las opciones de módulo según el pabellón seleccionado.
     * @param {HTMLFormElement} form - El formulario que contiene los selectores.
     * @param {Object} catalogo - El catálogo con los pabellones y módulos disponibles.
     * @param {string|number} pabellonInicial - El valor inicial del pabellón.
     * @param {string|number} moduloInicial - El valor inicial del módulo.
     */
    function enlazarPabellonModulo(form, catalogo, pabellonInicial, moduloInicial) {
        var pabellon = form.querySelector("[name='pabellonId']");
        var modulo = form.querySelector("[name='moduloId']");
        if (!pabellon || !modulo) return;
        function actualizarModulos() {
            var opciones = modulosDePabellon(catalogo, pabellon.value);
            modulo.replaceChildren(new Option("Seleccione", ""));
            opciones.forEach(function (op) {
                modulo.add(new Option(op.text, op.value));
            });
            if (moduloInicial && opciones.some(function (o) { return String(o.value) === String(moduloInicial); })) {
                modulo.value = String(moduloInicial);
            }
            dependencias.actualizarSelector(modulo);
        }
        pabellon.addEventListener("change", actualizarModulos);
        if (pabellonInicial) pabellon.value = String(pabellonInicial);
        dependencias.actualizarSelector(pabellon);
        actualizarModulos();
    }

    function abrirNuevaHabitacion() {
        dependencias.prepararCatalogo("habitaciones").then(function () {
            abrirFormularioHabitacion("crear", null);
        }).catch(function (error) { dependencias.mostrarAviso(error.message, "error"); });
    }

    function abrirEdicionHabitacion(fila) {
        abrirFormularioHabitacion("editar", fila);
    }

    function actualizarSelectBanosCompatible(form, sexoHabitacion, valorPreferido) {
        var select = form.querySelector("[name='banoId']");
        if (!select) return Promise.resolve();
        return mid("listarbanos", { soloActivos: 1, sexoHabitacion: sexoHabitacion || "" })
            .then(filasDeRespuesta)
            .then(function (filas) {
                var actual = valorPreferido != null ? String(valorPreferido) : select.value;
                select.replaceChildren();
                var vacio = document.createElement("option");
                vacio.value = "";
                vacio.textContent = "—";
                select.append(vacio);
                dependencias.aOpcion(filas.map(function (b) {
                    return {
                        id: b.id,
                        etiqueta: b.codigoNombre || b.CodigoNombre || ("Baño " + b.id)
                    };
                })).forEach(function (op) {
                    var opt = document.createElement("option");
                    opt.value = op.value;
                    opt.textContent = op.text;
                    select.append(opt);
                });
                if (actual && Array.from(select.options).some(function (o) { return o.value === actual; })) {
                    select.value = actual;
                } else {
                    select.value = "";
                }
                dependencias.actualizarSelector(select);
            });
    }

    /**
     * Abre el formulario de creación o edición de una habitación.
     * @param {string} opcion - La opción de formulario ("crear" o "editar").
     * @param {Object|null} fila - La fila de datos de la habitación a editar, o null para crear una nueva.
     */
    function abrirFormularioHabitacion(opcion, fila) {
        var catalogo = obtenerCatalogo() || { pabellones: [], modulos: [], sexos: [], estadosHabitacion: [], tiposInstalacion: [], banos: [] };
        var esAlta = opcion === "crear";
        var titulo = esAlta ? "Nueva habitación" : "Editar habitación";
        var estados = opcionesEstado(catalogo);
        var estadoDefecto = esAlta
            ? estadoDisponibleDefecto(catalogo)
            : (fila && fila.estado ? fila.estado : estadoDisponibleDefecto(catalogo));
        var camposUbicacion = [];
        var campoIdHab = dependencias.campoIdCreacion ? dependencias.campoIdCreacion(fila && fila.id) : null;
        if (campoIdHab) camposUbicacion.push(campoIdHab);
        camposUbicacion.push(
            dependencias.campo("pabellonId", "Pabellón", "select", dependencias.aOpcion(catalogo.pabellones), {
                requerido: true,
                valor: fila ? fila.pabellonId : ""
            }),
            dependencias.campo("moduloId", "Piso", "select", [], { requerido: true, valor: fila ? fila.moduloId : "" }),
            dependencias.campo("nombre", "Código / nombre", "text", [], { requerido: true, valor: fila ? fila.nombre : "" })
        );
        var seccionesFormulario = [
            dependencias.seccion("Ubicación", camposUbicacion),
            dependencias.seccion("Características", [
                dependencias.campo("sexo", "Género", "select", opcionesSexo(catalogo), {
                    requerido: true,
                    valor: fila ? valorSexoParaFormulario(fila.sexo, catalogo) : ""
                }),
                dependencias.campo("tipoInstalacionId", "Tipo de alojamiento", "select", opcionesTiposInstalacion(catalogo), {
                    requerido: true,
                    valor: fila && fila.tipoInstalacionId ? fila.tipoInstalacionId : ""
                }),
                dependencias.campo("banoId", "Baño", "select", [{ value: "", text: "—" }], { valor: fila && fila.banoId ? fila.banoId : "" }),
                dependencias.campo("cantidadCamas", "N° camas", "number", [], { requerido: true, valor: fila ? fila.cantidadCamas : 1 }),
                dependencias.campo("estado", "Estado habitación", "select", estados, {
                    sinVacio: estados.length > 0,
                    valor: estadoDefecto,
                    deshabilitado: true,
                    soloLectura: true
                }),
                !esAlta
                    ? dependencias.campo("observacionBloqueo", "Motivo de bloqueo", "textarea", [], {
                        soloLectura: true,
                        ancho: true,
                        valor: ""
                    })
                    : null
            ].filter(Boolean))
        ];
        var form = dependencias.formulario(seccionesFormulario, "Guardar", true, function (datos) {
            var flagsUso = esAlta
                ? { isReservable: true, usoPorTurnos: false, usoExclusivo: false }
                : {
                    isReservable: !fila || fila.isReservable !== false,
                    usoPorTurnos: !!(fila && fila.permiteUsoPorTurnos),
                    usoExclusivo: !!(fila && fila.permiteUsoExclusivo)
                };
            var payload = {
                opcion: opcion,
                id: fila ? fila.id : 0,
                moduloId: dependencias.numero(datos.moduloId),
                nombre: (datos.nombre || "").trim(),
                sexo: datos.sexo,
                tipoInstalacionId: dependencias.numero(datos.tipoInstalacionId),
                banoId: dependencias.numero(datos.banoId) || null,
                cantidadCamas: dependencias.numero(datos.cantidadCamas) || 1,
                estado: esAlta ? estadoDisponibleDefecto(catalogo) : (fila ? fila.estado : estadoDisponibleDefecto(catalogo)),
                isReservable: flagsUso.isReservable,
                usoPorTurnos: flagsUso.usoPorTurnos,
                usoExclusivo: flagsUso.usoExclusivo,
                minutosMin: 0,
                tiempoHigienizacionMin: 0
            };
            return mid(opcion, payload).then(function (resultado) {
                if (dependencias.invalidarCatalogoHabitacion) dependencias.invalidarCatalogoHabitacion();
                var id = fila ? fila.id : (resultado && resultado.id);
                return refrescarFilaEnListado(id, "habitaciones");
            }).then(function () {
                dependencias.mostrarAviso("Habitación guardada.", "success");
            });
        });
        if (esAlta) {
            enlazarPabellonModulo(form, catalogo, null, null);
        }
        var sexoCampo = form.querySelector("[name='sexo']");
        function sincronizarBanosCompatibles(valorBano) {
            var sexo = sexoCampo ? sexoCampo.value : (fila ? fila.sexo : "");
            var preferido = valorBano != null ? valorBano : (fila && fila.banoId ? fila.banoId : "");
            return actualizarSelectBanosCompatible(form, sexo, preferido);
        }
        if (sexoCampo) {
            sexoCampo.addEventListener("change", function () {
                sincronizarBanosCompatibles("").catch(function (error) {
                    dependencias.mostrarAviso(error.message, "error");
                });
            });
        }
        sincronizarBanosCompatibles(fila && fila.banoId ? fila.banoId : "").catch(function (error) {
            dependencias.mostrarAviso(error.message, "error");
        });
        if (!esAlta && fila) {
            mid("obtener", { id: fila.id }).then(function (det) {
                enlazarPabellonModulo(
                    form,
                    catalogo,
                    det.pabellonId || fila.pabellonId || null,
                    det.moduloId || fila.moduloId || null);
                if (det.banoId) {
                    sincronizarBanosCompatibles(det.banoId).catch(function () { });
                }
                if (det.tipoInstalacionId) {
                    var tipoAloj = form.querySelector("[name='tipoInstalacionId']");
                    if (tipoAloj) {
                        tipoAloj.value = String(det.tipoInstalacionId);
                        dependencias.actualizarSelector(tipoAloj);
                    }
                }
                var estadoCampo = form.querySelector("[name='estado']");
                if (estadoCampo && det.estado) {
                    estadoCampo.value = det.estado;
                    dependencias.actualizarSelector(estadoCampo);
                }
                actualizarCampoObservacionBloqueoEnEdicion(form, det.estado, det.observacionBloqueo);
            }).catch(function () { });
        }
        if (!esAlta && fila) {
            actualizarCampoObservacionBloqueoEnEdicion(form, fila.estado, null);
        }
        var inputCamas = form.querySelector("[name='cantidadCamas']");
        if (inputCamas) {
            inputCamas.type = "hidden";
            var contenedorCamas = inputCamas.closest(".campo");
            if (contenedorCamas) {
                var leyendaCamas = contenedorCamas.querySelector("span");
                if (leyendaCamas) leyendaCamas.textContent = "N° camas *";
                montarCantidadCamasRadios(contenedorCamas, {
                    valorInicial: fila ? fila.cantidadCamas : 1,
                    inputOculto: inputCamas
                });
            }
        }
        dependencias.abrirPanel(titulo, form);
    }

    function abrirNuevoBano() {
        abrirFormularioBano("crearbano", null);
    }

    function abrirEdicionBano(fila) {
        abrirFormularioBano("editarbano", fila);
    }

    function abrirFormularioBano(opcion, fila) {
        var esAlta = opcion === "crearbano";
        var titulo = esAlta ? "Nuevo baño" : "Editar baño";
        var camposBano = [];
        var campoIdBano = dependencias.campoIdCreacion ? dependencias.campoIdCreacion(fila && fila.id) : null;
        if (campoIdBano) camposBano.push(campoIdBano);
        camposBano.push(
                dependencias.campo("codigoNombre", "Nombre fantasía", "text", [], { requerido: true, valor: fila ? fila.codigoNombre : "" }),
                dependencias.campo("ubicacion", "Piso", "text", [], { requerido: true, valor: fila ? fila.ubicacion : "" }),
                dependencias.campo("tipoSexo", "Género", "select", opcionesTipoSexoBano(), {
                    requerido: true,
                    sinVacio: true,
                    valor: tipoSexoBanoParaFormulario(fila ? fila.tipoSexo : "MIXTO")
                })
        );
        var form = dependencias.formulario([
            dependencias.seccion("", camposBano)
        ], "Guardar", true, function (datos) {
            return mid(opcion, {
                id: fila ? fila.id : 0,
                codigoNombre: (datos.codigoNombre || "").trim(),
                ubicacion: (datos.ubicacion || "").trim(),
                tipoSexo: datos.tipoSexo
            }).then(function (resultado) {
                if (dependencias.invalidarCatalogoHabitacion) dependencias.invalidarCatalogoHabitacion();
                var id = fila ? fila.id : (resultado && resultado.id);
                return refrescarFilaEnListado(id, "banos");
            }).then(function () {
                dependencias.mostrarAviso("Baño guardado.", "success");
            });
        });
        dependencias.abrirPanel(titulo, form);
    }

    function inactivarHabitacion(id) {
        return mid("inactivar", { id: id }).then(function () {
            if (dependencias.invalidarCatalogoHabitacion) dependencias.invalidarCatalogoHabitacion();
            return refrescarFilaEnListado(id, "habitaciones");
        }).then(function () {
            dependencias.mostrarAviso("Habitación inactivada.", "success");
        });
    }

    function activarHabitacion(id) {
        return mid("activar", { id: id }).then(function () {
            if (dependencias.invalidarCatalogoHabitacion) dependencias.invalidarCatalogoHabitacion();
            return refrescarFilaEnListado(id, "habitaciones");
        }).then(function () {
            dependencias.mostrarAviso("Habitación activada.", "success");
        });
    }

    function inactivarBano(id) {
        return mid("inactivarbano", { id: id }).then(function () {
            if (dependencias.invalidarCatalogoHabitacion) dependencias.invalidarCatalogoHabitacion();
            return refrescarFilaEnListado(id, "banos");
        }).then(function () {
            dependencias.mostrarAviso("Baño inactivado.", "success");
        });
    }

    function activarBano(id) {
        return mid("activarbano", { id: id }).then(function () {
            if (dependencias.invalidarCatalogoHabitacion) dependencias.invalidarCatalogoHabitacion();
            return refrescarFilaEnListado(id, "banos");
        }).then(function () {
            dependencias.mostrarAviso("Baño activado.", "success");
        });
    }

    function banoEstaActivo(fila) {
        var estadoActivo = String(fila.estado || "").toUpperCase() === "ACTIVO";
        if (fila.isActive === true || fila.isActive === 1) return true;
        if (fila.isActive === false || fila.isActive === 0) return estadoActivo;
        return estadoActivo;
    }

    function alternarEstadoBano(fila) {
        if (banoEstaActivo(fila)) return inactivarBano(fila.id);
        return activarBano(fila.id);
    }

    function tipoCamaEstaActivo(fila) {
        return fila.isActive === true || fila.isActive === 1;
    }

    function debeOcultarPorFiltro(nodo, modo, fila) {
        var f = nodo._filtro || {};
        if (modo === "habitaciones") {
            var soloActivas = dependencias.numero(f.soloActivas);
            if (soloActivas === 1 && (fila.isActive === false || fila.isActive === 0)) return true;
        }
        if (modo === "banos") {
            var soloActivos = dependencias.numero(f.soloActivos);
            if (soloActivos === 1 && !banoEstaActivo(fila)) return true;
        }
        if (modo === "tiposcama") {
            var soloTipos = dependencias.numero(f.soloActivos);
            if (soloTipos === 1 && !tipoCamaEstaActivo(fila)) return true;
        }
        return false;
    }

    function obtenerFilaListado(id, modo) {
        if (modo === "habitaciones") {
            return mid("listar", {
                habitacionId: id,
                soloActivas: 0,
                pabellonId: 0,
                moduloId: 0
            }).then(filasDeRespuesta).then(function (filas) { return filas[0] || null; });
        }
        if (modo === "banos") {
            return mid("listarbanos", { banoId: id, soloActivos: 0 }).then(filasDeRespuesta).then(function (filas) {
                return filas[0] || null;
            });
        }
        if (modo === "tiposcama") {
            return mid("listartiposcama", { tipoCamaId: id, soloActivos: 0 }).then(filasDeRespuesta).then(function (filas) {
                return filas[0] || null;
            });
        }
        return Promise.resolve(null);
    }

    function refrescarFilaEnListado(id, modo) {
        var ctx = contextoListadoVisible();
        if (!ctx || ctx.modo !== modo || !sincronizacionListado) {
            return recargarModuloVisible();
        }
        return obtenerFilaListado(id, modo).then(function (fila) {
            if (!fila || debeOcultarPorFiltro(ctx.nodo, modo, fila)) {
                sincronizacionListado.quitarFila(ctx.nodo, id);
                return;
            }
            sincronizacionListado.sincronizarFila(ctx.nodo, id, fila, modo);
        }).catch(function () {
            return recargarModuloVisible();
        });
    }

    function abrirNuevoTipoCama() {
        abrirFormularioTipoCama("creartipocama", null);
    }

    function abrirEdicionTipoCama(fila) {
        abrirFormularioTipoCama("editartipocama", fila);
    }

    function abrirFormularioTipoCama(opcion, fila) {
        var esAlta = opcion === "creartipocama";
        var titulo = esAlta ? "Nuevo tipo de cama" : "Editar tipo de cama";
        var camposTipo = [];
        var campoIdTipo = dependencias.campoIdCreacion ? dependencias.campoIdCreacion(fila && fila.id) : null;
        if (campoIdTipo) camposTipo.push(campoIdTipo);
        camposTipo.push(
                dependencias.campo("nombre", "Nombre (ej. 1 plaza)", "text", [], {
                    requerido: true,
                    valor: fila ? fila.nombre : ""
                }),
                dependencias.campo("anchoCm", "Ancho (cm)", "number", [], {
                    requerido: true,
                    valor: fila ? fila.anchoCm : ""
                }),
                dependencias.campo("largoCm", "Largo (cm)", "number", [], {
                    requerido: true,
                    valor: fila ? fila.largoCm : ""
                })
        );
        var form = dependencias.formulario([
            dependencias.seccion("", camposTipo)
        ], "Guardar", true, function (datos) {
            return mid(opcion, {
                id: fila ? fila.id : 0,
                nombre: (datos.nombre || "").trim(),
                anchoCm: dependencias.numero(datos.anchoCm),
                largoCm: dependencias.numero(datos.largoCm)
            }).then(function (resultado) {
                if (dependencias.invalidarCatalogoHabitacion) dependencias.invalidarCatalogoHabitacion();
                var id = fila ? fila.id : (resultado && resultado.id);
                return refrescarFilaEnListado(id, "tiposcama");
            }).then(function () {
                dependencias.mostrarAviso("Tipo de cama guardado.", "success");
            });
        });
        dependencias.abrirPanel(titulo, form);
    }

    function inactivarTipoCama(id) {
        return mid("inactivartipocama", { id: id }).then(function () {
            if (dependencias.invalidarCatalogoHabitacion) dependencias.invalidarCatalogoHabitacion();
            return refrescarFilaEnListado(id, "tiposcama");
        }).then(function () {
            dependencias.mostrarAviso("Tipo de cama inactivado.", "success");
        });
    }

    function activarTipoCama(id) {
        return mid("activartipocama", { id: id }).then(function () {
            if (dependencias.invalidarCatalogoHabitacion) dependencias.invalidarCatalogoHabitacion();
            return refrescarFilaEnListado(id, "tiposcama");
        }).then(function () {
            dependencias.mostrarAviso("Tipo de cama activado.", "success");
        });
    }

    function alternarEstadoTipoCama(fila) {
        if (tipoCamaEstaActivo(fila)) return inactivarTipoCama(fila.id);
        return activarTipoCama(fila.id);
    }

    function camaPlazaActiva(cama) {
        return !(cama.isActive === false || cama.isActive === 0);
    }

    function guardarEstadoPlaza(habitacion, cama, activa) {
        return mid("guardarcama", {
            id: cama.id,
            habitacionId: habitacion.id,
            codigoCama: (cama.codigoCama || "").trim(),
            tipoCamaId: cama.tipoCamaId || null,
            habilitada: activa,
            inactivo: !activa,
            orden: cama.orden || 0
        }).then(function () {
            return refrescarFilaEnListado(habitacion.id, "habitaciones").then(function () {
                return abrirCamasHabitacion(habitacion);
            });
        });
    }

    function crearInterruptorPlaza(etiqueta, activa, alCambiar) {
        var envoltorio = document.createElement("label");
        envoltorio.className = "campo campo-interruptor plaza-cama-interruptor";
        var texto = document.createElement("span");
        texto.textContent = etiqueta;
        var input = document.createElement("input");
        input.type = "checkbox";
        input.setAttribute("role", "switch");
        input.checked = activa;
        input.addEventListener("change", function () {
            var nuevo = input.checked;
            input.disabled = true;
            alCambiar(nuevo).catch(function (error) {
                input.checked = !nuevo;
                dependencias.mostrarAviso(error.message, "error");
            }).finally(function () {
                input.disabled = false;
            });
        });
        envoltorio.append(texto, input);
        return envoltorio;
    }

    function abrirCamasHabitacion(fila) {
        dependencias.prepararCatalogo("habitaciones").then(function () {
            var catalogo = obtenerCatalogo() || { tiposCama: [] };
            return mid("listarcamas", { habitacionId: fila.id, soloActivas: 0 }).then(function (resultado) {
                var camas = (resultado.filas || []).slice().sort(function (a, b) {
                    var da = camaPlazaActiva(a) ? 0 : 1;
                    var db = camaPlazaActiva(b) ? 0 : 1;
                    if (da !== db) return da - db;
                    return (a.orden || 0) - (b.orden || 0);
                });
                var contenedor = document.createElement("div");
                contenedor.className = "panel-camas-habitacion";
                var tituloHab = document.createElement("p");
                tituloHab.textContent = "Habitación " + (fila.nombre || fila.id) + " — plazas (activas e inactivas)";
                contenedor.appendChild(tituloHab);
                if (!camas.length) {
                    var vacio = document.createElement("p");
                    vacio.textContent = "No hay plazas. Guarde la habitación con N° camas para generarlas.";
                    contenedor.appendChild(vacio);
                }
                camas.forEach(function (cama) {
                    var activa = camaPlazaActiva(cama);
                    var tarjeta = document.createElement("div");
                    tarjeta.className = "tarjeta-cama" + (activa ? " tarjeta-cama-activa" : " tarjeta-cama-inactiva");
                    var cuerpo = document.createElement("div");
                    cuerpo.className = "tarjeta-cama-cuerpo";
                    var resumen = document.createElement("p");
                    var tipo = cama.tipoCamaNombre
                        ? cama.tipoCamaNombre + " (" + (cama.tipoCamaAnchoCm || "?") + "×" + (cama.tipoCamaLargoCm || "?") + " cm)"
                        : "Sin tipo asignado";
                    resumen.textContent = (cama.codigoCama || "Cama") + " — " + tipo;
                    cuerpo.appendChild(resumen);
                    var estado = document.createElement("span");
                    estado.className = activa ? "plaza-estado plaza-estado-activa" : "plaza-estado plaza-estado-inactiva";
                    estado.textContent = activa ? "Activa" : "Inactiva";
                    cuerpo.appendChild(estado);
                    tarjeta.appendChild(cuerpo);
                    var acciones = document.createElement("div");
                    acciones.className = "tarjeta-cama-acciones";
                    if (activa) {
                        acciones.appendChild(crearInterruptorPlaza("Activa", true, function (encendido) {
                            if (encendido) return Promise.resolve();
                            return guardarEstadoPlaza(fila, cama, false).then(function () {
                                dependencias.mostrarAviso("Plaza desactivada.", "success");
                            });
                        }));
                        var editar = dependencias.boton
                            ? dependencias.boton("Editar", "accion-fila", function () {
                                abrirFormularioCama(fila, cama, catalogo);
                            })
                            : null;
                        if (editar) acciones.appendChild(editar);
                    } else {
                        var activar = dependencias.boton
                            ? dependencias.boton("Activar", "boton-primario", function () {
                                activar.disabled = true;
                                guardarEstadoPlaza(fila, cama, true).then(function () {
                                    dependencias.mostrarAviso("Plaza activada.", "success");
                                }).catch(function (error) {
                                    dependencias.mostrarAviso(error.message, "error");
                                }).finally(function () {
                                    activar.disabled = false;
                                });
                            })
                            : null;
                        if (activar) acciones.appendChild(activar);
                    }
                    tarjeta.appendChild(acciones);
                    contenedor.appendChild(tarjeta);
                });
                dependencias.abrirPanel("Camas de la habitación", contenedor);
            });
        }).catch(function (error) { dependencias.mostrarAviso(error.message, "error"); });
    }

    function abrirFormularioCama(habitacion, cama, catalogo) {
        opcionesTiposCamaParaFormulario(catalogo, cama).then(function (tiposOpts) {
            var form = dependencias.formulario([
                dependencias.seccion("Plaza", [
                    dependencias.campo("codigoCama", "Código", "text", [], {
                        requerido: true,
                        valor: cama.codigoCama || ""
                    }),
                    dependencias.campo("tipoCamaId", "Tipo de cama", "select", tiposOpts, {
                        valor: cama.tipoCamaId ? String(cama.tipoCamaId) : ""
                    }),
                    dependencias.campo("estado", "Plaza activa", "checkbox", [], {
                        interruptor: true,
                        valor: camaPlazaActiva(cama) && cama.habilitada !== false && cama.habilitada !== 0
                    })
                ])
            ], "Guardar", true, function (datos) {
                return mid("guardarcama", {
                    id: cama.id,
                    habitacionId: habitacion.id,
                    codigoCama: (datos.codigoCama || "").trim(),
                    tipoCamaId: dependencias.numero(datos.tipoCamaId) || null,
                    habilitada: !!datos.estado,
                    inactivo: !datos.estado,
                    orden: cama.orden || 0
                }).then(function () {
                    dependencias.mostrarAviso("Cama guardada.", "success");
                    return refrescarFilaEnListado(habitacion.id, "habitaciones").then(function () {
                        return abrirCamasHabitacion(habitacion);
                    });
                });
            });
            dependencias.abrirPanel("Editar cama — " + (habitacion.nombre || ""), form);
        }).catch(function (error) {
            dependencias.mostrarAviso(error.message, "error");
        });
    }

  function pintarResultadoImportacion(contenedor, datos) {
        contenedor.replaceChildren();
        var rechazadas = (datos.filas || []).filter(function (fila) { return !fila.procesada; });
        var titulo = document.createElement("h3");
        titulo.textContent = "Resultado de la importación";
        var resumen = document.createElement("dl");
        resumen.className = "importacion-resumen";
        [
            ["Total de filas", datos.filas.length],
            ["Procesadas", datos.filas.length - rechazadas.length],
            ["No procesadas", rechazadas.length]
        ].forEach(function (dato) {
            var tarjeta = document.createElement("div");
            var etiqueta = document.createElement("dt");
            var cantidad = document.createElement("dd");
            etiqueta.textContent = dato[0];
            cantidad.textContent = dato[1];
            tarjeta.append(etiqueta, cantidad);
            resumen.append(tarjeta);
        });
        contenedor.append(titulo, resumen);
        if (!rechazadas.length) {
            var completo = document.createElement("p");
            completo.className = "importacion-completa";
            completo.textContent = "No hay filas pendientes de revisión.";
            contenedor.append(completo);
            return;
        }
        dependencias.mostrarAviso("Hay filas de la importación pendientes de revisión.", "error");
        var subtitulo = document.createElement("h4");
        subtitulo.textContent = "Detalle de filas no procesadas";
        var lista = document.createElement("ol");
        lista.className = "importacion-errores";
        rechazadas.forEach(function (x) {
            var item = document.createElement("li");
            var fila = document.createElement("span");
            fila.className = "importacion-fila";
            fila.textContent = "Fila " + x.numeroFila;
            var mensaje = document.createElement("span");
            mensaje.textContent = x.mensaje;
            item.append(fila, mensaje);
            lista.append(item);
        });
        contenedor.append(subtitulo, lista);
    }

    function abrirImportacionCamas() {
        var form = document.querySelector("form[data-formulario='importacion-camas']");
        if (!form) {
            dependencias.mostrarAviso("No se encontró el formulario de importación en la página.", "error");
            return;
        }
        var clon = form.cloneNode(true);
        clon.hidden = false;
        clon.removeAttribute("aria-hidden");
        var resultado = clon.querySelector(".importacion-resultado");
        var importar = clon.querySelector("button[type='submit']");
        clon.querySelector("[data-accion='cerrar-panel']").addEventListener("click", dependencias.cerrarPanel);
        clon.addEventListener("submit", function (evento) {
            evento.preventDefault();
            if (!clon.reportValidity()) return;
            var archivoInput = clon.querySelector("input[name='archivo']");
            if (!archivoInput.files[0]) return;
            importar.disabled = true;
            resultado.replaceChildren();
            dependencias.enviarArchivo(rutaMid, archivoInput.files[0], {}).then(function (info) {
                var datos = info.registros || info;
                pintarResultadoImportacion(resultado, datos);
                var activo = document.querySelector(".modulo.modulo-habitaciones:not([hidden])");
                if (activo) dependencias.cargar(activo.dataset.id, recargaSinBloqueo);
            }).catch(function (error) {
                dependencias.mostrarAviso(error.message, "error");
            }).finally(function () { importar.disabled = false; });
        });
        dependencias.abrirPanel("Carga masiva de camas", clon);
    }

    return {
        filtros: filtros,
        filtroInicial: filtroInicial,
        buscar: buscar,
        fila: fila,
        columnas: columnas,
        abrirNuevaHabitacion: abrirNuevaHabitacion,
        abrirNuevoBano: abrirNuevoBano,
        abrirEdicionHabitacion: abrirEdicionHabitacion,
        abrirEdicionBano: abrirEdicionBano,
        inactivarHabitacion: inactivarHabitacion,
        activarHabitacion: activarHabitacion,
        inactivarBano: inactivarBano,
        activarBano: activarBano,
        alternarEstadoBano: alternarEstadoBano,
        abrirNuevoTipoCama: abrirNuevoTipoCama,
        abrirEdicionTipoCama: abrirEdicionTipoCama,
        alternarEstadoTipoCama: alternarEstadoTipoCama,
        abrirCamasHabitacion: abrirCamasHabitacion,
        abrirImportacionCamas: abrirImportacionCamas,
        enlazarSincronizacionListado: enlazarSincronizacionListado,
        enlazarFiltros: enlazarFiltrosHabitaciones,
        sincronizarFiltros: sincronizarFiltrosHabitaciones,
        alternarBloqueoHabitacion: alternarBloqueoHabitacion,
        habitacionEstaBloqueada: habitacionEstaBloqueada
    };
}