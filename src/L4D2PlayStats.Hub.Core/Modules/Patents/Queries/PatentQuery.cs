using L4D2PlayStats.Hub.Core.Modules.Patents.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Patents.Models;
using L4D2PlayStats.Hub.Core.Modules.Patents.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Patents.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;

namespace L4D2PlayStats.Hub.Core.Modules.Patents.Queries;

public class PatentQuery(ISettingsService settingsService, IPatentService patentService) : IPatentQuery
{
    public async Task<PatentScaleResult> ScaleAsync(CancellationToken cancellationToken = default)
    {
        var ranking = await settingsService.GetAsync<RankingSettings>(cancellationToken);
        var season = await settingsService.GetAsync<SeasonSettings>(cancellationToken);
        var scale = await patentService.ScaleAsync(cancellationToken);

        return new PatentScaleResult
        {
            SeasonLengthInMonths = season.LengthInMonths,
            Rules = new ExperienceRulesResult
            {
                Win = ranking.Win,
                Loss = ranking.Loss,
                RageQuit = ranking.RageQuit,
                MvpSiDamage = ranking.Mvp,
                MvpCommon = ranking.MvpCommon,
                TankWipe = ranking.TankWipe
            },
            Patents = [.. scale.All.Select(PatentResults.Patent)]
        };
    }
}
