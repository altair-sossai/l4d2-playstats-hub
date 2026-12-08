namespace L4D2PlayStats.Hub.Core.Modules.Queue.Extensions;

public static class QueueEntryExtensions
{
    public static bool IsConnected(this QueueEntry entry, DateTime now)
    {
        return entry.ExpiresAtUtc == null && now < entry.SeenAtUtc + AppConsts.QueueStaleAfter;
    }

    public static DateTime ExpiresOn(this QueueEntry entry)
    {
        return entry.ExpiresAtUtc ?? entry.SeenAtUtc + AppConsts.QueueStaleAfter + TimeSpan.FromSeconds(entry.TimeoutSeconds);
    }

    public static bool IsExpired(this QueueEntry entry, DateTime now)
    {
        return now >= entry.ExpiresOn();
    }

    public static int ExpiresIn(this QueueEntry entry, DateTime now)
    {
        if (entry.IsConnected(now))
            return 0;

        return Math.Max(1, (int)Math.Ceiling((entry.ExpiresOn() - now).TotalSeconds));
    }
}
