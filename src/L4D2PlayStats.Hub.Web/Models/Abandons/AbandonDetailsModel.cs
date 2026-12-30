using L4D2PlayStats.Hub.Core.Modules.Abandons;

namespace L4D2PlayStats.Hub.Web.Models.Abandons;

public record AbandonDetailsModel(Abandon Abandon, string Name, TimeZoneInfo TimeZone, string ReturnUrl);
