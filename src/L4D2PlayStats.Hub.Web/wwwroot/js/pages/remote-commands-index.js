$(function () {
    var $send = $('#remote-command-modal');
    var $command = $('#command');

    terminal.apply = function (command) {
        $command.val(command);

        return true;
    };

    $(document).on('click', '[data-terminal]', function () {
        $send.one('hidden.bs.modal', function () { terminal.show(); }).modal('hide');
    });

    $('#terminal').on('hidden.bs.modal', function () {
        $send.modal('show');
    });

    $send.on('shown.bs.modal', function () {
        $command.trigger('focus');
    });
});
