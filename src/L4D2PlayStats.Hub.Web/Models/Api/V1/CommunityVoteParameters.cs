using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Models.Api.V1;

/// <summary>
/// Filters of the list of votes of the community ranking. Both can be given together.
/// </summary>
public class CommunityVoteParameters
{
    /// <summary>SteamID64 of a voter: only the votes made by this player. Ignored when the site keeps the voters anonymous.</summary>
    /// <example>76561198000000001</example>
    [FromQuery(Name = AppConsts.PublicApiVoterParameter)]
    public string? Voter { get; init; }

    /// <summary>SteamID64 of a player: only the votes in which this player was one of the two players compared.</summary>
    /// <example>76561198000000002</example>
    [FromQuery(Name = AppConsts.PublicApiPlayerParameter)]
    public string? Player { get; init; }
}
