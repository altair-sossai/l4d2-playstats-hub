using L4D2PlayStats.Hub.Core.Modules.Servers.Enums;

namespace L4D2PlayStats.Hub.Web.Models.Admin;

public class ServerBroadcastForm
{
    public bool Enabled { get; set; }
    public string? Account { get; set; }
    public string? Title { get; set; }
    public BroadcastPrivacy Privacy { get; set; }
    public int? MinimumPlayers { get; set; }
    public int? StartAfterSeconds { get; set; }
    public int? StopAfterSeconds { get; set; }
    public int? DelayInSeconds { get; set; }
}
