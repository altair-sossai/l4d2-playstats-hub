using L4D2PlayStats.Hub.Core.Modules.Recordings.Models;

namespace L4D2PlayStats.Hub.Web.Models.Recordings;

// The rows a form edits: the links of one game of a series, which carry the game, or of a match, which carry the channel.
public record RecordingLinkListModel(IReadOnlyList<RecordingLink> Links, int? GameId, bool WithChannel);
