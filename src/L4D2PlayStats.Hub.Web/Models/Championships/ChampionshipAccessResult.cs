using System.Globalization;
using System.Text.Json.Serialization;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;

namespace L4D2PlayStats.Hub.Web.Models.Championships;

public class ChampionshipAccessResult(ChampionshipServerSession? session)
{
    public bool Active { get; } = session is { RestrictAccess: true };
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public string? Championship { get; } = session is { RestrictAccess: true } ? session.ChampionshipName : null;
    public List<string> Players { get; } = session is { RestrictAccess: true } ? [.. session.Allowed.Select(id => id.ToString(CultureInfo.InvariantCulture))] : [];
}
