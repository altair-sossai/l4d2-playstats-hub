using L4D2PlayStats.Hub.Core.Modules.Skins.Services.Contracts;

namespace L4D2PlayStats.Hub.Tests.Support.PublicApi;

public class FakeSkinThumbnails : ISkinThumbnails
{
    public const string WithoutPicture = "dragon-katana";

    public string? Url(string? assetsUrl, string skinId)
    {
        return skinId == WithoutPicture ? null : $"/thumbnails/{skinId}.jpg";
    }
}
