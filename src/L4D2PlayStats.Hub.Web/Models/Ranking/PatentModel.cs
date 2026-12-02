using L4D2PlayStats.Hub.Core.Modules.Patents.Models;

namespace L4D2PlayStats.Hub.Web.Models.Ranking;

public class PatentModel
{
    public required PatentScaleResult Scale { get; init; }
    public ExperienceRulesResult Rules => Scale.Rules;
    public int SeasonLengthInMonths => Scale.SeasonLengthInMonths;
    public IReadOnlyList<PatentResult> Patents => Scale.Patents;
}
