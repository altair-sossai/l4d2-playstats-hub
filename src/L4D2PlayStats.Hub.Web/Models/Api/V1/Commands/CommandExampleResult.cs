namespace L4D2PlayStats.Hub.Web.Models.Api.V1.Commands;

/// <summary>
/// An example of a chat command.
/// </summary>
public class CommandExampleResult
{
    /// <summary>What to type.</summary>
    /// <example>!queue</example>
    public required string Code { get; init; }

    /// <summary>What the example does. Absent when the code says enough.</summary>
    public string? Text { get; init; }
}
