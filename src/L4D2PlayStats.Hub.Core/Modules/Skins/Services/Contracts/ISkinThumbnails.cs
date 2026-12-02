namespace L4D2PlayStats.Hub.Core.Modules.Skins.Services.Contracts;

public interface ISkinThumbnails
{
    string? Url(string? assetsUrl, string skinId);
}
