using L4D2PlayStats.Hub.Core.Modules.Live.Models.Events;

namespace L4D2PlayStats.Hub.Core.Modules.Clips.Models;

public class ClipFeed
{
    public List<ClipMessage> Messages { get; set; } = [];
    public List<GameEvent> Events { get; set; } = [];
}
