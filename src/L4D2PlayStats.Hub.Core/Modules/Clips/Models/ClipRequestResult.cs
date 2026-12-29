using L4D2PlayStats.Hub.Core.Modules.Clips.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Clips.Models;

public class ClipRequestResult
{
    public ClipRequestStatus Status { get; init; }
    public Clip? Clip { get; init; }
    public int WaitInSeconds { get; init; }
    public int Maximum { get; init; }
}
