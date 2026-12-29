using FluentValidation;
using L4D2PlayStats.Hub.Core.Modules.Live.Enums;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Web.Models.Clips;

namespace L4D2PlayStats.Hub.Web.Validators.Clips;

public class ClipServerCommandValidator : AbstractValidator<ClipServerCommand>
{
    public ClipServerCommandValidator()
    {
        RuleFor(command => command.CommunityId).Must(communityId => SteamIds.TryParse(communityId, out _)).WithMessage(AppConsts.ClipPlayerInvalidMessage);
        RuleFor(command => command.Team).Must(team => team is LiveTeam.Spectator or LiveTeam.Survivor or LiveTeam.Infected).WithMessage(AppConsts.ClipTeamInvalidMessage);
    }
}
