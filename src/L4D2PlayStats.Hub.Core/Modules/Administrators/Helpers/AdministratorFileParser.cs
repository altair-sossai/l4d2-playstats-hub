using System.Globalization;
using System.Text.RegularExpressions;
using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Administrators.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;

namespace L4D2PlayStats.Hub.Core.Modules.Administrators.Helpers;

public static class AdministratorFileParser
{
    private static readonly Regex Token = new(AppConsts.AdministratorFileTokenPattern, RegexOptions.Compiled);

    public static AdministratorFile Parse(string? text)
    {
        var administrators = new Dictionary<long, ImportedAdministrator>();
        var invalid = new List<string>();
        string? comment = null;

        foreach (var line in (text ?? string.Empty).Split('\n', StringSplitOptions.TrimEntries))
        {
            if (line.Length == 0)
            {
                comment = null;
                continue;
            }

            if (line.StartsWith(AppConsts.AdministratorFileCommentPrefix, StringComparison.Ordinal))
            {
                var note = line.TrimStart(AppConsts.AdministratorFileCommentPrefix[0]).Trim();

                comment = IsName(note) ? note : null;

                continue;
            }

            var (tokens, trailing) = Tokens(line);
            var communityId = tokens.Count == 2 ? SteamIdParser.Parse(tokens[0]) : null;

            if (communityId == null || !TryAccess(tokens[1], out var flags, out var immunity))
                invalid.Add(line);
            else
                administrators[communityId.Value] = new ImportedAdministrator(communityId.Value, Text.Clip(IsName(trailing) ? trailing : comment, AppConsts.PlayerNameColumnMaxLength), flags, immunity);

            comment = null;
        }

        return new AdministratorFile([.. administrators.Values], invalid);
    }

    private static bool IsName(string? note)
    {
        if (string.IsNullOrEmpty(note) || !note.Any(char.IsLetterOrDigit))
            return false;

        var (tokens, _) = Tokens(note);

        return tokens.Count != 2 || SteamIdParser.Parse(tokens[0]) == null;
    }

    private static (List<string> Tokens, string? Trailing) Tokens(string line)
    {
        var tokens = new List<string>();

        foreach (Match match in Token.Matches(line))
        {
            if (!match.Groups[1].Success && match.Value.StartsWith(AppConsts.AdministratorFileCommentPrefix, StringComparison.Ordinal))
                return (tokens, line[(match.Index + AppConsts.AdministratorFileCommentPrefix.Length)..].Trim());

            tokens.Add(match.Groups[1].Success ? match.Groups[1].Value : match.Value);
        }

        return (tokens, null);
    }

    private static bool TryAccess(string value, out string flags, out int immunity)
    {
        flags = string.Empty;
        immunity = 0;

        var text = value.Trim();
        var separator = text.IndexOf(AppConsts.AdministratorFileImmunitySeparator);

        if (separator >= 0)
        {
            if (!int.TryParse(text[..separator], NumberStyles.None, CultureInfo.InvariantCulture, out immunity) || !AdminFlags.IsValidImmunity(immunity))
                return false;

            text = text[(separator + 1)..];
        }

        if (text.Length == 0 || text.Contains(AppConsts.AdministratorFileGroupPrefix) || !AdminFlags.IsValid(text.ToLowerInvariant()))
            return false;

        var normalized = AdminFlags.Normalize(text);

        if (normalized == null)
            return false;

        flags = normalized;

        return true;
    }
}
