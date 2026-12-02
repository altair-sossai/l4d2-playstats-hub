using System.Xml.Linq;

namespace L4D2PlayStats.Hub.Web.Infrastructure.OpenApi;

public static class OpenApiXmlDocumentation
{
    private static readonly Lazy<Dictionary<string, string>> Summaries = new(Load);

    public static IEnumerable<string> Files => AppConsts.PublicApiDocumentationFiles
        .Select(file => Path.Combine(AppContext.BaseDirectory, file))
        .Where(File.Exists);

    public static string? TypeSummary(Type type)
    {
        return Summaries.Value.GetValueOrDefault($"T:{Name(type)}");
    }

    public static string? FieldSummary(Type type, string field)
    {
        return Summaries.Value.GetValueOrDefault($"F:{Name(type)}.{field}");
    }

    private static string Name(Type type)
    {
        return (type.FullName ?? type.Name).Replace('+', '.');
    }

    private static Dictionary<string, string> Load()
    {
        var summaries = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var member in Files.SelectMany(file => XDocument.Load(file).Descendants("member")))
        {
            var name = (string?)member.Attribute("name");
            var summary = member.Element("summary");

            if (name == null || summary == null)
                continue;

            summaries[name] = Text(summary);
        }

        return summaries;
    }

    private static string Text(XElement summary)
    {
        var copy = new XElement(summary);

        foreach (var code in copy.Descendants("c").ToList())
            code.ReplaceWith($"`{code.Value}`");

        return string.Join(' ', copy.Value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }
}
