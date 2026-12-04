var punishmentsAdminIndexConfig = JSON.parse(document.getElementById("punishments-admin-index-config").textContent);

$(function () {
    var texts = punishmentsAdminIndexConfig.texts;
    var values = punishmentsAdminIndexConfig.values;
    var $saveForm = $('#punishment-save-modal form');
    var $removeForm = $('#punishment-remove-modal form');

    var removals = {
        revoke: { title: texts["Revoke the punishment"], text: texts["The player gets the points back. The punishment stays on the page of the player, marked as revoked."], confirm: texts["Revoke this punishment?"], ok: texts["Revoke"], reason: true },
        hide: { title: texts["Hide the punishment"], text: texts["The player gets the points back, if the punishment still counted. Only the administrators see it from now on."], confirm: texts["Hide this punishment?"], ok: texts["Hide"], reason: true },
        delete: { title: texts["Delete the punishment"], text: texts["The punishment is erased for good and the player gets the points back, if it still counted. This cannot be undone."], confirm: texts["Delete this punishment for good?"], ok: texts["Delete"], reason: false }
    };

    function open(id, player, name, points, reason, applies, match) {
        var editing = !!id;

        $('#punishment-id').val(id || '');
        $('#punishment-player').val(player || '').prop('required', !editing);
        $('#punishment-player-group').toggle(!editing);
        $('#punishment-edit-name').toggle(editing).find('strong').text(name || '');
        $('#punishment-points').val(points || values.defaultPoints);
        $('#punishment-reason').val(reason || '');
        $('#punishment-applies').val(applies || values.now);
        $('#punishment-match').val(match || '');
        $('#punishment-save-title').text(editing ? texts["Edit the punishment"] : texts["Punish a player"]);
        $saveForm.attr('data-confirm', editing ? texts["Save the changes to this punishment? The rankings are calculated again."] : texts["Take these experience points from the player? The rankings are calculated again and the player is told about it."]);
        Hub.showModal('#punishment-save-modal');
    }

    $(document).on('click', '[data-punishment-add]', function () {
        open('', $(this).attr('data-punishment-add'));
    });

    $(document).on('click', '[data-punishment-edit]', function () {
        var $button = $(this);

        open($button.attr('data-punishment-edit'), '', $button.attr('data-punishment-name'), $button.attr('data-punishment-points'), $button.attr('data-punishment-reason'), $button.attr('data-punishment-applies'), $button.attr('data-punishment-match'));
    });

    $(document).on('click', '[data-punishment-remove]', function () {
        var $button = $(this);
        var action = $button.attr('data-punishment-remove');
        var removal = removals[action];

        $removeForm.attr('action', values.adminUrl + '/' + action).attr('data-confirm', removal.confirm).attr('data-confirm-danger', '');
        $('#punishment-remove-id').val($button.attr('data-punishment-id'));
        $('#punishment-remove-title').text(removal.title);
        $('#punishment-remove-modal .punishment-remove-name').text($button.attr('data-punishment-name'));
        $('#punishment-remove-modal .punishment-remove-text').text(removal.text);
        $('#punishment-remove-reason').val('');
        $('#punishment-remove-reason-group').toggle(removal.reason);
        $('#punishment-remove-submit').text(removal.ok);
        Hub.showModal('#punishment-remove-modal');
    });

    $('#punishment-save-modal').on('shown.bs.modal', function () {
        $($('#punishment-id').val() || $('#punishment-player').val() ? '#punishment-reason' : '#punishment-player').trigger('focus');
    });

    var player = new URLSearchParams(window.location.search).get(values.addQuery);

    if (player)
        open('', player);
});
