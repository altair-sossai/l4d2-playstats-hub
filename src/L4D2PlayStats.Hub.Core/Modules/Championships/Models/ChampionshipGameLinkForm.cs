using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

public record ChampionshipGameLinkForm(int GameId, ChampionshipGameLinkType Type, string? Url);
