import {
    actualizarCombo,
    debeUsarCombo,
    destruirCombosEn,
    inicializarCombosEn,
    llenarOpciones,
    marcarComboBuscable,
    selectUsaSelect2
} from "./combo-buscable.js";

export { selectUsaSelect2, debeUsarCombo } from "./combo-buscable.js";

export function crearFormularios(dependencias) {
    function seccion(titulo, campos) {
        return { titulo: titulo, campos: campos };
    }

    function campo(nombre, etiqueta, tipo, opciones, extra) {
        extra = extra || {};
        return {
            nombre: nombre,
            etiqueta: etiqueta,
            tipo: tipo || "text",
            opciones: opciones || [],
            ancho: tipo === "textarea" || extra.ancho,
            sinVacio: extra.sinVacio,
            soloLectura: extra.soloLectura,
            deshabilitado: extra.deshabilitado,
            requerido: extra.requerido,
            valor: extra.valor,
            min: extra.min,
            max: extra.max,
            controlesCantidad: extra.controlesCantidad,
            interruptor: extra.interruptor,
            busqueda: extra.busqueda
        };
    }

    function campoIdCreacion(id) {
        if (id == null || id === "" || Number(id) === 0) return null;
        return campo("id", "Id", "text", [], {
            soloLectura: true,
            deshabilitado: true,
            valor: String(id)
        });
    }

    function boton(texto, clase, alClick) {
        var elemento = document.createElement("button");
        elemento.type = alClick ? "button" : "submit";
        elemento.className = clase;
        elemento.textContent = texto;
        if (alClick) elemento.addEventListener("click", alClick);
        return elemento;
    }

    function opcionesDe(definicion) {
        return (definicion.opciones || []).map(function (opcion) {
            if (typeof opcion === "string") return { value: opcion, text: opcion };
            return { value: String(opcion.value), text: opcion.text, padre: opcion.padre == null ? "" : String(opcion.padre) };
        });
    }

    function aOpcion(lista) {
        return (lista || []).map(function (opcion) {
            if (opcion && (opcion.value !== undefined || opcion.text !== undefined)) {
                return {
                    value: opcion.value,
                    text: opcion.text,
                    padre: opcion.padre == null ? opcion.padreId : opcion.padre
                };
            }
            var id = opcion.id != null ? opcion.id : opcion.Id;
            var texto = opcion.etiqueta || opcion.nombre || opcion.Nombre || opcion.text;
            if (texto == null || texto === "") texto = id != null ? String(id) : "";
            var padre = opcion.padreId != null ? opcion.padreId : opcion.padre;
            return { value: id, text: texto, padre: padre };
        });
    }

    function leer(form) {
        var datos = {};
        form.querySelectorAll("input, select, textarea").forEach(function (control) {
            if (!control.name || control.disabled) return;
            if (control.type === "checkbox") {
                datos[control.name] = control.checked;
                return;
            }
            datos[control.name] = control.value;
        });
        return datos;
    }

    function campoVisual(definicion, vacio) {
        if (definicion.tipo === "hidden") {
            var oculto = document.createElement("input");
            oculto.type = "hidden";
            if (definicion.nombre) oculto.name = definicion.nombre;
            if (definicion.valor !== undefined && definicion.valor !== null) oculto.value = definicion.valor;
            return oculto;
        }
        var etiqueta = document.createElement("label");
        var claseCampo = "campo" + (definicion.ancho ? " campo-ancho" : "");
        if (definicion.tipo === "checkbox" && definicion.interruptor) claseCampo += " campo-interruptor";
        etiqueta.className = claseCampo;
        var texto = document.createElement("span");
        texto.textContent = definicion.etiqueta;
        if (definicion.soloLectura || definicion.deshabilitado) {
            var estado = document.createElement("span");
            estado.className = "campo-estado";
            estado.textContent = definicion.deshabilitado ? "Bloqueado" : "Solo lectura";
            texto.append(" ", estado);
        }
        var control;
        if (definicion.tipo === "select") {
            control = document.createElement("select");
            control._opciones = opcionesDe(definicion);
            marcarComboBuscable(control);
            if (!definicion.sinVacio) {
                var todos = document.createElement("option");
                todos.value = "";
                todos.textContent = vacio;
                control.append(todos);
            }
            control._opciones.forEach(function (opcion) {
                var item = document.createElement("option");
                item.value = opcion.value;
                item.textContent = opcion.text;
                item.disabled = opcion.deshabilitado === true;
                if (item.disabled) item.setAttribute("aria-disabled", "true");
                control.append(item);
            });
            if (definicion.valor !== undefined && definicion.valor !== null) control.value = definicion.valor;
        } else if (definicion.tipo === "textarea") {
            control = document.createElement("textarea");
        } else {
            control = document.createElement("input");
            control.type = definicion.tipo || "text";
        }
        if (definicion.controlesCantidad) {
            var inputCantidad = control;
            inputCantidad.min = "0";
            var controlCantidad = document.createElement("span");
            controlCantidad.className = "campo-cantidad";
            var disminuir = boton("-", "campo-cantidad-boton", function () {
                var valor = Number.parseInt(inputCantidad.value, 10) || 0;
                inputCantidad.value = String(Math.max(0, valor - 1));
                inputCantidad.dispatchEvent(new Event("input", { bubbles: true }));
            });
            disminuir.setAttribute("aria-label", "Disminuir " + definicion.etiqueta);
            var aumentar = boton("+", "campo-cantidad-boton", function () {
                var valor = Number.parseInt(inputCantidad.value, 10) || 0;
                inputCantidad.value = String(valor + 1);
                inputCantidad.dispatchEvent(new Event("input", { bubbles: true }));
            });
            aumentar.setAttribute("aria-label", "Aumentar " + definicion.etiqueta);
            controlCantidad.append(disminuir, control, aumentar);
            control = controlCantidad;
        }
        var elemento = definicion.controlesCantidad ? control.querySelector("input") : control;
        if (definicion.soloLectura) elemento.readOnly = true;
        if (definicion.deshabilitado) elemento.disabled = true;
        if (definicion.nombre) elemento.name = definicion.nombre;
        if (definicion.min) elemento.min = definicion.min;
        if (definicion.max) elemento.max = definicion.max;
        if (definicion.tipo === "checkbox") {
            elemento.checked = definicion.valor === true || definicion.valor === "true" || definicion.valor === "1";
            if (definicion.interruptor) elemento.setAttribute("role", "switch");
        } else if (definicion.valor !== undefined && definicion.valor !== null && definicion.valor !== "") {
            elemento.value = definicion.valor;
        }
        if ((definicion.tipo === "date" || definicion.tipo === "month" || definicion.tipo === "datetime-local")
            && !definicion.soloLectura && !definicion.deshabilitado) {
            var linea = document.createElement("span");
            linea.className = "campo-fecha";
            var ahora = document.createElement("button");
            ahora.type = "button";
            ahora.className = "campo-ahora";
            var conHora = definicion.tipo === "datetime-local";
            ahora.textContent = conHora ? "Ahora" : "Hoy";
            ahora.addEventListener("click", function () {
                elemento.value = dependencias.momentoLocal(conHora);
                elemento.dispatchEvent(new Event("input", { bubbles: true }));
            });
            linea.append(elemento, ahora);
            etiqueta.append(texto, linea);
            return etiqueta;
        }
        etiqueta.append(texto, control);
        return etiqueta;
    }

    function inicializarSelectores(form) {
        inicializarCombosEn(form);
    }

    function destruirSelectores(form) {
        destruirCombosEn(form);
    }

    function actualizarSelector(select, opciones, vacio) {
        actualizarCombo(select, opciones, vacio === undefined ? false : vacio);
    }

    function llenarSelect(select, opciones, vacio) {
        llenarOpciones(select, opciones, vacio);
    }

    function crear(secciones, accion, esAlta, alEnviar, opciones) {
        opciones = opciones || {};
        var form = document.createElement("form");
        form.className = "formulario";
        var error = document.createElement("p");
        error.className = "formulario-error";
        error.hidden = true;
        form.append(error);
        secciones.forEach(function (grupo) {
            if (grupo.titulo) {
                var titulo = document.createElement("h3");
                titulo.className = "formulario-titulo";
                titulo.textContent = grupo.titulo;
                form.append(titulo);
            }
            var grilla = document.createElement("div");
            grilla.className = "formulario-grilla";
            grupo.campos.forEach(function (definicion) {
                grilla.append(campoVisual(definicion, esAlta ? "Seleccione" : "Todos"));
            });
            form.append(grilla);
        });
        inicializarSelectores(form);
        dependencias.enlazar(form);
        var pie = document.createElement("div");
        pie.className = "formulario-pie";
        var soloConsulta = !!opciones.soloConsulta;
        var guardar = soloConsulta ? null : boton(accion, "boton-primario", null);
        if (soloConsulta) {
            pie.append(boton("Cerrar", "boton-primario", dependencias.cerrarPanel));
        } else {
            pie.append(boton("Cancelar", "boton-secundario", dependencias.cerrarPanel), guardar);
        }
        form.append(pie);
        var actualizarEstado = function () {
            if (soloConsulta || !guardar) return;
            var valido = true;
            secciones.forEach(function (grupo) {
                grupo.campos.forEach(function (definicion) {
                    if (!definicion.requerido) return;
                    var control = form.querySelector("[name='" + definicion.nombre + "']");
                    var completo = control && String(control.value || "").trim() !== "";
                    var campoEtiqueta = control ? control.closest(".campo") : null;
                    if (campoEtiqueta) campoEtiqueta.classList.toggle("campo-error", !completo);
                    if (control) control.setAttribute("aria-invalid", completo ? "false" : "true");
                    if (!completo) valido = false;
                });
            });
            guardar.disabled = !valido;
        };
        form.addEventListener("input", actualizarEstado);
        form.addEventListener("change", actualizarEstado);
        actualizarEstado();
        window.setTimeout(actualizarEstado, 0);
        form.addEventListener("submit", function (evento) {
            evento.preventDefault();
            if (soloConsulta) {
                dependencias.cerrarPanel();
                return;
            }
            form.classList.add("validar");
            actualizarEstado();
            if (guardar.disabled) return;
            var promesa = alEnviar ? alEnviar(leer(form)) : null;
            if (!promesa || !promesa.then) {
                dependencias.cerrarPanel();
                return;
            }
            promesa.then(function () { dependencias.cerrarPanel(); }).catch(function (fallo) {
                var msg = fallo && fallo.message ? String(fallo.message).trim() : "";
                if (!msg || msg === "rut-invalido") return;
                dependencias.mostrarAviso(msg, "error");
            });
        });
        return form;
    }

    function contenido(origen) {
        var valor = typeof origen === "function" ? origen() : origen;
        if (!valor) return [];
        if (valor.length && valor[0].campos) return valor;
        return [seccion("Criterios", valor)];
    }

    return {
        formulario: crear,
        campo: campo,
        campoIdCreacion: campoIdCreacion,
        boton: boton,
        seccion: seccion,
        contenido: contenido,
        aOpcion: aOpcion,
        inicializarSelectores: inicializarSelectores,
        destruirSelectores: destruirSelectores,
        actualizarSelector: actualizarSelector,
        llenarSelect: llenarSelect,
        leer: leer
    };
}