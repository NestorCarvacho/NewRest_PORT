import { crearPanelLateral } from "../core/panel-lateral.js";
import { crearDataTableMaestros } from "../core/maestros-pagina.js";
import {
    destruirCombosEn,
    inicializarCombosEn,
    marcarComboBuscable
} from "../core/combo-buscable.js";
import { intentarRedirigirIngreso } from "../core/ingreso.js";

export const configuraciones = {
    turnos: {
        nombre: "Turnos",
        singular: "turno",
        puedeCrear: true,
        puedeEliminar: true,
        ruta: "/Configuracion/Mid/MidTurnos.cs",
        campos: [
            { nombre: "nombre", etiqueta: "Nombre", tipo: "text", maxLength: 20, requerido: true },
            { nombre: "diasTrabajados", etiqueta: "Días trabajados", tipo: "number", requerido: true },
            { nombre: "diasLibres", etiqueta: "Días libres", tipo: "number", requerido: true },
            { nombre: "sabanasProgramados", etiqueta: "Sábanas programadas", tipo: "number", requerido: true },
            { nombre: "tipoTurnoTabla", etiqueta: "Tabla tipo de turno", tipo: "number", requerido: true },
            { nombre: "tipoTurno", etiqueta: "Tipo de turno", tipo: "text", maxLength: 450, requerido: true },
            { nombre: "inactivo", etiqueta: "Inactivo", tipo: "checkbox" }
        ],
        columnas: [
            ["nombre", "Nombre"],
            ["diasTrabajados", "Días trabajados"],
            ["diasLibres", "Días libres"],
            ["sabanasProgramados", "Sábanas programadas"],
            ["tipoTurno", "Tipo de turno"],
            ["isActive", "Activo"]
        ],
        filtros: [
            { nombre: "nombre", etiqueta: "Nombre", tipo: "search" },
            { nombre: "incluirInactivas", etiqueta: "Incluir inactivos", tipo: "checkbox" }
        ]
    },
    precios: {
        nombre: "Precios",
        singular: "precio",
        puedeCrear: false,
        puedeEliminar: false,
        ruta: "/Configuracion/Mid/MidPrecios.cs",
        campos: [
            { nombre: "precioAlojamiento", etiqueta: "Precio alojamiento", tipo: "number", step: "0.01", requerido: true },
            { nombre: "alojamientoActivo", etiqueta: "Alojamiento activo", tipo: "checkbox" },
            { nombre: "precioLavadoSabana", etiqueta: "Precio lavado sábanas", tipo: "number", step: "0.01", requerido: true },
            { nombre: "lavadoSabanasActivo", etiqueta: "Lavado sábanas activo", tipo: "checkbox" },
            { nombre: "precioJabon", etiqueta: "Precio jabón", tipo: "number", step: "0.01", requerido: true },
            { nombre: "jabonActivo", etiqueta: "Jabón activo", tipo: "checkbox" },
            { nombre: "precioShampoo", etiqueta: "Precio shampoo", tipo: "number", step: "0.01", requerido: true },
            { nombre: "shampooActivo", etiqueta: "Shampoo activo", tipo: "checkbox" },
            { nombre: "precioLavadoToalla", etiqueta: "Precio lavado toallas", tipo: "number", step: "0.01", requerido: true },
            { nombre: "lavadoToallaActivo", etiqueta: "Lavado toallas activo", tipo: "checkbox" }
        ],
        columnas: [
            ["precioAlojamiento", "Precio alojamiento"],
            ["alojamientoActivo", "Alojamiento activo"],
            ["precioLavadoSabana", "Precio lavado sábanas"],
            ["lavadoSabanasActivo", "Lavado sábanas activo"],
            ["precioJabon", "Precio jabón"],
            ["jabonActivo", "Jabón activo"],
            ["precioShampoo", "Precio shampoo"],
            ["shampooActivo", "Shampoo activo"],
            ["precioLavadoToalla", "Precio lavado toallas"],
            ["lavadoToallaActivo", "Lavado toallas activo"]
        ]
    },
    plantillasubicacion: {
        nombre: "Plantillas de ubicación",
        singular: "plantilla de ubicación",
        puedeCrear: true,
        puedeEliminar: true,
        ruta: "/Configuracion/Mid/MidPlantillasUbicacion.cs",
        campos: [
            { nombre: "nombre", etiqueta: "Nombre", tipo: "text", maxLength: 30, requerido: true },
            { nombre: "inactivo", etiqueta: "Inactivo", tipo: "checkbox" },
            { nombre: "personasCantidadMin", etiqueta: "Cantidad Mín. de personas", tipo: "number", min: 1, max: 10000, maxLength: 5 },
            { nombre: "personasCantidadMax", etiqueta: "Cantidad Máx. de personas", tipo: "number", min: 1, max: 10000, maxLength: 5 },
            { nombre: "minutosMin", etiqueta: "Minutos mínimos", tipo: "number", min: 0, max: 1440, step: 30, maxLength: 4 },
            { nombre: "minutosMax", etiqueta: "Minutos Máximos", tipo: "number", min: 0, max: 1440, step: 30, maxLength: 4 },
            { nombre: "tieneServiciosAlimentacion", etiqueta: "Servicios de alimentación", tipo: "nullable-checkbox" },
            { nombre: "fechaReservaDesde", etiqueta: "Agenda Desde", tipo: "date" },
            { nombre: "fechaReservaHasta", etiqueta: "Agenda Hasta", tipo: "date" },
            { nombre: "reservaDiasAnticipacion", etiqueta: "Días anticipación", tipo: "number", min: 1, max: 10000, maxLength: 5 },
            { nombre: "reservaDiasCancelacion", etiqueta: "Días previos cancelación", tipo: "number", min: 1, max: 10000, maxLength: 5 },
            { nombre: "reservaTotalEnMes", etiqueta: "Total Agendas Usuario/Mes", tipo: "number", min: 1, max: 10000, maxLength: 5 },
            { nombre: "diasSemana", etiqueta: "Horario semanal", tipo: "textarea" },
            { nombre: "archivo", etiqueta: "Adjunto", tipo: "file" },
            { nombre: "eliminarArchivo", etiqueta: "Eliminar adjunto actual", tipo: "checkbox" },
            { nombre: "imagen", etiqueta: "Imagen", tipo: "file" },
            { nombre: "eliminarImagen", etiqueta: "Eliminar imagen actual", tipo: "checkbox" }
        ],
        columnas: [
            ["nombre", "Nombre"],
            ["isActive", "Activo"],
            ["personasCantidadMin", "Personas mínimas"],
            ["personasCantidadMax", "Personas máximas"],
            ["tieneServiciosAlimentacion", "Servicios de alimentación"]
        ],
        filtros: [
            { nombre: "incluirInactivas", etiqueta: "Incluir inactivas", tipo: "checkbox" }
        ],
        descargas: true
    },
    activos: {
        nombre: "Activos",
        singular: "activo",
        puedeCrear: true,
        puedeEliminar: true,
        ruta: "/Configuracion/Mid/MidActivos.cs",
        campos: [
            { nombre: "codigo", etiqueta: "Código", tipo: "text", maxLength: 50, requerido: true },
            { nombre: "nombre", etiqueta: "Nombre", tipo: "text", maxLength: 50, requerido: true },
            { nombre: "descripcion", etiqueta: "Descripción", tipo: "text", maxLength: 255 },
            { nombre: "habitacionId", etiqueta: "Habitación", tipo: "select", catalogo: "habitaciones", requerido: true },
            { nombre: "clasificacion", etiqueta: "Clasificación", tipo: "text", maxLength: 100 },
            { nombre: "m2", etiqueta: "Superficie (m²)", tipo: "number" },
            { nombre: "modelo", etiqueta: "Modelo", tipo: "text", maxLength: 30 },
            { nombre: "serie", etiqueta: "Serie", tipo: "text", maxLength: 30 },
            { nombre: "observacion", etiqueta: "Observación", tipo: "text", maxLength: 500 }
        ],
        columnas: [
            ["codigo", "Código"],
            ["nombre", "Nombre"],
            ["descripcion", "Descripción"],
            ["clasificacionNombre", "Clasificación"],
            ["m2", "Superficie (m²)"],
            ["pabellonNombre", "Pabellón"],
            ["moduloNombre", "Módulo"],
            ["habitacionNombre", "Habitación"]
        ],
        filtros: [
            { nombre: "nombre", etiqueta: "Nombre", tipo: "search" },
            { nombre: "pabellonId", etiqueta: "Pabellón", tipo: "select", catalogo: "pabellones" },
            { nombre: "moduloId", etiqueta: "Módulo", tipo: "select", catalogo: "modulos" },
            { nombre: "habitacionId", etiqueta: "Habitación", tipo: "select", catalogo: "habitaciones" }
        ]
    }
};

function nodo(tag, texto, clase) {
    const elemento = document.createElement(tag);
    if (texto !== undefined && texto !== null) elemento.textContent = String(texto);
    if (clase) elemento.className = clase;
    return elemento;
}

function crearModulo(raiz) {
    if (raiz.dataset.maestroOperativoIniciado === "1") return;
    raiz.dataset.maestroOperativoIniciado = "1";
    const tipo = raiz.dataset.maestroOperativo;
    const config = configuraciones[tipo];
    if (!config) return;

    const estado = raiz.querySelector("[data-estado]");
    const listado = raiz.querySelector("[data-listado]");
    const token = raiz.querySelector("input[name='__RequestVerificationToken']")?.value;
    const lateral = crearPanelLateral();
    const filtros = {};
    let tablaInteractiva;
    let catalogosActivos;
    let adjuntosDisponibles = false;

    function aviso(mensaje, error) {
        estado.textContent = mensaje || "";
        estado.hidden = !mensaje;
        estado.setAttribute("role", error ? "alert" : "status");
    }

    async function enviarEn(ruta, opcion, datos) {
        const respuesta = await fetch(ruta, {
            method: "POST",
            credentials: "same-origin",
            headers: {
                "Content-Type": "application/json",
                "RequestVerificationToken": token || ""
            },
            body: JSON.stringify(Object.assign({ opcion: opcion }, datos || {}))
        });
        const cuerpo = await respuesta.json();
        const registros = cuerpo && cuerpo.registros;
        if (registros && intentarRedirigirIngreso(registros)) {
            return new Promise(function () { /* redirección al login */ });
        }
        if (!respuesta.ok || !registros || registros.resultado === false) {
            throw new Error(registros?.mensaje || "No se pudo completar la operación.");
        }
        return registros;
    }

    function enviar(opcion, datos) {
        return enviarEn(config.ruta, opcion, datos);
    }

    async function cargarCatalogosActivos() {
        if (!catalogosActivos) {
            catalogosActivos = Promise.all([
                enviarEn("/Habitacion/Mid/MidHabitaciones.cs", "catalogo"),
                enviarEn("/Habitacion/Mid/MidHabitaciones.cs", "listar")
            ]).then(([estructura, respuestaHabitaciones]) => ({
                pabellones: estructura.pabellones || [],
                modulos: estructura.modulos || [],
                habitaciones: respuestaHabitaciones.filas || []
            })).catch(error => {
                catalogosActivos = null;
                throw error;
            });
        }
        return catalogosActivos;
    }

    function opcionesCatalogo(catalogo, nombre) {
        if (nombre === "habitaciones") {
            return (catalogo.habitaciones || []).map(habitacion => ({
                id: habitacion.id,
                etiqueta: [habitacion.pabellonNombre, habitacion.moduloNombre, habitacion.nombre]
                    .filter(Boolean)
                    .join(" / ")
            }));
        }
        return (catalogo[nombre] || []).map(item => ({ id: item.id, etiqueta: item.etiqueta }));
    }

    function cerrarPanel() {
        const cuerpo = document.getElementById("panel-cuerpo");
        if (cuerpo) destruirCombosEn(cuerpo);
        lateral.cerrar();
    }

    function formato(valor) {
        if (typeof valor === "boolean") return valor ? "Sí" : "No";
        if (typeof valor === "number") return new Intl.NumberFormat("es-CL", { maximumFractionDigits: 2 }).format(valor);
        return valor == null ? "" : valor;
    }

    function boton(etiqueta, accion) {
        const control = nodo("button", etiqueta, "boton-secundario");
        control.type = "button";
        control.addEventListener("click", accion);
        return control;
    }

    function pintar(filas) {
        if (tablaInteractiva) {
            tablaInteractiva.destroy();
            tablaInteractiva = null;
        }
        listado.replaceChildren();
        const tabla = nodo("table", undefined, "tabla modulo-tabla");
        const thead = nodo("thead");
        const encabezado = nodo("tr");
        config.columnas.forEach(([, etiqueta]) => {
            const th = nodo("th", etiqueta);
            th.scope = "col";
            encabezado.append(th);
        });
        const thAcciones = nodo("th", "Acciones");
        thAcciones.scope = "col";
        encabezado.append(thAcciones);
        thead.append(encabezado);
        const tbody = nodo("tbody");

        filas.forEach(function (fila) {
            const tr = nodo("tr");
            config.columnas.forEach(([campo]) => tr.append(nodo("td", formato(fila[campo]))));
            const celdaAcciones = nodo("td");
            const acciones = nodo("div", undefined, "celda-acciones");
            acciones.append(boton("Editar", () => abrirFormulario(fila.id)));
            if (config.descargas && adjuntosDisponibles) {
                if (fila.archivoId) acciones.append(boton("Descargar adjunto", () => descargar(fila.id, fila.archivoId)));
                if (fila.imagenId) acciones.append(boton("Descargar imagen", () => descargar(fila.id, fila.imagenId)));
            }
            if (config.puedeEliminar && tipo !== "precios" && (tipo !== "plantillasubicacion" || adjuntosDisponibles))
                acciones.append(boton("Eliminar", () => eliminar(fila)));
            celdaAcciones.append(acciones);
            tr.append(celdaAcciones);
            tbody.append(tr);
        });

        tabla.append(thead, tbody);
        listado.append(tabla);
        tablaInteractiva = crearDataTableMaestros(tabla);
        raiz._destruirMaestroOperativo = function () {
            if (tablaInteractiva) tablaInteractiva.destroy();
            tablaInteractiva = null;
        };
    }

    async function cargar() {
        aviso("Cargando…");
        const datos = Object.assign({}, filtros);
        try {
            const resultado = await enviar("listar", datos);
            if (tipo === "plantillasubicacion") {
                adjuntosDisponibles = resultado.adjuntosDisponibles === true;
            }
            pintar(Array.isArray(resultado) ? resultado : (resultado.filas || []));
            aviso("");
        } catch (error) {
            aviso(error.message, true);
        }
    }

    function crearCampo(definicion, detalle, contenedor, catalogo) {
        const { nombre, etiqueta, tipo: tipoCampo, maxLength, requerido, step, min, max } = definicion;
        const envoltorio = nodo("label", undefined, "campo");
        envoltorio.append(nodo("span", etiqueta));
        let control;
        if (tipoCampo === "select") {
            control = document.createElement("select");
            const vacio = nodo("option", "Seleccione");
            vacio.value = "";
            control.append(vacio);
            const opciones = opcionesCatalogo(catalogo, definicion.catalogo);
            if (detalle?.[nombre] != null && !opciones.some(opcion => String(opcion.id) === String(detalle[nombre]))) {
                opciones.push({ id: detalle[nombre], etiqueta: "Habitación " + detalle[nombre] });
            }
            opciones.forEach(opcion => {
                const item = nodo("option", opcion.etiqueta);
                item.value = String(opcion.id);
                control.append(item);
            });
            control.value = detalle?.[nombre] == null ? "" : String(detalle[nombre]);
            marcarComboBuscable(control);
        } else if (tipoCampo === "textarea") {
            control = nodo("textarea");
            control.rows = 5;
            control.value = JSON.stringify(detalle?.diasSemana || [], null, 2);
        } else if (tipoCampo === "nullable-checkbox") {
            control = document.createElement("select");
            [["", "Sin definir"], ["true", "Sí"], ["false", "No"]].forEach(([valor, texto]) => {
                const opcion = nodo("option", texto);
                opcion.value = valor;
                control.append(opcion);
            });
            control.value = detalle?.[nombre] == null ? "" : String(detalle[nombre]);
        } else {
            control = document.createElement("input");
            control.type = tipoCampo;
            if (maxLength) control.maxLength = maxLength;
            if (requerido) control.required = true;
            if (step) control.step = step;
            if (min != null) control.min = min;
            if (max != null) control.max = max;
            if (tipoCampo === "checkbox") {
                control.checked = nombre === "inactivo" ? detalle?.isActive === false : !!detalle?.[nombre];
                control.setAttribute("role", "switch");
                envoltorio.classList.add("campo-interruptor");
            } else if (tipoCampo !== "file") {
                const dato = nombre === "inactivo" ? detalle?.isActive === false : detalle?.[nombre];
                control.value = dato == null ? "" : (tipoCampo === "date" ? String(dato).slice(0, 10) : String(dato));
            } else {
                control.accept = nombre === "imagen" ? "image/*" : "*/*";
                const actual = detalle?.[nombre];
                if (actual?.nombre) envoltorio.append(nodo("small", "Actual: " + actual.nombre));
            }
        }
        control.name = nombre;
        control.dataset.campo = nombre;
        if (requerido) {
            const limpiarError = () => {
                envoltorio.classList.remove("campo-error");
                control.removeAttribute("aria-invalid");
            };
            control.addEventListener("input", limpiarError);
            control.addEventListener("change", limpiarError);
        }
        envoltorio.append(control);
        contenedor.append(envoltorio);
    }

    function crearFormularioPlantilla(detalle, campos) {
        const form = nodo("form", undefined, "formulario formulario-maestro-operativo formulario-plantilla-ubicacion");
        form.noValidate = true;

        const informacion = nodo("section", undefined, "plantilla-informacion");
        informacion.append(nodo("h3", "Información de la Plantilla", "formulario-titulo"));
        if (detalle) {
            const identificador = nodo("div", undefined, "campo plantilla-identificador");
            identificador.append(nodo("span", "Id"), nodo("output", detalle.id));
            informacion.append(identificador);
        }
        const datosPrincipales = nodo("div", undefined, "plantilla-datos-principales");
        crearCampo(campos.find(campo => campo.nombre === "nombre"), detalle, datosPrincipales);
        crearCampo(
            Object.assign({}, campos.find(campo => campo.nombre === "inactivo"), { etiqueta: "Activo" }),
            detalle,
            datosPrincipales
        );
        datosPrincipales.querySelector("[data-campo='inactivo']").checked = detalle?.isActive !== false;
        informacion.append(datosPrincipales);
        form.append(informacion);

        const definicionesPestanas = [
            ["agenda", "Configuración Agenda"],
            ["semana", "Configuración Semana"],
            ["archivos", "Archivos"]
        ];
        const listaPestanas = nodo("div", undefined, "plantilla-pestanas");
        listaPestanas.setAttribute("role", "tablist");
        listaPestanas.setAttribute("aria-label", "Secciones de la plantilla");
        const paneles = new Map();
        const pestanas = new Map();

        function seleccionarPestana(clave, enfocar) {
            definicionesPestanas.forEach(([id]) => {
                const activa = id === clave;
                const pestana = pestanas.get(id);
                const panel = paneles.get(id);
                pestana.setAttribute("aria-selected", String(activa));
                pestana.tabIndex = activa ? 0 : -1;
                pestana.classList.toggle("plantilla-pestana-activa", activa);
                panel.hidden = !activa;
                if (activa && enfocar) pestana.focus();
            });
        }

        definicionesPestanas.forEach(([id, etiqueta], indice) => {
            const pestana = nodo("button", etiqueta, "plantilla-pestana");
            pestana.type = "button";
            pestana.id = "plantilla-tab-" + id;
            pestana.setAttribute("role", "tab");
            pestana.setAttribute("aria-controls", "plantilla-panel-" + id);
            pestana.setAttribute("aria-selected", String(indice === 0));
            pestana.tabIndex = indice === 0 ? 0 : -1;
            pestana.addEventListener("click", () => seleccionarPestana(id, false));
            pestana.addEventListener("keydown", evento => {
                const actual = definicionesPestanas.findIndex(([clave]) => clave === id);
                let siguiente = actual;
                if (evento.key === "ArrowRight") siguiente = (actual + 1) % definicionesPestanas.length;
                else if (evento.key === "ArrowLeft") siguiente = (actual + definicionesPestanas.length - 1) % definicionesPestanas.length;
                else if (evento.key === "Home") siguiente = 0;
                else if (evento.key === "End") siguiente = definicionesPestanas.length - 1;
                else return;
                evento.preventDefault();
                seleccionarPestana(definicionesPestanas[siguiente][0], true);
            });
            pestanas.set(id, pestana);
            listaPestanas.append(pestana);
        });
        form.append(listaPestanas);

        definicionesPestanas.forEach(([id]) => {
            const panel = nodo("section", undefined, "plantilla-panel");
            panel.id = "plantilla-panel-" + id;
            panel.setAttribute("role", "tabpanel");
            panel.setAttribute("aria-labelledby", "plantilla-tab-" + id);
            panel.tabIndex = 0;
            panel.hidden = id !== "agenda";
            paneles.set(id, panel);
            form.append(panel);
        });

        const camposAgenda = campos.filter(campo =>
            !["nombre", "inactivo", "diasSemana", "archivo", "eliminarArchivo", "imagen", "eliminarImagen"].includes(campo.nombre));
        const grillaAgenda = nodo("div", undefined, "plantilla-agenda-grilla");
        camposAgenda.forEach(campo => crearCampo(campo, detalle, grillaAgenda));
        paneles.get("agenda").append(
            nodo("h3", "Configuración Agenda", "formulario-titulo"),
            grillaAgenda
        );

        const panelSemana = paneles.get("semana");
        panelSemana.append(
            nodo("h3", "Configuración Semana", "formulario-titulo"),
            nodo("p", "Selecciona los días y define el horario de atención.")
        );
        const grillaSemana = nodo("div", undefined, "plantilla-semana-grilla");
        const encabezadoSemana = nodo("div", undefined, "plantilla-semana-encabezado");
        ["Día", "Activo", "Hora inicio", "Hora término"].forEach(etiqueta =>
            encabezadoSemana.append(nodo("span", etiqueta)));
        grillaSemana.append(encabezadoSemana);
        const dias = [
            [1, "Lunes"], [2, "Martes"], [3, "Miércoles"], [4, "Jueves"],
            [5, "Viernes"], [6, "Sábado"], [7, "Domingo"]
        ];
        const diasExistentes = new Map((detalle?.diasSemana || []).map(dia => [dia.diaNumber, dia]));
        dias.forEach(([numero, nombre]) => {
            const diaExistente = diasExistentes.get(numero);
            const fila = nodo("div", undefined, "plantilla-semana-fila");
            fila.dataset.dia = String(numero);
            fila.append(nodo("span", nombre, "plantilla-semana-nombre"));

            const selectorDia = nodo("label", undefined, "plantilla-semana-selector");
            const activo = document.createElement("input");
            activo.type = "checkbox";
            activo.checked = diaExistente?.isSelected === true;
            activo.setAttribute("aria-label", nombre + " activo");
            selectorDia.append(activo, nodo("span", "Activo"));
            fila.append(selectorDia);

            [["horaInicio", "Hora inicio"], ["horaTermino", "Hora término"]].forEach(([campo, etiqueta]) => {
                const control = document.createElement("input");
                control.type = "time";
                control.step = "1800";
                control.value = diaExistente?.[campo] ? String(diaExistente[campo]).slice(0, 5) : "";
                control.disabled = !activo.checked;
                control.setAttribute("aria-label", etiqueta + " " + nombre);
                control.dataset.hora = campo;
                const grupoHora = nodo("label", undefined, "plantilla-semana-hora");
                grupoHora.append(nodo("span", etiqueta), control);
                fila.append(grupoHora);
            });
            activo.addEventListener("change", () => {
                fila.querySelectorAll("input[type='time']").forEach(control => {
                    control.disabled = !activo.checked;
                    if (!activo.checked) control.value = "";
                });
                actualizarDiasSemana();
            });
            fila.querySelectorAll("input[type='time']").forEach(control =>
                control.addEventListener("change", actualizarDiasSemana));
            grillaSemana.append(fila);
        });
        const campoDias = document.createElement("input");
        campoDias.type = "hidden";
        campoDias.name = "diasSemana";
        campoDias.dataset.campo = "diasSemana";
        panelSemana.append(grillaSemana, campoDias);

        function actualizarDiasSemana() {
            campoDias.value = JSON.stringify(Array.from(grillaSemana.querySelectorAll(".plantilla-semana-fila"), fila => {
                const hora = campo => fila.querySelector(`[data-hora="${campo}"]`).value;
                const seleccion = fila.querySelector("input[type='checkbox']");
                return {
                    id: diasExistentes.get(Number(fila.dataset.dia))?.id || 0,
                    diaNumber: Number(fila.dataset.dia),
                    isSelected: seleccion.checked,
                    horaInicio: seleccion.checked && hora("horaInicio") ? hora("horaInicio") + ":00" : null,
                    horaTermino: seleccion.checked && hora("horaTermino") ? hora("horaTermino") + ":00" : null
                };
            }));
        }
        actualizarDiasSemana();

        const panelArchivos = paneles.get("archivos");
        panelArchivos.append(nodo("h3", "Archivos", "formulario-titulo"));
        if (!adjuntosDisponibles) {
            const limitacionArchivos = nodo(
                "p",
                "El almacenamiento HOTELDB_FILES no está disponible. La carga, descarga y eliminación de archivos están deshabilitadas; los datos de la plantilla sí se pueden consultar y guardar.",
                "plantilla-aviso-archivos"
            );
            limitacionArchivos.setAttribute("role", "status");
            panelArchivos.append(limitacionArchivos);
        } else {
            const grillaArchivos = nodo("div", undefined, "formulario-grilla");
            campos.filter(campo => ["archivo", "eliminarArchivo", "imagen", "eliminarImagen"].includes(campo.nombre))
                .forEach(campo => crearCampo(campo, detalle, grillaArchivos));
            panelArchivos.append(grillaArchivos);
        }

        inicializarCombosEn(form);
        return form;
    }

    async function archivoSeleccionado(control, metadata) {
        const archivo = control.files?.[0];
        if (!archivo) return metadata || null;
        const contenido = await new Promise(function (resolve, reject) {
            const lector = new FileReader();
            lector.onload = () => resolve(String(lector.result).split(",")[1] || "");
            lector.onerror = () => reject(new Error("No se pudo leer el archivo seleccionado."));
            lector.readAsDataURL(archivo);
        });
        return { nombre: archivo.name, contentType: archivo.type || "application/octet-stream", contenidoBase64: contenido };
    }

    async function abrirFormulario(id) {
        aviso("Cargando formulario…");
        try {
            const detalle = id ? await enviar("obtener", { id: id }) : null;
            const campos = config.campos.filter(definicion =>
                adjuntosDisponibles || !["archivo", "eliminarArchivo", "imagen", "eliminarImagen"].includes(definicion.nombre));
            let form;
            if (tipo === "plantillasubicacion") {
                form = crearFormularioPlantilla(detalle, campos);
            } else {
                form = nodo("form", undefined, "formulario formulario-maestro-operativo");
                form.noValidate = true;
                const grilla = nodo("div", undefined, "formulario-grilla");
                const catalogo = tipo === "activos" ? await cargarCatalogosActivos() : null;
                campos.forEach(definicion => crearCampo(definicion, detalle, grilla, catalogo));
                form.append(grilla);
                inicializarCombosEn(form);
            }
            if (tipo === "activos" && detalle)
                form.append(nodo("p", "Limitación del procedimiento legado: la edición no persiste el campo descripción."));

            const pie = nodo("div", undefined, "formulario-pie");
            pie.append(boton("Cancelar", cerrarPanel));
            const guardar = nodo("button", "Guardar", "boton-primario");
            guardar.type = "submit";
            pie.append(guardar);
            form.append(pie);

            form.addEventListener("submit", async function (evento) {
                evento.preventDefault();
                form.querySelectorAll(".campo-error").forEach(campo => campo.classList.remove("campo-error"));
                const campoInvalido = campos.find(definicion => {
                    if (!definicion.requerido) return false;
                    const control = form.querySelector(`[data-campo="${definicion.nombre}"]`);
                    return !String(control?.value || "").trim();
                });
                if (campoInvalido) {
                    const control = form.querySelector(`[data-campo="${campoInvalido.nombre}"]`);
                    const campo = control.closest(".campo");
                    campo.classList.add("campo-error");
                    control.setAttribute("aria-invalid", "true");
                    const selector = control.nextElementSibling?.querySelector(".select2-selection");
                    (selector || control).focus();
                    return;
                }
                if (!form.reportValidity()) return;
                guardar.disabled = true;
                try {
                    const datos = {};
                    for (const definicion of campos) {
                        const { nombre, tipo: tipoCampo } = definicion;
                        const control = form.querySelector(`[data-campo="${nombre}"]`);
                        if (tipoCampo === "checkbox") {
                            datos[nombre] = tipo === "plantillasubicacion" && nombre === "inactivo"
                                ? !control.checked
                                : control.checked;
                        } else if (tipoCampo === "nullable-checkbox") {
                            datos[nombre] = control.value === "" ? null : control.value === "true";
                        } else if (tipoCampo === "number") {
                            datos[nombre] = control.value === "" ? null : Number(control.value);
                        } else if (tipoCampo === "textarea") {
                            try { datos[nombre] = JSON.parse(control.value || "[]"); }
                            catch (_) { throw new Error("El horario semanal debe ser un JSON válido."); }
                        } else if (tipoCampo === "file") {
                            const borrarAdjunto = nombre === "archivo" ? "eliminarArchivo" : "eliminarImagen";
                            datos[nombre] = form.querySelector(`[data-campo="${borrarAdjunto}"]`)?.checked
                                ? null
                                : await archivoSeleccionado(control, detalle?.[nombre]);
                        } else {
                            datos[nombre] = control.value;
                        }
                    }
                    if (detalle) datos.id = detalle.id;
                    await enviar(detalle ? "editar" : "crear", datos);
                    cerrarPanel();
                    aviso(detalle ? "Registro actualizado." : "Registro creado.");
                    await cargar();
                } catch (error) {
                    aviso(error.message, true);
                    guardar.disabled = false;
                }
            });

            lateral.abrir((detalle ? "Editar " : "Nuevo ") + config.singular, form);
            aviso("");
        } catch (error) {
            aviso(error.message, true);
        }
    }

    async function abrirFiltros() {
        if (!config.filtros) return;
        const catalogo = tipo === "activos" ? await cargarCatalogosActivos() : null;
        const form = nodo("form", undefined, "formulario formulario-filtros-modulo");
        form.append(nodo("h3", "Criterios", "formulario-titulo"));
        const grilla = nodo("div", undefined, "formulario-grilla");
        config.filtros.forEach(function (definicion) {
            const campo = nodo("label", undefined, "campo");
            campo.append(nodo("span", definicion.etiqueta));
            const control = definicion.tipo === "select"
                ? document.createElement("select")
                : document.createElement("input");
            if (definicion.tipo === "select") {
                const todas = nodo("option", "Todos");
                todas.value = "";
                control.append(todas);
                opcionesCatalogo(catalogo, definicion.catalogo).forEach(opcion => {
                    const item = nodo("option", opcion.etiqueta);
                    item.value = String(opcion.id);
                    control.append(item);
                });
                marcarComboBuscable(control);
            } else {
                control.type = definicion.tipo;
            }
            control.name = definicion.nombre;
            if (definicion.tipo === "checkbox") {
                control.checked = filtros[definicion.nombre] === true;
                control.setAttribute("role", "switch");
                campo.classList.add("campo-interruptor");
            } else {
                control.value = filtros[definicion.nombre] == null ? "" : String(filtros[definicion.nombre]);
            }
            campo.append(control);
            grilla.append(campo);
        });
        form.append(grilla);
        inicializarCombosEn(form);
        const pie = nodo("div", undefined, "formulario-pie");
        pie.append(boton("Cancelar", cerrarPanel));
        const restablecer = boton("Restablecer", function () {
            form.reset();
            form.querySelectorAll("input[type='checkbox']").forEach(control => { control.checked = false; });
        });
        pie.append(restablecer);
        const aplicar = nodo("button", "Aplicar", "boton-primario");
        aplicar.type = "submit";
        pie.append(aplicar);
        form.append(pie);
        form.addEventListener("submit", function (evento) {
            evento.preventDefault();
            config.filtros.forEach(function (definicion) {
                const control = form.elements.namedItem(definicion.nombre);
                filtros[definicion.nombre] = definicion.tipo === "checkbox"
                    ? control.checked
                    : (control.value ? (definicion.tipo === "number" ? Number(control.value) : control.value) : null);
            });
            cerrarPanel();
            cargar();
        });
        lateral.abrir("Filtros", form);
    }

    async function eliminar(fila) {
        const identificador = fila.nombre || fila.codigo || "el registro";
        if (!window.confirm("¿Eliminar " + identificador + "?")) return;
        try {
            await enviar("eliminar", { id: fila.id });
            aviso("Registro eliminado.");
            await cargar();
        } catch (error) {
            aviso(error.message, true);
        }
    }

    async function descargar(id, archivoId) {
        if (!adjuntosDisponibles) {
            aviso("La descarga está deshabilitada hasta configurar HOTELDB_FILES.", true);
            return;
        }
        if (!archivoId) {
            aviso("No se encontró el archivo asociado.", true);
            return;
        }
        try {
            const archivo = await enviar("descargar", { id: id, archivoId: archivoId });
            const bytes = Uint8Array.from(atob(archivo.contenidoBase64), caracter => caracter.charCodeAt(0));
            const url = URL.createObjectURL(new Blob([bytes], { type: archivo.contentType }));
            const enlace = nodo("a");
            enlace.href = url;
            enlace.download = archivo.nombre;
            enlace.click();
            window.setTimeout(() => URL.revokeObjectURL(url), 0);
        } catch (error) {
            aviso(error.message, true);
        }
    }

    raiz.querySelector("[data-accion='operativo-nuevo']")?.addEventListener("click", () => abrirFormulario(null));
    raiz.querySelector("[data-accion='operativo-actualizar']")?.addEventListener("click", cargar);
    raiz.querySelector("[data-accion='operativo-filtros']")?.addEventListener("click", () => {
        abrirFiltros().catch(error => aviso(error.message, true));
    });
    if (!config.puedeCrear) raiz.querySelector("[data-accion='operativo-nuevo']")?.remove();
    cargar();
}

export function inicializarMaestroOperativo(raiz) {
    crearModulo(raiz);
}
