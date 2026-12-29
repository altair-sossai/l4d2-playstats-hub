using L4D2PlayStats.Hub.Core.Modules.Live.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Clips.Models;

public class ClipMessage : ChatMessageCommand
{
    public DateTime When { get; set; }

    public static ClipMessage From(LiveChatMessage message)
    {
        return new ClipMessage
        {
            When = message.When,
            Public = message.Public,
            Team = message.Team,
            CommunityId = message.Player.CommunityId,
            Name = message.Player.Name,
            IsAdmin = message.IsAdmin,
            Message = message.Message
        };
    }
}
