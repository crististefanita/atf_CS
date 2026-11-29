using Atf.Core;
using Atf.Governance;
namespace Atf.Governance.Checks;

public sealed class GovernanceRulesTests
{
    private static string Root => RunConfiguration.FindRoot();
    private static IReadOnlyList<Finding> Inspect(string text) => DocumentationRules.Inspect(Root, "Example.md", text);
    private static string Diagram => new string((char)96, 3) + "mermaid\nflowchart LR\nA[Capture] -->|compares| B[Compare] -->|publishes| C[Report]\n" + new string((char)96, 3) + "\n\n<details>\n<summary>Legend — evidence owners</summary>\n\nArrows carry owned observations.\n\n</details>\n";
    [Test]
    public void OperationalRecipesRequireAClosedDisclosureAndRepair()
    {
        var selected = new Dictionary<string, int> { ["Core"] = 9, ["Tests"] = 1 };
        var script = "$taskSelection = [ordered]@{Core=9}\nif ($IncludeUi) { $taskSelection['Tests'] = 1 }";
        var visible = "| Core | 9 checks | admission |\n| Application | 1 method | existing flow |";
        Assert.That(TestInventoryRules.Inspect(script, visible, selected), Is.Empty);
        foreach (var invalid in new[] { (script.Replace("Core=9", "Core=8", StringComparison.Ordinal), visible), (script, visible.Replace("9 checks", "8 checks", StringComparison.Ordinal)) })
            Assert.That(TestInventoryRules.Inspect(invalid.Item1, invalid.Item2, selected).All(f => f.Rule == "TEST-INVENTORY" && f.Hint.Length > 0) && TestInventoryRules.Inspect(invalid.Item1, invalid.Item2, selected).Count > 0, Is.True);
        var duplicated = script.Replace("Core=9", "Core=9;Core=9", StringComparison.Ordinal);
        Assert.That(TestInventoryRules.Inspect(duplicated, visible, selected).Any(f => f.Rule == "TEST-INVENTORY" && f.Hint.Length > 0), Is.True);
        var wrong = Inspect("dotnet test Atf.slnx"); Assert.That(wrong.Any(f => f.Rule == "DOC-COMMAND"), Is.True); Assert.That(wrong.All(f => f.Hint.Length > 0), Is.True); Assert.That(Inspect("<details>\n<summary>Commands</summary>\n\ndotnet test Atf.slnx\n</details>"), Is.Empty); Assert.That(Inspect("<details open>\ntext\n</details>").Any(f => f.Rule == "DOC-DISCLOSURE"), Is.True);
    }
    [Test]
    public void FlowchartsRequireHorizontalDirectionAndTheirOwnLegends()
    {
        Assert.That(Inspect(Diagram), Is.Empty); Assert.That(Inspect(Diagram.Replace("flowchart LR", "flowchart TD", StringComparison.Ordinal)).Any(f => f.Rule == "DOC-DIRECTION"), Is.True); var unlegended = Diagram[..Diagram.IndexOf("<details>", StringComparison.Ordinal)]; Assert.That(Inspect(Diagram + "\n## Another flow\n" + unlegended).Any(f => f.Rule == "DOC-LEGEND"), Is.True);
    }
    [Test]
    public void OneAndTwoNodeDiagramsCannotPretendToExplainAProject()
    {
        foreach (var nodes in new[] { "A[Only]", "A[First] --> B[Second]" }) Assert.That(Inspect(new string((char)96, 3) + "mermaid\nflowchart LR\n" + nodes + "\n" + new string((char)96, 3) + "\nLegend: flow\n").Any(f => f.Rule == "DOC-DIAGRAM-SIZE"), Is.True); Assert.That(Inspect(Diagram), Is.Empty);
    }
    [Test]
    public void LiteralMarkupCannotSpoofDisclosureOrHideUnclosedFences()
    {
        var fence = new string((char)96, 3); Assert.That(Inspect(fence + "html\n<details open>\n</details>\n" + fence), Is.Empty); Assert.That(Inspect(fence + "html\n<details>\n" + fence + "\ndotnet test Atf.slnx").Any(f => f.Rule == "DOC-COMMAND"), Is.True); Assert.That(Inspect("~~~shell\nexample").Any(f => f.Rule == "DOC-FENCE"), Is.True);
    }
    [Test]
    public void DenseProseAndMachineSpecificOrMissingLinksHaveRepairHints()
    {
        var directory = Directory.CreateTempSubdirectory("atf-document-links-").FullName;
        try
        {
            var project = Path.Combine(directory, "project"); Directory.CreateDirectory(project);
            File.WriteAllText(Path.Combine(directory, "outside.md"), "Owned external fixture");
            Assert.That(DocumentationRules.Inspect(project, "Example.md", "[Outside](../outside.md)").Any(f => f.Rule == "DOC-LINK"), Is.True);
            File.WriteAllText(Path.Combine(project, "inside.md"), "Owned internal fixture");
            Assert.That(DocumentationRules.Inspect(project, "Example.md", "[Inside](inside.md)"), Is.Empty);
        }
        finally { Directory.Delete(directory, true); }
        var leak = BoundaryRules.InspectProject("Core", "<Project><ItemGroup><ProjectReference Include='../Atf.Selenium/Atf.Selenium.csproj' /><PackageReference Include='NUnit' /></ItemGroup></Project>"); Assert.That(leak.Select(f => f.Rule), Does.Contain("PROJECT-EDGE")); Assert.That(leak.Select(f => f.Rule), Does.Contain("PACKAGE-OWNER")); Assert.That(leak.All(f => f.Hint.Length > 0), Is.True); Assert.That(BoundaryRules.InspectProject("Core", "<Project />"), Is.Empty);
        Assert.That(GenericNamingRules.Inspect("Example.cs", "namespace Atf." + "J" + "8" + "; class Example {}"), Is.Not.Empty); Assert.That(GenericNamingRules.Inspect("Example.cs", "namespace Atf.Core; // Published version 1.0.0-j26"), Is.Empty);
        Assert.That(Inspect(new string('x', 501)).Any(f => f.Rule == "DOC-PROSE"), Is.True); Assert.That(Inspect("[Owner](C:/machine/README.md)").Any(f => f.Rule == "DOC-LINK"), Is.True); Assert.That(Inspect("[Owner](missing.md)").Any(f => f.Rule == "DOC-LINK"), Is.True); Assert.That(Inspect("[Owner](docs/Testing.md)"), Is.Empty);
    }
    [Test]
    public void TranslationRejectsUntranslatedNarrativeAndChangedRecipes()
    {
        var english = "# Test strategy\n\nThe native test result and its observed comparisons retain separate owners and independently audited evidence.\n"; var ro = "# Strategia de testare\n\nRezultatul nativ și comparațiile observate au responsabilități distincte și dovezi auditate independent.\n";
        Assert.That(EditionAudit.InspectTranslation("Testing.md", english, english).Any(f => f.Rule == "EDITION-LANGUAGE"), Is.True); Assert.That(EditionAudit.InspectTranslation("Testing.md", english, ro), Is.Empty); Assert.That(EditionAudit.InspectTranslation("Testing.md", english, ro + english.Split('\n')[2]).Any(f => f.Rule == "EDITION-LANGUAGE"), Is.True);
        var fence = new string((char)96, 3); Assert.That(EditionAudit.InspectTranslation("Testing.md", english + fence + "shell\ndotnet test\n" + fence, ro + fence + "shell\ndotnet build\n" + fence).Any(f => f.Rule == "EDITION-STRUCTURE"), Is.True);
        Assert.That(EditionAudit.InspectTranslation("Testing.md", english + "~~~shell\ndotnet test\n~~~", ro + "~~~shell\ndotnet build\n~~~").Any(f => f.Rule == "EDITION-STRUCTURE"), Is.True);
        Assert.That(EditionAudit.InspectTranslation("Testing.md", english + "\n## Acceptance\n", ro).Any(f => f.Rule == "EDITION-STRUCTURE"), Is.True);
    }
}
