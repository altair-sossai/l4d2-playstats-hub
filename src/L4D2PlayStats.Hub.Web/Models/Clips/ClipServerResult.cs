using L4D2PlayStats.Hub.Core.Modules.Clips.Models;
using L4D2PlayStats.Hub.Core.Modules.Clips.Settings;

namespace L4D2PlayStats.Hub.Web.Models.Clips;

public class ClipServerResult(ClipRequestResult result, ClipSettings settings)
{
    public string Status { get; } = result.Status.ToString();
    public int Id { get; } = result.Clip?.Id ?? 0;
    public int SecondsBefore { get; } = result.Clip?.SecondsBefore ?? 0;
    public int SecondsAfter { get; } = result.Clip?.SecondsAfter ?? 0;
    public int WaitInSeconds { get; } = result.WaitInSeconds;
    public int Maximum { get; } = result.Maximum;
    public int CameraBefore { get; } = settings.MaximumSecondsBefore;
    public int CameraAfter { get; } = settings.MaximumSecondsAfter;
}
