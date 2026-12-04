using System.Text.Json;
using System.Xml.Linq;
namespace Atf.Governance;

public sealed record TechnologySelection(string Version, string Owner, string Scope);

/// <summary>Read selected facts from the declarations that own them, not from a README.</summary>
public static class TechnologyRules
{
    public static IReadOnlyDictionary<string, TechnologySelection> Selected(string root)
    {
        var versions = PackageVersions(root);
        using var global = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "global.json")));
        XNamespace ns = "http://maven.apache.org/POM/4.0.0";
        var reportingPom = ReportingPom(root);
        var publication = XDocument.Load(Path.Combine(root, reportingPom));
        var extent = publication.Descendants(ns + "dependency").Single(n => (string?)n.Element(ns + "artifactId") == "extentreports").Element(ns + "version")!.Value;
        var java = XDocument.Load(Path.Combine(root, "bridge", "pom.xml")).Descendants(ns + "maven.compiler.release").Single().Value;
        using var governance = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "lib", "governance-provenance.json")));
        var kit = governance.RootElement.GetProperty("governance").GetProperty("coordinate").GetString()!.Split(':')[^1];
        return new Dictionary<string, TechnologySelection>
        {
            [".NET SDK"] = new(global.RootElement.GetProperty("sdk").GetProperty("version").GetString()!, "global.json", "build"),
            ["NUnit"] = new(versions["NUnit"], "Directory.Packages.props", "runtime / verification"),
            ["Playwright"] = new(versions["Microsoft.Playwright"], "Directory.Packages.props", "runtime"),
            ["Selenium"] = new(versions["Selenium.WebDriver"], "Directory.Packages.props", "runtime"),
            ["Java"] = new(java, "bridge/pom.xml", "reporting / verification"),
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
        var projectName = "Atf." + module + ".csproj";
        var project = XDocument.Load(Path.Combine(root, "src", "Atf." + module, projectName));
        var checksPath = "../../tests/Atf." + module + ".Checks/Atf." + module + ".Checks.csproj";
        var checks = XDocument.Load(Path.Combine(root, "tests", "Atf." + module + ".Checks", "Atf." + module + ".Checks.csproj"));
        var result = new Dictionary<string, TechnologySelection>
        {
            [".NET SDK"] = shared[".NET SDK"] with { Owner = "../../global.json" }
        };
        foreach (var reference in project.Descendants("ProjectReference"))
        {
            var owner = ((string)reference.Attribute("Include")!).Replace('\\', '/');
            result.Add(Path.GetFileNameWithoutExtension(owner), new("source", owner, "runtime"));
        }
        foreach (var reference in checks.Descendants("ProjectReference"))
        {
            var name = Path.GetFileNameWithoutExtension(((string)reference.Attribute("Include")!).Replace('\\', '/'));
            if (name == "Atf." + module) continue;
            if (result.TryGetValue(name, out var existing)) result[name] = existing with { Scope = "runtime / verification" };
            else result.Add(name, new("source", checksPath, "verification"));
        }
        foreach (var (model, owner, scope) in new[] { (project, projectName, "runtime"), (checks, checksPath, "verification") })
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
            result.Add(name, shared[name] with { Owner = "../../" + shared[name].Owner, Scope = "reporting" });
        if (module == "Governance")
        {
            XNamespace ns = "http://maven.apache.org/POM/4.0.0";
            var bridge = XDocument.Load(Path.Combine(root, "bridge", "governance", "pom.xml"));
            var java = bridge.Descendants(ns + "maven.compiler.release").Single().Value;
            result.Add("Java", new(java, "../../bridge/governance/pom.xml", "verification"));
            result.Add("Governance Kit", shared["Governance Kit"] with { Owner = "../../lib/governance-provenance.json" });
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
        XDocument.Load(Path.Combine(root, "Directory.Packages.props")).Descendants("PackageVersion")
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
