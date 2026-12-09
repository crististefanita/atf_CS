using System.Text.RegularExpressions;
namespace Atf.Governance.Policy;

public static class GenericNamingRules
{
    public static IReadOnlyList<Finding> Inspect(string path, string source)
    {
        return Regex.IsMatch(path + "\n" + source, @"(?i)\batf[ ._/-]?j[1-9]\d*(?!\d)")
            ? [new("GENERIC-NAME", path, "A numbered project identity escaped into reusable source", "Use Atf module namespaces and project-relative generic owner names; preserve published versions")]
            : [];
    }
}
