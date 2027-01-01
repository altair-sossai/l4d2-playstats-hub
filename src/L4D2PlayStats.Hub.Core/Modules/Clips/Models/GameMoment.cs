namespace L4D2PlayStats.Hub.Core.Modules.Clips.Models;

/// <summary>A moment of a match, in one game server.</summary>
public record GameMoment(int GameServerId, DateTime HappenedAtUtc);
