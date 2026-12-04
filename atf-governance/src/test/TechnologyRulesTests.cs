using Atf.Core;
using Atf.Governance;
namespace Atf.Governance.Checks;

public sealed class TechnologyRulesTests
{
    private static string Catalog(IReadOnlyDictionary<string, TechnologySelection> selected) => "| Technology | Selection | Purpose | Declaration |\n|---|---|---|---|\n" + string.Join("\n", selected.Select(row => "| " + row.Key + " | " + row.Value.Version + " | `" + row.Value.Scope + "` — Explicit owned responsibility | [Owner](" + row.Value.Owner + ") |"));
    [Test]
    public void SelectedTechnologiesFollowPhysicalModelsInsteadOfMemorizedValues()
    {
        var root = RunConfiguration.FindRoot(); var temporary = Directory.CreateTempSubdirectory("atf-models-").FullName;
        try
        {
            Directory.CreateDirectory(Path.Combine(temporary, "lib"));
            Directory.CreateDirectory(Path.Combine(temporary, "atf-reporting", "bridge"));
            var relativePom = TechnologyRules.ReportingPom(root);
            foreach (var file in new[] { "global.json", "Directory.Packages.props", relativePom, "lib/library-provenance.json", "lib/governance-provenance.json", "atf-reporting/bridge/pom.xml" })
                File.Copy(Path.Combine(root, file), Path.Combine(temporary, file));
            var packages = Path.Combine(temporary, "Directory.Packages.props");
            var original = TechnologyRules.Selected(root);
            File.WriteAllText(packages, File.ReadAllText(packages).Replace(original["Playwright"].Version, "2.0.0", StringComparison.Ordinal));
            var publication = Path.Combine(temporary, relativePom);
            File.WriteAllText(publication, File.ReadAllText(publication).Replace(original["ExtentReports"].Version, "6.0.0", StringComparison.Ordinal));
            var selected = TechnologyRules.Selected(temporary);
            Assert.That(selected["Playwright"].Version, Is.EqualTo("2.0.0"));
            Assert.That(selected["ExtentReports"].Version, Is.EqualTo("6.0.0"));
        }
        finally { Directory.Delete(temporary, true); }
    }
    [Test]
    public void MissingStaleDuplicatedAndWrongOwnerClaimsAreRejectedWithHints()
    {
        var selected = TechnologyRules.Selected(RunConfiguration.FindRoot()); var valid = Catalog(selected); Assert.That(TechnologyRules.Inspect(valid, selected), Is.Empty);
        var playwright = selected["Playwright"].Version;
        foreach (var invalid in new[] { valid.Replace("| Playwright |", "| Missing |", StringComparison.Ordinal), valid.Replace($"| Playwright | {playwright} |", "| Playwright | 0.0.0 |", StringComparison.Ordinal), valid + "\n| NUnit | duplicate | role | owner |", valid.Replace("(Directory.Packages.props)", "(global.json)", StringComparison.Ordinal), valid.Replace("`runtime`", "`verification`", StringComparison.Ordinal), valid + "\nAllure", valid + "\n| Invented | 1 | Unsupported selection | [Owner](global.json) |" }) { var wrong = TechnologyRules.Inspect(invalid, selected); Assert.That(wrong, Is.Not.Empty); Assert.That(wrong.All(f => f.Rule == "DOC-TECHNOLOGY" && f.Hint.Length > 0), Is.True); }
    }
}
