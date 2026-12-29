(function () {
    function refresh(game) {
        var max = parseInt(game.closest('.gl-editor').getAttribute('data-max-links'), 10);
        var count = game.querySelectorAll('.gl-row').length;

        game.classList.toggle('gl-none', count === 0);
        game.querySelector('.gl-add').disabled = count >= max;
    }

    function check(row) {
        var option = row.querySelector('select[name="type"]').selectedOptions[0];
        var input = row.querySelector('input[name="url"]');
        var value = input.value.trim();
        var valid = !value || !option || new RegExp('^(' + option.getAttribute('data-pattern') + ')$', 'i').test(value);

        input.setCustomValidity(valid ? '' : option.getAttribute('data-invalid'));
    }

    function placeholder(row) {
        var option = row.querySelector('select[name="type"]').selectedOptions[0];

        row.querySelector('input[name="url"]').placeholder = option ? option.getAttribute('data-example') : '';
        check(row);
    }

    document.querySelectorAll('.gl-editor').forEach(function (editor) {
        editor.addEventListener('click', function (event) {
            var button = event.target.closest('button');

            if (!button)
                return;

            var game = button.closest('.gl-game');

            if (button.classList.contains('gl-add')) {
                var row = game.querySelector('.gl-template').content.firstElementChild.cloneNode(true);

                game.querySelector('.gl-rows').appendChild(row);
                placeholder(row);
                refresh(game);
                row.querySelector('input[name="url"]').focus();
            } else if (button.classList.contains('gl-remove')) {
                button.closest('.gl-row').remove();
                refresh(game);
            }
        });

        editor.addEventListener('change', function (event) {
            if (event.target.matches('select[name="type"]'))
                placeholder(event.target.closest('.gl-row'));
        });

        editor.addEventListener('input', function (event) {
            if (event.target.matches('input[name="url"]'))
                check(event.target.closest('.gl-row'));
        });

        editor.querySelectorAll('.gl-row').forEach(check);
    });
})();
