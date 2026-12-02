namespace L4D2PlayStats.Hub.Core.Modules.Live.Enums;

/// <summary>
/// Quality of the connection of a player, from the latency.
/// </summary>
public enum LatencyType
{
    /// <summary>Less than 100 ms.</summary>
    Low,

    /// <summary>From 100 ms to less than 200 ms.</summary>
    Medium,

    /// <summary>200 ms or more.</summary>
    High
}
