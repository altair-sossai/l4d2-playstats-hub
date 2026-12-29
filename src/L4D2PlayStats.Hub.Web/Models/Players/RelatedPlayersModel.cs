using L4D2PlayStats.Hub.Core.Modules.Live.Models;

namespace L4D2PlayStats.Hub.Web.Models.Players;

public record RelatedPlayersModel(IReadOnlyList<PlayerConnectionResult> Players, string? SeasonId, TimeZoneInfo TimeZone);
