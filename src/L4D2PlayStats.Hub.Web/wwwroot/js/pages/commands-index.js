// Also runs in the game's browser (Chromium 18, see docs/in-game-browser.md): ES5 only, no
// String.prototype.normalize and no second argument to classList.toggle.
(function () {
    var input = document.getElementById('cmd-search');
    var count = document.getElementById('cmd-count');
    var empty = document.getElementById('cmd-empty');
    var cells = Array.prototype.slice.call(document.querySelectorAll('#cmd-page .cmd-cell'));
    var sections = Array.prototype.slice.call(document.querySelectorAll('#cmd-page .cmd-section'));
    var chips = Array.prototype.slice.call(document.querySelectorAll('#cmd-chips a'));

    var accents = [
        [/[à-å]/g, 'a'],
        [/ç/g, 'c'],
        [/[è-ë]/g, 'e'],
        [/[ì-ï]/g, 'i'],
        [/ñ/g, 'n'],
        [/[ò-ö]/g, 'o'],
        [/[ù-ü]/g, 'u'],
        [/[ýÿ]/g, 'y']
    ];

    function normalize(text) {
        var result = (text || '').toLowerCase();

        accents.forEach(function (accent) {
            result = result.replace(accent[0], accent[1]);
        });

        return result.replace(/\s+/g, ' ').trim();
    }

    function setHidden(element, hidden) {
        if (hidden)
            element.classList.add('cmd-hidden');
        else
            element.classList.remove('cmd-hidden');
    }

    cells.forEach(function (cell) {
        cell.setAttribute('data-search', normalize(cell.textContent));
    });

    function openAdmin(section) {
        var body = section.querySelector('.panel-collapse');

        if (body && !body.classList.contains('in'))
            $(body).collapse('show');
    }

    function filter() {
        var terms = normalize(input.value).split(' ').filter(function (term) { return term.length > 0; });
        var total = 0;

        cells.forEach(function (cell) {
            var text = cell.getAttribute('data-search');
            var match = terms.every(function (term) { return text.indexOf(term) >= 0; });

            setHidden(cell, !match);

            if (match)
                total++;
        });

        sections.forEach(function (section) {
            var visible = section.querySelector('.cmd-cell:not(.cmd-hidden)') !== null;
            var chip = document.querySelector('#cmd-chips a[data-section="' + section.id + '"]');

            setHidden(section, !visible);

            if (chip)
                setHidden(chip, !visible);

            if (visible && terms.length > 0 && section.classList.contains('cmd-admin'))
                openAdmin(section);
        });

        setHidden(empty, terms.length === 0 || total > 0);
        count.textContent = terms.length === 0 ? '' : count.getAttribute('data-found').replace('{0}', total);
    }

    input.addEventListener('input', filter);

    chips.forEach(function (chip) {
        chip.addEventListener('click', function () {
            var section = document.getElementById(chip.getAttribute('data-section'));

            if (section && section.classList.contains('cmd-admin'))
                openAdmin(section);
        });
    });

    if (window.location.hash) {
        var target = document.getElementById(window.location.hash.substring(1));

        if (target && target.classList.contains('cmd-admin'))
            openAdmin(target);
    }
})();
