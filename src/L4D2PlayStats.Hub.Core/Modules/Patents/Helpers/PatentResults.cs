using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Patents.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Patents.Helpers;

public static class PatentResults
{
    public static PatentResult Patent(Patent patent)
    {
        return new PatentResult
        {
            Level = patent.Level,
            Name = patent.Name,
            FullName = patent.FullName,
            Experience = patent.Experience,
            ImageUrl = patent.Image
        };
    }

    public static PatentProgressResult Progress(PatentProgress progress)
    {
        return new PatentProgressResult
        {
            Current = Patent(progress.Patent),
            Next = progress.NextPatent == null ? null : Patent(progress.NextPatent),
            Progress = ResultNumbers.Rate(progress.Progress),
            MaxLevel = progress.MaxLevel,
            LevelUp = progress.LevelUp,
            LevelDrop = progress.LevelDrop
        };
    }
}
