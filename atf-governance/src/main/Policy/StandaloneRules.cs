using Atf.Governance.Documentation;
using System.Text.RegularExpressions;
using System.Xml.Linq;
namespace Atf.Governance.Policy;

/// <summary>Keep authored references and physical build inputs owned by this checkout.</summary>
public static class StandaloneRules
{
    private const string BuildProperties = "config/dotnet/Build.props";
    private const string NuGetFeed = "https://api.nuget.org/v3/index.json";
    internal const string CentralPackages = "config/dotnet/Packages.props";

    public static IReadOnlyList<Finding> Inspect(string root)
    {
        var files = EditionAudit.Files(root);
        var findings = new List<Finding>(BoundaryRules.InspectLayout(files, File.ReadAllText(Path.Combine(root, "Atf.slnx"))));
        foreach (var legacy in new[] { "Directory.Build.props", "Directory.Packages.props", "NuGet.Config" })
            if (files.Contains(legacy, StringComparer.OrdinalIgnoreCase))
                findings.Add(new("BUILD-POLICY", legacy, "Redundant root-level build configuration",
                    "Keep the shared build and package declarations under config/dotnet"));
        foreach (var shared in new[] { BuildProperties, CentralPackages })
            if (Resolve(root, Path.GetFullPath(root), shared) == null)
                findings.Add(new("BUILD-POLICY", shared, "Shared build declaration is missing or leaves the checkout",
                    "Restore the versioned declaration under config/dotnet"));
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
        var owner = Path.GetDirectoryName(Path.GetFullPath(file, Path.GetFullPath(root)))!;
        var project = model.Root!;
        var isCSharpProject = file.EndsWith(".csproj", StringComparison.Ordinal);
        if (isCSharpProject && !UsesSharedBuildProperties(project, owner, root))
            findings.Add(new("BUILD-POLICY", file, "The project does not select shared build properties before SDK evaluation",
                "Set a project-relative DirectoryBuildPropsPath to config/dotnet/Build.props before Sdk.props and end with Sdk.targets"));
        if (file == BuildProperties && !UsesOwnedProperty(project, "DirectoryPackagesPropsPath", "$(MSBuildThisFileDirectory)Packages.props"))
            findings.Add(new("BUILD-POLICY", file, "Shared build properties do not select the owned package versions",
                "Set DirectoryPackagesPropsPath to $(MSBuildThisFileDirectory)Packages.props in an unconditional PropertyGroup"));
        if (file == BuildProperties && !UsesOwnedProperty(project, "RestoreSources", NuGetFeed))
            findings.Add(new("BUILD-POLICY", file, "Shared restore properties do not select the NuGet.org feed",
                "Set RestoreSources to the NuGet.org v3 service index in an unconditional PropertyGroup"));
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
            if (node.Name.LocalName == "Import" && (string?)node.Attribute("Sdk") is string sdk)
            {
                if (isCSharpProject && node.Parent == project && IsStandardSdkImport(node, target))
                    continue;
                findings.Add(new("STANDALONE-PATH", file, $"Unsupported SDK import: {sdk} / {target}",
                    "Use the standard Microsoft.NET.Sdk props and targets imports in C# projects and keep other imports project-relative"));
                continue;
            }
            if (target != null && Resolve(root, owner, target) == null)
                findings.Add(new("STANDALONE-PATH", file, "Build input leaves its checkout or is missing: " + target,
                    "Use a reachable project-relative owner path and keep binary publications under lib"));
        }
        return findings;
    }

    private static bool UsesSharedBuildProperties(XElement project, string owner, string root)
    {
        var nodes = project.Elements().ToArray();
        var relative = Path.GetRelativePath(owner, Path.GetFullPath(BuildProperties, Path.GetFullPath(root))).Replace('\\', '/');
        const string property = "DirectoryBuildPropsPath";
        return nodes.Length >= 3 && project.Attribute("Sdk") == null && !project.Descendants("Sdk").Any()
            && UsesOwnedProperty(project, property, "$(MSBuildProjectDirectory)/" + relative)
            && nodes[0].Element(property) != null
            && IsStandardSdkImport(nodes[1], "Sdk.props") && IsStandardSdkImport(nodes[^1], "Sdk.targets")
            && project.Descendants("Import").Count(node => node.Attribute("Sdk") != null) == 2;
    }

    private static bool UsesOwnedProperty(XElement project, string name, string expected)
    {
        var properties = project.Descendants(name).ToArray();
        return properties.Length == 1 && properties[0].Value == expected && !properties[0].HasAttributes
            && properties[0].Parent is { Name.LocalName: "PropertyGroup", HasAttributes: false } group && group.Parent == project;
    }

    private static bool IsStandardSdkImport(XElement node, string? target) =>
        node.Name.LocalName == "Import" && (target is "Sdk.props" or "Sdk.targets")
        && (string?)node.Attribute("Project") == target && (string?)node.Attribute("Sdk") == "Microsoft.NET.Sdk"
        && node.Attributes().Count() == 2;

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
