namespace L4D2PlayStats.Hub.Web.Models.Incidents;

/// <summary>A line of what happened around an incident.</summary>
public record IncidentMoment(double Seconds, string Icon, string Text);
