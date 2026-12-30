using L4D2PlayStats.Hub.Core.Modules.Abandons.Enums;
using L4D2PlayStats.Hub.Core.Modules.Abandons.Settings;

namespace L4D2PlayStats.Hub.Web.Models.Abandons;

public class AbandonServerSettings(AbandonSettings settings)
{
    public bool Applies { get; } = settings.Mode == AbandonMode.Apply;
    public int MinutesToReturn { get; } = settings.MinutesToReturn;
    public int MinutesToReturnAfterConnectionLoss { get; } = settings.MinutesToReturnAfterConnectionLoss;
    public int EndMatchPercentage { get; } = settings.EndMatchPercentage;
}
