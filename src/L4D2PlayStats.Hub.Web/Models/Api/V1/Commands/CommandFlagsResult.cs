namespace L4D2PlayStats.Hub.Web.Models.Api.V1.Commands;

/// <summary>
/// The SourceMod flags that let an administrator use one name of a command. Any one of the flags is enough, and the root flag <c>z</c> allows everything.
/// </summary>
public class CommandFlagsResult
{
    /// <summary>The name of the command, as in <c>names</c>.</summary>
    /// <example>!kick</example>
    public required string Name { get; init; }

    /// <summary>The letters of the flags.</summary>
    /// <example>c</example>
    public required string Flags { get; init; }
}
