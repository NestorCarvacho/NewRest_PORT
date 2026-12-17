document.addEventListener('DOMContentLoaded', function () {
    const rutaMid = '/Configuracion/Mid/MidMatrizEmpresas.cs';
    const modal = document.getElementById('modalNuevo');
    const formMatriz = document.getElementById('formMatriz');
    const selMandante = document.getElementById('selMandante');
    const selArea = document.getElementById('selArea');
    const btnGuardar = document.getElementById('btnGuardar');
    const btnFiltrar = document.getElementById('btnFiltrar');
    const txtFiltro = document.getElementById('txtFiltro');
    const divListado = document.getElementById('divListado');
    const divSinRegistros = document.getElementById('divSinRegistros');
    const tbodyMatriz = document.getElementById('tbodyMatriz');

    function escapeHtml(text) {
        const div = document.createElement('div');
        div.textContent = text || '';
        return div.innerHTML;
    }

    function formatearFecha(fecha) {
        if (!fecha) return '';
        const f = new Date(fecha);
        return f.toLocaleDateString('es-CL') + ' ' + f.toLocaleTimeString('es-CL', { hour: '2-digit', minute: '2-digit' });
    }

    function mostrarMensaje(msg, esError = false) {
        // Usar mostrarAviso si está disponible (inyectado por el entorno), sino usar console
        if (typeof window.mostrarAviso === 'function') {
            window.mostrarAviso(msg, esError ? 'error' : 'success');
        } else {
            console.log((esError ? '❌ ' : '✅ ') + msg);
        }
    }

    function enviarMid(opcion, datos = {}) {
        const payload = { opcion, ...datos };
        return fetch(rutaMid, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value || ''
            },
            body: JSON.stringify(payload)
        })
            .then(r => r.json())
            .then(res => {
                if (res.registros && res.registros.requiereIngreso === true) {
                    var retorno = window.location.pathname + window.location.search;
                    var destino = '/Cuenta/Login';
                    if (retorno && !retorno.toLowerCase().startsWith('/cuenta/login')) {
                        destino += '?returnUrl=' + encodeURIComponent(retorno);
                    }
                    window.location.assign(destino);
                    return new Promise(function () { });
                }
                if (res.registros && res.registros.resultado === false) {
                    throw new Error(res.registros.mensaje || 'Error en la operación');
                }
                return res.registros || [];
            });
    }

    function listar(filtro = null) {
        enviarMid('listar', filtro ? { empresaMandanteId: filtro } : {})
            .then(filas => {
                tbodyMatriz.innerHTML = '';

                if (!filas || filas.length === 0) {
                    divListado.style.display = 'none';
                    divSinRegistros.style.display = 'block';
                    return;
                }

                divListado.style.display = 'block';
                divSinRegistros.style.display = 'none';

                filas.forEach(f => {
                    const tr = document.createElement('tr');
                    tr.innerHTML = `
                        <td>${escapeHtml(f.empresaMandanteNombre)}</td>
                        <td>${escapeHtml(f.areaNombre)}</td>
                        <td>${escapeHtml(f.empresaContratatista)}</td>
                        <td>${formatearFecha(f.fechaCreacion)}</td>
                        <td>
                            <button class="btn btn-sm btn-danger btn-eliminar" 
                                    data-mandante="${f.empresaMandanteId}" 
                                    data-area="${f.areaEmpresaContratistaId}">
                                <i class="fa fa-trash"></i>
                            </button>
                        </td>
                    `;
                    tbodyMatriz.appendChild(tr);
                });

                // Agregar listeners a botones eliminar
                document.querySelectorAll('.btn-eliminar').forEach(btn => {
                    btn.addEventListener('click', eliminar);
                });
            })
            .catch(err => mostrarMensaje(err.message, true));
    }

    function cargarMandantes() {
        // Cargar desde la API de empresas
        return fetch('/Empresas/Mid/MidEmpresas.cs', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value || ''
            },
            body: JSON.stringify({ opcion: 'listar' })
        })
            .then(r => r.json())
            .then(res => {
                const mandantes = res.registros || [];
                selMandante.innerHTML = '<option value="">Seleccionar...</option>';
                mandantes.forEach(m => {
                    const opt = document.createElement('option');
                    opt.value = m.id;
                    opt.textContent = escapeHtml(m.nombre);
                    selMandante.appendChild(opt);
                });
                return mandantes;
            });
    }

    function cargarAreas() {
        // Cargar áreas disponibles (no asociadas al mandante seleccionado)
        return fetch('/Configuracion/Mid/MidAreasEmpresa.cs', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value || ''
            },
            body: JSON.stringify({ opcion: 'listar' })
        })
            .then(r => r.json())
            .then(res => {
                const areas = res.registros || [];
                selArea.innerHTML = '<option value="">Seleccionar...</option>';
                areas.forEach(a => {
                    const opt = document.createElement('option');
                    opt.value = a.id;
                    opt.textContent = escapeHtml(a.nombre);
                    selArea.appendChild(opt);
                });
                return areas;
            });
    }

    function guardar() {
        const mandanteId = parseInt(selMandante.value);
        const areaId = parseInt(selArea.value);

        if (!mandanteId) {
            mostrarMensaje('Seleccione una empresa mandante', true);
            return;
        }
        if (!areaId) {
            mostrarMensaje('Seleccione un área', true);
            return;
        }

        enviarMid('crear', { empresaMandanteId: mandanteId, areaEmpresaContratistaId: areaId })
            .then(() => {
                mostrarMensaje('Relación creada exitosamente');
                modal.querySelectorAll('.btn-close')[0].click();
                formMatriz.reset();
                listar();
            })
            .catch(err => mostrarMensaje(err.message, true));
    }

    function eliminar(e) {
        const btn = e.target.closest('.btn-eliminar');
        const mandanteId = parseInt(btn.dataset.mandante);
        const areaId = parseInt(btn.dataset.area);

        if (!confirm('¿Desea eliminar esta relación?')) return;

        enviarMid('eliminar', { empresaMandanteId: mandanteId, areaEmpresaContratistaId: areaId })
            .then(() => {
                mostrarMensaje('Relación eliminada exitosamente');
                listar();
            })
            .catch(err => mostrarMensaje(err.message, true));
    }

    // Event listeners
    btnGuardar.addEventListener('click', guardar);
    btnFiltrar.addEventListener('click', () => {
        const filtro = txtFiltro.value;
        if (filtro) {
            // Filtrar por texto en la tabla actual
            const filas = tbodyMatriz.querySelectorAll('tr');
            filas.forEach(tr => {
                const texto = tr.textContent.toLowerCase();
                tr.style.display = texto.includes(filtro.toLowerCase()) ? '' : 'none';
            });
        } else {
            listar();
        }
    });
    txtFiltro.addEventListener('keypress', (e) => {
        if (e.key === 'Enter') {
            btnFiltrar.click();
        }
    });

    // Cargar datos al abrir el modal
    const modalEl = new bootstrap.Modal(modal);
    modal.addEventListener('show.bs.modal', () => {
        Promise.all([cargarMandantes(), cargarAreas()])
            .catch(err => mostrarMensaje(err.message, true));
    });

    // Cargar listado inicial
    listar();
});
