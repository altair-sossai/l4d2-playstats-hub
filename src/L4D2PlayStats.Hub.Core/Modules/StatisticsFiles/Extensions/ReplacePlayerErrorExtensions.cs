using L4D2PlayStats.Enums;
using L4D2PlayStats.Hub.Core.Modules.StatisticsFiles.Models;

namespace L4D2PlayStats.Hub.Core.Modules.StatisticsFiles.Extensions;

public static class ReplacePlayerErrorExtensions
{
    public static PlayerReplacementError ToReplacementError(this ReplacePlayerError error)
    {
        return error switch
        {
            ReplacePlayerError.NotInHalf => PlayerReplacementError.NotInHalf,
            ReplacePlayerError.AlreadyInHalf => PlayerReplacementError.AlreadyInHalf,
            ReplacePlayerError.OtherTeam => PlayerReplacementError.OtherTeam,
            _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
        };
    }
}
