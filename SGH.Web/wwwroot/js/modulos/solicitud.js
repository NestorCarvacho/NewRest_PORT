export function crearSolicitud(d) {
    var ruta = "/Solicitud/Mid/MidSolicitudes.cs";
    function mid(opcion, datos) {
        return d.enviar(ruta, Object.assign({ opcion: opcion }, datos || {}));
    }
    function opciones(lista) {
        return (lista || []).map(function (x) { return { value: x.id, text: x.nombre }; });
    }
    function empresaDeGrupo(grupo) {
        if (!grupo) return "";
        var empresa = grupo.empresaNombre || grupo.EmpresaNombre;
        if (empresa) return String(empresa).trim();
        var nombre = String(grupo.nombre || grupo.Nombre || "").trim();
        var separador = nombre.lastIndexOf(" - ");
        if (separador >= 0) return nombre.slice(separador + 3).trim();
        return "";
    }
    function filtros() {
        var catalogo = d.obtenerCatalogo() || {};
        return d.camposPeriodoFiltro(d.campo, { etiquetaPeriodo: "Período" }).concat([
            d.campo("grupoId", "Grupo empresa", "select", opciones(catalogo.grupos)),
            d.campo("solicitanteId", "Solicitante", "select", opciones(catalogo.solicitantes)),
            d.campo("estado", "Estado", "select", opciones(catalogo.estados)),
            d.campo("numero", "Número", "number")
        ]);
    }
    function filtroInicial() {
        return d.filtroInicialPeriodo({ periodoDefault: "0" });
    }
    function buscar(filtro, enviarMid) {
        var payload = d.normalizarFiltroPeriodo
            ? d.normalizarFiltroPeriodo(filtro)
            : (d.aplicarPresetPeriodo ? d.aplicarPresetPeriodo(filtro, filtro && filtro.periodo) : filtro);
        var enviar = enviarMid || function (url, cuerpo) { return d.enviar(url, cuerpo); };
        return enviar(ruta, Object.assign({ opcion: "listar" }, payload));
    }
    function boton(texto, accion) {
        var el = document.createElement("button");
        el.type = "button";
        el.className = "boton-secundario";
        el.textContent = texto;
        el.addEventListener("click", accion);
        return el;
    }
    function campo(form, etiqueta, nombre, tipo, valor, requerido) {
        var label = document.createElement("label");
        label.className = tipo === "checkbox" && (
            form.classList.contains("formulario-solicitud") ||
            form.classList.contains("formulario-pasajero") ||
            form.classList.contains("solicitud-asignacion"))
            ? "campo-interruptor" : "campo";
        var texto = document.createElement("span");
        texto.textContent = requerido ? etiqueta + " *" : etiqueta;
        var input = document.createElement(tipo === "select" ? "select" : tipo === "textarea" ? "textarea" : "input");
        if (tipo === "select") input.className = "selector-buscable";
        if (input.tagName === "INPUT") input.type = tipo;
        input.name = nombre;
        if (input.type === "checkbox") {
            input.checked = !!valor;
            if (label.classList.contains("campo-interruptor")) input.setAttribute("role", "switch");
        }
        else if (valor != null) input.value = valor;
        input.required = !!requerido;
        label.append(texto, input);
        form.append(label);
        return input;
    }
    function llenar(select, lista, seleccionado) {
        if (d.destruirSelector) d.destruirSelector(select);
        select.replaceChildren(new Option("Seleccione", ""));
        (lista || []).forEach(function (item) { select.add(new Option(item.nombre, item.id)); });
        select.value = seleccionado == null || seleccionado === 0 || seleccionado === "0" ? "" : String(seleccionado);
        d.actualizarSelector(select);
    }
    function fecha(valor) { return valor ? String(valor).slice(0, 10) : ""; }
    function fechaPasajero(valor, defecto) {
        if (!valor) return fecha(defecto);
        var partes = /^(\d{2})\/(\d{2})\/(\d{4})$/.exec(valor);
        return partes ? partes[3] + "-" + partes[2] + "-" + partes[1] : fecha(valor);
    }
    function errorEn(error) {
        d.mostrarAviso(error.message, "error");
    }
    function crearFormulario(detalle, catalogo, organizacion) {
        var form = document.createElement("form");
        form.className = "formulario formulario-solicitud";
        var edicion = !!detalle;
        var filaNumeroFecha = document.createElement("div");
        filaNumeroFecha.className = "formulario-solicitud-numero-fecha";
        form.append(filaNumeroFecha);
        var numero = campo(filaNumeroFecha, "Número", "numero", "text", detalle ? detalle.id : "0");
        numero.readOnly = true;
        var fechaSolicitud = campo(filaNumeroFecha, "Fecha solicitud", "fechaSolicitud", "date",
            edicion ? fecha(detalle.fechaSolicitud) : d.fechaActual(), true);
        if (!edicion) fechaSolicitud.min = d.fechaActual();
        var estado = campo(form, "Estado", "estado", "text", detalle ? (detalle.estadoNombre || detalle.estado) : "En ingreso");
        estado.readOnly = true;
        var grupo = campo(form, "Grupo empresa", "grupoId", "select", null, true);
        llenar(grupo, catalogo.grupos, detalle && detalle.areaEmpresaSolicitanteId);
        grupo.disabled = edicion;
        var empresaContratista = campo(form, "Empresa", "empresaContratista", "text",
            detalle && (detalle.empresaContratistaNombre || ""));
        empresaContratista.readOnly = true;
        if (detalle && detalle.empresaContratistaNombre) {
            empresaContratista.value = detalle.empresaContratistaNombre;
        } else if (grupo.value) {
            var grupoInicial = catalogo.grupos.find(function (g) { return String(g.id) === grupo.value; });
            empresaContratista.value = empresaDeGrupo(grupoInicial);
        }
        var solicitante = campo(form, "Solicitante", "solicitanteId", "select");
        llenar(solicitante, catalogo.solicitantes, detalle && detalle.usuarioSolicitanteId);
        solicitante.disabled = edicion || (!edicion && !(detalle && detalle.areaEmpresaSolicitanteId));
        var filaCheckFechas = document.createElement("div");
        filaCheckFechas.className = "formulario-solicitud-check-fechas";
        form.append(filaCheckFechas);
        var checkIn = campo(filaCheckFechas, "Check In", "fechaCheckIn", "date", edicion ? fecha(detalle.fechaCheckIn) : "", true);
        var checkOut = campo(filaCheckFechas, "Check Out", "fechaCheckOut", "date", edicion ? fecha(detalle.fechaCheckOut) : "", true);
        var conTurno = campo(form, "Sistema de turno", "conSistemaTurno", "checkbox", edicion && detalle.conSistemaTurno);
        var turno = campo(form, "Turno", "turnoId", "select", null, true);
        llenar(turno, catalogo.turnos, detalle && detalle.turno);
        function correoSugerido(cat) {
            if (!cat) return "";
            if (cat.emailEmpresa) return cat.emailEmpresa;
            if (cat.emailCampamento) return cat.emailCampamento;
            return "";
        }
        var email = campo(form, "Correo de contacto", "emailContactoCampamento", "email",
            edicion ? (detalle.emailContactoCampamento || "") : correoSugerido(catalogo), true);
        var rotacion = campo(form, "Turno rotación", "turnoRotacionId", "select");
        llenar(rotacion, catalogo.turnos, detalle && detalle.turnoRotacion);
        [fechaSolicitud, checkIn, checkOut, conTurno, turno, rotacion].forEach(function (el) { el.disabled = edicion; });
        function actualizarTurnos() {
            turno.disabled = edicion || !conTurno.checked;
            rotacion.disabled = edicion || !conTurno.checked;
        }
        conTurno.addEventListener("change", actualizarTurnos);
        actualizarTurnos();
        var telefono = campo(form, "Teléfono", "numeroContactoCampamento", "text", detalle && detalle.numeroContactoCampamento);
        var adc = campo(form, "ADC", "adc", "text", detalle && detalle.adc);
        var unidad = campo(form, "Unidad de negocio", "unidadNegocioId", "select");
        var division = campo(form, "División", "divisionId", "select");
        var departamento = campo(form, "Departamento", "departamentoId", "select");
        llenar(unidad, organizacion.unidadesNegocio, detalle && detalle.unidadNegocioId);
        llenar(division, organizacion.divisiones, detalle && detalle.divisionId);
        llenar(departamento, organizacion.departamentos, detalle && detalle.departamentoId);
        if (!edicion) {
            [unidad, division, departamento].forEach(function (el) { el.disabled = true; });
        }
        var contrato = campo(form, "Contrato", "numeroContrato", "text", detalle && detalle.numeroContrato);
        var visita = campo(form, "Reserva visita", "reservaVisita", "checkbox", detalle && detalle.reservaVisita);
        var observacion = campo(form, "Observación", "observacion", "textarea", detalle && detalle.observacion);
        observacion.parentElement.classList.add("campo-ancho");
        var versionOrganizacion = 0;
        var versionGrupo = 0;
        function cargarOrganizacion(unidadId, divisionId, deptoId) {
            var version = ++versionOrganizacion;
            return mid("organizacion", { unidadId: unidadId || 0, divisionId: divisionId || 0 })
                .then(function (datos) {
                    if (version !== versionOrganizacion) return;
                    llenar(unidad, datos.unidadesNegocio, unidadId);
                    llenar(division, datos.divisiones, divisionId);
                    llenar(departamento, datos.departamentos, deptoId);
                    if (!edicion) {
                        unidad.disabled = !!(unidadId && Number(unidadId) > 0);
                        division.disabled = false;
                        departamento.disabled = false;
                    }
                }).catch(function (ex) { if (version === versionOrganizacion) errorEn(ex); });
        }
        function cargarSolicitantesPorGrupo(grupoId, seleccionado) {
            var version = ++versionGrupo;
            if (!grupoId) {
                llenar(solicitante, [], null);
                solicitante.disabled = !edicion;
                return Promise.resolve();
            }
            solicitante.disabled = edicion;
            return mid("catalogo", { grupoId: grupoId })
                .then(function (datos) {
                    if (version !== versionGrupo) return;
                    llenar(solicitante, datos.solicitantes, seleccionado);
                    if (!edicion) solicitante.disabled = false;
                }).catch(function (ex) { if (version === versionGrupo) errorEn(ex); });
        }
        grupo.addEventListener("change", function () {
            var seleccionado = catalogo.grupos.find(function (g) { return String(g.id) === grupo.value; });
            turno.value = seleccionado && seleccionado.turnoId ? String(seleccionado.turnoId) : "";
            d.actualizarSelector(turno);
            contrato.value = seleccionado && seleccionado.contrato || "";
            empresaContratista.value = empresaDeGrupo(seleccionado);
            if (!edicion && !grupo.value) {
                [unidad, division, departamento].forEach(function (el) { el.disabled = true; });
                llenar(unidad, [], null);
                llenar(division, [], null);
                llenar(departamento, [], null);
                cargarSolicitantesPorGrupo(0, null);
                return;
            }
            unidad.disabled = !!(seleccionado && seleccionado.unidadNegocioId);
            cargarOrganizacion(seleccionado && seleccionado.unidadNegocioId, 0, null);
            cargarSolicitantesPorGrupo(Number(grupo.value) || 0, null);
        });
        unidad.addEventListener("change", function () { cargarOrganizacion(unidad.value, 0, null); });
        division.addEventListener("change", function () { cargarOrganizacion(unidad.value, division.value, null); });
        var guardar = document.createElement("button");
        guardar.type = "submit";
        guardar.className = "boton-primario";
        guardar.textContent = "Guardar";
        form.append(guardar);
        form.addEventListener("submit", function (evento) {
            evento.preventDefault();
            if (!form.reportValidity()) return;
            guardar.disabled = true;
            var cuerpo = {
                id: edicion ? detalle.id : 0, grupoId: Number(grupo.value), solicitanteId: Number(solicitante.value) || null,
                fechaSolicitud: fechaSolicitud.value || null, fechaCheckIn: checkIn.value || null,
                fechaCheckOut: checkOut.value || null, conSistemaTurno: conTurno.checked,
                turnoId: Number(turno.value) || null, turnoRotacionId: Number(rotacion.value) || null,
                emailContactoCampamento: email.value, numeroContactoCampamento: telefono.value,
                adc: adc.value, unidadNegocioId: Number(unidad.value) || null, divisionId: Number(division.value) || null,
                departamentoId: Number(departamento.value) || null, numeroContrato: contrato.value,
                reservaVisita: visita.checked, observacion: observacion.value
            };
            mid(edicion ? "editar" : "crear", cuerpo)
                .then(function (resultado) {
                    d.mostrarAviso("Solicitud guardada N° " + resultado.id + ".", "success");
                    d.cargar("solicitud", { bloquearPantalla: false });
                    abrirDetalle(resultado.id);
                }).catch(function (ex) { errorEn(ex); }).finally(function () { guardar.disabled = false; });
        });
        d.inicializarSelectores(form);
        if (!edicion && grupo.value) {
            var g0 = catalogo.grupos.find(function (g) { return String(g.id) === grupo.value; });
            if (g0) empresaContratista.value = empresaDeGrupo(g0);
            grupo.dispatchEvent(new Event("change"));
        } else if (edicion && grupo.value) {
            var gEd = catalogo.grupos.find(function (g) { return String(g.id) === grupo.value; });
            if (gEd && !empresaContratista.value) {
                empresaContratista.value = empresaDeGrupo(gEd);
            }
        }
        return form;
    }
    function abrirFormulario(detalle) {
        if (!detalle) {
            mid("catalogo", { grupoId: 0 }).then(function (catalogo) {
                d.abrirPanel("Nueva solicitud", crearFormulario(null, catalogo, {
                    unidadesNegocio: [], divisiones: [], departamentos: []
                }));
            }).catch(function (ex) { d.mostrarAviso(ex.message, "error"); });
            return;
        }
        var grupoId = detalle.areaEmpresaSolicitanteId;
        var unidadId = detalle.unidadNegocioId || 0;
        var divisionId = detalle.divisionId || 0;
        Promise.all([
            mid("catalogo", { grupoId: grupoId }),
            mid("organizacion", { unidadId: unidadId, divisionId: divisionId })
        ]).then(function (resultados) {
            d.abrirPanel("Editar solicitud " + detalle.id, crearFormulario(detalle, resultados[0], resultados[1]));
        }).catch(function (ex) { d.mostrarAviso(ex.message, "error"); });
    }
    function llenarSelectFiltro(select, lista, valor) {
        if (d.destruirSelector) d.destruirSelector(select);
        select.replaceChildren(new Option("Todos", ""));
        (lista || []).forEach(function (item) {
            select.add(new Option(item.nombre, item.id));
        });
        select.value = valor == null || valor === 0 || valor === "0" ? "" : String(valor);
        d.actualizarSelector(select);
    }
    function cargarSolicitantesEnFiltro(form, grupoId, solicitanteId) {
        var solicitante = form.querySelector("[name='solicitanteId']");
        if (!solicitante) return Promise.resolve();
        if (!grupoId) {
            llenarSelectFiltro(solicitante, [], "");
            return Promise.resolve();
        }
        return mid("catalogo", { grupoId: grupoId }).then(function (cat) {
            llenarSelectFiltro(solicitante, cat.solicitantes, solicitanteId);
        });
    }
    function enlazarFiltros(form) {
        if (form.dataset.enlazadoSolicitud === "1") return;
        form.dataset.enlazadoSolicitud = "1";
        var grupo = form.querySelector("[name='grupoId']");
        if (!grupo) return;
        grupo.addEventListener("change", function () {
            var solicitante = form.querySelector("[name='solicitanteId']");
            if (solicitante) solicitante.value = "";
            cargarSolicitantesEnFiltro(form, Number(grupo.value) || 0, null).catch(errorEn);
        });
    }
    function sincronizarFiltros(form, filtro) {
        var grupo = form.querySelector("[name='grupoId']");
        if (!grupo || !grupo.value) return Promise.resolve();
        var sid = filtro && filtro.solicitanteId;
        return cargarSolicitantesEnFiltro(form, Number(grupo.value) || 0, sid).catch(errorEn);
    }
    function ejecutar(botonAccion, url, cuerpo, alTerminar) {
        botonAccion.disabled = true;
        mid(url, cuerpo).then(alTerminar)
            .catch(errorEn)
            .finally(function () { botonAccion.disabled = false; });
    }
    function esPasajeroConPreasignacion(pasajero) {
        return Number(pasajero.usuarioPasajeroId) > 0 && Number(pasajero.habitacionId) > 0;
    }
    function pasajerosConHabitacionFueraDeDisponibles(pasajeros, habitaciones) {
        if (!habitaciones || !habitaciones.length) return [];
        var ids = new Set(habitaciones.map(function (h) { return h.habitacionId; }));
        return (pasajeros || []).filter(function (p) {
            if (esPasajeroConPreasignacion(p)) return false;
            return Number(p.habitacionId) > 0 && !ids.has(p.habitacionId);
        });
    }

    function mostrarDetalle(detalle, pasajeros, habitacionesDisponibles) {
        var panel = document.createElement("div");
        panel.className = "solicitud-detalle";
        var resumen = document.createElement("dl");
        resumen.className = "solicitud-resumen";
        [
            ["Estado", detalle.estadoNombre || detalle.estado],
            ["Grupo empresa", detalle.areaEmpresaSolicitante || "—"],
            ["Empresa", detalle.empresaContratistaNombre || "—"],
            ["Check-in", fecha(detalle.fechaCheckIn) || "—"],
            ["Check-out", fecha(detalle.fechaCheckOut) || "—"]
        ].forEach(function (item) {
            var dato = document.createElement("div");
            var etiqueta = document.createElement("dt");
            var valor = document.createElement("dd");
            etiqueta.textContent = item[0];
            valor.textContent = item[1];
            dato.append(etiqueta, valor);
            resumen.append(dato);
        });
        panel.append(resumen);
        var accionesSolicitud = document.createElement("div");
        accionesSolicitud.className = "solicitud-acciones";
        if (detalle.estado === "P") {
            accionesSolicitud.append(boton("Editar solicitud", function () { abrirFormulario(detalle); }));
            var anular = boton("Anular solicitud", function () {
                if (!window.confirm("¿Anular esta solicitud?")) return;
                ejecutar(anular, "anular", { id: detalle.id }, function () {
                    d.cargar("solicitud", { bloquearPantalla: false });
                    abrirDetalle(detalle.id);
                });
            });
            accionesSolicitud.append(anular);
        }
        if (detalle.estado === "R") {
            var notificar = boton("Enviar correo de reservas", function () {
                ejecutar(notificar, "notificar", { id: detalle.id },
                    function () { d.mostrarAviso("Correo enviado.", "success"); });
            });
            accionesSolicitud.append(notificar);
        }
        panel.append(accionesSolicitud);
        var seccion = document.createElement("section");
        seccion.className = "solicitud-pasajeros";
        var cabeceraSeccion = document.createElement("div");
        cabeceraSeccion.className = "solicitud-pasajeros-cabecera";
        var titulo = document.createElement("h3");
        titulo.textContent = "Pasajeros y cupos (" + pasajeros.length + ")";
        cabeceraSeccion.append(titulo);
        if (detalle.estado === "P") {
            var fuera = pasajerosConHabitacionFueraDeDisponibles(pasajeros, habitacionesDisponibles);
            if (fuera.length) {
                var avisoDetalle = document.createElement("p");
                avisoDetalle.className = "solicitud-aviso solicitud-aviso-error";
                avisoDetalle.setAttribute("role", "alert");
                avisoDetalle.textContent =
                    "Hay asignaciones que no están en habitaciones disponibles para esta solicitud: "
                    + fuera.map(function (p) {
                        return (p.nombrePasajero || p.rut || ("cupo " + p.id)) + " → " + (p.habitacion || p.habitacionId);
                    }).join("; ")
                    + ". Desasígnelas y use Asignar habitaciones.";
                seccion.append(avisoDetalle);
            }
        }
        var accionesPasajeros = document.createElement("div");
        accionesPasajeros.className = "solicitud-acciones";
        if (detalle.estado === "P") {
            var agregar = boton("Agregar pasajero", function () { abrirPasajero(detalle); });
            agregar.className = "boton-primario";
            var crearPasajero = boton("Crear pasajero", function () {
                abrirPasajeroRut(detalle);
            });
            crearPasajero.className = "boton-secundario";
            accionesPasajeros.append(agregar, crearPasajero,
                boton("Importar pasajeros", function () { abrirImportacion(detalle); }));
        }
        cabeceraSeccion.append(accionesPasajeros);
        seccion.append(cabeceraSeccion);
        if (detalle.estado === "R" || detalle.estado === "A") {
            var avisoEstado = document.createElement("p");
            avisoEstado.className = "solicitud-pasajeros-aviso";
            avisoEstado.textContent = "No se pueden modificar los pasajeros de una solicitud reservada o anulada.";
            seccion.append(avisoEstado);
        }
        var accionesSeleccion = document.createElement("div");
        accionesSeleccion.className = "solicitud-acciones solicitud-acciones-seleccion";
        if (detalle.estado === "P") {
            var generar = boton("Generar reservas", function () {
                if (!window.confirm("¿Esta seguro que desea generar las reservas para la solicitud seleccionada?")) return;
                ejecutar(generar, "generar", { id: detalle.id }, function (resultado) {
                    d.mostrarAviso("Reservas generadas. Primera reserva N° " + resultado.primeraReservaId + ".", "success");
                    if (resultado.advertenciaCorreo) d.mostrarAviso(resultado.advertenciaCorreo, "error");
                    d.cargar("solicitud", { bloquearPantalla: false });
                    abrirDetalle(detalle.id);
                });
            });
            generar.className = "boton-primario boton-generar-reservas";
            generar.disabled = true;
        }
        var seleccion = new Set();
        var tabla = document.createElement("table");
        tabla.className = "solicitud-tabla";
        var encabezado = document.createElement("tr");
        var seleccionarTodos = document.createElement("input");
        seleccionarTodos.type = "checkbox";
        seleccionarTodos.setAttribute("aria-label", "Seleccionar todos los pasajeros");
        var celdaSeleccion = document.createElement("th");
        if (detalle.estado === "P") {
            celdaSeleccion.append(seleccionarTodos);
            encabezado.append(celdaSeleccion);
        }
        var columnasPasajeros = ["Habitación", "Identificador", "Tipo identificador", "Nombre"];
        if (detalle.estado === "R" || detalle.estado === "A") columnasPasajeros.splice(1, 0, "Nº reserva");
        if (detalle.estado === "P") columnasPasajeros.push("Acciones");
        columnasPasajeros.forEach(function (texto) {
            var th = document.createElement("th");
            th.textContent = texto;
            encabezado.append(th);
        });
        var cabecera = document.createElement("thead");
        cabecera.append(encabezado);
        var cuerpo = document.createElement("tbody");
        tabla.append(cabecera, cuerpo);
        var eliminarSeleccionados;
        var asignarSeleccionados;
        var desasignarSeleccionados;
        function pasajerosSeleccionadosConHabitacion() {
            return pasajeros.filter(function (p) {
                return seleccion.has(p.id) && Number(p.habitacionId) > 0;
            });
        }
        function actualizarSeleccion() {
            if (detalle.estado !== "P") return;
            var todosConHabitacion = pasajeros.length > 0 && pasajeros.every(function (p) {
                return Number(p.habitacionId) > 0;
            });
            if (generar) generar.disabled = !todosConHabitacion;
            eliminarSeleccionados.disabled = seleccion.size === 0;
            asignarSeleccionados.disabled = seleccion.size === 0;
            desasignarSeleccionados.disabled = pasajerosSeleccionadosConHabitacion().length === 0;
            seleccionarTodos.checked = pasajeros.length > 0 && seleccion.size === pasajeros.length;
            seleccionarTodos.indeterminate = seleccion.size > 0 && seleccion.size < pasajeros.length;
        }
        if (detalle.estado === "P") {
            eliminarSeleccionados = boton("Eliminar pasajeros", async function () {
                if (!window.confirm("¿Eliminar los pasajeros seleccionados?")) return;
                var ids = Array.from(seleccion);
                panel.querySelectorAll("button, input").forEach(function (control) { control.disabled = true; });
                var realizados = 0;
                try {
                    var r = await mid("eliminarlote", { id: detalle.id, pasajeroIds: ids });
                    realizados = (r && r.eliminados != null) ? Number(r.eliminados) : ids.length;
                    d.mostrarAviso("Pasajeros eliminados: " + realizados + ".", "success");
                } catch (ex) {
                    d.mostrarAviso("Eliminados antes del error: " + realizados + ". " + ex.message, "error");
                }
                abrirDetalle(detalle.id);
            });
            asignarSeleccionados = boton("Asignar habitaciones", function () {
                abrirHabitacionesMultiples(detalle, pasajeros.filter(function (p) { return seleccion.has(p.id); }), pasajeros);
            });
            desasignarSeleccionados = boton("Desasignar habitaciones", async function () {
                var candidatos = pasajerosSeleccionadosConHabitacion();
                if (!candidatos.length) return;
                if (!window.confirm("¿Quitar la habitación de los " + candidatos.length + " pasajero(s) seleccionado(s)?"))
                    return;
                panel.querySelectorAll("button, input").forEach(function (control) { control.disabled = true; });
                var realizados = 0;
                var omitidos = 0;
                try {
                    for (var i = 0; i < candidatos.length; i++) {
                        var pasajero = candidatos[i];
                        try {
                            await mid("desasignar", { solicitudId: detalle.id, pasajeroId: pasajero.id });
                            realizados++;
                        } catch (ex) {
                            omitidos++;
                        }
                    }
                    var texto = "Habitaciones quitadas: " + realizados + ".";
                    if (omitidos) texto += " Sin cambio en " + omitidos + " fila(s).";
                    d.mostrarAviso(texto, omitidos ? "warning" : "success");
                } catch (ex) {
                    d.mostrarAviso("Quitadas antes del error: " + realizados + ". " + ex.message, "error");
                }
                abrirDetalle(detalle.id);
            });
            accionesSeleccion.append(asignarSeleccionados, desasignarSeleccionados, eliminarSeleccionados, generar);
            seccion.append(accionesSeleccion);
            seleccionarTodos.addEventListener("change", function () {
                seleccion.clear();
                cuerpo.querySelectorAll("input[type=checkbox]").forEach(function (checkbox) {
                    checkbox.checked = seleccionarTodos.checked;
                    if (checkbox.checked) seleccion.add(Number(checkbox.value));
                });
                actualizarSeleccion();
            });
            actualizarSeleccion();
        }
        pasajeros.forEach(function (pasajero) {
            var fila = document.createElement("tr");
            var tdSeleccion = document.createElement("td");
            if (detalle.estado === "P") {
                var checkbox = document.createElement("input");
                checkbox.type = "checkbox";
                checkbox.value = pasajero.id;
                checkbox.setAttribute("aria-label", "Seleccionar " + (pasajero.nombrePasajero || "cupo " + pasajero.id));
                checkbox.addEventListener("change", function () {
                    if (checkbox.checked) seleccion.add(pasajero.id);
                    else seleccion.delete(pasajero.id);
                    actualizarSeleccion();
                });
                tdSeleccion.append(checkbox);
                fila.append(tdSeleccion);
            }
            var celdas = [pasajero.habitacion || ""];
            if (detalle.estado === "R" || detalle.estado === "A")
                celdas.push(pasajero.numeroReserva ? String(pasajero.numeroReserva) : "—");
            celdas.push(pasajero.rut || "", pasajero.tipoIdentificador || "",
                pasajero.nombrePasajero || "Cupo sin identificar");
            celdas.forEach(function (valor) {
                var td = document.createElement("td");
                td.textContent = valor;
                fila.append(td);
            });
            var acciones = document.createElement("td");
            if (detalle.estado === "P") {
                acciones.append(boton("Editar", function () { abrirPasajero(detalle, pasajero); }));
                var eliminar = boton("Eliminar", function () {
                    if (!window.confirm("¿Eliminar este pasajero o cupo?")) return;
                    ejecutar(eliminar, "eliminar", { id: detalle.id, pasajeroId: pasajero.id }, function () { abrirDetalle(detalle.id); });
                });
                acciones.append(eliminar);
                fila.append(acciones);
            }
            cuerpo.append(fila);
        });
        if (pasajeros.length) {
            var tablaContenedor = document.createElement("div");
            tablaContenedor.className = "solicitud-tabla-contenedor";
            tablaContenedor.append(tabla);
            seccion.append(tablaContenedor);
        } else {
            var vacio = document.createElement("p");
            vacio.className = "solicitud-pasajeros-vacio";
            vacio.textContent = detalle.estado === "P"
                ? "Aún no hay pasajeros ni cupos. Agregue uno o importe una planilla."
                : "No hay pasajeros ni cupos para esta solicitud.";
            seccion.append(vacio);
        }
        panel.append(seccion);
        d.abrirPanel("Solicitud N° " + detalle.id, panel);
    }
    function abrirDetalle(id) {
        Promise.all([mid("detalle", { id: id }), mid("pasajeros", { id: id }), mid("habitaciones", { id: id })])
            .then(function (r) {
                var detalleRespuesta = r[0] && r[0].detalle ? r[0].detalle : r[0];
                var pasajerosRespuesta = r[1] && r[1].pasajeros ? r[1].pasajeros : r[1];
                var habitacionesRespuesta = r[2] && r[2].habitaciones ? r[2].habitaciones : (r[2] || []);
                var disponibles = detalleRespuesta.estado === "P" ? habitacionesRespuesta : null;
                mostrarDetalle(detalleRespuesta, pasajerosRespuesta, disponibles);
            })
            .catch(function (ex) { d.mostrarAviso(ex.message, "error"); });
    }
    function abrirPasajero(detalle, pasajero) {
        Promise.all([
            mid("catalogo", { grupoId: detalle.areaEmpresaSolicitanteId }),
            mid("pasajeros", { id: detalle.id })
        ]).then(function (resultados) {
            var catalogo = resultados[0];
            var enSolicitud = (resultados[1] && resultados[1].pasajeros) || [];
            var form = document.createElement("form");
            form.className = "formulario formulario-pasajero";
            var porCantidad = !pasajero ? campo(form, "¿Por cantidad?", "porCantidad", "checkbox", false) : null;
            var cantidad = !pasajero ? campo(form, "Cantidad", "cantidad", "number", 1) : null;
            if (cantidad) { cantidad.min = "1"; cantidad.max = "999"; }
            function normalizarCodigoGenero(valor) {
                var codigo = (valor || "").trim().toUpperCase();
                if (codigo === "HOMBRE" || codigo === "MASCULINO" || codigo === "MALE") codigo = "M";
                if (codigo === "MUJER" || codigo === "FEMENINO" || codigo === "FEMALE") codigo = "F";
                return codigo === "M" || codigo === "F" ? codigo : "";
            }
            var generoInicial = pasajero ? normalizarCodigoGenero(pasajero.genero || pasajero.Genero) : "";
            var idsEnSolicitud = {};
            enSolicitud.forEach(function (p) {
                if (Number(p.usuarioPasajeroId) > 0 && (!pasajero || p.id !== pasajero.id))
                    idsEnSolicitud[String(p.usuarioPasajeroId)] = true;
            });
            var todosSolicitantes = (catalogo.solicitantes || []).filter(function (s) {
                return !idsEnSolicitud[String(s.id)];
            });
            var usuario = campo(form, "Pasajero", "usuario", "select", null, true);
            var genero = campo(form, "Género", "genero", "select", null, true);
            llenar(genero, [
                { id: "M", nombre: "Masculino" },
                { id: "F", nombre: "Femenino" }
            ], generoInicial || "");
            function sincronizarGeneroConPasajero() {
                if (!usuario.value) {
                    genero.value = "";
                    genero.disabled = true;
                    d.actualizarSelector(genero);
                    return;
                }
                genero.disabled = false;
                var seleccionado = todosSolicitantes.find(function (s) { return String(s.id) === usuario.value; });
                var codigo = seleccionado
                    ? normalizarCodigoGenero(seleccionado.genero || seleccionado.Genero)
                    : "";
                if (!codigo && generoInicial && pasajero && String(pasajero.usuarioPasajeroId) === usuario.value)
                    codigo = generoInicial;
                if (codigo) genero.value = codigo;
                d.actualizarSelector(genero);
            }
            llenar(usuario, todosSolicitantes, pasajero && pasajero.usuarioPasajeroId);
            sincronizarGeneroConPasajero();
            usuario.addEventListener("change", sincronizarGeneroConPasajero);
            var desde = campo(form, "Check-in", "desde", "date", fechaPasajero(pasajero && pasajero.checkIn, detalle.fechaCheckIn), true);
            var hasta = campo(form, "Check-out", "hasta", "date", pasajero ? fechaPasajero(pasajero.checkOut, null) : fecha(detalle.fechaCheckOut));
            desde.readOnly = true;
            hasta.readOnly = true;
            if (porCantidad) {
                function actualizarCantidad() {
                    cantidad.parentElement.hidden = !porCantidad.checked;
                    cantidad.required = porCantidad.checked;
                    usuario.parentElement.hidden = porCantidad.checked;
                    usuario.required = !porCantidad.checked;
                    genero.parentElement.hidden = porCantidad.checked;
                    genero.required = !porCantidad.checked;
                }
                porCantidad.addEventListener("change", actualizarCantidad);
                actualizarCantidad();
            }
            var guardar = document.createElement("button");
            guardar.type = "submit";
            guardar.className = "boton-primario";
            guardar.textContent = "Guardar";
            var acciones = document.createElement("div");
            acciones.className = "formulario-pie solicitud-acciones";
            acciones.append(boton("Cancelar", function () { abrirDetalle(detalle.id); }), guardar);
            form.append(acciones);
            form.addEventListener("submit", function (e) {
                e.preventDefault();
                if (!form.reportValidity()) return;
                if (porCantidad && porCantidad.checked) {
                    ejecutar(guardar, "cupos", { id: detalle.id, cantidad: Number(cantidad.value) },
                        function () { abrirDetalle(detalle.id); });
                    return;
                }
                var payload = {
                    solicitudId: detalle.id,
                    pasajeroId: pasajero ? pasajero.id : 0,
                    usuarioPasajeroId: Number(usuario.value),
                    fechaCheckIn: desde.value,
                    fechaCheckOut: hasta.value || null
                };
                payload.genero = genero.value;
                ejecutar(guardar, "pasajero", payload, function () { abrirDetalle(detalle.id); });
            });
            d.inicializarSelectores(form);
            d.abrirPanel("Pasajero de solicitud " + detalle.id, form);
        }).catch(function (ex) { d.mostrarAviso(ex.message, "error"); });
    }
    function abrirPasajeroRut(detalle, alTerminar) {
        var volver = typeof alTerminar === "function"
            ? alTerminar
            : function () { abrirDetalle(detalle.id); };
        var form = document.createElement("form");
        form.className = "formulario formulario-pasajero-rut";
        var tipoIdentificador = campo(form, "Tipo identificador", "tipoIdentificador", "select", null, true);
        llenar(tipoIdentificador, [
            { id: "rut", nombre: "RUT" },
            { id: "dni", nombre: "Pasaporte" }
        ], "rut");
        var identificador = campo(form, "Identificador", "identificador", "text", null, true);
        var nombres = campo(form, "Nombres", "nombres", "text", null, true);
        var apellidos = campo(form, "Apellidos", "apellidos", "text", null, true);
        var genero = campo(form, "Género", "genero", "select", null, true);
        llenar(genero, [
            { id: "M", nombre: "Masculino" },
            { id: "F", nombre: "Femenino" }
        ]);
        var guardar = document.createElement("button");
        guardar.type = "submit";
        guardar.className = "boton-primario";
        guardar.textContent = "Agregar a la solicitud";
        var acciones = document.createElement("div");
        acciones.className = "formulario-pie solicitud-acciones";
        acciones.append(boton("Cancelar", volver), guardar);
        form.append(acciones);
        form.addEventListener("submit", function (e) {
            e.preventDefault();
            if (!form.reportValidity()) return;
            guardar.disabled = true;
            mid("pasajerorut", {
                solicitudId: detalle.id,
                tipoIdentificador: tipoIdentificador.value,
                identificador: identificador.value.trim(),
                nombres: nombres.value.trim(),
                apellidos: apellidos.value.trim(),
                genero: genero.value
            }).then(function (resultado) {
                var avisoPasajero = (resultado && resultado.mensaje) || "Pasajero creado correctamente.";
                if (/^OK$/i.test(String(avisoPasajero).trim())) avisoPasajero = "Pasajero creado correctamente.";
                d.mostrarAviso(avisoPasajero, "success");
                volver();
            }).catch(errorEn).finally(function () { guardar.disabled = false; });
        });
        d.inicializarSelectores(form);
        d.abrirPanel("Crear pasajero", form);
    }
    function abrirPasajeroRutAsignacion(detalle, alTerminar) {
        abrirPasajeroRut(detalle, alTerminar);
    }
    function abrirHabitacionesMultiples(detalle, pasajeros, todosPasajeros) {
        mid("habitaciones", { id: detalle.id }).then(function (resultado) {
            var form = document.createElement("form");
            form.className = "formulario solicitud-asignacion";
            var modulo = campo(form, "Pabellón", "modulo", "select");
            var piso = campo(form, "Piso", "piso", "select");
            var busqueda = campo(form, "Buscar habitaciones", "busquedaHabitaciones", "search");
            var filtroGenero = campo(form, "Género habitación", "filtroGeneroHab", "select");
            llenar(filtroGenero, [
                { id: "", nombre: "Todos" },
                { id: "M", nombre: "Masculino" },
                { id: "F", nombre: "Femenino" },
                { id: "MIXTO", nombre: "Mixto" }
            ]);
            var soloCompatibles = campo(form, "Solo compatibles con el siguiente pasajero", "soloCompatibles", "checkbox", true);
            var habitaciones = resultado.habitaciones || [];
            function etiquetaGeneroHabitacion(codigo) {
                var c = normalizarCodigoSexo(codigo) || "MIXTO";
                if (c === "M") return "Masculino";
                if (c === "F") return "Femenino";
                if (c === "O") return "Otros";
                return "Mixto";
            }
            function opcionesUnicas(lista, id, nombre) {
                return Array.from(new Map(lista.map(function (h) { return [h[id], { id: h[id], nombre: h[nombre] }]; })).values());
            }
            llenar(modulo, opcionesUnicas(habitaciones, "pabellonId", "pabellonName"));
            var lista = document.createElement("div");
            lista.className = "habitaciones-lista";
            var avisoVacio = document.createElement("p");
            avisoVacio.className = "habitaciones-vacio";
            avisoVacio.textContent = "No hay habitaciones disponibles para los filtros seleccionados.";
            var resumenSeleccion = document.createElement("ol");
            resumenSeleccion.className = "habitaciones-seleccion";
            var seleccionadas = [];
            var controlesHabitacion = new Map();
            var habitacionesPorId = new Map(habitaciones.map(function (h) { return [h.habitacionId, h]; }));
            var grupoEmpresaId = detalle.areaEmpresaSolicitanteId;
            var asignacionesFueraDeListado = (todosPasajeros || []).filter(function (p) {
                return Number(p.habitacionId) > 0 && !habitacionesPorId.has(p.habitacionId) && !esPasajeroConPreasignacion(p);
            });
            if (asignacionesFueraDeListado.length) {
                var avisoPreasign = document.createElement("p");
                avisoPreasign.className = "solicitud-aviso solicitud-aviso-error";
                avisoPreasign.setAttribute("role", "alert");
                avisoPreasign.textContent =
                    "Hay cupos con habitación que no está en el listado disponible para esta solicitud: "
                    + asignacionesFueraDeListado.map(function (p) {
                        return (p.nombrePasajero || "cupo " + p.id) + " → " + (p.habitacion || ("Id " + p.habitacionId));
                    }).join("; ")
                    + ". Asigne un pasajero con habitación preasignada o elija una habitación de la lista.";
                form.appendChild(avisoPreasign);
            }
            function prioridadOrigenHabitacion(h) {
                if (h.esPreasignada) return 0;
                if (Number(h.areaEmpresaContratista) === Number(grupoEmpresaId)) return 1;
                return 2;
            }
            function aplicarOcupacion(ocupacion, id, pasajero) {
                var anterior = pasajero.habitacionId;
                if (anterior === id) return true;
                var habitacion = habitacionesPorId.get(id);
                if (!habitacion || (ocupacion.get(id) || 0) >= habitacion.cantidadCamasDisponibles) return false;
                if (!sexoCompatiblePasajero(pasajero.genero, habitacion.sexo)) return false;
                if (anterior) ocupacion.set(anterior, (ocupacion.get(anterior) || 0) - 1);
                ocupacion.set(id, (ocupacion.get(id) || 0) + 1);
                return true;
            }
            var idsLote = new Set(pasajeros.map(function (p) { return p.id; }));
            function calcularOcupacion(seleccion) {
                var ocupacion = new Map();
                (todosPasajeros || []).forEach(function (pasajero) {
                    if (!pasajero.habitacionId || idsLote.has(pasajero.id)) return;
                    ocupacion.set(pasajero.habitacionId, (ocupacion.get(pasajero.habitacionId) || 0) + 1);
                });
                for (var indice = 0; indice < seleccion.length; indice++) {
                    if (!seleccion[indice]) continue;
                    if (!aplicarOcupacion(ocupacion, seleccion[indice], pasajeros[indice])) return null;
                }
                return ocupacion;
            }
            function cambiarCantidad(id, cantidad) {
                if (cantidad > pasajeros.length) return false;
                var propuesta = seleccionadas.slice();
                var actual = propuesta.filter(function (seleccionada) { return seleccionada === id; }).length;
                while (actual > cantidad) {
                    propuesta.splice(propuesta.lastIndexOf(id), 1);
                    actual--;
                }
                while (actual < cantidad) {
                    propuesta.push(id);
                    actual++;
                }
                if (propuesta.length > pasajeros.length || !calcularOcupacion(propuesta)) return false;
                seleccionadas = propuesta;
                return true;
            }
            function cantidadMaxima(id, actual, ocupacion) {
                var prueba = new Map(ocupacion);
                var maximo = actual;
                for (var indice = seleccionadas.length; indice < pasajeros.length; indice++) {
                    if (!aplicarOcupacion(prueba, id, pasajeros[indice])) break;
                    maximo++;
                }
                return maximo;
            }
            function aplicarCantidad(id, valor) {
                if (!/^\d+$/.test(valor) || !Number.isSafeInteger(Number(valor)) ||
                    !cambiarCantidad(id, Number(valor))) {
                    d.mostrarAviso("La cantidad no es válida o supera las camas disponibles. Revise las selecciones anteriores.", "error");
                    actualizarResumen();
                    return;
                }
                mostrarHabitaciones();
            }
            function camasDisponibles(h, ocupacion) {
                return Math.max(0, Math.min(h.totalCamas, h.cantidadCamasDisponibles - (ocupacion.get(h.habitacionId) || 0)));
            }
            function descripcionHabitacion(h) {
                return [h.pabellonName, h.moduloName, h.habitacionName].filter(Boolean).join(" · ");
            }
            function normalizar(texto) {
                return texto.toLowerCase().normalize("NFD").replace(/[\u0300-\u036f]/g, "");
            }
            function normalizarCodigoSexo(texto) {
                if (!texto) return "";
                var s = String(texto).trim().toUpperCase();
                if (s === "HOMBRE" || s === "MASCULINO") return "M";
                if (s === "MUJER" || s === "FEMENINO") return "F";
                if (s === "OTROS") return "O";
                return s;
            }
            function sexoCompatiblePasajero(generoPasajero, sexoHabitacion) {
                var p = normalizarCodigoSexo(generoPasajero);
                var h = normalizarCodigoSexo(sexoHabitacion) || "MIXTO";
                if (!p) return h === "MIXTO";
                if (p === "O" || p === "MIXTO") return h === "MIXTO" || h === "O";
                if (h === "MIXTO" || h === "O") return p === "M" || p === "F" || p === "O" || p === "MIXTO";
                return h === p;
            }
            function prioridadHabitacionParaPasajero(habitacion, generoPasajero) {
                var g = normalizarCodigoSexo(generoPasajero);
                var s = normalizarCodigoSexo(habitacion.sexo) || "MIXTO";
                if (!g) return s === "MIXTO" ? 0 : 3;
                if (g && s === g) return 0;
                if (s === "MIXTO") return 1;
                return 2;
            }
            function referenciaPasajero(pasajero) {
                return pasajero.nombrePasajero || pasajero.rut || ("cupo " + pasajero.id);
            }
            function clonarOcupacion(ocupacion) {
                return new Map(ocupacion);
            }
            function reservarCamaPlanificacion(ocupacion, habitacionId, pasajero) {
                var habitacion = habitacionesPorId.get(habitacionId);
                if (!habitacion) return false;
                var usadas = ocupacion.get(habitacionId) || 0;
                if (usadas >= habitacion.cantidadCamasDisponibles) return false;
                if (!sexoCompatiblePasajero(pasajero.genero, habitacion.sexo)) return false;
                ocupacion.set(habitacionId, usadas + 1);
                return true;
            }
            function ocupacionFueraDelLote() {
                var ocupacion = new Map();
                (todosPasajeros || []).forEach(function (pasajero) {
                    if (!pasajero.habitacionId || idsLote.has(pasajero.id)) return;
                    var id = pasajero.habitacionId;
                    ocupacion.set(id, (ocupacion.get(id) || 0) + 1);
                });
                return ocupacion;
            }
            function coincideFiltrosFormulario(h) {
                if (modulo.value && String(h.pabellonId) !== modulo.value) return false;
                if (piso.value && String(h.moduloId) !== piso.value) return false;
                var termino = normalizar(busqueda.value.trim());
                if (termino && !normalizar(descripcionHabitacion(h)).includes(termino)) return false;
                if (filtroGenero.value) {
                    var g = normalizarCodigoSexo(filtroGenero.value);
                    var hs = normalizarCodigoSexo(h.sexo) || "MIXTO";
                    if (g !== hs) return false;
                }
                return true;
            }
            var habitacionesOrdenadasPorGenero = new Map();
            function indiceFiltrosAsignacion() {
                return [modulo.value || "", piso.value || "", normalizar(busqueda.value.trim()),
                    filtroGenero.value || "", soloCompatibles.checked ? "1" : "0"].join("|");
            }
            function candidatosHabitacionOrdenados(pasajero, base) {
                var lista = base || habitaciones;
                var clave = (normalizarCodigoSexo(pasajero.genero) || "_") + "@" + indiceFiltrosAsignacion() + "#" + lista.length;
                if (!habitacionesOrdenadasPorGenero.has(clave)) {
                    habitacionesOrdenadasPorGenero.set(clave, lista.slice().sort(function (a, b) {
                        var origen = prioridadOrigenHabitacion(a) - prioridadOrigenHabitacion(b);
                        if (origen !== 0) return origen;
                        var prio = prioridadHabitacionParaPasajero(a, pasajero.genero) -
                            prioridadHabitacionParaPasajero(b, pasajero.genero);
                        return prio !== 0 ? prio : a.habitacionId - b.habitacionId;
                    }));
                }
                return habitacionesOrdenadasPorGenero.get(clave);
            }
            function habitacionesElegiblesParaPasajero(pasajero, ocupacion) {
                return habitaciones.filter(function (h) {
                    if (!coincideFiltrosFormulario(h)) return false;
                    if (soloCompatibles.checked &&
                        !sexoCompatiblePasajero(pasajero.genero, h.sexo)) return false;
                    if (camasDisponibles(h, ocupacion) < 1) return false;
                    return true;
                });
            }
            function elegirHabitacionAutomatica(pasajero, ocupacion, habitacionesUsadasEnLote) {
                var elegibles = habitacionesElegiblesParaPasajero(pasajero, ocupacion);
                var idsElegibles = new Set(elegibles.map(function (h) { return h.habitacionId; }));
                function intentar(id) {
                    if (!idsElegibles.has(id)) return 0;
                    var prueba = clonarOcupacion(ocupacion);
                    return reservarCamaPlanificacion(prueba, id, pasajero) ? id : 0;
                }
                if (Number(pasajero.habitacionId) > 0) {
                    var preferida = intentar(pasajero.habitacionId);
                    if (preferida) return preferida;
                }
                var usadas = habitacionesUsadasEnLote.values();
                var siguienteUsada = usadas.next();
                while (!siguienteUsada.done) {
                    var reusada = intentar(siguienteUsada.value);
                    if (reusada) return reusada;
                    siguienteUsada = usadas.next();
                }
                var ordenadas = candidatosHabitacionOrdenados(pasajero, elegibles);
                for (var i = 0; i < ordenadas.length; i++) {
                    var elegida = intentar(ordenadas[i].habitacionId);
                    if (elegida) return elegida;
                }
                return 0;
            }
            function asignarAutomaticamente() {
                var propuesta = seleccionadas.slice();
                var ocupacion = calcularOcupacion(propuesta);
                if (!ocupacion) {
                    d.mostrarAviso("Las asignaciones actuales no son válidas. Ajuste las cantidades o cancele.", "error");
                    return;
                }
                var habitacionesUsadas = new Set(propuesta.filter(function (id) { return id > 0; }));
                while (propuesta.length < pasajeros.length) {
                    var pasajero = pasajeros[propuesta.length];
                    var habitacionId = elegirHabitacionAutomatica(pasajero, ocupacion, habitacionesUsadas);
                    if (habitacionId > 0) {
                        reservarCamaPlanificacion(ocupacion, habitacionId, pasajero);
                        habitacionesUsadas.add(habitacionId);
                    }
                    propuesta.push(habitacionId);
                }
                seleccionadas = propuesta;
                actualizarResumen();
                var asignadosNuevos = propuesta.filter(function (id) { return id > 0; }).length;
                var sinCama = propuesta.filter(function (id) { return !id; }).length;
                if (!asignadosNuevos) {
                    d.mostrarAviso("No se pudo asignar ningún pasajero con las habitaciones disponibles.", "error");
                    return;
                }
                if (sinCama) {
                    d.mostrarAviso(
                        "No hay habitación compatible para " + sinCama + " pasajero(s) con los filtros actuales. "
                        + "Ajuste pabellón, piso o asigne manualmente.", "error");
                    return;
                }
                guardarAsignaciones({ modoProgreso: "auto", omitirConfirmacion: true });
            }
            function actualizarResumen() {
                var asignados = seleccionadas.filter(function (id) { return id > 0; }).length;
                var omitidos = seleccionadas.filter(function (id) { return id === 0; }).length;
                var pendientes = pasajeros.length - seleccionadas.length;
                contador.textContent =
                    "Asignados: " + asignados + ", omitidos en el lote: " + omitidos
                    + ", pendientes: " + pendientes + " (de " + pasajeros.length + ")";
                resumenSeleccion.replaceChildren();
                seleccionadas.forEach(function (id, indice) {
                    var item = document.createElement("li");
                    var pasajero = pasajeros[indice];
                    var quien = pasajero.nombrePasajero || "Cupo " + pasajero.id;
                    if (!id) {
                        item.textContent = quien + " → omitido (sin habitación en este lote)";
                        item.className = "habitacion-asignacion-omitida";
                    } else {
                        item.textContent = quien + " → " + descripcionHabitacion(habitacionesPorId.get(id));
                    }
                    resumenSeleccion.append(item);
                });
                var ocupacion = calcularOcupacion(seleccionadas);
                var siguiente = pasajeros[seleccionadas.length];
                siguienteNombre.textContent = siguiente ? (siguiente.nombrePasajero || "Cupo " + siguiente.id) : "—";
                controlesHabitacion.forEach(function (control, id) {
                    var h = habitacionesPorId.get(id);
                    var disponibles = camasDisponibles(h, ocupacion);
                    control.cantidad.textContent = disponibles;
                    control.disponibilidad.className = "habitacion-disponibilidad " +
                        (disponibles === 0 ? "disponibilidad-agotada" :
                            disponibles === h.totalCamas ? "disponibilidad-completa" : "disponibilidad-parcial");
                    var seleccionadasHabitacion = seleccionadas.filter(function (valor) { return valor === id; }).length;
                    var maximo = cantidadMaxima(id, seleccionadasHabitacion, ocupacion);
                    control.input.value = String(seleccionadasHabitacion);
                    control.input.max = String(maximo);
                    control.menos.disabled = seleccionadasHabitacion === 0;
                    control.mas.disabled = seleccionadasHabitacion >= maximo;
                });
                asignar.disabled = asignados === 0;
                asignar.textContent = (pendientes > 0 || omitidos > 0) && asignados > 0
                    ? "Guardar asignaciones"
                    : "Asignar";
                saltarSiguiente.disabled = pendientes === 0;
            }
            function saltarSiguientePasajero() {
                if (seleccionadas.length >= pasajeros.length) return;
                seleccionadas.push(0);
                mostrarHabitaciones();
            }
            function mostrarHabitaciones() {
                lista.replaceChildren();
                controlesHabitacion.clear();
                var siguiente = pasajeros[seleccionadas.length];
                var ocupacionListado = calcularOcupacion(seleccionadas);
                var filtradas = habitaciones.filter(function (h) {
                    if (!coincideFiltrosFormulario(h)) return false;
                    if (siguiente) {
                        if (!ocupacionListado) return false;
                        if (soloCompatibles.checked &&
                            !sexoCompatiblePasajero(siguiente.genero, h.sexo)) return false;
                        if (camasDisponibles(h, ocupacionListado) < 1) return false;
                    }
                    return true;
                });
                filtradas.sort(function (a, b) {
                    var origen = prioridadOrigenHabitacion(a) - prioridadOrigenHabitacion(b);
                    if (origen !== 0) return origen;
                    if (!siguiente) return 0;
                    return prioridadHabitacionParaPasajero(a, siguiente.genero) -
                        prioridadHabitacionParaPasajero(b, siguiente.genero);
                });
                avisoVacio.hidden = filtradas.length > 0;
                filtradas.forEach(function (h) {
                    var tarjeta = document.createElement("div");
                    tarjeta.className = "habitacion-opcion";
                    var controlCantidad = document.createElement("span");
                    controlCantidad.className = "campo-cantidad";
                    var input = document.createElement("input");
                    input.type = "number";
                    input.min = "0";
                    input.step = "1";
                    input.inputMode = "numeric";
                    input.setAttribute("aria-label", "Camas asignadas en " + descripcionHabitacion(h));
                    var menos = boton("-", function () { aplicarCantidad(h.habitacionId, String(Number(input.value) - 1)); });
                    var mas = boton("+", function () { aplicarCantidad(h.habitacionId, String(Number(input.value) + 1)); });
                    menos.className = mas.className = "campo-cantidad-boton";
                    menos.setAttribute("aria-label", "Disminuir camas en " + descripcionHabitacion(h));
                    mas.setAttribute("aria-label", "Aumentar camas en " + descripcionHabitacion(h));
                    input.addEventListener("change", function () { aplicarCantidad(h.habitacionId, input.value); });
                    input.addEventListener("keydown", function (evento) { if (evento.key === "Enter") { evento.preventDefault(); input.blur(); } });
                    controlCantidad.append(menos, input, mas);
                    var contenido = document.createElement("span");
                    contenido.className = "habitacion-opcion-contenido";
                    var nombre = document.createElement("strong");
                    nombre.textContent = (h.esPreasignada ? "Preasignada · " : "") + (h.habitacionName || "—");
                    var ubicacion = document.createElement("span");
                    ubicacion.textContent = [h.pabellonName, h.moduloName].filter(Boolean).join(" · ");
                    var genero = document.createElement("span");
                    genero.className = "habitacion-genero";
                    genero.textContent = "Género: " + etiquetaGeneroHabitacion(h.sexo);
                    var disponibilidad = document.createElement("span");
                    disponibilidad.className = "habitacion-disponibilidad";
                    disponibilidad.setAttribute("aria-live", "polite");
                    var cantidad = document.createElement("span");
                    var conector = document.createElement("span");
                    conector.textContent = " de ";
                    var total = document.createElement("span");
                    total.textContent = h.totalCamas;
                    var etiquetaDisponibilidad = document.createElement("span");
                    etiquetaDisponibilidad.textContent = " camas disponibles";
                    disponibilidad.append(cantidad, conector, total, etiquetaDisponibilidad);
                    contenido.append(nombre, ubicacion, genero, disponibilidad, controlCantidad);
                    tarjeta.append(contenido);
                    lista.append(tarjeta);
                    controlesHabitacion.set(h.habitacionId, { input: input, menos: menos, mas: mas, disponibilidad: disponibilidad, cantidad: cantidad });
                });
                actualizarResumen();
            }
            function invalidarCacheOrdenAutomatico() {
                habitacionesOrdenadasPorGenero.clear();
            }
            modulo.addEventListener("change", function () {
                invalidarCacheOrdenAutomatico();
                var filtradas = habitaciones.filter(function (h) { return !modulo.value || String(h.pabellonId) === modulo.value; });
                llenar(piso, opcionesUnicas(filtradas, "moduloId", "moduloName"));
                mostrarHabitaciones();
            });
            piso.addEventListener("change", function () {
                invalidarCacheOrdenAutomatico();
                mostrarHabitaciones();
            });
            filtroGenero.addEventListener("change", function () {
                invalidarCacheOrdenAutomatico();
                mostrarHabitaciones();
            });
            soloCompatibles.addEventListener("change", function () {
                invalidarCacheOrdenAutomatico();
                mostrarHabitaciones();
            });
            busqueda.addEventListener("input", function () {
                invalidarCacheOrdenAutomatico();
                mostrarHabitaciones();
            });
            busqueda.addEventListener("keydown", function (evento) {
                if (evento.key === "Enter") evento.preventDefault();
            });
            llenar(piso, opcionesUnicas(habitaciones, "moduloId", "moduloName"));
            var contador = document.createElement("p");
            contador.className = "habitaciones-contador";
            contador.setAttribute("aria-live", "polite");
            var progresoAsignacion = document.createElement("div");
            progresoAsignacion.className = "asignacion-progreso";
            progresoAsignacion.hidden = true;
            var progresoAsignacionEtiqueta = document.createElement("p");
            progresoAsignacionEtiqueta.className = "asignacion-progreso-etiqueta";
            var progresoAsignacionBarra = document.createElement("div");
            progresoAsignacionBarra.className = "asignacion-progreso-barra";
            progresoAsignacionBarra.setAttribute("role", "progressbar");
            progresoAsignacionBarra.setAttribute("aria-valuemin", "0");
            progresoAsignacionBarra.setAttribute("aria-valuemax", "100");
            var progresoAsignacionRelleno = document.createElement("div");
            progresoAsignacionRelleno.className = "asignacion-progreso-relleno";
            progresoAsignacionBarra.append(progresoAsignacionRelleno);
            progresoAsignacion.append(progresoAsignacionEtiqueta, progresoAsignacionBarra);
            function actualizarProgresoAsignacion(actual, total, modo) {
                var valor = total > 0 ? Math.round((actual / total) * 100) : 0;
                progresoAsignacion.hidden = false;
                var prefijo = modo === "auto" ? "Asignación automática: " : "Guardando asignaciones: ";
                progresoAsignacionEtiqueta.textContent = prefijo + actual + " de " + total;
                progresoAsignacionRelleno.style.width = valor + "%";
                progresoAsignacionBarra.setAttribute("aria-valuenow", String(valor));
                progresoAsignacionBarra.setAttribute("aria-valuetext", valor + "%");
            }
            var instruccion = document.createElement("p");
            instruccion.className = "habitaciones-instruccion";
            instruccion.textContent =
                "Indique camas por habitación en el orden del listado. Si no hay habitación compatible, use «Saltar pasajero» y guarde solo los asignados. Sin género: solo habitaciones mixtas.";
            var siguientePasajero = document.createElement("p");
            siguientePasajero.className = "habitaciones-contador habitaciones-siguiente-fila";
            var siguienteEtiqueta = document.createElement("span");
            siguienteEtiqueta.textContent = "Siguiente pasajero: ";
            var siguienteNombre = document.createElement("strong");
            var saltarSiguiente = boton("Saltar pasajero", saltarSiguientePasajero);
            saltarSiguiente.className = "boton-secundario";
            saltarSiguiente.type = "button";
            saltarSiguiente.title = "Pasa al siguiente sin asignar habitación a este pasajero";
            siguientePasajero.append(siguienteEtiqueta, siguienteNombre, document.createTextNode(" "), saltarSiguiente);
            var crearPasajeroBtn = boton("Crear pasajero (RUT)", function () {
                abrirPasajeroRutAsignacion(detalle, function () {
                    Promise.all([mid("pasajeros", { id: detalle.id }), mid("habitaciones", { id: detalle.id })])
                        .then(function (resp) {
                            var todos = resp[0] && resp[0].pasajeros ? resp[0].pasajeros : resp[0];
                            abrirHabitacionesMultiples(detalle, pasajeros, todos);
                        }).catch(errorEn);
                });
            });
            crearPasajeroBtn.type = "button";
            crearPasajeroBtn.className = "boton-secundario";
            var asignar = document.createElement("button");
            asignar.type = "submit";
            asignar.className = "boton-primario";
            asignar.textContent = "Asignar";
            var automatico = boton("Asignar automático", asignarAutomaticamente);
            automatico.type = "button";
            automatico.className = "boton-secundario";
            automatico.title = "Completa el lote usando los filtros del formulario (pabellón, piso, búsqueda, género y solo compatibles), con las mismas reglas de empresa y disponibilidad.";
            var acciones = document.createElement("div");
            acciones.className = "solicitud-acciones";
            acciones.append(
                boton("Cancelar", function () { abrirDetalle(detalle.id); }),
                asignar,
                automatico);
            var tituloAsignados = document.createElement("h3");
            tituloAsignados.textContent = "Pasajeros asignados";
            var cuerpoAsignacion = document.createElement("div");
            cuerpoAsignacion.className = "solicitud-asignacion-cuerpo";
            var columnaHabitaciones = document.createElement("div");
            columnaHabitaciones.className = "solicitud-asignacion-habitaciones";
            var columnaAsignados = document.createElement("div");
            columnaAsignados.className = "solicitud-asignacion-asignados";
            columnaHabitaciones.append(avisoVacio, lista);
            columnaAsignados.append(tituloAsignados, resumenSeleccion);
            cuerpoAsignacion.append(columnaHabitaciones, columnaAsignados);
            form.prepend(acciones);
            form.append(contador, progresoAsignacion, instruccion, siguientePasajero, crearPasajeroBtn, cuerpoAsignacion);
            mostrarHabitaciones();
            async function guardarAsignaciones(opciones) {
                opciones = opciones || {};
                var modoProgreso = opciones.modoProgreso === "auto" ? "auto" : "manual";
                var plan = [];
                for (var i = 0; i < seleccionadas.length; i++) {
                    if (seleccionadas[i] > 0) {
                        plan.push({ pasajeroId: pasajeros[i].id, habitacionId: seleccionadas[i] });
                    }
                }
                if (!plan.length) {
                    d.mostrarAviso("Asigne al menos una habitación o cancele.", "error");
                    return;
                }
                var pendientes = pasajeros.length - seleccionadas.length;
                var omitidos = seleccionadas.filter(function (id) { return id === 0; }).length;
                if (!opciones.omitirConfirmacion && (pendientes > 0 || omitidos > 0)) {
                    var mensaje = "Se guardarán " + plan.length + " asignación(es).";
                    if (omitidos) mensaje += " " + omitidos + " pasajero(s) quedaron omitidos en este lote.";
                    if (pendientes) mensaje += " " + pendientes + " pasajero(s) no se procesaron en el panel.";
                    mensaje += " ¿Continuar?";
                    if (!window.confirm(mensaje)) return;
                }
                form.querySelectorAll("button, input, select").forEach(function (control) { control.disabled = true; });
                var textoGuardar = asignar.textContent;
                asignar.textContent = "Guardando…";
                var realizados = 0;
                try {
                    for (var j = 0; j < plan.length; j++) {
                        actualizarProgresoAsignacion(j, plan.length, modoProgreso);
                        await mid("asignar", {
                            solicitudId: detalle.id,
                            pasajeroId: plan[j].pasajeroId,
                            habitacionId: plan[j].habitacionId
                        });
                        realizados++;
                        actualizarProgresoAsignacion(realizados, plan.length, modoProgreso);
                    }
                    d.mostrarAviso("Habitaciones asignadas: " + realizados + ".", "success");
                    abrirDetalle(detalle.id);
                } catch (ex) {
                    d.mostrarAviso(ex.message || "No se pudieron guardar las asignaciones.", "error");
                    form.querySelectorAll("button, input, select").forEach(function (control) { control.disabled = false; });
                } finally {
                    asignar.textContent = textoGuardar;
                }
            }
            form.addEventListener("submit", function (e) {
                e.preventDefault();
                guardarAsignaciones();
            });
            d.inicializarSelectores(form);
            d.abrirPanel("Asignar habitaciones", form);
        }).catch(function (ex) { d.mostrarAviso(ex.message, "error"); });
    }
    function abrirImportacion(detalle) {
        var form = document.createElement("form");
        form.className = "formulario solicitud-importacion";
        var aviso = document.createElement("p");
        aviso.textContent = "La importación puede crear usuarios y actualizar nombres, género, grupo y empresa de usuarios existentes. Revise las filas antes de continuar.";
        var plantilla = document.createElement("a");
        plantilla.href = "/Solicitud/PlantillaPasajeros";
        plantilla.textContent = "Descargar plantilla";
        var archivo = campo(form, "Planilla de pasajeros (.xlsx)", "archivo", "file", null, true);
        archivo.accept = ".xlsx,application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        var resultado = document.createElement("div");
        resultado.className = "importacion-resultado";
        resultado.setAttribute("aria-live", "polite");
        var progreso = document.createElement("div");
        progreso.className = "importacion-progreso";
        progreso.hidden = true;
        var progresoEtiqueta = document.createElement("p");
        progresoEtiqueta.className = "importacion-progreso-etiqueta";
        var progresoBarra = document.createElement("div");
        progresoBarra.className = "importacion-progreso-barra";
        progresoBarra.setAttribute("role", "progressbar");
        progresoBarra.setAttribute("aria-valuemin", "0");
        progresoBarra.setAttribute("aria-valuemax", "100");
        var progresoRelleno = document.createElement("div");
        progresoRelleno.className = "importacion-progreso-relleno";
        progresoBarra.append(progresoRelleno);
        var progresoEta = document.createElement("p");
        progresoEta.className = "importacion-progreso-eta";
        progresoEta.hidden = true;
        progreso.append(progresoEtiqueta, progresoBarra, progresoEta);
        var temporizadorProgresoImportacion = null;
        var CLAVE_MS_POR_FILA = "sgh.importacion.msPorFila";
        var MS_POR_FILA_DEFECTO = 250;
        var MS_FIJO_ANTES_PROCESO = 5000;
        function leerMsPorFilaEstimado() {
            try {
                var almacenado = localStorage.getItem(CLAVE_MS_POR_FILA);
                var valor = almacenado ? Number(almacenado) : NaN;
                if (valor > 50 && valor < 8000) return valor;
            } catch (ignorar) { }
            return MS_POR_FILA_DEFECTO;
        }
        function guardarMsPorFilaObservado(msPorFila) {
            if (!isFinite(msPorFila) || msPorFila <= 0) return;
            var anterior = leerMsPorFilaEstimado();
            var mezcla = Math.round(anterior * 0.55 + msPorFila * 0.45);
            try {
                localStorage.setItem(CLAVE_MS_POR_FILA, String(mezcla));
            } catch (ignorar) { }
        }
        function formatearEtaRestante(segundos) {
            if (!isFinite(segundos) || segundos <= 0) return "";
            var total = Math.ceil(segundos);
            if (total < 60) return "~" + total + " s restantes";
            var minutos = Math.floor(total / 60);
            var sobra = total % 60;
            if (sobra === 0) return "~" + minutos + " min restantes";
            return "~" + minutos + " min " + sobra + " s restantes";
        }
        function formatearEtaTotal(segundos) {
            if (!isFinite(segundos) || segundos <= 0) return "";
            var total = Math.ceil(segundos);
            if (total < 60) return "Tiempo estimado total: ~" + total + " s";
            var minutos = Math.floor(total / 60);
            var sobra = total % 60;
            if (sobra === 0) return "Tiempo estimado total: ~" + minutos + " min";
            return "Tiempo estimado total: ~" + minutos + " min " + sobra + " s";
        }
        function formatearDuracionCompletada(ms) {
            if (!isFinite(ms) || ms < 0) return "";
            var totalSeg = Math.round(ms / 1000);
            if (totalSeg < 60) return totalSeg + " s";
            var minutos = Math.floor(totalSeg / 60);
            var sobra = totalSeg % 60;
            if (sobra === 0) return minutos + " min";
            return minutos + " min " + sobra + " s";
        }
        function detenerTemporizadorProgreso() {
            if (temporizadorProgresoImportacion !== null) {
                window.clearInterval(temporizadorProgresoImportacion);
                temporizadorProgresoImportacion = null;
            }
        }
        function estimarMsProcesamiento(cantidadFilas) {
            return MS_FIJO_ANTES_PROCESO + cantidadFilas * leerMsPorFilaEstimado();
        }
        function actualizarProgreso(porcentaje, texto, segundosRestantes, mensajeEta) {
            var valor = Math.max(0, Math.min(100, Math.round(porcentaje)));
            progreso.hidden = false;
            progresoEtiqueta.textContent = texto;
            var eta = mensajeEta || formatearEtaRestante(segundosRestantes);
            progresoEta.hidden = !eta;
            progresoEta.textContent = eta;
            progresoRelleno.style.width = valor + "%";
            progresoBarra.setAttribute("aria-valuenow", String(valor));
            progresoBarra.setAttribute("aria-valuetext", eta ? valor + "% — " + eta : valor + "%");
        }
        function iniciarProgresoProcesamiento(cantidadFilas) {
            detenerTemporizadorProgreso();
            progreso.classList.remove("importacion-progreso-demorado");
            var duracionEstimadaMs = estimarMsProcesamiento(cantidadFilas);
            var inicio = Date.now();
            var textoBase = "Procesando " + cantidadFilas + " filas…";
            var etaTotal = formatearEtaTotal(duracionEstimadaMs / 1000);
            if (etaTotal) progresoEta.textContent = etaTotal;
            progresoEta.hidden = !etaTotal;
            function pintar() {
                var transcurrido = Date.now() - inicio;
                var restanteSeg = (duracionEstimadaMs - transcurrido) / 1000;
                if (restanteSeg > 0) {
                    progreso.classList.remove("importacion-progreso-demorado");
                    var fraccion = Math.min(0.9, transcurrido / duracionEstimadaMs);
                    actualizarProgreso(45 + fraccion * 45, textoBase, restanteSeg);
                    return;
                }
                progreso.classList.add("importacion-progreso-demorado");
                var extraMs = transcurrido - duracionEstimadaMs;
                var avanceExtra = Math.min(8, Math.floor(extraMs / 3000) + 1);
                var valor = 90 + avanceExtra;
                actualizarProgreso(
                    valor,
                    "Guardando en el servidor (" + cantidadFilas + " filas)…",
                    null,
                    "Tarda más de lo estimado; espere sin cerrar el panel. Puede tomar varios minutos en planillas grandes.");
            }
            pintar();
            temporizadorProgresoImportacion = window.setInterval(pintar, 1000);
            return function finalizarProcesamiento(observadoMs) {
                detenerTemporizadorProgreso();
                progreso.classList.remove("importacion-progreso-demorado");
                if (cantidadFilas > 0 && observadoMs > 0) {
                    guardarMsPorFilaObservado(observadoMs / cantidadFilas);
                }
            };
        }
        function pintarResultadoImportacion(datos, duracionMs) {
            resultado.replaceChildren();
            var filasResultado = datos.filas || [];
            var rechazadas = filasResultado.filter(function (fila) { return !fila.procesada; });
            var titulo = document.createElement("h3");
            titulo.textContent = "Resultado de la importación";
            var resumen = document.createElement("dl");
            resumen.className = "importacion-resumen";
            [
                ["Total de filas", filasResultado.length],
                ["Procesadas", filasResultado.length - rechazadas.length],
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
            resultado.append(titulo);
            if (duracionMs > 0 && filasResultado.length > 0) {
                var duracion = document.createElement("p");
                duracion.className = "importacion-progreso-eta";
                var textoDuracion = formatearDuracionCompletada(duracionMs);
                var msFila = Math.round(duracionMs / filasResultado.length);
                duracion.textContent = "Tiempo total: " + textoDuracion
                    + " (" + filasResultado.length + " filas, ~" + (msFila / 1000).toFixed(1) + " s por fila en el servidor).";
                resultado.append(duracion);
            }
            resultado.append(resumen);
            if (!rechazadas.length) {
                var completo = document.createElement("p");
                completo.className = "importacion-completa";
                completo.textContent = "No hay filas pendientes de revisión.";
                resultado.append(completo);
                return;
            }
            d.mostrarAviso("Hay filas de la importación pendientes de revisión.", "error");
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
            resultado.append(subtitulo, lista);
        }
        var enviarArchivoProgreso = d.enviarArchivoConProgreso || d.enviarArchivo;
        var importar = document.createElement("button");
        importar.type = "submit";
        importar.className = "boton-primario";
        importar.textContent = "Importar";
        form.prepend(aviso, plantilla);
        form.append(importar, progreso, resultado, boton("Volver a la solicitud", function () { abrirDetalle(detalle.id); }));
        form.addEventListener("submit", function (e) {
            e.preventDefault();
            if (!form.reportValidity() || !window.confirm("La carga puede modificar usuarios existentes. ¿Desea continuar?")) return;
            importar.disabled = true;
            archivo.disabled = true;
            resultado.replaceChildren();
            detenerTemporizadorProgreso();
            var inicioImportacion = Date.now();
            var inicioSubida = inicioImportacion;
            actualizarProgreso(0, "Subiendo planilla…");
            var leerUrl = "/Solicitud/LeerPlanillaPasajeros";
            enviarArchivoProgreso(leerUrl, archivo.files[0], {}, {
                onUploadProgress: function (fraccion) {
                    var restanteSeg;
                    if (fraccion > 0.03) {
                        var transcurrido = Date.now() - inicioSubida;
                        restanteSeg = ((transcurrido / fraccion) * (1 - fraccion)) / 1000;
                    }
                    actualizarProgreso(fraccion * 35, "Subiendo planilla…", restanteSeg);
                }
            }).then(function (lectura) {
                var filasPlanilla = lectura.filas || [];
                if (!filasPlanilla.length) {
                    throw new Error("La planilla no contiene filas para importar.");
                }
                actualizarProgreso(38, "Preparando solicitud…");
                return mid("prepararimportacion", { id: detalle.id }).then(function () {
                    return filasPlanilla;
                });
            }).then(function (filasPlanilla) {
                var cerrarProgreso = iniciarProgresoProcesamiento(filasPlanilla.length);
                var inicioProceso = Date.now();
                return mid("cargarfilas", {
                    id: detalle.id,
                    prepararPeriodo: "0",
                    filas: filasPlanilla
                }).then(function (resp) {
                    cerrarProgreso(Date.now() - inicioProceso);
                    var duracionTotalMs = Date.now() - inicioImportacion;
                    var textoFin = "Importación finalizada en " + formatearDuracionCompletada(duracionTotalMs) + ".";
                    actualizarProgreso(100, textoFin);
                    progresoEta.hidden = true;
                    var filasResp = (resp && resp.filas) ? resp.filas : [];
                    return { filas: filasResp, duracionMs: duracionTotalMs };
                }, function (error) {
                    cerrarProgreso(0);
                    throw error;
                });
            }).then(function (datos) {
                pintarResultadoImportacion(datos, datos.duracionMs || 0);
            }).catch(function (ex) {
                detenerTemporizadorProgreso();
                d.mostrarAviso(ex.message, "error");
            }).finally(function () {
                importar.disabled = false;
                archivo.disabled = false;
            });
        });
        d.abrirPanel("Importar pasajeros", form);
    }
    function fila(origen) {
        return { acciones: origen, numero: origen.numero, fecha: fecha(origen.fecha),
            empresa: origen.empresa, solicitante: origen.solicitante || "", estado: origen.estado || "" };
    }
    function columnas() {
        return ["acciones", "numero", "fecha", "empresa", "solicitante", "estado"].map(function (nombre) {
            if (nombre === "acciones") return { data: nombre, orderable: false, createdCell: function (td, dato) {
                td.replaceChildren(boton("Ver", function () { abrirDetalle(dato.numero); }));
            } };
            return { data: nombre, render: DataTable.render.text() };
        });
    }
    return { filtros: filtros, filtroInicial: filtroInicial, buscar: buscar,
        fila: fila, columnas: columnas, enlazarFiltros: enlazarFiltros, sincronizarFiltros: sincronizarFiltros,
        abrirNueva: function () { abrirFormulario(null); } };
}
