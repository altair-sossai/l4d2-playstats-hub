using L4D2PlayStats.Hub.Core.Modules.Streams.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Streams.Helpers;

public static class StreamChannelTexts
{
    public static string Asked(StreamChannelRequest request)
    {
        return request switch
        {
            StreamChannelRequest.Add => "{0} asked to show the {1} channel {2}.",
            _ => "{0} asked to change the {1} channel to {2}."
        };
    }

    public static string Approved(StreamChannelRequest request)
    {
        return request switch
        {
            StreamChannelRequest.Add => "Your {0} channel {1} was approved: it is shown on your page and on the server page while you play.",
            _ => "Your {0} channel was changed to {1}."
        };
    }
}
