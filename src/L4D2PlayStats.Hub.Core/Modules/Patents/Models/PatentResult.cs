namespace L4D2PlayStats.Hub.Core.Modules.Patents.Models;

/// <summary>
/// A patent: a rank insignia reached with experience. There are 15 levels, from Bronze #1 to Global.
/// </summary>
public class PatentResult
{
    /// <summary>Level of the patent, from 1 (lowest) to 15 (highest).</summary>
    /// <example>11</example>
    public required int Level { get; init; }

    /// <summary>Name of the patent.</summary>
    /// <example>Gold #1</example>
    public required string Name { get; init; }

    /// <summary>Name with the level, as shown in tooltips.</summary>
    /// <example>Level 11 - Gold #1</example>
    public required string FullName { get; init; }

    /// <summary>Experience needed to reach the patent. The first level needs 0.</summary>
    /// <example>1110</example>
    public required int Experience { get; init; }

    /// <summary>Address of the insignia image, relative to the site (PNG).</summary>
    /// <example>/imgs/patents/11.png</example>
    public required string ImageUrl { get; init; }
}
