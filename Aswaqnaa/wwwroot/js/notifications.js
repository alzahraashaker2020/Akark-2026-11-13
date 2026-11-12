(function () {
    'use strict';
    var root = document.querySelector('[data-notifications]');
    if (!root) return;
    var list = root.querySelector('[data-notification-items]'), badge = root.querySelector('[data-notification-count]');
    var toggle = root.querySelector('[data-notification-enable]'), status = root.querySelector('[data-notification-status]');
    var items = [], scope = '', stopped = false, loading = false, memory = {}, permissionBusy = false;
    function read(key, fallback) { try { var raw = localStorage.getItem(key); return raw === null ? fallback : JSON.parse(raw); } catch (_) { return key in memory ? memory[key] : fallback; } }
    function write(key, value) { memory[key] = value; try { localStorage.setItem(key, JSON.stringify(value)); } catch (_) {} }
    function storageKey(kind) { return 'bf-notification:' + scope + ':' + kind; }
    function identifiers(kind) { var value = read(storageKey(kind), []); return Array.isArray(value) ? value.filter(function (v) { return typeof v === 'string'; }).slice(-200) : []; }
    function safeUrl(value) { try { var url = new URL(value, location.origin); return url.origin === location.origin && /^\/(UserRequest|Admin)\//.test(url.pathname) ? url.href : null; } catch (_) { return null; } }
    function enabled() { return scope && read(storageKey('enabled'), false) === true; }
    function permissionState() {
        toggle.textContent = enabled() ? root.dataset.disable : root.dataset.enable;
        toggle.disabled = permissionBusy || stopped || !scope;
        if (!('Notification' in window)) { status.textContent = root.dataset.unsupported; toggle.disabled = true; }
        else if (!window.isSecureContext) { status.textContent = root.dataset.secure; toggle.disabled = true; }
        else if (Notification.permission === 'denied') { status.textContent = root.dataset.denied; toggle.disabled = true; }
    }
    function render() {
        list.replaceChildren(); var readIds = identifiers('read'), unread = 0;
        items.forEach(function (item) {
            var url = safeUrl(item.url); if (!url) return;
            var li = document.createElement('li'), link = document.createElement('a'), title = document.createElement('span'), time = document.createElement('time');
            link.href = url; title.textContent = item.title;
            if (readIds.indexOf(item.key) < 0) { link.className = 'is-unread'; unread++; }
            var date = new Date(item.occurredOn); if (!isNaN(date.getTime())) { time.dateTime = date.toISOString(); time.textContent = date.toLocaleString(document.documentElement.lang || undefined); }
            link.append(title, time); link.addEventListener('click', function () { write(storageKey('read'), identifiers('read').concat(item.key).slice(-200)); render(); });
            li.appendChild(link); list.appendChild(li);
        });
        if (!list.children.length) { var empty = document.createElement('li'); empty.textContent = root.dataset.empty; empty.className = 'bf-notification-empty'; list.appendChild(empty); }
        badge.textContent = String(unread); badge.hidden = unread === 0;
    }
    function sessionChanged() { stopped = true; items = []; render(); status.textContent = root.dataset.session; toggle.disabled = true; }
    function notifyNew() {
        var process = function () {
            if (stopped || !scope) return;
            var old = read(storageKey('seen'), null), seen = Array.isArray(old) ? old : [];
            var fresh = old === null ? [] : items.filter(function (item) { return seen.indexOf(item.key) < 0; });
            write(storageKey('seen'), seen.concat(items.map(function (item) { return item.key; })).filter(function (key, index, all) { return all.indexOf(key) === index; }).slice(-200));
            if (!fresh.length || !enabled() || !('Notification' in window) || Notification.permission !== 'granted') return;
            var first = fresh[0], url = safeUrl(first.url); if (!url) return;
            try {
                var alert = new Notification(fresh.length === 1 ? first.title : root.dataset.several, { body: root.dataset.body, icon: '/images/brand/better-future-icon.webp', tag: 'better-future-' + scope + '-' + first.key });
                alert.onclick = function () { window.focus(); location.assign(url); alert.close(); };
            } catch (_) { status.textContent = root.dataset.unsupported; }
        };
        if (navigator.locks && navigator.locks.request) return navigator.locks.request('bf-notification-' + scope, process);
        process();
    }
    async function refresh() {
        if (stopped || loading) return; loading = true;
        try {
            var response = await fetch(root.dataset.feed, { credentials: 'same-origin', cache: 'no-store', headers: { Accept: 'application/json' } });
            if (response.status === 401 || response.status === 403 || response.redirected) { sessionChanged(); return; }
            if (!response.ok) throw Error();
            if (!(response.headers.get('content-type') || '').includes('application/json')) { sessionChanged(); return; }
            var data = await response.json();
            if (String(data.actor) !== root.dataset.actor || typeof data.scope !== 'string') { sessionChanged(); return; }
            if (scope !== data.scope) { scope = data.scope; status.textContent = ''; }
            items = (Array.isArray(data.items) ? data.items : []).filter(function (item) { return typeof item.key === 'string' && typeof item.title === 'string' && safeUrl(item.url); });
            render(); permissionState(); await notifyNew();
        } catch (_) { if (!stopped) status.textContent = root.dataset.error; }
        finally { loading = false; }
    }
    toggle.addEventListener('click', async function () {
        if (!scope || stopped || permissionBusy) return;
        if (enabled()) { write(storageKey('enabled'), false); status.textContent = root.dataset.paused; permissionState(); return; }
        if (!('Notification' in window) || !window.isSecureContext) { permissionState(); return; }
        permissionBusy = true; permissionState();
        try {
            var permission = await Notification.requestPermission();
            if (permission === 'granted') { write(storageKey('enabled'), true); write(storageKey('seen'), items.map(function (item) { return item.key; })); status.textContent = root.dataset.enabled; }
            else status.textContent = permission === 'denied' ? root.dataset.denied : root.dataset.paused;
        } catch (_) { status.textContent = root.dataset.unsupported; }
        finally { permissionBusy = false; permissionState(); }
    });
    root.querySelector('[data-notification-read]').addEventListener('click', function () { if (scope) { write(storageKey('read'), identifiers('read').concat(items.map(function (item) { return item.key; })).slice(-200)); render(); } });
    root.querySelector('details').addEventListener('toggle', function () { if (this.open) refresh(); });
    document.addEventListener('click', function (event) { if (!root.contains(event.target)) root.querySelector('details').open = false; });
    document.addEventListener('keydown', function (event) { if (event.key === 'Escape') root.querySelector('details').open = false; });
    window.addEventListener('storage', function (event) { if (scope && event.key && event.key.indexOf('bf-notification:' + scope + ':') === 0) { render(); permissionState(); } });
    document.addEventListener('visibilitychange', function () { if (!document.hidden) refresh(); });
    window.addEventListener('focus', refresh);
    permissionState(); refresh(); setInterval(refresh, 30000);
})();
