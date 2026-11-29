using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Enums;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Pauses.Settings;

public class PauseSettings : INormalizable
{
    public Dictionary<SiteAction, ActionPause> Actions { get; set; } = [];

    public void Normalize()
    {
        foreach (var pause in Actions.Values)
            pause.Message = Text.Clip(pause.Message, AppConsts.PauseMessageMaxLength);
    }
}
