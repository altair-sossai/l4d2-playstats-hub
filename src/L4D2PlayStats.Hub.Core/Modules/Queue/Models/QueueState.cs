using L4D2PlayStats.Hub.Core.Modules.Queue.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Queue.Models;

public record QueueState(IReadOnlyList<QueueStateEntry> Players, IReadOnlyList<long> TeamA, IReadOnlyList<long> TeamB, QueueTeam? WinningTeam);
