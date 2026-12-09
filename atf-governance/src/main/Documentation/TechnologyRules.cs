using Atf.Governance.Policy;
using System.Text.Json;
using System.Xml.Linq;
namespace Atf.Governance.Documentation;

public sealed record TechnologySelection(string Version, string Owner, string Scope);

/// <summary>Read selected facts from the declarations that own them, not from a README.</summary>
public static class TechnologyRules
{
    private const string ReportingBridge = "atf-reporting/bridge/pom.xml";
    private const string GovernanceBridge = "atf-governance/bridge/pom.xml";

    public static IReadOnlyDictionary<string, TechnologySelection> Selected(string root)
    {
        var versions = PackageVersions(root);
        using var global = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "global.json")));
        XNamespace ns = "http://maven.apache.org/POM/4.0.0";
        var reportingPom = ReportingPom(root);
        var publication = XDocument.Load(Path.Combine(root, reportingPom));
        var extent = publication.Descendants(ns + "dependency").Single(n => (string?)n.Element(ns + "artifactId") == "extentreports").Element(ns + "version")!.Value;
        var java = XDocument.Load(Path.Combine(root, ReportingBridge)).Descendants(ns + "maven.compiler.release").Single().Value;
        using var governance = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "lib", "governance-provenance.json")));
        var kit = governance.RootElement.GetProperty("governance").GetProperty("coordinate").GetString()!.Split(':')[^1];
        return new Dictionary<string, TechnologySelection>
        {
            [".NET SDK"] = new(global.RootElement.GetProperty("sdk").GetProperty("version").GetString()!, "global.json", "build"),
            ["NUnit"] = new(versions["NUnit"], StandaloneRules.CentralPackages, "runtime / verification"),
            ["Playwright"] = new(versions["Microsoft.Playwright"], StandaloneRules.CentralPackages, "runtime"),
            ["Selenium"] = new(versions["Selenium.WebDriver"], StandaloneRules.CentralPackages, "runtime"),
            ["Java"] = new(java, ReportingBridge, "reporting / verification"),
            ["Reporting"] = new(publication.Root!.Element(ns + "version")!.Value, reportingPom, "reporting"),
            ["ExtentReports"] = new(extent, reportingPom, "reporting"),
            ["Governance Kit"] = new(kit, "lib/governance-provenance.json", "verification"),
            ["Mermaid"] = new("Markdown", "docs/Architecture.md", "documentation")
        };
    }

    public static IReadOnlyDictionary<string, TechnologySelection> ForModule(string root, string module)
    {
        if (!BoundaryRules.Modules.Contains(module)) throw new ArgumentException("Unknown module", nameof(module));
        var versions = PackageVersions(root);
        var shared = Selected(root);
        root = Path.GetFullPath(root);
        var ownerDirectory = Path.Combine(root, BoundaryRules.ModuleDirectory(module));
        var projectPath = Path.Combine(root, BoundaryRules.ProjectPath(module));
        var projectDirectory = Path.GetDirectoryName(projectPath)!;
        var project = XDocument.Load(projectPath);
        var checksPath = Path.Combine(root, BoundaryRules.ProjectPath(module, checks: true));
        var checks = XDocument.Load(checksPath);
        string FromReadme(string file) => Path.GetRelativePath(ownerDirectory, Path.Combine(root, file)).Replace('\\', '/');

        var result = new Dictionary<string, TechnologySelection>
        {
            [".NET SDK"] = shared[".NET SDK"] with { Owner = FromReadme("global.json") }
        };
        foreach (var reference in project.Descendants("ProjectReference"))
        {
            var include = ((string)reference.Attribute("Include")!).Replace('\\', '/');
            var target = Path.GetFullPath(include, projectDirectory);
            result.Add(Path.GetFileNameWithoutExtension(target), new("source", FromReadme(target), "runtime"));
        }
        foreach (var reference in checks.Descendants("ProjectReference"))
        {
            var name = Path.GetFileNameWithoutExtension(((string)reference.Attribute("Include")!).Replace('\\', '/'));
            if (name == "Atf." + module) continue;
            if (result.TryGetValue(name, out var existing)) result[name] = existing with { Scope = "runtime / verification" };
            else result.Add(name, new("source", FromReadme(checksPath), "verification"));
        }
        foreach (var (model, owner, scope) in new[] { (project, FromReadme(projectPath), "runtime"), (checks, FromReadme(checksPath), "verification") })
        {
            foreach (var package in model.Descendants("PackageReference"))
            {
                var name = (string)package.Attribute("Include")!;
                var version = (string?)package.Attribute("VersionOverride") ?? (string?)package.Attribute("Version") ?? versions[name];
                if (result.TryGetValue(name, out var existing))
                {
                    if (existing.Version != version) throw new InvalidDataException("Conflicting runtime/check selection: " + name);
                    result[name] = existing with { Scope = "runtime / verification" };
                }
                else result.Add(name, new(version, owner, scope));
            }
        }
        if (module == "Reporting") foreach (var name in new[] { "Java", "Reporting", "ExtentReports" })
            result.Add(name, shared[name] with { Owner = FromReadme(shared[name].Owner), Scope = "reporting" });
        if (module == "Governance")
        {
            XNamespace ns = "http://maven.apache.org/POM/4.0.0";
            var bridge = XDocument.Load(Path.Combine(root, GovernanceBridge));
            var java = bridge.Descendants(ns + "maven.compiler.release").Single().Value;
            result.Add("Java", new(java, FromReadme(GovernanceBridge), "verification"));
            result.Add("Governance Kit", shared["Governance Kit"] with { Owner = FromReadme(shared["Governance Kit"].Owner) });
        }
        return result;
    }

    public static string ReportingPom(string root)
    {
        using var provenance = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "lib", "library-provenance.json")));
        var target = provenance.RootElement.GetProperty("libraries").EnumerateArray().Single().GetProperty("pom").GetString()!;
        return StandaloneRules.Resolve(root, Path.GetFullPath(root), target) == null
            ? throw new InvalidDataException("LIBRARY-ORIGIN: the reporting POM must resolve within the project")
            : target;
    }

    private static Dictionary<string, string> PackageVersions(string root) =>
        XDocument.Load(Path.Combine(root, StandaloneRules.CentralPackages)).Descendants("PackageVersion")
            .ToDictionary(n => (string)n.Attribute("Include")!, n => (string)n.Attribute("Version")!);

    public static IReadOnlyList<Finding> Inspect(string table, IReadOnlyDictionary<string, TechnologySelection> selected, string path = "README.md")
    {
        var findings = new List<Finding>();
        void Add(string message) => findings.Add(new("DOC-TECHNOLOGY", path, message,
            "Rebuild this closed inventory from global.json, the module/checks project, central NuGet versions and the original POM; retain scope, purpose and a relative declaration link"));
        var rows = table.Split('\n').Select(line => line.Trim()).Where(line => line.StartsWith('|')).Skip(2)
            .Select(line => line.Split('|').Skip(1).SkipLast(1).Select(cell => cell.Trim()).ToArray()).ToArray();
        foreach (var item in selected)
        {
            var matches = rows.Where(cells => cells.Length > 0 && cells[0] == item.Key).ToArray();
            if (matches.Length != 1) { Add("Missing or duplicate technology: " + item.Key); continue; }
            var row = matches[0];
            var prefix = "`" + item.Value.Scope + "` — ";
            if (row.Length != 4 || row[1] != item.Value.Version || !row[2].StartsWith(prefix, StringComparison.Ordinal)
                || row[2].Length < prefix.Length + 10 || !row[3].Contains("(" + item.Value.Owner + ")", StringComparison.Ordinal))
                Add("Stale selection, wrong scope, missing purpose or wrong declaration: " + item.Key);
        }
        foreach (var row in rows.Where(row => row.Length > 0 && !selected.ContainsKey(row[0]))) Add("Unselected technology in this inventory: " + row[0]);
        if (table.Contains("Allure", StringComparison.OrdinalIgnoreCase) || table.Contains("AventStack", StringComparison.OrdinalIgnoreCase)) Add("Unselected reporting implementation");
        return findings;
    }
}
