namespace L4D2PlayStats.Hub.Core.Modules.Administrators.Models;

public record AdministratorFile(IReadOnlyList<ImportedAdministrator> Administrators, IReadOnlyList<string> Invalid);
