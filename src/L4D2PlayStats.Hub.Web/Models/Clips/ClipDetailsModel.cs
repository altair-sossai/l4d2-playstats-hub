using L4D2PlayStats.Hub.Core.Modules.Clips;

namespace L4D2PlayStats.Hub.Web.Models.Clips;

public record ClipDetailsModel(Clip Clip, string Name, TimeZoneInfo TimeZone, string ReturnUrl);
