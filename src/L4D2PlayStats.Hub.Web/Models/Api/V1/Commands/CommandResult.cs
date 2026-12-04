namespace L4D2PlayStats.Hub.Web.Models.Api.V1.Commands;

/// <summary>
/// A chat command of the game servers. Text between backticks, such as <c>`!ready`</c>, is a command or a value to type.
/// </summary>
public class CommandResult
{
    /// <summary>Identifier of the command, stable between languages.</summary>
    /// <example>queue-list</example>
    public required string Id { get; init; }

    /// <summary>Short title of the command. Absent when the names say enough.</summary>
    public string? Title { get; init; }

    /// <summary>The names the command answers to in the chat, the main one first.</summary>
    public required IReadOnlyList<string> Names { get; init; }

    /// <summary>How to write the command with its arguments. Empty when it takes none.</summary>
    public required IReadOnlyList<string> Syntax { get; init; }

    /// <summary>Who can use it, such as everyone, the team players or the administrators.</summary>
    public required IReadOnlyList<string> Who { get; init; }

    /// <summary>When it can be used, such as only in the ready-up. Empty when there is no limit.</summary>
    public required IReadOnlyList<string> When { get; init; }

    /// <summary>True when only the administrators of the game servers can use it.</summary>
    /// <example>false</example>
    public required bool Admin { get; init; }

    /// <summary>For each name of an administrator command, the SourceMod flags that let an administrator use it. Empty for the commands of the players.</summary>
    public required IReadOnlyList<CommandFlagsResult> Flags { get; init; }

    /// <summary>What the command does.</summary>
    public required string Description { get; init; }

    /// <summary>Examples of use. Empty when there are none.</summary>
    public required IReadOnlyList<CommandExampleResult> Examples { get; init; }

    /// <summary>Details and limits worth knowing. Empty when there are none.</summary>
    public required IReadOnlyList<string> Notes { get; init; }
}
