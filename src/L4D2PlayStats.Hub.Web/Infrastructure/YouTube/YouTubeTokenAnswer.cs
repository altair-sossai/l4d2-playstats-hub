namespace L4D2PlayStats.Hub.Web.Infrastructure.YouTube;

public record YouTubeTokenAnswer(YouTubeTokenStatus Status, string? AccessToken, int ExpiresInSeconds);
