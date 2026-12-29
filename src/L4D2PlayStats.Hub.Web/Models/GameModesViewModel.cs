using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.GameModes;

namespace L4D2PlayStats.Hub.Web.Models;

public class GameModesViewModel
{
    public Page<GameModeRule> Rules { get; init; } = null!;
    public Page<SeenConfiguration> Configurations { get; init; } = null!;
    public string ReturnUrl { get; init; } = AppConsts.AdminGameModesUrl;
}
