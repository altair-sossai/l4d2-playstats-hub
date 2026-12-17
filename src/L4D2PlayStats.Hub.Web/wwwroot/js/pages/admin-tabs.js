var adminTabsConfig = JSON.parse(document.getElementById("admin-tabs-config").textContent);

document.addEventListener('DOMContentLoaded', function () {
    var bars = Array.prototype.slice.call(document.querySelectorAll('[data-admin-tabs]'));

    function rows(bar) {
        return Array.prototype.slice.call(bar.querySelectorAll('[data-admin-tabs-row]'));
    }

    function more(row) {
        return row.querySelector(':scope > .admin-tabs-more');
    }

    function fits(row) {
        return row.scrollWidth <= row.clientWidth + 1;
    }

    function label(row) {
        var toggle = more(row);
        var active = toggle.querySelector('.dropdown-menu > li.active > a');

        toggle.classList.toggle('active', !!active);
        toggle.querySelector('[data-admin-tabs-more-label]').textContent = active ? active.getAttribute('data-admin-tab-label') : adminTabsConfig.texts.more;
    }

    function fit(row) {
        var toggle = more(row);
        var menu = toggle.querySelector('.dropdown-menu');

        while (menu.firstElementChild)
            row.insertBefore(menu.firstElementChild, toggle);

        toggle.classList.add('hidden');
        label(row);

        if (row.classList.contains('hidden') || fits(row))
            return;

        toggle.classList.remove('hidden');

        var items = Array.prototype.slice.call(row.children).filter(function (item) {
            return item !== toggle;
        });

        for (var index = items.length - 1; index > 0 && !fits(row); index--) {
            menu.insertBefore(items[index], menu.firstElementChild);
            label(row);
        }
    }

    function fitAll() {
        bars.forEach(function (bar) {
            rows(bar).forEach(fit);
        });
    }

    function current(key) {
        document.querySelectorAll('input[name="' + adminTabsConfig.values.adminTabQuery + '"][data-admin-tab-field]').forEach(function (field) {
            field.value = key;
        });

        try {
            var params = new URLSearchParams(window.location.search);
            params.set(adminTabsConfig.values.adminTabQuery, key);
            history.replaceState(null, '', window.location.pathname + '?' + params.toString() + window.location.hash.replace(new RegExp('^#' + adminTabsConfig.values.adminTabPanePrefix + '.*$'), ''));
        } catch (e) {
        }
    }

    function show(bar, key) {
        var link = bar.querySelector('a[data-admin-tab="' + key + '"]');

        if (!link)
            return false;

        var group = link.getAttribute('data-admin-tab-in');

        bar.querySelectorAll('a[data-admin-tab]').forEach(function (item) {
            var selected = item.getAttribute('data-admin-tab') === key;
            var pane = document.getElementById(adminTabsConfig.values.adminTabPanePrefix + item.getAttribute('data-admin-tab'));

            item.parentElement.classList.toggle('active', selected);
            item.setAttribute('aria-selected', selected ? 'true' : 'false');

            if (pane)
                pane.classList.toggle('active', selected);
        });

        bar.querySelectorAll('a[data-admin-tab-first]').forEach(function (item) {
            var selected = item.getAttribute('data-admin-tab-group') === group;

            item.parentElement.classList.toggle('active', selected);
            item.setAttribute('aria-selected', selected ? 'true' : 'false');
        });

        bar.querySelectorAll('[data-admin-tabs-of]').forEach(function (row) {
            row.classList.toggle('hidden', row.getAttribute('data-admin-tabs-of') !== group);
        });

        rows(bar).forEach(fit);
        current(key);

        return true;
    }

    bars.forEach(function (bar) {
        bar.addEventListener('click', function (event) {
            var link = event.target.closest('a[data-admin-tab], a[data-admin-tab-first]');

            if (!link || !bar.contains(link))
                return;

            event.preventDefault();
            show(bar, link.getAttribute('data-admin-tab') || link.getAttribute('data-admin-tab-first'));
        });
    });

    document.addEventListener('invalid', function (event) {
        var pane = event.target.closest('.tab-pane');

        if (!pane || pane.classList.contains('active') || pane.id.indexOf(adminTabsConfig.values.adminTabPanePrefix) !== 0)
            return;

        var key = pane.id.substring(adminTabsConfig.values.adminTabPanePrefix.length);
        var shown = bars.some(function (bar) {
            return show(bar, key);
        });

        if (shown)
            setTimeout(function () {
                event.target.reportValidity();
            }, 200);
    }, true);

    var pending = false;

    window.addEventListener('resize', function () {
        if (pending)
            return;

        pending = true;
        window.requestAnimationFrame(function () {
            pending = false;
            fitAll();
        });
    });

    window.addEventListener('load', fitAll);

    if (document.fonts && document.fonts.ready)
        document.fonts.ready.then(fitAll);

    fitAll();
});
