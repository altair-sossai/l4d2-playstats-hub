using System.Collections.Concurrent;

namespace L4D2PlayStats.Hub.Web.Infrastructure.Live;

public class DraftWatchers
{
    private readonly ConcurrentDictionary<string, int> _connections = new();

    public IReadOnlyList<int> Championships => [.. _connections.Values.Distinct()];

    public int Count => _connections.Count;

    public static string Group(int championshipId)
    {
        return $"{AppConsts.DraftHubGroupPrefix}{championshipId}";
    }

    public void Add(string connectionId, int championshipId)
    {
        _connections[connectionId] = championshipId;
    }

    public int? Remove(string connectionId)
    {
        return _connections.TryRemove(connectionId, out var championshipId) ? championshipId : null;
    }
}
