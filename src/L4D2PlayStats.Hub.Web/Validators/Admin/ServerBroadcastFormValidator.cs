using FluentValidation;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Web.Models.Admin;
using L4D2PlayStats.Hub.Web.Validators.Extensions;

namespace L4D2PlayStats.Hub.Web.Validators.Admin;

public class ServerBroadcastFormValidator : AbstractValidator<ServerBroadcastForm>
{
    public ServerBroadcastFormValidator()
    {
        RuleFor(form => form.Account).Must(account => string.IsNullOrWhiteSpace(account) || SteamIdParser.Parse(account) != null).WithMessage(AppConsts.InvalidSteamIdMessage);
        RuleFor(form => form.DelayInSeconds).Range(Core.AppConsts.GameServerBroadcastMinDelayInSeconds, Core.AppConsts.GameServerBroadcastMaxDelayInSeconds, AppConsts.ServerBroadcastDelayInvalidMessage);
    }
}
