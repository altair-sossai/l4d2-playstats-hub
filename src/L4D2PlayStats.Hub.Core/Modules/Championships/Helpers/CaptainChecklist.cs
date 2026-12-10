using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;

/// <summary>
/// Everything the captain and the vice-captain of a team go through in a championship, step by step: what is done, what waits for the team, for the other team or for the administration.
/// </summary>
public static class CaptainChecklist
{
    public static List<ChampionshipChecklistGroup> Of(Championship championship, ChampionshipTeam team, DateTime now)
    {
        var groups = new List<ChampionshipChecklistGroup>();

        if (!championship.IsPublic || championship.IsOver)
            return groups;

        groups.Add(new ChampionshipChecklistGroup(null, TeamItems(championship, team)));

        if (championship.Status != ChampionshipStatus.Running)
            return groups;

        foreach (var stage in championship.Stages.OrderBy(stage => stage.Order))
        foreach (var series in stage.Series.Where(series => series is { Finished: false, Bye: false } && series.HasTeams && series.Has(team.Id)).OrderBy(series => series.Round).ThenBy(series => series.Position))
            groups.Add(new ChampionshipChecklistGroup(series, SeriesItems(stage, series, team, now)));

        return groups;
    }

    private static List<ChampionshipChecklistItem> TeamItems(Championship championship, ChampionshipTeam team)
    {
        var items = new List<ChampionshipChecklistItem>();

        if (ChampionshipDraftService.IsOrdered(championship) && (championship.DraftPicks.Count > 0 || championship.Teams.Any(item => item.DraftPosition != null)))
        {
            var onTheClock = ChampionshipDraftService.OnTheClock(championship);

            if (onTheClock?.Id == team.Id)
                items.Add(new ChampionshipChecklistItem(ChampionshipChecklistStep.Draft, ChampionshipChecklistState.Ours, new ChampionshipCaptainTask(ChampionshipCaptainTaskKind.DraftTurn), team.Id));
            else if (onTheClock != null)
                items.Add(new ChampionshipChecklistItem(ChampionshipChecklistStep.Draft, ChampionshipChecklistState.Theirs, TeamId: onTheClock.Id));
            else if (championship.Teams.Any(item => item.DraftPosition == null))
                items.Add(new ChampionshipChecklistItem(ChampionshipChecklistStep.Draft, ChampionshipChecklistState.Administration));
            else
                items.Add(new ChampionshipChecklistItem(ChampionshipChecklistStep.Draft, ChampionshipChecklistState.Done));
        }

        if (team.HasPendingIdentity)
            items.Add(new ChampionshipChecklistItem(ChampionshipChecklistStep.Identity, ChampionshipChecklistState.Administration));
        else if (team.RejectionReason != null)
            items.Add(new ChampionshipChecklistItem(ChampionshipChecklistStep.Identity, ChampionshipChecklistState.Ours, new ChampionshipCaptainTask(ChampionshipCaptainTaskKind.IdentityRejected), team.Id));
        else
            items.Add(new ChampionshipChecklistItem(ChampionshipChecklistStep.Identity, team.Flag != null ? ChampionshipChecklistState.Done : ChampionshipChecklistState.Optional, TeamId: team.Id));

        items.Add(new ChampionshipChecklistItem(ChampionshipChecklistStep.ViceCaptain, team.ViceCaptainCommunityId != null ? ChampionshipChecklistState.Done : ChampionshipChecklistState.Optional, TeamId: team.Id));

        return items;
    }

    private static List<ChampionshipChecklistItem> SeriesItems(ChampionshipStage stage, ChampionshipSeries series, ChampionshipTeam team, DateTime now)
    {
        var items = new List<ChampionshipChecklistItem>();
        var teamA = series.TeamAId == team.Id;
        var opponent = teamA ? series.TeamBId : series.TeamAId;
        var started = series.Games.Any(game => game.IsPlayed || game.IsInProgress);
        var ourVeto = teamA ? series.TeamAVetoCampaignId : series.TeamBVetoCampaignId;
        var theirVeto = teamA ? series.TeamBVetoCampaignId : series.TeamAVetoCampaignId;
        var vetoesDone = !stage.Veto || ourVeto != null && theirVeto != null;

        items.Add(DateItem(series, team, opponent, teamA, started, now));

        if (stage.Veto)
        {
            items.Add(ourVeto != null || started
                ? new ChampionshipChecklistItem(ChampionshipChecklistStep.Veto, ChampionshipChecklistState.Done, TeamId: team.Id, CampaignId: ourVeto)
                : new ChampionshipChecklistItem(ChampionshipChecklistStep.Veto, ChampionshipChecklistState.Ours, new ChampionshipCaptainTask(ChampionshipCaptainTaskKind.Veto, series.Id), team.Id));

            items.Add(new ChampionshipChecklistItem(ChampionshipChecklistStep.OpponentVeto, theirVeto != null || started ? ChampionshipChecklistState.Done : ChampionshipChecklistState.Theirs, TeamId: opponent, CampaignId: theirVeto));
        }

        if (stage.CampaignRule == ChampionshipCampaignRule.Picks)
        {
            foreach (var game in series.Games.OrderBy(game => game.Number))
            {
                var pickedByTeamA = GamePlan.PickedByTeamA(game, series.BestOf);

                if (pickedByTeamA == null)
                {
                    items.Add(new ChampionshipChecklistItem(ChampionshipChecklistStep.Decider, game.CampaignId != null ? ChampionshipChecklistState.Done : ChampionshipChecklistState.Upcoming, GameNumber: game.Number, CampaignId: game.CampaignId));
                    continue;
                }

                var ours = pickedByTeamA == teamA;
                var picker = ours ? team.Id : opponent;

                if (game.CampaignId != null || game.Status != ChampionshipGameStatus.Pending)
                    items.Add(new ChampionshipChecklistItem(ChampionshipChecklistStep.Pick, ChampionshipChecklistState.Done, TeamId: picker, GameNumber: game.Number, CampaignId: game.CampaignId));
                else if (!vetoesDone)
                    items.Add(new ChampionshipChecklistItem(ChampionshipChecklistStep.Pick, ChampionshipChecklistState.Locked, TeamId: picker, GameNumber: game.Number));
                else if (ours)
                    items.Add(new ChampionshipChecklistItem(ChampionshipChecklistStep.Pick, ChampionshipChecklistState.Ours, new ChampionshipCaptainTask(ChampionshipCaptainTaskKind.Pick, series.Id, game.Number), picker, game.Number));
                else
                    items.Add(new ChampionshipChecklistItem(ChampionshipChecklistStep.Pick, ChampionshipChecklistState.Theirs, TeamId: picker, GameNumber: game.Number));
            }
        }
        else
        {
            var chosen = series.Games.Where(game => !game.Replay).All(game => game.CampaignId != null);

            items.Add(new ChampionshipChecklistItem(ChampionshipChecklistStep.Campaigns, chosen ? ChampionshipChecklistState.Done : ChampionshipChecklistState.Administration));
        }

        items.Add(new ChampionshipChecklistItem(ChampionshipChecklistStep.Play, ChampionshipChecklistState.Upcoming, DateUtc: series.ScheduledAtUtc));

        return items;
    }

    private static ChampionshipChecklistItem DateItem(ChampionshipSeries series, ChampionshipTeam team, int? opponent, bool teamA, bool started, DateTime now)
    {
        var open = series.Proposals.Where(proposal => !proposal.Confirmed && !proposal.Refused && proposal.DateUtc > now).OrderBy(proposal => proposal.DateUtc).ToList();
        var toAnswer = open.FirstOrDefault(proposal => proposal.TeamId != team.Id && (teamA ? proposal.TeamAAnswer : proposal.TeamBAnswer) == ChampionshipAnswer.None);

        if (toAnswer != null)
            return new ChampionshipChecklistItem(ChampionshipChecklistStep.Date, ChampionshipChecklistState.Ours, new ChampionshipCaptainTask(ChampionshipCaptainTaskKind.AnswerDate, series.Id), team.Id, DateUtc: toAnswer.DateUtc);

        if (series.ScheduledAtUtc != null || started)
            return new ChampionshipChecklistItem(ChampionshipChecklistStep.Date, ChampionshipChecklistState.Done, DateUtc: series.ScheduledAtUtc);

        if (open.Count == 0)
            return new ChampionshipChecklistItem(ChampionshipChecklistStep.Date, ChampionshipChecklistState.Ours, new ChampionshipCaptainTask(ChampionshipCaptainTaskKind.ProposeDate, series.Id), team.Id);

        return new ChampionshipChecklistItem(ChampionshipChecklistStep.Date, ChampionshipChecklistState.Theirs, TeamId: opponent, DateUtc: open[0].DateUtc);
    }
}
