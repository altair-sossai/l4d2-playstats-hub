using FluentValidation;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Web.Models.Incidents;

namespace L4D2PlayStats.Hub.Web.Validators.Incidents;

public class IncidentServerCommandValidator : AbstractValidator<IncidentServerCommand>
{
    public IncidentServerCommandValidator()
    {
        RuleFor(command => command.CommunityId).Must(communityId => SteamIds.TryParse(communityId, out _)).WithMessage(AppConsts.IncidentPlayerInvalidMessage);
        RuleFor(command => command.Kind).NotNull().IsInEnum().WithMessage(AppConsts.IncidentKindInvalidMessage);
        RuleFor(command => command.Details).NotNull().WithMessage(AppConsts.IncidentDetailsInvalidMessage);
    }
}
