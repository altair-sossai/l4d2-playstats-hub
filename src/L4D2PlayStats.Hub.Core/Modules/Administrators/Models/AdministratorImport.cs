namespace L4D2PlayStats.Hub.Core.Modules.Administrators.Models;

public record AdministratorImport(int Added, int Updated, int Unchanged, IReadOnlyList<string> Invalid);
