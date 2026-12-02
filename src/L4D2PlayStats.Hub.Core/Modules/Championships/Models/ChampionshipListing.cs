using L4D2PlayStats.Hub.Core.Infrastructure.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

public record ChampionshipListing<T>(IReadOnlyList<T> Current, Page<T> History);
