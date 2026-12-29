using L4D2PlayStats.Hub.Core.Modules.Recordings.Models;

namespace L4D2PlayStats.Hub.Web.Models.Recordings;

public record RecordingLinkRowModel(RecordingLink? Link, int? GameId, bool WithChannel);
