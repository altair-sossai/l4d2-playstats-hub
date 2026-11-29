namespace L4D2PlayStats.Hub.Core.Modules.Pauses.Models;

public class ActionPause
{
    public bool Paused { get; set; }
    public string? Message { get; set; }
    public DateTime? ReopensAtUtc { get; set; }

    public bool IsActive(DateTime now)
    {
        return Paused && (ReopensAtUtc == null || ReopensAtUtc > now);
    }
}
