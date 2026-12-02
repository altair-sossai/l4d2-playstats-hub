namespace L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;

public static class ChampionshipTeams
{
    public static List<ChampionshipTeam> Ordered(Championship championship)
    {
        return championship.Teams.OrderBy(team => team.Seed).ThenBy(team => team.Name).ToList();
    }

    public static List<ChampionshipTeamMember> Roster(ChampionshipTeam team)
    {
        return team.Members.OrderByDescending(member => member.CommunityId == team.CaptainCommunityId).ThenByDescending(member => member.CommunityId == team.ViceCaptainCommunityId).ThenBy(member => member.JoinedAtUtc).ToList();
    }

    public static List<long> Participants(Championship championship)
    {
        return championship.Participants.OrderBy(participant => participant.AddedAtUtc).ThenBy(participant => participant.Id).Select(participant => participant.CommunityId).ToList();
    }

    public static List<ChampionshipParticipant> WithoutTeam(Championship championship)
    {
        var taken = championship.Teams.SelectMany(team => team.Members).Select(member => member.CommunityId).ToHashSet();

        return championship.Participants.Where(participant => !taken.Contains(participant.CommunityId)).OrderBy(participant => participant.AddedAtUtc).ThenBy(participant => participant.Id).ToList();
    }

    public static int? PlacesLeft(Championship championship)
    {
        return championship.MaxParticipants == null ? null : Math.Max(0, championship.MaxParticipants.Value - championship.Participants.Count);
    }
}
