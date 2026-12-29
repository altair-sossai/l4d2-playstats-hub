namespace L4D2PlayStats.Hub.Core.Modules.Clips.Models;

public class ClipEdit
{
    public string? Description { get; set; }
    public int SecondsBefore { get; set; }
    public int SecondsAfter { get; set; }
    public bool Published { get; set; }
}
