document.addEventListener('DOMContentLoaded', function () {
    $(document).on('click', '[data-block-voter]', function () {
        var $button = $(this);
        var id = $button.attr('data-block-voter');

        $('#ca-block-id').val(id);
        $('#ca-block-return').val($button.attr('data-block-return') || $('#ca-block-return').attr('data-default'));
        $('#ca-block-name').text($button.attr('data-block-name') || id);
        $('#ca-block-avatar').attr('src', '/avatar/' + id);
        Hub.showModal('#ca-block-modal');
    });
});
