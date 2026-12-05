using L4D2PlayStats.Hub.Core.Modules.Players.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Streams.Models;

public record StreamChannelsQuery(PlayerSearch Search, bool WaitingOnly);
