using L4D2PlayStats.Hub.Core.Modules.Abandons.Enums;

namespace L4D2PlayStats.Hub.Web.Helpers;

public static class AbandonDisplay
{
    public static string Kind(AbandonKind kind)
    {
        return kind switch
        {
            AbandonKind.Spectators => "Went to the spectators",
            AbandonKind.Away => "Moved to the spectators for being away",
            AbandonKind.ConnectionLost => "Lost the connection",
            _ => "Left the server"
        };
    }

    public static string Reason(AbandonKind kind)
    {
        return kind switch
        {
            AbandonKind.Spectators => "Abandoned the match: went to the spectators and did not come back",
            AbandonKind.Away => "Abandoned the match: was away and did not come back",
            AbandonKind.ConnectionLost => "Abandoned the match: lost the connection and did not come back",
            _ => "Abandoned the match: left the server and did not come back"
        };
    }
}
