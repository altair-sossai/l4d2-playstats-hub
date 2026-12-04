$(function () {
    var $tabs = $('#player-tabs a[data-toggle="tab"]');

    $tabs.on('shown.bs.tab', function () {
        history.replaceState(null, '', $(this).attr('href'));
        $(window).trigger('resize');
    });

    if (location.hash)
        $tabs.filter('[href="' + location.hash + '"]').tab('show');

    $('[data-show-tab]').on('click', function (event) {
        event.preventDefault();
        $tabs.filter('[href="' + $(this).attr('data-show-tab') + '"]').tab('show');
    });

    $('.players-dropdown-menu a, .relation-card-item .panel-heading a, .period-selector .dropdown-menu a').on('click', function () {
        if (location.hash)
            this.href = this.href.split('#')[0] + location.hash;
    });

    $('#btn-show-more-relations').click(function () {
        var $button = $(this);
        var $cards = $('.relation-card-item');

        if ($cards.hasClass('hidden')) {
            $cards.removeClass('hidden');
            $button.text($button.data('less'));
        } else {
            $cards.each(function (index) {
                if (index >= $button.data('visible')) {
                    $(this).addClass('hidden');
                }
            });
            $button.text($button.data('more'));
        }
    });
});
