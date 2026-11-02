/* Reservas - listado: combos dependientes, selección y operaciones (individuales y masivas). */
(function () {
    const pageUrl = window.location.pathname;

    // ── Combos dependientes del filtro ───────────────────────
    function llenar(select, items, textoTodos, textoFn) {
        select.innerHTML = '<option value="0">' + sghT(textoTodos) + '</option>';
        items.forEach(function (i) {
            const o = document.createElement('option');
            o.value = i.id;
            o.textContent = textoFn ? textoFn(i) : i.nombre;
            select.appendChild(o);
        });
    }
    function enlaza(origenId, destinoId, handler, param, textoTodos, textoFn, limpiar) {
        const origen = document.getElementById(origenId);
        const destino = document.getElementById(destinoId);
        if (!origen || !destino) return;
        origen.addEventListener('change', async function () {
            (limpiar || []).forEach(function (id) { llenar(document.getElementById(id), [], id === 'fHabitacion' ? 'Js_AllF' : 'Js_All'); });
            llenar(destino, [], textoTodos);
            if (origen.value === '0') return;
            try {
                const items = await sghFetchJson(pageUrl + '?handler=' + handler + '&' + param + '=' + encodeURIComponent(origen.value));
                llenar(destino, items, textoTodos, textoFn);
            } catch (e) { /* el combo queda vacío */ }
        });
    }
    enlaza('fArea', 'fPasajero', 'Pasajeros', 'areaId', 'Js_All', function (p) { return p.nombre + ' (' + p.rut + ')'; });
    enlaza('fPabellon', 'fModulo', 'Modulos', 'pabellonId', 'Js_All', null, ['fHabitacion']);
    enlaza('fModulo', 'fHabitacion', 'Habitaciones', 'moduloId', 'Js_AllF');

    // ── Selección ────────────────────────────────────────────
    const tabla = document.getElementById('tablaReservas');
    if (!tabla) return;
    const barra = document.getElementById('barraMasiva');
    const contador = document.getElementById('contSel');
    const todos = document.getElementById('selTodos');

    function seleccionadas() {
        return Array.from(tabla.querySelectorAll('.sel-fila:checked')).map(function (c) { return parseInt(c.value, 10); });
    }
    function actualizaBarra() {
        const n = seleccionadas().length;
        contador.textContent = n;
        barra.classList.toggle('d-none', n === 0);
    }
    tabla.addEventListener('change', function (e) {
        if (e.target === todos) tabla.querySelectorAll('.sel-fila').forEach(function (c) { c.checked = todos.checked; });
        actualizaBarra();
    });

    // ── Modal de operación ───────────────────────────────────
    const modalEl = document.getElementById('opModal');
    const modal = new bootstrap.Modal(modalEl);
    const $ = function (id) { return document.getElementById(id); };
    const diasLlegada = parseInt(tabla.dataset.diasLlegada, 10);
    const diasSalida = parseInt(tabla.dataset.diasSalida, 10);

    let ctx = null; // { op, ids }
    let terminado = false;

    function fechaLocalAhora() {
        const d = new Date();
        d.setMinutes(d.getMinutes() - d.getTimezoneOffset());
        return d.toISOString().slice(0, 16);
    }
    function mostrar(el, visible) { el.classList.toggle('d-none', !visible); }

    function abre(op, ids) {
        ctx = { op: op, ids: ids };
        terminado = false;
        $('opTitulo').textContent = sghT('Js_OpTitle_' + op);
        $('opMensaje').textContent = sghT('Js_OpMsg_' + op);
        mostrar($('opGrupoFecha'), op === 'checkin' || op === 'checkout');
        mostrar($('opGrupoAgua'), op === 'agua');
        mostrar($('opGrupoArticulo'), op === 'articulo');
        mostrar($('opError'), false);
        mostrar($('opResultados'), false);
        $('opResultados').innerHTML = '';
        $('opFecha').value = fechaLocalAhora();
        $('opConfirmar').classList.remove('d-none');
        $('opConfirmar').disabled = false;
        $('opCerrar').textContent = sghT('Js_Cancel');

        // Aviso de check anticipado (misma regla de días que la versión anterior).
        const adv = $('opAnticipado');
        const atr = op === 'checkin' ? 'inAnticipado' : op === 'checkout' ? 'outAnticipado' : null;
        const ants = atr ? ids.filter(function (id) {
            const tr = tabla.querySelector('tr[data-id="' + id + '"]');
            return tr && tr.dataset[atr] === '1';
        }) : [];
        if (ants.length) {
            adv.textContent = op === 'checkin'
                ? sghT('Js_EarlyIn', diasLlegada, ants.length)
                : sghT('Js_EarlyOut', diasSalida, ants.length);
            mostrar(adv, true);
        } else { mostrar(adv, false); }
        modal.show();
    }

    document.addEventListener('click', function (e) {
        const btn = e.target.closest('[data-op]');
        if (!btn || btn.id === 'opConfirmar') return;
        const op = btn.dataset.op;
        const ids = btn.dataset.id ? [parseInt(btn.dataset.id, 10)] : seleccionadas();
        if (!ids.length) return;
        abre(op, ids);
    });

    modalEl.addEventListener('hidden.bs.modal', function () { if (terminado) window.location.reload(); });

    $('opConfirmar').addEventListener('click', async function () {
        if (!ctx) return;
        let op = ctx.op;
        const body = { operacion: op, ids: ctx.ids, fecha: null, articuloId: 0, cantidad: 0 };

        if (op === 'agua') { op = body.operacion = document.querySelector('input[name="opAgua"]:checked').value; }
        if (op === 'checkin' || op === 'checkout') {
            if (!$('opFecha').value) { error(sghT('Js_ErrDate')); return; }
            body.fecha = $('opFecha').value;
        }
        if (op === 'articulo') {
            body.articuloId = parseInt($('opArticulo').value || '0', 10);
            body.cantidad = parseInt($('opCantidad').value || '0', 10);
            if (!body.articuloId) { error(sghT('Js_ErrItem')); return; }
            if (!(body.cantidad > 0)) { error(sghT('Js_ErrQty')); return; }
        }

        mostrar($('opError'), false);
        $('opConfirmar').disabled = true;
        try {
            const res = await sghFetchJson(pageUrl + '?handler=Operacion', { method: 'POST', body: JSON.stringify(body) });
            resumen(res);
        } catch (e) {
            error(sghT('Js_OpFailed', e.message));
            $('opConfirmar').disabled = false;
        }
    });

    function error(msg) { const el = $('opError'); el.textContent = msg; mostrar(el, true); }

    function resumen(res) {
        const ok = res.filter(function (r) { return r.ok; }).length;
        const fallas = res.filter(function (r) { return !r.ok; });
        let html = '<div class="alert ' + (fallas.length ? 'alert-warning' : 'alert-success') + ' py-2 mb-2">' +
                   escapa(fallas.length ? sghT('Js_OpResultConflicts', ok, fallas.length) : sghT('Js_OpResult', ok)) + '</div>';
        if (fallas.length) {
            html += '<ul class="small mb-0">' + fallas.map(function (r) {
                return '<li><strong>' + escapa(sghT('Js_ReservaN', r.reservaId)) + ':</strong> ' + escapa(r.mensaje) + '</li>';
            }).join('') + '</ul>';
        }
        $('opResultados').innerHTML = html;
        mostrar($('opResultados'), true);
        ['opGrupoFecha', 'opGrupoAgua', 'opGrupoArticulo', 'opAnticipado'].forEach(function (id) { mostrar($(id), false); });
        $('opMensaje').textContent = '';
        $('opConfirmar').classList.add('d-none');
        $('opCerrar').textContent = sghT('Js_Close');
        terminado = true; // al cerrar se recarga el listado
    }

    function escapa(s) {
        return String(s).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
    }
})();
