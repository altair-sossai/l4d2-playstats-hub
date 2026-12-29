using L4D2PlayStats.Hub.Core.Modules.Recordings.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Matches;

public class MatchRecordingLink
{
    public int Id { get; set; }
    public int MatchId { get; set; }
    public RecordingLinkType Type { get; set; }
    public string Url { get; set; } = null!;
    public string? Channel { get; set; }
    public int Order { get; set; }
}
