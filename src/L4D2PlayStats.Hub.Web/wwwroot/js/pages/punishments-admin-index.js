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

    var $saveModal = $('#punishment-save-modal');
    var $reasonChoice = $('#punishment-reason-choice');
    var $matchModal = $('#punishment-match-modal');
    var $matchList = $matchModal.find('.punishment-match-list');
    var $matchMore = $matchModal.find('.punishment-match-more');
    var $matchCount = $matchModal.find('.punishment-match-count');
    var matchPage = 0;
    var matchSequence = 0;
    var chosenMatch = null;

    function chooseReason(reason) {
        var $preset = $reasonChoice.find('option').filter(function () {
            return this.value !== '' && this.value !== values.otherReason && $(this).text() === reason;
        });

        $reasonChoice.val(reason === '' ? '' : ($preset.length > 0 ? $preset.val() : values.otherReason)).trigger('change');
        $('#punishment-reason').val($preset.length > 0 ? '' : reason);
    }

    $reasonChoice.on('change', function () {
        var other = $reasonChoice.val() === values.otherReason;

        $('#punishment-reason-group').toggle(other);
        $('#punishment-reason').prop('required', other);
    });

    function matchNote(text, css) {
        $matchList.append($('<div class="list-group-item pp-note"></div>').addClass(css || 'text-muted').text(text));
    }

    function matchItem(match) {
        var $item = $('<a href="#" class="list-group-item"></a>');

        $item.append($('<strong></strong>').text(match.label));
        $item.append($('<small class="punishment-sub"></small>').text(match.server || ''));
        $item.on('click', function (event) {
            event.preventDefault();
            chosenMatch = match;
            $matchModal.modal('hide');
        });

        return $item;
    }

    function loadMatches(reset) {
        var current = ++matchSequence;

        if (reset) {
            matchPage = 0;
            $matchList.empty();
            $matchCount.text('');
            $matchMore.hide();
            matchNote(texts["Loading matches..."]);
        }

        $matchMore.prop('disabled', true);

        $.getJSON(values.matchesUrl, { page: matchPage + 1 }).done(function (result) {
            if (current !== matchSequence)
                return;

            $matchList.find('.pp-note').remove();
            matchPage = result.page;

            $.each(result.matches || [], function (index, match) {
                $matchList.append(matchItem(match));
            });

            var shown = $matchList.children('a').length;

            if (shown === 0)
                matchNote(texts["No matches found."]);

            $matchCount.text(shown > 0 ? Hub.format(texts["{0} of {1} matches"], shown, result.total) : '');
            $matchMore.toggle(!!result.hasMore).prop('disabled', false);
        }).fail(function () {
            if (current !== matchSequence)
                return;

            $matchList.find('.pp-note').remove();
            $matchMore.hide();
            matchNote(texts["Could not load the matches. Close and try again."], 'text-danger');
        });
    }

    $matchMore.on('click', function () {
        loadMatches(false);
    });

    $(document).on('click', '[data-punishment-match-picker]', function () {
        chosenMatch = null;
        $saveModal.one('hidden.bs.modal', function () {
            $matchModal.modal('show');
            loadMatches(true);
        }).modal('hide');
    });

    $matchModal.on('hidden.bs.modal', function () {
        var match = chosenMatch;

        chosenMatch = null;
        matchSequence++;

        if (!match) {
            $saveModal.modal('show');
            return;
        }

        window.PlayerPicker.open(function (player) {
            if (player) {
                $('#punishment-player').val(player.communityId).trigger('input');
                $('#punishment-match').val(match.id);
                var $applies = $('#punishment-applies');

                if (match.appliesAt > $applies.attr('max'))
                    $applies.attr('max', match.appliesAt);

                $applies.val(match.appliesAt);
            }

            $saveModal.modal('show');
        }, { url: values.matchesUrl + '/' + match.id + '/players', hint: Hub.format(texts["The players of match #{0}."], match.id) });
    });

    function open(id, player, name, points, reason, applies, match) {
        var editing = !!id;

        $('#punishment-id').val(id || '');
        $('#punishment-player').val(player || '').prop('required', !editing);
        $('#punishment-player-group').toggle(!editing);
        $('#punishment-edit-name').toggle(editing).find('strong').text(name || '');
        $('#punishment-points').val(points || values.defaultPoints);
        chooseReason(reason || '');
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
        $($('#punishment-id').val() || $('#punishment-player').val() ? '#punishment-reason-choice' : '#punishment-player').trigger('focus');
    });

    var player = new URLSearchParams(window.location.search).get(values.addQuery);

    if (player)
        open('', player);
});
