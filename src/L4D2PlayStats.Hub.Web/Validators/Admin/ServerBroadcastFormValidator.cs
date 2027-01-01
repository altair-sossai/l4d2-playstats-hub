using FluentValidation;
using L4D2PlayStats.Hub.Web.Models.Admin;
using L4D2PlayStats.Hub.Web.Validators.Extensions;

namespace L4D2PlayStats.Hub.Web.Validators.Admin;

public class ServerBroadcastFormValidator : AbstractValidator<ServerBroadcastForm>
{
    public ServerBroadcastFormValidator()
    {
        RuleFor(form => form.Account).OptionalSteamId(AppConsts.InvalidSteamIdMessage);
        RuleFor(form => form.Title).MaximumLength(Core.AppConsts.GameServerBroadcastTitleMaxLength).WithMessage(AppConsts.ServerBroadcastTitleTooLongMessage);
        RuleFor(form => form.Privacy).IsInEnum().WithMessage(AppConsts.ServerBroadcastValueInvalidMessage);
        RuleFor(form => form.MinimumPlayers).Range(Core.AppConsts.GameServerBroadcastMinPlayers, Core.AppConsts.GameServerBroadcastMaxPlayers, AppConsts.ServerBroadcastPlayersInvalidMessage);
        RuleFor(form => form.StartAfterSeconds).Range(Core.AppConsts.GameServerBroadcastMinStartAfterInSeconds, Core.AppConsts.GameServerBroadcastMaxStartAfterInSeconds, AppConsts.ServerBroadcastStartAfterInvalidMessage);
        RuleFor(form => form.StopAfterSeconds).Range(Core.AppConsts.GameServerBroadcastMinStopAfterInSeconds, Core.AppConsts.GameServerBroadcastMaxStopAfterInSeconds, AppConsts.ServerBroadcastStopAfterInvalidMessage);
        RuleFor(form => form.MaximumPerMatch).Range(Core.AppConsts.GameServerBroadcastMinPerMatch, Core.AppConsts.GameServerBroadcastMaxPerMatch, AppConsts.ServerBroadcastMaximumPerMatchInvalidMessage);
        RuleFor(form => form.DelayInSeconds).Range(Core.AppConsts.GameServerBroadcastMinDelayInSeconds, Core.AppConsts.GameServerBroadcastMaxDelayInSeconds, AppConsts.ServerBroadcastDelayInvalidMessage);
        RuleFor(form => form.VideoQuality).IsInEnum().WithMessage(AppConsts.ServerBroadcastValueInvalidMessage);
        RuleFor(form => form.FramesPerSecond).IsInEnum().WithMessage(AppConsts.ServerBroadcastValueInvalidMessage);
        RuleFor(form => form.VideoBitrateInKbps).Range(Core.AppConsts.GameServerBroadcastMinVideoBitrateInKbps, Core.AppConsts.GameServerBroadcastMaxVideoBitrateInKbps, AppConsts.ServerBroadcastVideoBitrateInvalidMessage);
    }
}
