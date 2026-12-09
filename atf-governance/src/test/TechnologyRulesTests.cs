using Atf.Core;
using Atf.Governance;
using Atf.Governance.Documentation;
namespace Atf.Governance.Checks;

public sealed class TechnologyRulesTests
{
    private const string CentralPackages = "config/dotnet/Packages.props";

    private static string Catalog(IReadOnlyDictionary<string, TechnologySelection> selected) => "| Technology | Selection | Purpose | Declaration |\n|---|---|---|---|\n" + string.Join("\n", selected.Select(row => "| " + row.Key + " | " + row.Value.Version + " | `" + row.Value.Scope + "` — Explicit owned responsibility | [Owner](" + row.Value.Owner + ") |"));
    [Test]
    public void SelectedTechnologiesFollowPhysicalModelsInsteadOfMemorizedValues()
    {
        var root = RunConfiguration.FindRoot(); var temporary = Directory.CreateTempSubdirectory("atf-models-").FullName;
        try
        {
            Directory.CreateDirectory(Path.Combine(temporary, "lib"));
            Directory.CreateDirectory(Path.Combine(temporary, "atf-reporting", "bridge"));
            Directory.CreateDirectory(Path.Combine(temporary, "config", "dotnet"));
            var relativePom = TechnologyRules.ReportingPom(root);
            foreach (var file in new[] { "global.json", CentralPackages, relativePom, "lib/library-provenance.json", "lib/governance-provenance.json", "atf-reporting/bridge/pom.xml" })
                File.Copy(Path.Combine(root, file), Path.Combine(temporary, file));
            var packages = Path.Combine(temporary, CentralPackages);
            var original = TechnologyRules.Selected(root);
            File.WriteAllText(packages, File.ReadAllText(packages).Replace(original["Playwright"].Version, "2.0.0", StringComparison.Ordinal));
            var publication = Path.Combine(temporary, relativePom);
            File.WriteAllText(publication, File.ReadAllText(publication).Replace(original["ExtentReports"].Version, "6.0.0", StringComparison.Ordinal));
            var selected = TechnologyRules.Selected(temporary);
            Assert.That(selected["Playwright"], Is.EqualTo(new TechnologySelection("2.0.0", CentralPackages, "runtime")));
            Assert.That(selected["ExtentReports"].Version, Is.EqualTo("6.0.0"));
        }
        finally { Directory.Delete(temporary, true); }
    }
    [Test]
    public void MissingStaleDuplicatedAndWrongOwnerClaimsAreRejectedWithHints()
    {
        var selected = TechnologyRules.Selected(RunConfiguration.FindRoot()); var valid = Catalog(selected); Assert.That(TechnologyRules.Inspect(valid, selected), Is.Empty);
        var playwright = selected["Playwright"].Version;
        foreach (var invalid in new[] { valid.Replace("| Playwright |", "| Missing |", StringComparison.Ordinal), valid.Replace($"| Playwright | {playwright} |", "| Playwright | 0.0.0 |", StringComparison.Ordinal), valid + "\n| NUnit | duplicate | role | owner |", valid.Replace("(" + CentralPackages + ")", "(global.json)", StringComparison.Ordinal), valid.Replace("`runtime`", "`verification`", StringComparison.Ordinal), valid + "\nAllure", valid + "\n| Invented | 1 | Unsupported selection | [Owner](global.json) |" }) { var wrong = TechnologyRules.Inspect(invalid, selected); Assert.That(wrong, Is.Not.Empty); Assert.That(wrong.All(f => f.Rule == "DOC-TECHNOLOGY" && f.Hint.Length > 0), Is.True); }
    }
}
