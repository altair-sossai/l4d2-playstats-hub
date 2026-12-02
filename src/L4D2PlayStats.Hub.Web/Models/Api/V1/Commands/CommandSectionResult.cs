namespace L4D2PlayStats.Hub.Web.Models.Api.V1.Commands;

/// <summary>
/// A group of chat commands of the game servers, as the commands page shows it. Text between backticks, such as <c>`!ready`</c>, is a command or a value to type.
/// </summary>
public class CommandSectionResult
{
    /// <summary>Identifier of the section, stable between languages.</summary>
    /// <example>queue</example>
    public required string Id { get; init; }

    /// <summary>Title of the section.</summary>
    /// <example>Queue and slots</example>
    public required string Title { get; init; }

    /// <summary>What the commands of the section are for.</summary>
    public required string Intro { get; init; }

    /// <summary>True for the section of commands only the administrators of the game servers can use.</summary>
    /// <example>false</example>
    public required bool Admin { get; init; }

    /// <summary>The commands of the section.</summary>
    public required IReadOnlyList<CommandResult> Commands { get; init; }
}
