using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;

namespace L4D2PlayStats.Hub.Web.Infrastructure.YouTube;

public class YouTubeTokenCache(IClock clock)
{
    private readonly Lock _lock = new();
    private string? _accessToken;
    private DateTime _expiresAtUtc;
    private string? _clientId;
    private string? _clientSecret;
    private string? _refreshToken;

    public YouTubeTokenAnswer? Find(BroadcastSettings settings)
    {
        lock (_lock)
        {
            var remaining = _expiresAtUtc - clock.UtcNow;

            // An access about to expire is not given: the program would start a broadcast with it and lose it in the middle.
            if (_accessToken == null || remaining <= TimeSpan.FromMinutes(AppConsts.YouTubeTokenRenewInMinutes))
                return null;

            // An access is only given with the keys it was asked with: a request that was still waiting for Google when the keys changed keeps, after the change, an access of the channel saved before.
            if (_clientId != settings.YouTubeClientId || _clientSecret != settings.YouTubeClientSecret || _refreshToken != settings.YouTubeRefreshToken)
                return null;

            return new YouTubeTokenAnswer(YouTubeTokenStatus.Success, _accessToken, (int)remaining.TotalSeconds);
        }
    }

    public void Keep(YouTubeTokenAnswer answer, BroadcastSettings settings)
    {
        lock (_lock)
        {
            _accessToken = answer.AccessToken;
            _expiresAtUtc = clock.UtcNow.AddSeconds(answer.ExpiresInSeconds);
            _clientId = settings.YouTubeClientId;
            _clientSecret = settings.YouTubeClientSecret;
            _refreshToken = settings.YouTubeRefreshToken;
        }
    }
}
