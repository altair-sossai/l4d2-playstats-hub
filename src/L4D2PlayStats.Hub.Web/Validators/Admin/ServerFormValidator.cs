using FluentValidation;
using L4D2PlayStats.Hub.Core.Modules.Servers.Helpers;
using L4D2PlayStats.Hub.Web.Models;
using L4D2PlayStats.Hub.Web.Validators.Extensions;

namespace L4D2PlayStats.Hub.Web.Validators.Admin;

public class ServerFormValidator : AbstractValidator<ServerForm>
{
    public ServerFormValidator()
    {
        RuleFor(form => form.Name).Required();
        RuleFor(form => form.Address).Must(GameServerAddress.IsValid).WithMessage(AppConsts.ServerAddressInvalidMessage);
        RuleFor(form => form.AlternativeAddress).Must(GameServerAddress.IsValid).WithMessage(AppConsts.ServerAddressInvalidMessage);
        RuleFor(form => form.Description).Must(GameServerDescription.FitsMaxLength).WithMessage(AppConsts.ServerDescriptionTooLongMessage);
    }
}
