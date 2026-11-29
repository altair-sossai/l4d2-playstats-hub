using L4D2PlayStats.Hub.Core.Modules.Players;

namespace L4D2PlayStats.Hub.Web.Models.Players;

public record NameRequestsModel(PagedListModel<NameRequest> Requests, string Name, bool Pending, TimeZoneInfo TimeZone);
