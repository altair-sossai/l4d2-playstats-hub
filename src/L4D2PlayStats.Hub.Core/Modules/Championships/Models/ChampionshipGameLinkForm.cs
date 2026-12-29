using L4D2PlayStats.Hub.Core.Modules.Recordings.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

public record ChampionshipGameLinkForm(int GameId, RecordingLinkType Type, string? Url);
