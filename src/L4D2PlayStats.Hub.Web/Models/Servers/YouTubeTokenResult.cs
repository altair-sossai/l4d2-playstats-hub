namespace L4D2PlayStats.Hub.Web.Models.Servers;

public class YouTubeTokenResult
{
    public required string AccessToken { get; init; }
    public required int ExpiresInSeconds { get; init; }
}
