using Atf.Core;
using Atf.Governance;
namespace Atf.Governance.Checks;

public sealed class GovernanceRulesTests
{
    private static string Root => RunConfiguration.FindRoot();
    private static IReadOnlyList<Finding> Inspect(string text) => DocumentationRules.Inspect("Example.md", text);
    private static string Diagram => new string((char)96, 3) + "mermaid\nflowchart LR\nA[Capture] -->|compares| B[Compare] -->|publishes| C[Report]\n" + new string((char)96, 3) + "\n\n<details>\n<summary>Legend — evidence owners</summary>\n\nArrows carry owned observations.\n\n</details>\n";
    [Test]
    public void OperationalRecipesRequireAClosedDisclosureAndRepair()
    {
        var selected = new Dictionary<string, int> { ["Core"] = 9, ["Shop"] = 2, ["Application"] = 6 };
        var script = "$taskSelection = [ordered]@{Core=9;Shop=2}\n$taskUiSelection = 6\n$filter = 'TestCategory!=UI'\nif ($IncludeUi) { $filter = 'TestCategory=UI' }";
        var visible = "| Core | 9 checks | admission |\n| Shop | 2 checks | component |\n| Application | 6 methods | existing flows |";
        Assert.That(TestInventoryRules.Inspect(script, visible, selected), Is.Empty);
        foreach (var invalid in new[] { (script.Replace("Core=9", "Core=8", StringComparison.Ordinal), visible), (script, visible.Replace("9 checks", "8 checks", StringComparison.Ordinal)) })
            Assert.That(TestInventoryRules.Inspect(invalid.Item1, invalid.Item2, selected).All(f => f.Rule == "TEST-INVENTORY" && f.Hint.Length > 0) && TestInventoryRules.Inspect(invalid.Item1, invalid.Item2, selected).Count > 0, Is.True);
        var duplicated = script.Replace("Core=9", "Core=9;Core=9", StringComparison.Ordinal);
        Assert.That(TestInventoryRules.Inspect(duplicated, visible, selected).Any(f => f.Rule == "TEST-INVENTORY" && f.Hint.Length > 0), Is.True);
        Assert.That(TestInventoryRules.Inspect(script.Replace("TestCategory!=UI", "TestCategory=UI", StringComparison.Ordinal), visible, selected)
            .Any(f => f.Rule == "TEST-INVENTORY"), Is.True);
        selected["Playwright"] = 5;
        selected["Selenium"] = 3;
        var providerScript = script.Replace("Shop=2", "Shop=2;Playwright=5;Selenium=3", StringComparison.Ordinal) + """

            $taskProviderSelection = 1
            $defaultFilter = 'TestCategory!=ProviderBrowser'
            if ($ProviderBrowser) { $filter = "TestCategory=ProviderBrowser&FullyQualifiedName=Atf.$taskModule.Checks.BrowserComponentTests.VerifyLocalProviderContract" }
            """;
        var providerStrategy = visible + "\n| Playwright | 5 checks | admission |\n| Selenium | 3 checks | admission |\n| Local browser | 1 per engine | provider contract |";
        Assert.That(TestInventoryRules.Inspect(providerScript, providerStrategy, selected), Is.Empty);
        Assert.That(TestInventoryRules.Inspect(providerScript.Replace("TestCategory!=ProviderBrowser", "TestCategory=ProviderBrowser", StringComparison.Ordinal),
            providerStrategy, selected), Has.Some.Matches<Finding>(f => f.Rule == "TEST-INVENTORY" && f.Hint.Length > 0));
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
    public async Task SharedMarkdownLinksRejectEscapesAndMissingAnchorsAndAcceptTheRepair()
    {
        var directory = Directory.CreateTempSubdirectory("atf-document-links-").FullName;
        try
        {
            var project = Path.Combine(directory, "project"); Directory.CreateDirectory(project);
            File.WriteAllText(Path.Combine(directory, "outside.md"), "# External fixture");
            File.WriteAllText(Path.Combine(project, "inside.md"), "# Owned section");
            var entry = Path.Combine(project, "Example.md");
            File.WriteAllText(entry, "[Outside](../outside.md)\n[Inside][section]\n\n[section]: inside.md#missing");
            var wrong = await SharedMarkdownLinks.InspectAsync(Root, project, ["Example.md"]);
            Assert.That(wrong.Select(f => f.Rule), Is.EquivalentTo(new[] { "DOC-LINK-PORTABILITY", "DOC-README-ANCHOR" }));
            Assert.That(wrong.All(f => f.Path == "Example.md" && f.Message.Contains("Line ", StringComparison.Ordinal) && f.Hint.Length > 0), Is.True);
            File.WriteAllText(entry, "[Inside][section]\n\n[section]: inside.md#owned-section");
            Assert.That(await SharedMarkdownLinks.InspectAsync(Root, project, ["Example.md"]), Is.Empty);
        }
        finally { Directory.Delete(directory, true); }
    }

    [Test]
    public void StandaloneInputsRejectSiblingReferencesAndRestoreOwnedPaths()
    {
        const string path = "atf-ui/src/main/Atf.UI.csproj";
        const string build = "<PropertyGroup><DirectoryBuildPropsPath>$(MSBuildProjectDirectory)/../../../config/dotnet/Build.props</DirectoryBuildPropsPath></PropertyGroup>";
        const string sdkProps = "<Import Project='Sdk.props' Sdk='Microsoft.NET.Sdk' />";
        const string sdkTargets = "<Import Project='Sdk.targets' Sdk='Microsoft.NET.Sdk' />";
        IReadOnlyList<Finding> Project(string content) =>
            StandaloneRules.InspectDeclaration(Root, path, "<Project>" + content + "</Project>");
        const string ownedReference = "<ItemGroup><ProjectReference Include='../../../atf-core/src/main/Atf.Core.csproj' /></ItemGroup>";
        Assert.That(Project(build + sdkProps + ownedReference + sdkTargets), Is.Empty);

        foreach (var invalidInput in new[]
        {
            "<ItemGroup><ProjectReference Include='../../../../foreign/Atf.Core.csproj' /></ItemGroup>",
            "<Import Project='../../../../foreign/Build.props' />",
            "<Import Project='Sdk.props' Sdk='Other.Sdk' />",
            "<Import Project='../../../config/dotnet/Build.props' Sdk='Microsoft.NET.Sdk' />",
            "<Import Project='Sdk.props' Sdk='Microsoft.NET.Sdk' Version='10.0.0' />",
            "<ImportGroup>" + sdkProps + "</ImportGroup>"
        })
            Assert.That(Project(build + sdkProps + invalidInput + sdkTargets),
                Has.Some.Matches<Finding>(f => f.Rule == "STANDALONE-PATH" && f.Hint.Length > 0), invalidInput);

        foreach (var invalidBuild in new[]
        {
            sdkProps + build + sdkTargets,
            build.Replace("../../../config", "../../../../config", StringComparison.Ordinal) + sdkProps + sdkTargets,
            build + sdkProps + build + sdkTargets,
            build + sdkProps + sdkTargets + ownedReference
        })
            Assert.That(Project(invalidBuild), Has.Some.Matches<Finding>(f => f.Rule == "BUILD-POLICY" && f.Hint.Length > 0), invalidBuild);

        const string sharedBuild = "config/dotnet/Build.props";
        var shared = File.ReadAllText(Path.Combine(Root, sharedBuild));
        Assert.That(StandaloneRules.InspectDeclaration(Root, sharedBuild, shared), Is.Empty);
        var missingPackageOwner = shared.Replace("$(MSBuildThisFileDirectory)Packages.props", "../Packages.props", StringComparison.Ordinal);
        Assert.That(StandaloneRules.InspectDeclaration(Root, sharedBuild, missingPackageOwner),
            Has.Some.Matches<Finding>(f => f.Rule == "BUILD-POLICY" && f.Hint.Length > 0));
        const string officialFeed = "https://api.nuget.org/v3/index.json";
        foreach (var restoreSource in new[] { "", officialFeed + ";https://other.invalid/v3/index.json" })
            Assert.That(StandaloneRules.InspectDeclaration(Root, sharedBuild,
                shared.Replace(officialFeed, restoreSource, StringComparison.Ordinal)),
                Has.Some.Matches<Finding>(f => f.Rule == "BUILD-POLICY" && f.Hint.Contains("RestoreSources", StringComparison.Ordinal)));

        Assert.That(GenericNamingRules.Inspect("Example.md", "https://example.invalid/ATF_" + "J" + "8/tree/main"), Is.Not.Empty);
        Assert.That(GenericNamingRules.Inspect("Example.md", "The pinned producer is ATF J0"), Is.Empty);
        var leak = BoundaryRules.InspectProject("Core", "<Project><ItemGroup><ProjectReference Include='../../../atf-selenium/src/main/Atf.Selenium.csproj' /><PackageReference Include='NUnit' /></ItemGroup></Project>"); Assert.That(leak.Select(f => f.Rule), Does.Contain("PROJECT-EDGE")); Assert.That(leak.Select(f => f.Rule), Does.Contain("PACKAGE-OWNER")); Assert.That(leak.All(f => f.Hint.Length > 0), Is.True); Assert.That(BoundaryRules.InspectProject("Core", "<Project />"), Is.Empty);
        Assert.That(GenericNamingRules.Inspect("Example.cs", "namespace Atf." + "J" + "8" + "; class Example {}"), Is.Not.Empty); Assert.That(GenericNamingRules.Inspect("Example.cs", "namespace Atf.Core; // Published version 1.0.0-j26"), Is.Empty);
        Assert.That(Inspect(new string('x', 501)).Any(f => f.Rule == "DOC-PROSE"), Is.True);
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
