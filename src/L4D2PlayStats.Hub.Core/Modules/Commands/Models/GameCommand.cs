using L4D2PlayStats.Hub.Core.Modules.Commands.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Commands.Models;

public record GameCommand(string Name, string Flags, string Description, bool Remote = false, IReadOnlyList<GameCommandArgument>? Arguments = null, IReadOnlyList<string>? Aliases = null)
{
    public IReadOnlyList<GameCommandArgument> Arguments { get; } = Arguments ?? [];

    public IReadOnlyList<string> Aliases { get; } = Aliases ?? [];

    public bool AnswersTo(string name)
    {
        return string.Equals(Name, name, StringComparison.OrdinalIgnoreCase) || Aliases.Contains(name, StringComparer.OrdinalIgnoreCase);
    }

    public bool AllowedFor(string? flags)
    {
        return !string.IsNullOrEmpty(flags) && (flags.Contains(AppConsts.AdministratorRootFlag) || Flags.Any(flags.Contains));
    }
}
