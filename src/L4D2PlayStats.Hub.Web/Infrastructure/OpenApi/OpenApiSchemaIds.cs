using System.Collections.Concurrent;

namespace L4D2PlayStats.Hub.Web.Infrastructure.OpenApi;

public static class OpenApiSchemaIds
{
    private const string ModulesSegment = "Modules";

    private static readonly ConcurrentDictionary<string, Type> TypesById = new();

    public static string For(Type type)
    {
        var id = SimpleName(type);
        var registered = TypesById.GetOrAdd(id, type);

        return registered == type ? id : $"{Module(type)}{id}";
    }

    private static string SimpleName(Type type)
    {
        var name = type.IsGenericType
            ? $"{type.Name[..type.Name.IndexOf('`')]}{string.Concat(type.GetGenericArguments().Select(SimpleName))}"
            : type.Name;

        return type.IsNested && type.DeclaringType != null ? $"{SimpleName(type.DeclaringType)}{name}" : name;
    }

    private static string Module(Type type)
    {
        var segments = type.Namespace?.Split('.') ?? [];
        var index = Array.IndexOf(segments, ModulesSegment);

        return index >= 0 && index + 1 < segments.Length ? segments[index + 1] : string.Concat(segments);
    }
}
