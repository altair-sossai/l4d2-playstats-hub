namespace L4D2PlayStats.Hub.Core.Modules.Penalties.Models;

/// <summary>
///     What a punishment and a ban were given for, to undo both together later.
/// </summary>
public record PenaltySource
{
    public int? AbandonId { get; init; }
    public int? IncidentId { get; init; }
}
