using L4D2PlayStats.Hub.Core.Modules.Servers;

namespace L4D2PlayStats.Hub.Web.Models.AntiCheat;

public class AntiCheatServerResult(GameServer server)
{
    public string PublicId { get; } = server.PublicId;
    public string Name { get; } = server.Name;
    public string? Address { get; } = server.Address;
    public bool Enabled { get; } = server.Enabled;
}
