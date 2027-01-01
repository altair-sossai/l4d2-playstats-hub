namespace L4D2PlayStats.Hub.Web.Models.Incidents;

/// <summary>Something that helps to tell an accident from what was done on purpose.</summary>
public record IncidentSign(bool Suspicious, string Text);
