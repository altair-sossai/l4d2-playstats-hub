using L4D2PlayStats.Hub.Core.Modules.Abandons.Settings;

namespace L4D2PlayStats.Hub.Web.Models.Rules;

public class RulesPageModel
{
    public string? Text { get; init; }
    public AbandonSettings? Abandons { get; init; }
    public int RageQuitPoints { get; init; }
}
