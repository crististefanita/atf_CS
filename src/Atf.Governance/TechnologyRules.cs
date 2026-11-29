using System.Text.Json;
using System.Xml.Linq;
namespace Atf.Governance;

public static class TechnologyRules
{
    public static IReadOnlyDictionary<string, (string Version, string Owner)> Selected(string root)
    {
        var versions = XDocument.Load(Path.Combine(root, "Directory.Packages.props")).Descendants("PackageVersion").ToDictionary(n => (string)n.Attribute("Include")!, n => (string)n.Attribute("Version")!);
        using var global = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "global.json")));
        XNamespace ns = "http://maven.apache.org/POM/4.0.0"; var publication = XDocument.Load(Path.Combine(root, "lib", "atf-reporting-1.0.0-j26.pom"));
        var extent = publication.Descendants(ns + "dependency").Single(n => (string?)n.Element(ns + "artifactId") == "extentreports").Element(ns + "version")!.Value;
        var java = XDocument.Load(Path.Combine(root, "bridge", "pom.xml")).Descendants(ns + "maven.compiler.release").Single().Value;
        return new Dictionary<string, (string, string)>
        {
            [".NET SDK"] = (global.RootElement.GetProperty("sdk").GetProperty("version").GetString()!, "global.json"),
            ["NUnit"] = (versions["NUnit"], "src/Atf.NUnit/README.md"),
            ["Playwright"] = (versions["Microsoft.Playwright"], "src/Atf.Playwright/README.md"),
            ["Selenium"] = (versions["Selenium.WebDriver"], "src/Atf.Selenium/README.md"),
            ["Java"] = (java, "bridge/README.md"),
            ["Reporting"] = (publication.Root!.Element(ns + "version")!.Value, "src/Atf.Reporting/README.md"),
            ["ExtentReports"] = (extent, "lib/atf-reporting-1.0.0-j26.pom"),
            ["Mermaid"] = ("Markdown", "docs/Architecture.md")
        };
    }
    public static IReadOnlyList<Finding> Inspect(string text, IReadOnlyDictionary<string, (string Version, string Owner)> selected)
    {
        var findings = new List<Finding>();
        void Add(string message) => findings.Add(new("DOC-TECHNOLOGY", "README.md", message, "Align each version and owner link with global.json, Directory.Packages.props and the original publication POM"));
        if (!text.Contains("id=\"technology-stack\"", StringComparison.Ordinal)) Add("Missing stable technology section");
        foreach (var item in selected)
        {
            var rows = text.Split('\n').Where(l => l.TrimStart().StartsWith("| " + item.Key + " |", StringComparison.Ordinal)).ToArray();
            if (rows.Length != 1) { Add("Missing or duplicate technology: " + item.Key); continue; }
            var cells = rows[0].Split('|');
            if (cells.Length != 6 || cells[2].Trim() != item.Value.Version || string.IsNullOrWhiteSpace(cells[3]) || !cells[4].Contains("(" + item.Value.Owner + ")", StringComparison.Ordinal)) Add("Stale selection, empty role or wrong owner: " + item.Key);
        }
        if (text.Contains("Allure", StringComparison.OrdinalIgnoreCase) || text.Contains("AventStack", StringComparison.OrdinalIgnoreCase)) Add("Unselected reporting implementation");
        return findings;
    }
}
