using FluentValidation;
using L4D2PlayStats.Hub.Web.Models.Servers;

namespace L4D2PlayStats.Hub.Web.Validators.Live;

public class BroadcastOnAirCommandValidator : AbstractValidator<BroadcastOnAirCommand>
{
    public BroadcastOnAirCommandValidator()
    {
        RuleFor(command => command.VideoId).NotNull().WithMessage(AppConsts.BroadcastVideoIdInvalidMessage).Matches(AppConsts.BroadcastVideoIdPattern).WithMessage(AppConsts.BroadcastVideoIdInvalidMessage);
        RuleFor(command => command.PositionInSeconds).InclusiveBetween(AppConsts.BroadcastEarliestPositionInSeconds, AppConsts.BroadcastLatestPositionInSeconds).WithMessage(AppConsts.BroadcastPositionInvalidMessage);
    }
}
