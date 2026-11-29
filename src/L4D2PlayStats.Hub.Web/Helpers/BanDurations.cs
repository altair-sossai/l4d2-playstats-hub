namespace L4D2PlayStats.Hub.Web.Helpers;

public static class BanDurations
{
    public static string Label(int minutes)
    {
        return minutes switch
        {
            60 => "1 hour",
            1440 => "1 day",
            4320 => "3 days",
            10080 => "1 week",
            20160 => "2 weeks",
            43200 => "1 month",
            129600 => "3 months",
            525600 => "1 year",
            _ => "Permanent"
        };
    }

    public static bool IsValid(string? duration)
    {
        return duration == AppConsts.BanPermanentDuration
               || duration == AppConsts.BanCustomDuration
               || (int.TryParse(duration, out var minutes) && AppConsts.BanDurationsInMinutes.Contains(minutes));
    }

    public static bool TryEndsAt(string? duration, string? endsAt, TimeZoneInfo timeZone, DateTime now, out DateTime? endsAtUtc)
    {
        endsAtUtc = null;

        if (duration == AppConsts.BanPermanentDuration)
            return true;

        if (duration == AppConsts.BanCustomDuration)
        {
            endsAtUtc = ChampionshipDates.ToUtc(endsAt, timeZone);

            return endsAtUtc > now;
        }

        if (!int.TryParse(duration, out var minutes) || !AppConsts.BanDurationsInMinutes.Contains(minutes))
            return false;

        endsAtUtc = now.AddMinutes(minutes);

        return true;
    }
}
