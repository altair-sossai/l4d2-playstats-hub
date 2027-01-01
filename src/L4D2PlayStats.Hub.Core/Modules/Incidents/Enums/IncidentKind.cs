namespace L4D2PlayStats.Hub.Core.Modules.Incidents.Enums;

public enum IncidentKind
{
    /// <summary>A survivor hurt the own team above the limit of a round.</summary>
    TeamDamage,

    /// <summary>A survivor died with nobody killing them, such as a fall or the kill command.</summary>
    Death,

    /// <summary>A survivor was downed by a fall, and did not die of it.</summary>
    Fall
}
