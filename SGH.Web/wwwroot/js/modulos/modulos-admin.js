import { renderizadorCeldaTruncada } from "../core/celda-truncada.js";

var RUTA_MID = "/Configuracion/Mid/MidModulos.cs";
var catalogoFormulario = null;

export function crearModulosAdmin(dependencias) {
    function poblarSelect(select, opciones, vacio) {
        if (!select) return;
        if (dependencias.llenarSelect) dependencias.llenarSelect(select, opciones, vacio);
        else dependencias.actualizarSelector(select, opciones, vacio);
        dependencias.actualizarSelector(select);
    }

    function mid(opcion, datos, enviarMid) {
        var enviar = enviarMid || dependencias.enviar;
        return enviar(RUTA_MID, Object.assign({ opcion: opcion }, datos || {}));
    }

    function filtroInicial() {
        return { campamentoId: "", pabellonId: "", tipoModuloId: "", nombre: "", incluirInactivas: false };
    }

    function filtros() {
        return [];
    }

    function cargarCatalogo() {
        if (catalogoFormulario) return Promise.resolve(catalogoFormulario);
        return mid("catalogo").then(function (data) {
            catalogoFormulario = data || { campamentos: [], tiposModulo: [] };
            return catalogoFormulario;
        });
    }

    function cargarPabellones(campamentoId) {
        var id = campamentoId ? parseInt(campamentoId, 10) : 0;
        return mid("pabellones", { campamentoId: id }).then(function (resp) {
            return Array.isArray(resp) ? resp : [];
        });
    }

    function opcionesCampamento(detalle) {
        var filas = (catalogoFormulario && catalogoFormulario.campamentos || []).slice();
        if (detalle && detalle.campamentoId > 0) {
            var idCamp = detalle.campamentoId;
            if (!filas.some(function (c) { return Number(c.id) === Number(idCamp); })) {
                filas.push({
                    id: idCamp,
                    nombre: detalle.campamentoNombre || ""
                });
            }
        }
        return dependencias.aOpcion(filas.map(function (c) {
            return { id: c.id, etiqueta: c.nombre };
        }));
    }

    function opcionesTipoModulo(detalle) {
        var filas = (catalogoFormulario && catalogoFormulario.tiposModulo || []).slice();
        if (detalle && detalle.tipoModuloId > 0) {
            var idTipo = detalle.tipoModuloId;
            if (!filas.some(function (t) { return Number(t.id) === Number(idTipo); })) {
                filas.push({
                    id: idTipo,
                    nombre: detalle.tipoModuloNombre || ""
                });
            }
        }
        return dependencias.aOpcion(filas.map(function (t) {
            return { id: t.id, etiqueta: t.nombre };
        }));
    }

    function opcionesPabellon(pabellones, detalle) {
        var filas = (pabellones || []).slice();
        if (detalle && detalle.pabellonId > 0) {
            var idPab = detalle.pabellonId;
            if (!filas.some(function (p) { return Number(p.id) === Number(idPab); })) {
                filas.push({
                    id: idPab,
                    nombre: detalle.pabellonNombre || "",
                    campamentoId: detalle.campamentoId
                });
            }
        }
        return dependencias.aOpcion(filas.map(function (p) {
            return { id: p.id, etiqueta: p.nombre };
        }));
    }

    function payloadCampamento(filtro) {
        if (filtro.campamentoId === "0") return { todosCampamentos: true };
        if (filtro.campamentoId) {
            return { campamentoId: parseInt(filtro.campamentoId, 10) };
        }
        return {};
    }

    function buscar(filtro, enviarMid) {
        var pabellon = filtro.pabellonId ? parseInt(filtro.pabellonId, 10) : null;
        var tipo = filtro.tipoModuloId ? parseInt(filtro.tipoModuloId, 10) : null;
        var payload = Object.assign({
            nombre: filtro.nombre || "",
            tipoModuloId: tipo,
            incluirInactivas: !!filtro.incluirInactivas
        }, payloadCampamento(filtro));
        if (pabellon) payload.pabellonId = pabellon;
        return mid("listar", payload, enviarMid).then(function (resp) {
            return Array.isArray(resp) ? resp : (resp && resp.filas) || resp || [];
        });
    }

    function fusionarDetalle(obtener, filaLista) {
        return Object.assign({}, filaLista || {}, obtener || {});
    }

    function fila(origen) {
        return {
            acciones: origen,
            nombre: origen.nombre || "",
            pabellon: origen.pabellonNombre || "",
            campamento: origen.campamentoNombre || "",
            tipo: origen.tipoModuloNombre || "",
            activo: origen.isActive === false ? "No" : "Sí",
            _fila: origen
        };
    }

    function columnas() {
        return ["acciones", "nombre", "pabellon", "campamento", "tipo", "activo"].map(function (clave) {
            if (clave !== "acciones") return { data: clave, render: renderizadorCeldaTruncada() };
            return {
                data: "acciones",
                orderable: false,
                defaultContent: "",
                render: function () { return ""; },
                createdCell: function (td, _cell, rowData) {
                    var registro = rowData && rowData._fila != null ? rowData._fila : rowData;
                    var contenedor = document.createElement("div");
                    contenedor.className = "celda-acciones";
                    var editar = document.createElement("button");
                    editar.type = "button";
                    editar.className = "boton-secundario";
                    editar.textContent = "Editar";
                    editar.addEventListener("click", function () {
                        if (registro && registro.id != null) abrirEdicion(registro.id, registro);
                    });
                    var eliminar = document.createElement("button");
                    eliminar.type = "button";
                    eliminar.className = "boton-secundario";
                    eliminar.textContent = "Desactivar";
                    eliminar.addEventListener("click", function () {
                        if (registro && registro.id != null) desactivarModulo(registro.id, registro.nombre);
                    });
                    contenedor.append(editar, eliminar);
                    td.replaceChildren(contenedor);
                }
            };
        });
    }

    function opcionesCampamentoFiltro() {
        var extras = dependencias.aOpcion([
            { id: "", etiqueta: "Campamento en sesión" },
            { id: "0", etiqueta: "Todos (minera)" }
        ]);
        return extras.concat(opcionesCampamento());
    }

    function enlazarCascadaPabellon(form, detalle, campamentoInicial) {
        var selCamp = form.querySelector("[name='campamentoFiltroPabellon']");
        var selPab = form.querySelector("[name='pabellonId']");
        if (!selCamp || !selPab) return Promise.resolve();

        function refrescarPabellones() {
            return cargarPabellones(selCamp.value).then(function (pabellones) {
                poblarSelect(selPab, opcionesPabellon(pabellones, detalle), "Seleccione");
                if (detalle && detalle.pabellonId > 0) {
                    selPab.value = String(detalle.pabellonId);
                }
                dependencias.actualizarSelector(selPab);
            });
        }

        selCamp.addEventListener("change", function () {
            refrescarPabellones().catch(function (err) {
                dependencias.mostrarAviso(err && err.message ? err.message : "No se pudieron cargar pabellones.", "error");
            });
        });

        if (campamentoInicial) selCamp.value = String(campamentoInicial);
        return refrescarPabellones();
    }

    function enlazarFiltrosModulo(form) {
        return cargarCatalogo().then(function () {
            var selCamp = form.querySelector("[name='campamentoId']");
            var selPab = form.querySelector("[name='pabellonId']");
            var selTipo = form.querySelector("[name='tipoModuloId']");
            if (selCamp) poblarSelect(selCamp, opcionesCampamentoFiltro(), false);
            if (selTipo) poblarSelect(selTipo, opcionesTipoModulo(), "Todos");
            if (selCamp && selPab) {
                selCamp.addEventListener("change", function () {
                    var camp = selCamp.value === "0" || selCamp.value === "" ? 0 : parseInt(selCamp.value, 10);
                    cargarPabellones(camp).then(function (pabellones) {
                        poblarSelect(selPab, opcionesPabellon(pabellones, null), "Todos");
                    });
                });
                var campIni = selCamp.value === "0" || selCamp.value === "" ? 0 : parseInt(selCamp.value, 10);
                return cargarPabellones(campIni).then(function (pabellones) {
                    poblarSelect(selPab, opcionesPabellon(pabellones, null), "Todos");
                    dependencias.inicializarSelectores(form);
                });
            }
            dependencias.inicializarSelectores(form);
        }).catch(function (err) {
            dependencias.mostrarAviso(err && err.message ? err.message : "No se pudieron cargar los filtros.", "error");
            throw err;
        });
    }

    function abrirFormulario(detalle) {
        var esEdicion = !!detalle;
        cargarCatalogo().then(function () {
            var campamentoIni = esEdicion && detalle.campamentoId > 0 ? detalle.campamentoId : "";
            var secciones = [
                dependencias.seccion("Datos", [
                    dependencias.campo("id", "", "hidden", [], {
                        valor: esEdicion && detalle.id != null ? String(detalle.id) : ""
                    }),
                    dependencias.campo("campamentoFiltroPabellon", "Campamento", "select", opcionesCampamento(esEdicion ? detalle : null), {
                        requerido: true,
                        sinVacio: true,
                        busqueda: true,
                        valor: campamentoIni ? String(campamentoIni) : ""
                    }),
                    dependencias.campo("pabellonId", "Pabellón", "select", [], {
                        requerido: true,
                        sinVacio: true,
                        busqueda: true,
                        valor: esEdicion && detalle.pabellonId > 0 ? String(detalle.pabellonId) : ""
                    }),
                    dependencias.campo("nombre", "Nombre", "text", [], {
                        requerido: true,
                        valor: esEdicion ? detalle.nombre || "" : ""
                    }),
                    dependencias.campo("observacion", "Observación", "textarea", [], {
                        valor: esEdicion ? detalle.observacion || "" : ""
                    }),
                    dependencias.campo("inactivo", "Inactivo", "checkbox", [], {
                        interruptor: true,
                        valor: esEdicion ? detalle.isActive === false : false
                    })
                ])
            ];
            var form = dependencias.formulario(secciones, "Guardar", !esEdicion, function (datos) {
                var id = datos.id ? parseInt(datos.id, 10) : 0;
                return mid(esEdicion ? "editar" : "crear", {
                    id: esEdicion ? id : undefined,
                    nombre: datos.nombre,
                    pabellonId: parseInt(datos.pabellonId, 10),
                    observacion: datos.observacion || "",
                    inactivo: datos.inactivo === true
                }).then(function () {
                    dependencias.mostrarAviso(esEdicion ? "Módulo actualizado." : "Módulo creado.", "success");
                    return dependencias.cargar("modulos", { bloquearPantalla: false, avisarConteoFilas: false });
                });
            });
            dependencias.inicializarSelectores(form);
            enlazarCascadaPabellon(form, esEdicion ? detalle : null, campamentoIni).then(function () {
                dependencias.abrirPanel(esEdicion ? "Editar módulo" : "Nuevo módulo", form);
            });
        }).catch(function (err) {
            dependencias.mostrarAviso(err.message, "error");
        });
    }

    function abrirEdicion(id, filaLista) {
        mid("obtener", { id: id }).then(function (obtener) {
            abrirFormulario(fusionarDetalle(obtener, filaLista));
        }).catch(function (err) {
            dependencias.mostrarAviso(err.message, "error");
        });
    }

    function desactivarModulo(id, nombre) {
        var etiqueta = nombre ? String(nombre).trim() : "este módulo";
        if (!window.confirm("¿Desactivar " + etiqueta + "?")) return;
        mid("eliminar", { id: id }).then(function () {
            dependencias.mostrarAviso("Módulo desactivado.", "success");
            return dependencias.cargar("modulos", { bloquearPantalla: false, avisarConteoFilas: false });
        }).catch(function (err) {
            dependencias.mostrarAviso(err.message, "error");
        });
    }

    function abrirNuevo() {
        abrirFormulario(null);
    }

    return {
        filtros: filtros,
        filtroInicial: filtroInicial,
        buscar: buscar,
        fila: fila,
        columnas: columnas,
        abrirNuevo: abrirNuevo,
        enlazarFiltrosModulo: enlazarFiltrosModulo
    };
}