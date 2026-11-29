var bansAdminIndexConfig = JSON.parse(document.getElementById("bans-admin-index-config").textContent);

$(function () {
    var values = bansAdminIndexConfig.values;
    var $addForm = $('#ban-add-modal form');

    function scopesOf($button) {
        return parseInt($button.attr('data-ban-scopes') || '0', 10);
    }

    function add(player, name, reason, relatedTo, ends, scopes) {
        $('#ban-player').val(player);
        $('#ban-name').val(player ? name : '');
        $('#ban-add-reason').val(reason);
        $('#ban-related-to').val(relatedTo);
        BanForm.duration($('#ban-add-duration'), ends);
        BanForm.scopes($addForm, scopes);
        Hub.showModal('#ban-add-modal');
    }

    $addForm.on('ban:scopes', function (event, scopes) {
        $addForm.attr('data-related-accounts', values.relatedPrefix + scopes);
    });

    $(document).on('click', '[data-ban-add]', function () {
        var $button = $(this);

        add($button.attr('data-ban-add'), $button.attr('data-ban-name') || '', $button.attr('data-ban-reason') || '', $button.attr('data-ban-related-to') || '', $button.attr('data-ban-ends') || '', scopesOf($button));
    });

    $(document).on('click', '[data-ban-edit]', function () {
        var $button = $(this);

        $('#ban-edit-id').val($button.attr('data-ban-edit'));
        $('#ban-edit-modal .ban-edit-name').text($button.attr('data-ban-name'));
        $('#ban-edit-reason').val($button.attr('data-ban-reason') || '');
        BanForm.duration($('#ban-edit-duration'), $button.attr('data-ban-ends') || '');
        BanForm.scopes($('#ban-edit-modal form'), scopesOf($button));
        Hub.showModal('#ban-edit-modal');
    });

    $(document).on('click', '[data-ban-lift]', function () {
        var $button = $(this);

        $('#ban-lift-id').val($button.attr('data-ban-lift'));
        $('#ban-lift-modal .ban-lift-name').text($button.attr('data-ban-name'));
        $('#ban-lift-reason').val('');
        Hub.showModal('#ban-lift-modal');
    });

    $('.ban-filter').on('change', function () {
        this.form.submit();
    });

    $('#ban-add-modal').on('shown.bs.modal', function () {
        $($('#ban-player').val() ? '#ban-add-reason' : '#ban-player').trigger('focus');
    });

    var query = new URLSearchParams(window.location.search);
    var player = query.get(values.addQuery);

    if (player)
        add(player, '', '', '', '', bansAdminIndexConfig.scopes[query.get(values.scopeQuery)] || 0);
});
