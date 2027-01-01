using L4D2PlayStats.Hub.Core.Modules.Clips.Settings;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Models;

namespace L4D2PlayStats.Hub.Web.Models.Incidents;

public class IncidentServerResult(IncidentReportResult result, ClipSettings settings)
{
    public string Outcome { get; } = result.Outcome.ToString();
    public int Id { get; } = result.Incident.Id;
    public int ClipId { get; } = result.Incident.ClipId ?? 0;
    public int CameraBefore { get; } = settings.MaximumSecondsBefore;
    public int CameraAfter { get; } = settings.MaximumSecondsAfter;
}
