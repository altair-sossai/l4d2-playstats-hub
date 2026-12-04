namespace L4D2PlayStats.Hub.Web.Models.Punishments;

public class PunishmentForm
{
    public int? Id { get; set; }
    public string? CommunityId { get; set; }
    public int? Points { get; set; }
    public string? ReasonChoice { get; set; }
    public string? Reason { get; set; }
    public string? AppliesAt { get; set; }
    public int? MatchId { get; set; }
    public string? ReturnUrl { get; set; }
}
