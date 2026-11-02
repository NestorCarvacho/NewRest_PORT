/*
  SGH - sistema de pestañas.
  Shell (ventana superior): el menú abre cada opción como una pestaña con su propio iframe,
  sin salir de la misma ventana. Una página = una pestaña.
  Iframe: las páginas se cargan con ?_tab=1 (layout sin menú); este script propaga ese marcador
  a los links/forms internos para que la navegación dentro de la pestaña conserve el contexto.
*/

// Textos traducidos (los inyecta _I18nScript en window.SGH_I18N): sghT('Js_Clave', arg0, arg1...) reemplaza {0}, {1}...
function sghT(key) {
    const args = Array.prototype.slice.call(arguments, 1);
    const txt = (window.SGH_I18N && window.SGH_I18N[key]) || key;
    return txt.replace(/\{(\d+)\}/g, function (m, i) { return args[i] !== undefined ? args[i] : m; });
}

// Si la sesión vence, el login no debe cargarse dentro de una pestaña: se redirige la ventana completa.
function sghGoToLogin() {
    try { window.top.location.href = '/Account/Login'; } catch (e) { window.location.href = '/Account/Login'; }
}

// fetch JSON con antiforgery; detecta sesión vencida (redirección al login).
async function sghFetchJson(url, options) {
    const opts = Object.assign({ credentials: 'same-origin' }, options || {});
    opts.headers = Object.assign({ 'Accept': 'application/json' }, opts.headers || {});
    if (opts.body && !opts.headers['Content-Type']) opts.headers['Content-Type'] = 'application/json';
    const tokenEl = document.querySelector('input[name="__RequestVerificationToken"]');
    if (tokenEl) opts.headers['RequestVerificationToken'] = tokenEl.value;
    const res = await fetch(url, opts);
    if (res.redirected && /\/Account\/Login/i.test(res.url)) { sghGoToLogin(); throw new Error(sghT('Js_SessionExpired')); }
    if (!res.ok) throw new Error(sghT('Js_HttpError', res.status));
    return res.json();
}

// Abre una página como pestaña (desde el shell o desde dentro de un iframe).
function sghOpenInTab(url, title, icon) {
    if (window.self !== window.top) {
        window.parent.postMessage({ type: 'sgh:openTab', url: url, title: title || sghT('Js_DefaultPageTitle'), icon: icon || 'fas fa-file-alt' }, window.location.origin);
    } else if (window.SGHTabs) {
        window.SGHTabs.openTab(url, title, icon);
    } else {
        window.location.href = url;
    }
}

(function () {
    const inIframe = window.self !== window.top;

    function addTab(url) {
        try {
            const u = new URL(url, window.location.href);
            if (u.origin !== window.location.origin) return url;
            u.searchParams.set('_tab', '1');
            return u.pathname + u.search + u.hash;
        } catch (e) { return url; }
    }

    // ── MODO IFRAME ──────────────────────────────────────────
    if (inIframe) {
        document.addEventListener('DOMContentLoaded', function () {
            window.parent.postMessage({ type: 'sgh:title', title: tituloPagina(document.title) }, window.location.origin);

            document.querySelectorAll('a[href]').forEach(function (a) {
                const href = a.getAttribute('href') || '';
                if (!href || href.startsWith('#') || href.startsWith('javascript') || a.target === '_blank' || a.hasAttribute('download')) return;
                a.setAttribute('href', addTab(href));
            });
            document.querySelectorAll('form').forEach(function (f) {
                const method = (f.getAttribute('method') || 'get').toLowerCase();
                if (method === 'get') {
                    if (!f.querySelector('input[name="_tab"]')) {
                        const inp = document.createElement('input');
                        inp.type = 'hidden'; inp.name = '_tab'; inp.value = '1';
                        f.appendChild(inp);
                    }
                } else {
                    f.setAttribute('action', addTab(f.getAttribute('action') || window.location.href));
                }
            });
        });
        return;
    }

    // ── MODO SHELL ───────────────────────────────────────────
    const tabBar = document.getElementById('sghTabBar');
    const viewport = document.getElementById('sghTabViewport');
    if (!tabBar || !viewport) return;

    const MAX_TABS = 15;
    const STORAGE_KEY = 'sgh.tabs.v1';
    const tabs = [];
    let nextId = 1;
    let activeId = null;

    function esc(s) {
        return String(s).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
    }

    // Una página = una pestaña: '/Ruta', '/Ruta/' y '/Ruta/Index' comparten clave.
    // /Modulo es un marcador genérico: la ruta legacy distingue una pestaña de otra.
    function normKey(url) {
        try {
            const u = new URL(url, window.location.origin);
            let p = u.pathname.toLowerCase().replace(/\/+$/, '');
            if (p.endsWith('/index')) p = p.slice(0, -'/index'.length);
            if (p === '') p = '/';
            if (p === '/modulo') p += '?ruta=' + (u.searchParams.get('ruta') || '').toLowerCase();
            return p;
        } catch (e) { return String(url).toLowerCase(); }
    }

    function tabQs(url) {
        try {
            const u = new URL(url, window.location.origin);
            u.searchParams.delete('_tab');
            return u.searchParams.toString();
        } catch (e) { return ''; }
    }

    function persist() {
        try {
            sessionStorage.setItem(STORAGE_KEY, JSON.stringify({
                active: activeId,
                tabs: tabs.map(function (t) { return { id: t.id, url: t.url, title: t.title, icon: t.icon }; })
            }));
        } catch (e) { /* almacenamiento no disponible: la sesión de pestañas no se recuerda */ }
    }

    function render() {
        tabBar.innerHTML = '';
        tabs.forEach(function (t) {
            const el = document.createElement('div');
            el.className = 'sgh-tab' + (t.id === activeId ? ' active' : '');
            el.setAttribute('role', 'tab');
            el.title = t.title;
            el.innerHTML =
                '<i class="sgh-tab-icon ' + esc(t.icon) + '"></i>' +
                '<span class="sgh-tab-title">' + esc(t.title) + '</span>' +
                '<button type="button" class="sgh-tab-close" title="' + esc(sghT('Js_TabClose')) + '" aria-label="' + esc(sghT('Js_TabCloseAria')) + '"><i class="fas fa-times"></i></button>';
            el.addEventListener('click', function (e) {
                if (e.target.closest('.sgh-tab-close')) { closeTab(t.id); return; }
                activateTab(t.id);
            });
            el.addEventListener('auxclick', function (e) { if (e.button === 1) { e.preventDefault(); closeTab(t.id); } });
            tabBar.appendChild(el);
        });
    }

    function activateTab(id) {
        activeId = id;
        viewport.querySelectorAll('.sgh-frame').forEach(function (f) {
            f.classList.toggle('active', parseInt(f.dataset.tabid, 10) === id);
        });
        render();
        const el = tabBar.querySelector('.sgh-tab.active');
        if (el) el.scrollIntoView({ block: 'nearest', inline: 'nearest' });
        persist();
    }

    function openTab(url, title, icon) {
        const key = normKey(url);
        const existing = tabs.find(function (t) { return normKey(t.url) === key; });
        if (existing) {
            // Mismos parámetros (clic repetido en el menú): solo activar. Distintos: recargar el iframe.
            if (tabQs(url) !== tabQs(existing.url)) {
                const frame = viewport.querySelector('.sgh-frame[data-tabid="' + existing.id + '"]');
                if (frame) frame.src = addTab(url);
                existing.url = url;
            }
            activateTab(existing.id);
            return;
        }
        if (tabs.length >= MAX_TABS) {
            alert(sghT('Js_TabMax', MAX_TABS));
            return;
        }
        const id = nextId++;
        const tab = { id: id, url: url, title: title || url, icon: icon || 'fas fa-file-alt' };
        tabs.push(tab);

        const frame = document.createElement('iframe');
        frame.className = 'sgh-frame';
        frame.dataset.tabid = id;
        frame.src = addTab(url);
        frame.addEventListener('load', function () {
            try {
                const t = frame.contentDocument && frame.contentDocument.title;
                if (t) { tab.title = tituloPagina(t); render(); persist(); }
            } catch (e) { /* mismo origen: no debería fallar */ }
        });
        viewport.appendChild(frame);
        activateTab(id);
    }

    function closeTab(id) {
        const idx = tabs.findIndex(function (t) { return t.id === id; });
        if (idx === -1) return;
        tabs.splice(idx, 1);
        const frame = viewport.querySelector('.sgh-frame[data-tabid="' + id + '"]');
        if (frame) { frame.onload = null; frame.remove(); }
        if (activeId === id) {
            const next = tabs[idx] || tabs[idx - 1];
            if (next) activateTab(next.id); else { activeId = null; render(); persist(); }
        } else { render(); persist(); }
    }

    window.SGHTabs = { openTab: openTab, closeTab: closeTab };

    // Mensajes desde los iframes (abrir pestaña / actualizar título).
    window.addEventListener('message', function (e) {
        if (e.origin !== window.location.origin || !e.data || typeof e.data !== 'object') return;
        if (e.data.type === 'sgh:openTab') {
            openTab(e.data.url, e.data.title, e.data.icon);
        } else if (e.data.type === 'sgh:title') {
            const frames = viewport.querySelectorAll('.sgh-frame');
            for (let i = 0; i < frames.length; i++) {
                if (frames[i].contentWindow === e.source) {
                    const tab = tabs.find(function (t) { return t.id === parseInt(frames[i].dataset.tabid, 10); });
                    if (tab) { tab.title = e.data.title; render(); persist(); }
                    break;
                }
            }
        }
    });

    // Opciones del menú: se abren como pestaña (los desplegables padre no tienen .sgh-menu-link).
    document.querySelectorAll('a.sgh-menu-link').forEach(function (a) {
        a.addEventListener('click', function (e) {
            if (e.ctrlKey || e.metaKey || e.shiftKey || e.button !== 0) return; // dejar abrir en ventana nueva
            e.preventDefault();
            const label = (a.dataset.tabTitle || a.textContent || '').trim();
            openTab(a.getAttribute('href'), label, a.dataset.tabIcon);
            const nav = document.getElementById('nav');
            if (nav && nav.classList.contains('show')) bootstrap.Collapse.getOrCreateInstance(nav).hide();
        });
    });

    // Cerrar sesión: olvidar las pestañas guardadas.
    const logout = document.getElementById('sghLogoutForm');
    if (logout) logout.addEventListener('submit', function () { try { sessionStorage.removeItem(STORAGE_KEY); } catch (e) { } });

    // Pestañas iniciales: las guardadas en esta sesión del navegador o, si no hay, la página actual.
    (function () {
        let restored = false;
        try {
            const saved = JSON.parse(sessionStorage.getItem(STORAGE_KEY) || 'null');
            if (saved && Array.isArray(saved.tabs) && saved.tabs.length) {
                saved.tabs.forEach(function (t) { openTab(t.url, t.title, t.icon); });
                const act = tabs.find(function (t, i) { return saved.tabs[i] && saved.tabs[i].id === saved.active; });
                if (act) activateTab(act.id);
                restored = true;
            }
        } catch (e) { restored = false; }
        if (!restored) {
            const first = window.location.pathname + window.location.search;
            openTab(first, tituloPagina(document.title), 'fas fa-home');
        }
        // Las páginas viven en pestañas: la barra de direcciones muestra siempre la raíz.
        try { history.replaceState(null, '', '/'); } catch (e) { }
    })();
})();

// "Reservas - SGH" -> "Reservas"
function tituloPagina(t) {
    const i = (t || '').lastIndexOf(' - ');
    return (i > 0 ? t.substring(0, i) : (t || '')).trim() || sghT('Js_DefaultPageTitle');
}
