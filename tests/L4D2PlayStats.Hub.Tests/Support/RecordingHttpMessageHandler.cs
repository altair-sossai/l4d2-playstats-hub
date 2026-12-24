namespace L4D2PlayStats.Hub.Tests.Support;

public class RecordingHttpMessageHandler : HttpMessageHandler
{
    public List<string> Bodies { get; } = [];

    public Func<HttpResponseMessage> Answer { get; set; } = () => throw new HttpRequestException("no answer was set");

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var body = request.Content == null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);

        Bodies.Add($"{request.Method} {request.RequestUri} {body}");

        return Answer();
    }
}
