using L4D2PlayStats.Hub.Core.Modules.Clips;

namespace L4D2PlayStats.Hub.Web.Models.Clips;

public record ClipCardsModel(IReadOnlyCollection<Clip> Clips, TimeZoneInfo TimeZone, bool Mine);
