using L4D2PlayStats.Hub.Core.Modules.Live.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Live.Models;

/// <summary>
/// A player of the infected team, as the live page shows it.
/// </summary>
public class LiveInfectedResult : LivePlayerResult
{
    /// <summary>Class of the infected now. Absent while the player has no class, such as when dead.</summary>
    /// <example>Hunter</example>
    public InfectedType? Type { get; init; }

    /// <summary>True while the infected is a ghost choosing where to spawn.</summary>
    /// <example>false</example>
    public required bool IsGhost { get; init; }

    /// <summary>True while the infected is alive.</summary>
    /// <example>true</example>
    public required bool IsAlive { get; init; }

    /// <summary>Health points now. Absent when the server did not send it.</summary>
    /// <example>250</example>
    public int? Health { get; init; }

    /// <summary>Maximum health points of the class. Absent when the server did not send it.</summary>
    /// <example>250</example>
    public int? MaxHealth { get; init; }

    /// <summary>Damage the player dealt to the survivors in the round.</summary>
    /// <example>37</example>
    public required int Damage { get; init; }
}
