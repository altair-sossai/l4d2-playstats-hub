namespace L4D2PlayStats.Hub.Core.Modules.BanReports.Models;

public record BanProposedDuration(DateTime? EndsAtUtc, int? Minutes)
{
    public bool IsPermanent => EndsAtUtc == null && Minutes == null;
}
