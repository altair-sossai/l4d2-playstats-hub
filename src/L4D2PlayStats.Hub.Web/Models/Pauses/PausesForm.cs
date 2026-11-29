namespace L4D2PlayStats.Hub.Web.Models.Pauses;

public class PausesForm
{
    public List<ActionPauseForm> Pauses { get; set; } = [];
    public string? ReturnUrl { get; set; }
}
