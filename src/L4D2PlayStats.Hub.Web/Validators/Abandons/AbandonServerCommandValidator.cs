using FluentValidation;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Web.Models.Abandons;

namespace L4D2PlayStats.Hub.Web.Validators.Abandons;

public class AbandonServerCommandValidator : AbstractValidator<AbandonServerCommand>
{
    public AbandonServerCommandValidator()
    {
        RuleFor(command => command.CommunityId).Must(communityId => SteamIds.TryParse(communityId, out _)).WithMessage(AppConsts.AbandonPlayerInvalidMessage);
        RuleFor(command => command.Kind).NotNull().IsInEnum().WithMessage(AppConsts.AbandonKindInvalidMessage);
    }
}
