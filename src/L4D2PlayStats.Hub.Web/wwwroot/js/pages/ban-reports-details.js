$(function () {
    $('[data-ban-select]').each(function () {
        var $group = $(this);
        var $select = $($group.attr('data-ban-select'));
        var custom = $group.attr('data-ban-custom');

        if (custom)
            BanForm.duration($select, custom);
        else
            $select.val($group.attr('data-ban-minutes')).trigger('change');
    });
});
