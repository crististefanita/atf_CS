using System.Text.RegularExpressions;
using System.Xml.Linq;
namespace Atf.Governance;

/// <summary>Keep authored references and physical build inputs owned by this checkout.</summary>
public static class StandaloneRules
{
    public static IReadOnlyList<Finding> Inspect(string root)
    {
        var files = EditionAudit.Files(root);
        var findings = new List<Finding>(BoundaryRules.InspectLayout(files, File.ReadAllText(Path.Combine(root, "Atf.slnx"))));
        foreach (var file in files.Where(IsMaintainedText))
        {
            var source = File.ReadAllText(Path.Combine(root, file));
            findings.AddRange(GenericNamingRules.Inspect(file, source));
            if (file is "Atf.slnx" || file.EndsWith(".csproj", StringComparison.Ordinal)
                || file.EndsWith(".props", StringComparison.Ordinal) || file.EndsWith(".targets", StringComparison.Ordinal))
                findings.AddRange(InspectDeclaration(root, file, source));
        }
        return findings;
    }

    public static IReadOnlyList<Finding> InspectDeclaration(string root, string file, string source)
    {
        var model = XDocument.Parse(source);
        var findings = new List<Finding>();
        foreach (var node in model.Descendants())
        {
            var target = node.Name.LocalName switch
            {
                "Project" when file.EndsWith(".slnx", StringComparison.Ordinal) => (string?)node.Attribute("Path"),
                "ProjectReference" or "Compile" => (string?)node.Attribute("Include"),
                "Import" => (string?)node.Attribute("Project"),
                "HintPath" => node.Value,
                _ => null
            };
            if (target == null) continue;
            var owner = Path.GetDirectoryName(Path.GetFullPath(file, Path.GetFullPath(root)))!;
            if (Resolve(root, owner, target) == null)
                findings.Add(new("STANDALONE-PATH", file, "Build input leaves its checkout or is missing: " + target,
                    "Use a reachable project-relative owner path and keep binary publications under lib"));
        }
        return findings;
    }

    internal static string? Resolve(string root, string owner, string target)
    {
        target = target.Replace('\\', Path.DirectorySeparatorChar);
        if (string.IsNullOrWhiteSpace(target) || Path.IsPathRooted(target) || Regex.IsMatch(target, @"[:;$@*?]"))
            return null;
        var basePath = Path.GetFullPath(root);
        var file = Path.GetFullPath(target, owner);
        var relative = Path.GetRelativePath(basePath, file);
        if (relative == ".." || relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal)
            || Path.IsPathRooted(relative) || !File.Exists(file))
            return null;
        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        for (FileSystemInfo entry = new FileInfo(file); !string.Equals(entry.FullName, basePath, comparison);)
        {
            if (entry.LinkTarget != null) return null;
            if (Path.GetDirectoryName(entry.FullName) is not string parent) return null;
            entry = new DirectoryInfo(parent);
        }
        return file;
    }

    private static bool IsMaintainedText(string file) =>
        Path.GetExtension(file) is ".cs" or ".java" or ".md" or ".ps1" or ".csproj" or ".props" or ".targets"
            or ".slnx" or ".xml" or ".pom" or ".json" or ".properties" or ".yaml" or ".yml";
}
