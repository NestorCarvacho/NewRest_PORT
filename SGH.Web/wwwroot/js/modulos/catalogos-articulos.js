import { intentarRedirigirIngreso } from "../core/ingreso.js";

(() => {
    const config = {
        grupos: { columns: ["codigo", "nombre", "isActive"], fields: ["codigo", "nombre", "inactivo"] },
        articulos: { columns: ["codigo", "nombre", "isActive", "reqDevolucion", "diasProxEntrega"], fields: ["codigo", "nombre", "reqDevolucion", "diasProxEntrega", "inactivo"] },
        estados: { columns: ["codigo", "nombre", "descripcion", "isActive"], fields: ["codigo", "nombre", "descripcion", "inactivo"] }
    };
    const labels = { codigo: "Código", nombre: "Nombre", descripcion: "Descripción", isActive: "Activo",
        reqDevolucion: "Requiere devolución", diasProxEntrega: "Días próxima entrega", inactivo: "Inactivo" };
    const raiz = document.querySelector("[data-catalogo]");
    if (!raiz || raiz.dataset.iniciado) return;
    raiz.dataset.iniciado = "1";
    const tipo = raiz.dataset.catalogo, cfg = config[tipo], campos = raiz.querySelector("[data-campos]");
    const padre = raiz.querySelector("[data-padre]"), filas = raiz.querySelector("[data-filas]");
    const modal = raiz.querySelector("[data-editor]"), mensaje = raiz.querySelector("[data-mensaje]");
    const crear = raiz.querySelector("[data-crear]");
    const token = raiz.querySelector("input[name='__RequestVerificationToken']")?.value;
    const prefijo = tipo === "articulos" ? "articulos" : tipo === "estados" ? "estados" : "grupos";
    let editando = 0;
    async function post(opcion, datos = {}) {
        const r = await fetch("/Configuracion/Mid/MidCatalogos.cs", { method: "POST", credentials: "same-origin",
            headers: { "Content-Type": "application/json", "RequestVerificationToken": token || "" },
            body: JSON.stringify({ opcion, ...datos }) });
        const body = await r.json(), result = body?.registros;
        if (result && intentarRedirigirIngreso(result)) return new Promise(function () { /* redirección al login */ });
        if (!r.ok || !result || result.resultado === false) throw new Error(result?.mensaje || "No se pudo completar la operación.");
        return result;
    }
    function avisar(texto, error = false) { mensaje.textContent = texto || ""; mensaje.hidden = !texto; mensaje.className = `alert ${error ? "alert-danger" : "alert-success"}`; }
    async function cargarPadres() {
        if (tipo === "grupos") return;
        const seleccionado = padre.value;
        const lista = await post("grupos_listar");
        const opciones = tipo === "articulos" ? lista : await Promise.all(lista.map(async g => ({ ...g, articulos: await post("articulos_listar", { grupoId: g.id }) })));
        padre.replaceChildren(new Option("Seleccione…", ""));
        for (const g of opciones) {
            if (tipo === "articulos") padre.append(new Option(`${g.codigo} - ${g.nombre}`, g.id));
            else for (const a of g.articulos) padre.append(new Option(`${g.nombre} / ${a.nombre}`, a.id));
        }
        padre.hidden = false;
        if ([...padre.options].some(o => o.value === seleccionado)) padre.value = seleccionado;
        if (!padre.value && padre.options.length > 1) padre.selectedIndex = 1;
    }
    async function listar() {
        try {
            await cargarPadres();
            if (tipo !== "grupos" && !padre.value) {
                filas.replaceChildren();
                crear.disabled = true;
                avisar(tipo === "articulos"
                    ? "No hay grupos disponibles para administrar artículos."
                    : "No hay artículos disponibles para administrar estados.");
                return;
            }
            crear.disabled = false;
            avisar("");
            const activo = raiz.querySelector("[data-activo]").value;
            const datos = activo === "" ? {} : { isActive: Number(activo) };
            if (tipo === "articulos") datos.grupoId = Number(padre.value);
            if (tipo === "estados") datos.articuloId = Number(padre.value);
            const lista = await post(`${prefijo}_listar`, datos);
            filas.replaceChildren();
            for (const item of lista) {
                const tr = document.createElement("tr");
                for (const col of cfg.columns) { const td = document.createElement("td"); td.textContent = item[col] ?? ""; tr.append(td); }
                const acciones = document.createElement("td");
                const editar = document.createElement("button"); editar.className = "btn btn-sm btn-outline-primary me-2"; editar.textContent = "Editar";
                editar.onclick = () => abrir(item); acciones.append(editar);
                const eliminar = document.createElement("button"); eliminar.className = "btn btn-sm btn-outline-danger"; eliminar.textContent = "Eliminar";
                eliminar.onclick = async () => { try { await post(`${prefijo}_eliminar`, { id: item.id }); await listar(); } catch (e) { avisar(e.message, true); } };
                acciones.append(eliminar); tr.append(acciones); filas.append(tr);
            }
        } catch (e) { avisar(e.message, true); }
    }
    function abrir(item = {}) {
        editando = item.id || 0; raiz.querySelector("[data-titulo]").textContent = editando ? "Editar" : "Crear";
        campos.replaceChildren();
        for (const name of cfg.fields) {
            const label = document.createElement("label"); label.className = "form-label d-block";
            label.textContent = labels[name];
            const input = document.createElement("input"); input.className = "form-control mb-2";
            input.type = ["inactivo", "reqDevolucion"].includes(name) ? "checkbox" : name === "diasProxEntrega" ? "number" : "text";
            input.dataset.campo = name; input.value = item[name] ?? "";
            input.checked = name === "inactivo" ? item.isActive === false : Boolean(item[name]);
            if (name === "diasProxEntrega") { input.min = "0"; input.required = true; }
            if (!["inactivo", "reqDevolucion"].includes(name)) input.required = ["codigo", "nombre", "diasProxEntrega"].includes(name);
            label.append(input); campos.append(label);
        }
        modal.showModal();
    }
    crear.onclick = () => abrir();
    raiz.querySelector("[data-guardar]").onclick = async () => {
        const data = {};
        for (const input of campos.querySelectorAll("[data-campo]")) data[input.dataset.campo] = input.type === "checkbox" ? input.checked : input.value;
        if (tipo === "articulos") data.grupoId = Number(padre.value);
        if (tipo === "estados") data.articuloId = Number(padre.value);
        try { await post(`${prefijo}_${editando ? "editar" : "crear"}`, { ...data, id: editando }); modal.close(); avisar("Guardado."); await listar(); }
        catch (e) { avisar(e.message, true); }
    };
    raiz.querySelector("[data-activo]").onchange = listar;
    padre.onchange = listar;
    const th = document.createElement("tr");
    for (const col of [...cfg.columns, ""]) { const cell = document.createElement("th"); cell.textContent = labels[col] || "Acciones"; th.append(cell); }
    raiz.querySelector("[data-cabecera]").append(th);
    listar();
})();
