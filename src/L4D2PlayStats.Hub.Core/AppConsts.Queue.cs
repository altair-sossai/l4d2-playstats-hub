namespace L4D2PlayStats.Hub.Core;

public static partial class AppConsts
{
    public const int QueueDefaultTimeoutSeconds = 300;
    public const int QueueMaxTimeoutSeconds = 3600;
    public const int QueueMaxPlayers = 64;
    public static readonly TimeSpan QueueStaleAfter = TimeSpan.FromMinutes(2);
    public static readonly TimeSpan QueueGameMaxAge = TimeSpan.FromHours(1);
}
