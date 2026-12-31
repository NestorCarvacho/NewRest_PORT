/** Selector de cantidad de camas (1–4) con radios, alineado al censo. */
export function montarCantidadCamasRadios(contenedor, opciones) {
    var seleccionado = opciones.valorInicial != null ? Number(opciones.valorInicial) : 1;
    if (!Number.isFinite(seleccionado) || seleccionado < 1) seleccionado = 1;
    if (seleccionado > 4) seleccionado = 4;

    var inputOculto = opciones.inputOculto;
    var previo = contenedor.querySelector(".habitacion-cantidad-camas");
    if (previo) previo.remove();

    var raiz = document.createElement("div");
    raiz.className = "censo-camas-selector habitacion-cantidad-camas";
    var fila = document.createElement("div");
    fila.className = "censo-camas-radios";

    function sincronizarOculto(valor) {
        if (!inputOculto) return;
        inputOculto.value = String(valor);
        inputOculto.dispatchEvent(new Event("input", { bubbles: true }));
    }

    for (var i = 1; i <= 4; i++) {
        var id = "cantidad-camas-" + i;
        var etiquetaNodo = document.createElement("label");
        etiquetaNodo.className = "censo-camas-radio";
        etiquetaNodo.htmlFor = id;
        var input = document.createElement("input");
        input.type = "radio";
        input.name = "cantidadCamasRadio";
        input.id = id;
        input.value = String(i);
        input.required = true;
        input.checked = i === seleccionado;
        input.addEventListener("change", function () {
            if (this.checked) sincronizarOculto(this.value);
        });
        etiquetaNodo.append(input, document.createTextNode(String(i)));
        fila.append(etiquetaNodo);
    }
    raiz.append(fila);
    contenedor.append(raiz);
    sincronizarOculto(seleccionado);
}