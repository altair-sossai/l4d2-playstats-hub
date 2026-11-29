var BanForm = (function ($) {
    function refresh($form) {
        var scopes = 0;

        $form.find('[data-ban-scope]:checked').each(function () {
            scopes |= parseInt($(this).attr('data-ban-scope'), 10);
        });

        $form.find('[data-ban-when]').each(function () {
            var $option = $(this);
            var shown = (scopes & parseInt($option.attr('data-ban-when'), 10)) !== 0;

            $option.toggle(shown);

            if (!shown)
                $option.find('input[type="checkbox"]').prop('checked', false);
        });

        $form.find('[data-ban-scope]').each(function () {
            this.setCustomValidity('');
        });

        $form.find('[data-ban-scope]').first().prop('required', scopes === 0);
        $form.trigger('ban:scopes', scopes);

        return scopes;
    }

    $(document).on('change', '[data-ban-scope]', function () {
        refresh($(this).closest('form'));
    });

    $(document).on('change', '.ban-duration', function () {
        var $select = $(this);
        var custom = $select.val() === 'custom';
        var $ends = $($select.attr('data-ban-ends'));

        $ends.prop('required', custom).closest('.ban-ends-group').toggle(custom);
    });

    $(function () {
        $('.ban-duration').trigger('change');

        $('form[data-ban-form]').each(function () {
            refresh($(this));
        });
    });

    return {
        duration: function ($select, ends) {
            var $ends = $($select.attr('data-ban-ends'));

            $select.val(ends ? 'custom' : '0');
            $ends.val(ends || '');
            $select.trigger('change');
        },
        scopes: function ($form, scopes) {
            $form.find('[data-ban-scope]').each(function () {
                $(this).prop('checked', (scopes & parseInt($(this).attr('data-ban-scope'), 10)) !== 0);
            });

            return refresh($form);
        }
    };
})(jQuery);
