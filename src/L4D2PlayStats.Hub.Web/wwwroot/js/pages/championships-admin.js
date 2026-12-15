var championshipsAdminConfig = JSON.parse(document.getElementById("championships-admin-config").textContent);

$(function () {
    var texts = championshipsAdminConfig.texts;
    var $game = $('#game-edit-modal');
    var $match = $('#game-match');

    function sections(result) {
        $game.find('[data-game-section]').each(function () {
            var shown = $(this).attr('data-game-section').split(' ').indexOf(result) >= 0;

            $(this).toggle(shown);
            $(this).find('input, select').prop('disabled', !shown);
        });

        $('#game-score-a, #game-score-b').prop('required', result === 'typed');
        $match.prop('required', result === 'match');
    }

    function candidates(url, current) {
        $match.empty().append($('<option>').val('').text(texts.loading));

        $.getJSON(url).done(function (items) {
            $match.empty();

            if (items.length === 0)
                $match.append($('<option>').val('').text(texts.noMatch));

            items.forEach(function (item) {
                var option = $('<option>').val(item.matchId).text(item.label + (item.linked ? ' · ' + texts.linked : ''));

                if (item.linked && String(item.matchId) !== String(current))
                    option.prop('disabled', true);

                $match.append(option);
            });

            if (current)
                $match.val(String(current));
        });
    }

    $(document).on('click', '[data-game-edit]', function () {
        var data = $(this).data();
        var result = data.gameResult || 'none';
        var teamA = $(this).attr('data-game-team-a');
        var teamB = $(this).attr('data-game-team-b');

        $('#game-form').attr('action', $(this).attr('data-game-edit'));
        $('#game-edit-title').text(Hub.format(texts.gameTitle, data.gameNumber, teamA, teamB));
        $game.find('.game-team-a').text(teamA);
        $game.find('.game-team-b').text(teamB);
        $('#game-campaign').val(data.gameCampaign === undefined || data.gameCampaign === '' ? '' : String(data.gameCampaign));
        $('#game-original-campaign').val(data.gameCampaign === undefined ? '' : data.gameCampaign);
        $('#game-score-a').val(data.gameScoreA === undefined ? '' : data.gameScoreA);
        $('#game-score-b').val(data.gameScoreB === undefined ? '' : data.gameScoreB);
        $('#game-played-at').val($(this).attr('data-game-played-at') || '');
        $('#game-penalty-a').val(data.gamePenaltyA || 0);
        $('#game-penalty-b').val(data.gamePenaltyB || 0);
        $('#game-notes').val($(this).attr('data-game-notes') || '');
        $game.find('input[name="result"][value="' + result + '"]').prop('checked', true);
        $('#game-end-form').attr('action', $(this).attr('data-game-end') || '');
        $('#game-in-progress').toggle(!!$(this).attr('data-game-end'));
        sections(result);
        candidates($(this).attr('data-game-candidates'), data.gameMatch);
        $game.modal('show');
    });

    $game.on('click', '[data-game-end-submit]', function () {
        $('#game-end-form').trigger('submit');
    });

    $game.on('change', '[data-game-result-option]', function () {
        sections($(this).val());
    });

    $(document).on('click', '[data-campaigns-select]', function () {
        var selection = $(this).attr('data-campaigns-select');

        $('[data-campaign-original]').each(function () {
            $(this).prop('checked', selection === 'all' || selection === 'original' && $(this).attr('data-campaign-original') === 'true');
        });
    });

    $(document).on('click', '[data-participant-pot]', function () {
        var $modal = $('#participant-pot-modal');

        $('#participant-pot-form').attr('action', $(this).attr('data-participant-pot'));
        $modal.find('.championship-pot-name').text($(this).attr('data-participant-name'));
        $('#participant-pot').val($(this).attr('data-participant-value') || 0);
        $modal.modal('show');
    });

    $(document).on('click', '[data-participants-picker]', function (event) {
        var $target = $($(this).attr('data-participants-picker'));

        event.preventDefault();

        PlayerPicker.swap($(this).closest('.modal'), function (player) {
            var value = $.trim($target.val());

            $target.val(value ? value + '\n' + player.communityId : player.communityId);
        });
    });
});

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
        var template = editor.querySelector('.gl-template');

        editor.addEventListener('click', function (event) {
            var button = event.target.closest('button');

            if (!button)
                return;

            var game = button.closest('.gl-game');

            if (button.classList.contains('gl-add')) {
                var row = template.content.firstElementChild.cloneNode(true);

                row.querySelector('input[name="gameId"]').value = game.getAttribute('data-game-id');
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
