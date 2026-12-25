using System.Text.Json;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;

namespace L4D2PlayStats.Hub.Web.Infrastructure.YouTube;

public class YouTubeTokenClient(IHttpClientFactory httpClientFactory, ISettingsService settingsService, YouTubeTokenCache cache, ILogger<YouTubeTokenClient> logger)
{
    public async Task<YouTubeTokenAnswer> AccessTokenAsync(CancellationToken cancellationToken)
    {
        var settings = await settingsService.GetAsync<BroadcastSettings>(cancellationToken);

        if (string.IsNullOrEmpty(settings.YouTubeClientId) || string.IsNullOrEmpty(settings.YouTubeClientSecret) || string.IsNullOrEmpty(settings.YouTubeRefreshToken))
            return new YouTubeTokenAnswer(YouTubeTokenStatus.NotConfigured, null, 0);

        var kept = cache.Find(settings);

        if (kept != null)
            return kept;

        var form = new Dictionary<string, string>
        {
            ["client_id"] = settings.YouTubeClientId,
            ["client_secret"] = settings.YouTubeClientSecret,
            ["refresh_token"] = settings.YouTubeRefreshToken,
            ["grant_type"] = AppConsts.YouTubeRefreshGrant
        };

        try
        {
            using var client = httpClientFactory.CreateClient(AppConsts.YouTubeHttpClient);
            client.Timeout = TimeSpan.FromSeconds(AppConsts.YouTubeTokenTimeoutInSeconds);

            using var content = new FormUrlEncodedContent(form);
            using var response = await client.PostAsync(AppConsts.YouTubeTokenUrl, content, cancellationToken);
            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

            var root = document.RootElement;

            if (response.IsSuccessStatusCode && root.TryGetProperty("access_token", out var token) && token.ValueKind == JsonValueKind.String)
            {
                var expiresIn = root.TryGetProperty("expires_in", out var seconds) && seconds.TryGetInt32(out var value) ? value : 0;

                var answer = new YouTubeTokenAnswer(YouTubeTokenStatus.Success, token.GetString(), expiresIn);

                cache.Keep(answer, settings);

                return answer;
            }

            var error = root.TryGetProperty("error", out var reason) && reason.ValueKind == JsonValueKind.String ? reason.GetString() : null;

            logger.LogWarning("Google refused the YouTube keys saved in the settings: {Status} {Error}", (int)response.StatusCode, error);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested && exception is HttpRequestException or JsonException or TaskCanceledException)
        {
            logger.LogWarning("Google could not be asked for the access to the YouTube channel: {Message}", exception.Message);
        }

        return new YouTubeTokenAnswer(YouTubeTokenStatus.Refused, null, 0);
    }
}
