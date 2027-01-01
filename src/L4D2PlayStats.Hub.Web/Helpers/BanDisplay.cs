using L4D2PlayStats.Hub.Core.Modules.Abandons.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Incidents;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Enums;
using L4D2PlayStats.Hub.Web.Infrastructure.Localization;
using L4D2PlayStats.Hub.Web.Models.Bans;
using Microsoft.Extensions.Localization;

namespace L4D2PlayStats.Hub.Web.Helpers;

public static class BanDisplay
{
    public static BanCause Cause(BanStory story)
    {
        if (story.Abandon != null)
            return new BanCause("Match abandon", "log-out");

        if (story.Incident != null)
            return story.Incident.Kind switch
            {
                IncidentKind.Death => new BanCause("Death on purpose", "remove-circle"),
                IncidentKind.Fall => new BanCause("Fall on purpose", "arrow-down"),
                _ => new BanCause("Friendly fire", "screenshot")
            };

        if (story.Report != null)
            return new BanCause("Ban request", "flag");

        return story.Ban.Origin() switch
        {
            BanOrigin.Vote => new BanCause("Bans.Vote", "thumbs-up"),
            BanOrigin.GameServer => new BanCause("Server", "hdd"),
            BanOrigin.Import => new BanCause("Imported", "import"),
            _ => new BanCause("Administration", "user")
        };
    }

    /// <summary>What the site knows about the ban, in sentences. Empty when it knows only the reason.</summary>
    public static IReadOnlyList<string> Sentences(BanStory story, string name, IStringLocalizer<SharedResource> localizer)
    {
        if (story.Abandon != null)
            return
            [
                localizer[Abandoned(story.Abandon.Kind), name].Value,
                localizer["The team was left with one player less for the rest of the match."].Value
            ];

        if (story.Incident != null)
            return story.Incident.Kind == IncidentKind.TeamDamage ? TeamDamage(story.Incident, name, localizer) : Death(story.Incident, name, localizer);

        return story.Report == null ? [] : [localizer["The players asked for this ban, and the administration approved it. This is what the request says:"].Value];
    }

    public static string Turn(int step)
    {
        return step switch
        {
            1 => "First time",
            2 => "Second time",
            _ => "Third time or more"
        };
    }

    private static string Abandoned(AbandonKind kind)
    {
        return kind switch
        {
            AbandonKind.Spectators => "{0} went to the spectators in the middle of the match and did not take the place back within the time of the rules.",
            AbandonKind.Away => "{0} stopped playing in the middle of the match, was moved to the spectators and did not take the place back within the time of the rules.",
            AbandonKind.ConnectionLost => "{0} lost the connection in the middle of the match and did not come back within the time of the rules.",
            _ => "{0} left the server in the middle of the match and did not come back within the time of the rules."
        };
    }

    private static List<string> TeamDamage(Incident incident, string name, IStringLocalizer<SharedResource> localizer)
    {
        var details = incident.ReadDetails();
        List<string> sentences = [localizer["{0} did {1} of damage to teammates in the same round, above what the rules allow.", name, details.Damage].Value];

        if (details.Hits.Count > 0)
            sentences.Add(localizer["Who was hit, and the damage taken: {0}.", IncidentDisplay.Victims(details)].Value);

        if (details.BlockedHits > 0)
            sentences.Add(localizer["After the shots stopped hurting, the player hit the team {0} more times.", details.BlockedHits].Value);

        return sentences;
    }

    private static List<string> Death(Incident incident, string name, IStringLocalizer<SharedResource> localizer)
    {
        var details = incident.ReadDetails();
        var signs = IncidentDisplay.Signs(details, localizer);
        var text = incident.Kind == IncidentKind.Death ? "{0} died with no infected causing it. The administration looked at the case and decided that it was on purpose." : "{0} fell and was downed with no infected causing it. The administration looked at the case and decided that it was on purpose.";

        return
        [
            localizer[text, name].Value,
            .. signs.Where(sign => sign.Suspicious).Select(sign => $"{sign.Text}.")
        ];
    }
}
