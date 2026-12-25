using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;

namespace L4D2PlayStats.Hub.Web.Infrastructure.YouTube;

public class YouTubeTokenCache(IClock clock)
{
    private readonly Lock _lock = new();
    private string? _accessToken;
    private DateTime _expiresAtUtc;

    public YouTubeTokenAnswer? Find()
    {
        lock (_lock)
        {
            var remaining = _expiresAtUtc - clock.UtcNow;

            // An access about to expire is not given: the program would start a broadcast with it and lose it in the middle.
            if (_accessToken == null || remaining <= TimeSpan.FromMinutes(AppConsts.YouTubeTokenRenewInMinutes))
                return null;

            return new YouTubeTokenAnswer(YouTubeTokenStatus.Success, _accessToken, (int)remaining.TotalSeconds);
        }
    }

    public void Keep(YouTubeTokenAnswer answer)
    {
        lock (_lock)
        {
            _accessToken = answer.AccessToken;
            _expiresAtUtc = clock.UtcNow.AddSeconds(answer.ExpiresInSeconds);
        }
    }

    public void Clear()
    {
        lock (_lock)
        {
            _accessToken = null;
        }
    }
}
