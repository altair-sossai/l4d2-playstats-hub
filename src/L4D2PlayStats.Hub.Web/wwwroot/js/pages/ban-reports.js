var banReportsConfig = JSON.parse(document.getElementById("ban-reports-config").textContent);

$(function () {
    var $modal = $('#ban-report-modal');
    var $player = $('#ban-report-player');
    var $name = $('#ban-report-name');
    var $reason = $('#ban-report-reason');
    var $obstacle = $modal.find('.ban-report-obstacle');
    var $clips = $('#ban-report-clips');

    function obstacle(text) {
        $obstacle.text(text || '').toggle(!!text);
        $modal.find('[type="submit"]').prop('disabled', !!text);
    }

    function loadClips(player) {
        $clips.empty();

        if (player === '')
            return;

        $.get(banReportsConfig.values.clipsUrl, { player: player, clip: $clips.attr('data-clip') }).done(function (html) {
            if ($player.val() === player)
                $clips.html(html || '');
        });
    }

    $player.on('change', function () {
        var player = $player.val();

        obstacle(null);
        loadClips(player);

        $.getJSON(banReportsConfig.values.checkUrl, { player: player }).done(function (result) {
            if ($player.val() === player)
                obstacle(result.obstacle);
        });
    });

    $reason.on('input', function () {
        $modal.find('.ban-report-length').text($reason.val().length);
    });

    $name.on('keydown paste drop', function (event) {
        if (event.key !== 'Tab')
            event.preventDefault();
    });

    $name.on('click', function () {
        $modal.find('[data-player-picker]').trigger('click');
    });

    $modal.on('click', '[data-player-picker]', function () {
        $name.val('');
    });

    $modal.on('shown.bs.modal', function () {
        if ($name.val() === '' && $player.val() !== '')
            $player.val('');
    });

    $modal.on('hidden.bs.modal', function () {
        var params = new URLSearchParams(window.location.search);

        if (!params.has(banReportsConfig.values.askQuery) && !params.has(banReportsConfig.values.playerQuery))
            return;

        params.delete(banReportsConfig.values.askQuery);
        params.delete(banReportsConfig.values.playerQuery);
        params.delete(banReportsConfig.values.clipQuery);

        var query = params.toString();

        history.replaceState(null, '', window.location.pathname + (query ? '?' + query : ''));
    });

    loadClips($player.val());

    if ($modal.attr('data-open') === 'true')
        $modal.modal('show');
});
