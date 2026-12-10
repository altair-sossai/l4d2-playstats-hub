namespace L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;

public interface IChampionshipTagNameService
{
    Task<IReadOnlyDictionary<long, string>> ApplyAsync(IReadOnlyDictionary<long, string> forcedNames, CancellationToken cancellationToken = default);
}
