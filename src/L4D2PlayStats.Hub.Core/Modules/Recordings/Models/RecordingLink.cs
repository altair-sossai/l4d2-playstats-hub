using L4D2PlayStats.Hub.Core.Modules.Recordings.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Recordings.Models;

public record RecordingLink(RecordingLinkType Type, string Url, string? Channel = null);
