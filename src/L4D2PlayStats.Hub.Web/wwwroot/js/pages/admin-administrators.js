function adminServerFields() {
    $('#admin-server-fields').prop('disabled', !$('#admin-servers').prop('checked'));
}

function adminFlags(flags) {
    $('[data-admin-flag]').each(function () {
        $(this).prop('checked', flags.indexOf($(this).attr('data-admin-flag')) !== -1);
    });
    adminRoot();
}

function adminRoot() {
    var root = $('#admin-flag-z').prop('checked');

    $('[data-admin-flag]').not('#admin-flag-z').prop('disabled', root);
}

$(document).on('click', '[data-admin-edit]', function () {
    var id = $(this).attr('data-admin-edit');
    var $title = $('#admin-edit-title');
    var editing = id !== '';
    var flags = editing ? ($(this).attr('data-admin-flags') || '') : '';

    $title.text(editing ? $title.attr('data-edit') : $title.attr('data-add'));
    $('#communityId').val(id).prop('readonly', editing);
    $('#admin-edit-modal .admin-picker').prop('disabled', editing);
    $('#name').val(editing ? $(this).attr('data-admin-name') : '');
    $('#admin-site').prop('checked', editing ? $(this).attr('data-admin-site') === 'true' : true);
    $('#admin-servers').prop('checked', flags !== '');
    $('#admin-immunity').val(editing ? $(this).attr('data-admin-immunity') : 0);
    adminFlags(flags);
    adminServerFields();
    $('#admin-edit-modal').modal('show');
});

$(document).on('change', '#admin-servers', adminServerFields);

$(document).on('change', '#admin-flag-z', adminRoot);

$(document).on('click', '[data-admin-preset]', function () {
    adminFlags($(this).attr('data-admin-preset'));
});

$('#admin-edit-modal').on('shown.bs.modal', function () {
    $($('#communityId').prop('readonly') ? '#name' : '#communityId').trigger('focus');
});
