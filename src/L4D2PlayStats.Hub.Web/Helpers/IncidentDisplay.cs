using System.Globalization;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Enums;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Models;
using L4D2PlayStats.Hub.Web.Infrastructure.Localization;
using L4D2PlayStats.Hub.Web.Models.Incidents;
using Microsoft.Extensions.Localization;
using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;

namespace L4D2PlayStats.Hub.Web.Helpers;

public static class IncidentDisplay
{
    public static string Kind(IncidentKind kind)
    {
        return kind switch
        {
            IncidentKind.Death => "Died alone",
            IncidentKind.Fall => "Downed by a fall",
            _ => "Friendly fire"
        };
    }

    public static string Cause(IncidentCause cause)
    {
        return cause switch
        {
            IncidentCause.Fall => "Fall",
            IncidentCause.Command => "Kill command",
            IncidentCause.OwnDamage => "Own damage",
            _ => "Other cause"
        };
    }

    public static string State(IncidentPlayerState state)
    {
        return state switch
        {
            IncidentPlayerState.Down => "Down",
            IncidentPlayerState.Hanging => "Hanging",
            IncidentPlayerState.Dead => "Dead",
            _ => "Standing"
        };
    }

    /// <summary>What the player reads on the punishment and on the ban.</summary>
    public static string Reason(IncidentKind kind)
    {
        return kind switch
        {
            IncidentKind.Death => "Died on purpose, leaving the team with one less",
            IncidentKind.Fall => "Fell on purpose, harming the team",
            _ => "Friendly fire above the limit of a round"
        };
    }

    public static string Offset(double seconds)
    {
        return seconds.ToString(AppConsts.IncidentOffsetFormat, CultureInfo.InvariantCulture);
    }

    public static string Victims(IncidentDetails details)
    {
        var victims = details.Hits
            .GroupBy(hit => hit.CommunityId)
            .Select(group => (group.Last().Name, Damage: group.Sum(hit => hit.Damage)))
            .OrderByDescending(victim => victim.Damage)
            .Select(victim => $"{victim.Name} {victim.Damage}");

        return string.Join(", ", victims);
    }

    public static IReadOnlyList<IncidentSign> Signs(IncidentDetails details, IStringLocalizer<SharedResource> localizer)
    {
        var signs = new List<IncidentSign>();
        var push = details.LastPush();
        var standing = details.TeammatesStanding();

        signs.Add(push == null
            ? new IncidentSign(true, localizer["No infected hit, grabbed or pushed the player in the {0} s before", CoreConsts.IncidentSecondsAlone].Value)
            : new IncidentSign(false, $"{Offset(push.Seconds)}: {Contact(push, localizer)}"));

        signs.Add(new IncidentSign(standing > 0, localizer["Teammates standing at the moment: {0}", standing].Value));
        signs.Add(new IncidentSign(!details.Down && details.Health > CoreConsts.IncidentLowHealth, localizer["Health before it: {0} + {1} temporary", details.Health, details.TemporaryHealth].Value));

        if (details.Cause == IncidentCause.Command)
            signs.Add(new IncidentSign(true, localizer["The player wrote the kill command in the console"].Value));

        if (details.FallHeight > 0)
        {
            signs.Add(details.Jumped
                ? new IncidentSign(true, localizer["Jumped to the fall"].Value)
                : new IncidentSign(false, localizer["Left the ground without jumping"].Value));

            signs.Add(new IncidentSign(false, localizer["Fell {0} units in {1} s", details.FallHeight, details.SecondsInTheAir.ToString("0.0", CultureInfo.CurrentCulture)].Value));
        }

        return signs;
    }

    public static IReadOnlyList<IncidentMoment> Moments(IncidentDetails details, IStringLocalizer<SharedResource> localizer)
    {
        var hits = details.Hits.Select(hit => new IncidentMoment(hit.Seconds, "screenshot", Hit(hit, localizer)));
        var contacts = details.Contacts.Select(contact => new IncidentMoment(contact.Seconds, contact.Teammate ? "user" : "flash", Contact(contact, localizer)));
        var chat = details.Chat.Select(line => new IncidentMoment(line.Seconds, "comment", $"{line.Name}{(line.TeamOnly ? $" ({localizer["team"].Value})" : null)}: {line.Text}"));

        return [.. hits.Concat(contacts).Concat(chat).OrderBy(moment => moment.Seconds)];
    }

    private static string Hit(IncidentHit hit, IStringLocalizer<SharedResource> localizer)
    {
        var text = localizer["{0} of damage on {1}, who had {2} of health, with {3}, from {4} units", hit.Damage, hit.Name ?? "?", hit.Health, hit.Weapon ?? "?", hit.Distance].Value;

        return hit.Down ? $"{text} ({localizer["already down"].Value})" : text;
    }

    private static string Contact(IncidentContact contact, IStringLocalizer<SharedResource> localizer)
    {
        var who = contact.Name == null ? contact.What : $"{contact.Name} ({contact.What})";

        return contact.Action switch
        {
            IncidentAction.Grab => localizer["Grabbed by {0}", who ?? "?"].Value,
            IncidentAction.Stagger => localizer["Pushed by {0}", who ?? "?"].Value,
            IncidentAction.Vomit => localizer["Covered in vomit by {0}", who ?? "?"].Value,
            _ => localizer["Took {0} of damage from {1}", contact.Damage, who ?? "?"].Value
        };
    }
}
