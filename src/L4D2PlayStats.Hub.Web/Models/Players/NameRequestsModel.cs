using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Players;

namespace L4D2PlayStats.Hub.Web.Models.Players;

public record NameRequestsModel(Page<NameRequest> Requests, string Name, bool Pending, TimeZoneInfo TimeZone);
