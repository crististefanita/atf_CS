using Atf.Core;
using Atf.Governance;
using Atf.Governance.Documentation;
using Atf.Governance.Policy;
namespace Atf.Governance.Checks;

public sealed class GovernanceRulesTests
{
    private static string Root => RunConfiguration.FindRoot();
    [Test]
    public void NativeSelectionsMatchTheRunnerAndStrategy()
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
    }
    [Test]
    public async Task SharedDocumentationAppliesTheCsProfileAndReportsOwnedRepairs()
    {
        var directory = Directory.CreateTempSubdirectory("atf-document-links-").FullName;
        try
        {
            var project = Path.Combine(directory, "project"); Directory.CreateDirectory(project);
            File.WriteAllText(Path.Combine(directory, "outside.md"), "# External fixture");
            File.WriteAllText(Path.Combine(project, "inside.md"), "# Owned section");
            var entry = Path.Combine(project, "Example.md");
            const string wide = "| A | B | C | D | E |\n|---|---|---|---|---|\n| 1 | 2 | 3 | 4 | 5 |";
            File.WriteAllText(entry, "[Outside](../outside.md)\n[Inside][section]\n\n[section]: inside.md#missing\n\n" + wide);
            var wrong = await SharedMarkdownLinks.InspectAsync(Root, project, ["Example.md"]);
            Assert.That(wrong.Select(f => f.Rule), Is.EquivalentTo(new[] { "DOC-TABLE", "DOC-LINK-PORTABILITY", "DOC-README-ANCHOR" }));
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
    }
    [Test]
    public async Task TranslationRejectsUntranslatedNarrativeAndChangedRecipes()
    {
        var directory = Directory.CreateTempSubdirectory("atf-edition-bridge-").FullName;
        try
        {
            var english = Directory.CreateDirectory(Path.Combine(directory, "en")).FullName;
            var romanian = Directory.CreateDirectory(Path.Combine(directory, "ro")).FullName;
            const string guide = "Guide.md";
            const string en = "# Test strategy\n\nKeep native evidence with its producing run.\n";
            const string translated = "# Strategia de testare\n\nPăstrează dovada nativă lângă rularea care a produs-o.\n";
            const string recipe = "\n<details>\n<summary>Run the selected native tests</summary>\n\n~~~shell\ndotnet test\n~~~\n\n</details>\n";
            File.WriteAllText(Path.Combine(english, guide), en + recipe);
            var owned = Path.Combine(romanian, guide);
            File.WriteAllText(owned, en + recipe.Replace("dotnet test", "dotnet build", StringComparison.Ordinal));
            var findings = await SharedMarkdownLinks.InspectAsync(Root, romanian, [guide], english);
            Assert.That(findings.Select(finding => finding.Rule), Does.Contain("EDITION-LANGUAGE").And.Contain("EDITION-STRUCTURE"));
            Assert.That(findings.All(finding => finding.Path == guide && finding.Hint.Length > 0), Is.True);
            File.WriteAllText(owned, translated + recipe.Replace("Run the selected native tests", "Rulează testele native selectate", StringComparison.Ordinal));
            Assert.That(await SharedMarkdownLinks.InspectAsync(Root, romanian, [guide], english), Is.Empty);
        }
        finally { Directory.Delete(directory, true); }
    }
}
