using FluentValidation;
using L4D2PlayStats.Hub.Web.Models.Admin;
using L4D2PlayStats.Hub.Web.Validators.Extensions;

namespace L4D2PlayStats.Hub.Web.Validators.Admin;

public class AdministratorFormValidator : AbstractValidator<AdministratorForm>
{
    public AdministratorFormValidator()
    {
        RuleFor(form => form.CommunityId).AnySteamId();
        RuleFor(form => form).Must(form => form.SiteAccess || form.ServerAccess).WithMessage(AppConsts.AdministratorNoAccessMessage);
        RuleFor(form => form.Flags).NotEmpty().When(form => form.ServerAccess).WithMessage(AppConsts.AdministratorInvalidFlagsMessage);
        RuleFor(form => form.Immunity).InclusiveBetween(0, L4D2PlayStats.Hub.Core.AppConsts.AdministratorImmunityMax).When(form => form.ServerAccess).WithMessage(AppConsts.AdministratorInvalidFlagsMessage);
    }
}
