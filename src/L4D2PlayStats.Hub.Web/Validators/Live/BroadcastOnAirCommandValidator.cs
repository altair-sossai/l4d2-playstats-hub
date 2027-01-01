using FluentValidation;
using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Web.Models.Servers;

namespace L4D2PlayStats.Hub.Web.Validators.Live;

public class BroadcastOnAirCommandValidator : AbstractValidator<BroadcastOnAirCommand>
{
    public BroadcastOnAirCommandValidator(IClock clock)
    {
        RuleFor(command => command.VideoId).NotNull().WithMessage(AppConsts.BroadcastVideoIdInvalidMessage).Matches(AppConsts.BroadcastVideoIdPattern).WithMessage(AppConsts.BroadcastVideoIdInvalidMessage);
        RuleFor(command => command.PositionInSeconds).InclusiveBetween(AppConsts.BroadcastEarliestPositionInSeconds, AppConsts.BroadcastLatestPositionInSeconds).WithMessage(AppConsts.BroadcastPositionInvalidMessage);

        // A moment far from now would put the video on the matches of another day.
        RuleFor(command => command.CapturedAt)
            .Must(capturedAt => capturedAt == null || (capturedAt.Value.UtcDateTime >= clock.UtcNow.AddHours(-AppConsts.BroadcastOldestCaptureInHours) && capturedAt.Value.UtcDateTime <= clock.UtcNow.AddMinutes(AppConsts.BroadcastCaptureAheadInMinutes)))
            .WithMessage(AppConsts.BroadcastCapturedAtInvalidMessage);
    }
}
