using Atf.Core;
using Atf.Governance;
using Atf.Governance.Documentation;
using Atf.Governance.Evidence;
using Atf.Governance.Policy;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
namespace Atf.Governance.Checks;

public sealed class ProjectGovernanceTests
{
    private static string Root => RunConfiguration.FindRoot();
    private const string StrategyPath = "docs/testing/ATF_TestingStrategy.md";

    [Test]
    public void SourceQualifiedShopCohortOwnsTheOriginalNativeRuns()
    {
        var directory = Path.Combine(Root, QualifiedShopCohort.CatalogPath);
        Assert.That(QualifiedShopCohort.Inspect(directory), Is.Empty);
        var manifest = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(Path.Combine(directory, "manifest.json")))!;
        manifest["sourceRevision"] = new string('0', 40);
        Assert.That(QualifiedShopCohort.Inspect(directory, manifest.ToJsonString()), Is.Not.Empty);
    }

    [Test]
    public async Task ExplicitTestChangeScopeUsesSharedGate()
    {
        Assert.That(Directory.Exists(Path.Combine(Root, TestChangeReview.Feedback)), Is.True,
            "TEST-CHANGE-OWNER: Restore the active feedback directory");
        foreach (var path in new[] { TestChangeReview.Baseline, TestChangeReview.ProtectedPaths })
            Assert.That(File.Exists(Path.Combine(Root, path)), Is.True,
                $"TEST-CHANGE-OWNER: Restore the declared local input {path}");

        var baseRef = Environment.GetEnvironmentVariable(TestChangeReview.BaseVariable);
        var stamp = Environment.GetEnvironmentVariable(TestChangeReview.StampVariable);
        var archive = Environment.GetEnvironmentVariable(TestChangeReview.ArchiveVariable);
        if (baseRef == null && stamp == null && archive == null)
            return;

        Assert.That(baseRef, Is.Not.Null.And.Not.Empty, $"TEST-CHANGE-BASE: Select an exact Git base with {TestChangeReview.BaseVariable}");
        if (stamp != null)
            TestContext.Out.WriteLine("ATF_CHANGE_PROOF " + stamp);
        var result = await TestChangeReview.RunAsync(Root, ["check", baseRef!, archive ?? "-"]);
        Assert.That(result.ExitCode, Is.Zero, result.Error);
        Assert.That(result.Output.Trim(), Is.EqualTo("TEST-CHANGE-ACCEPTED"), "The published kit must explicitly accept the selected Git scope");
    }
    [Test]
    public void RenderingReceiptsRejectSemanticContradictionsWithRepairHints()
    {
        var receipt = File.ReadAllText(Path.Combine(Root, "artifacts/reports/accepted/playwright/render-acceptance.json"));
        Assert.That(ArtifactRules.InspectRendering(receipt), Is.Empty);
        foreach (var defect in new[] { "expected", "route", "identity", "action-result", "action-observed", "sequence", "target", "duration" })
        {
            var broken = System.Text.Json.Nodes.JsonNode.Parse(receipt)!;
            if (defect == "expected") broken["comparisons"]![3]![1] = "invented expectation";
            else if (defect == "route") broken["comparisons"]![1]![2] = "/incorrect/";
            else if (defect == "identity") broken["comparisons"]![2]![2] = "a different product";
            else if (defect == "action-result") broken["actions"]![0]![0]![5] = "FAIL";
            else if (defect == "action-observed") broken["actions"]![0]![0]![3] = "not completed";
            else if (defect == "sequence") broken["actions"]![0]![1]![0] = "Observe first catalog product\n#1";
            else if (defect == "target") broken["actions"]![1]![0]![1] = "#unrelated";
            else broken["actions"]![0]![0]![4] = "-1 ms";
            var findings = ArtifactRules.InspectRendering(broken.ToJsonString());
            Assert.That(findings, Is.Not.Empty, "REPORT-EVIDENCE: Repair hint: compare values and ordered mechanic fields against the retained source contract");
            Assert.That(findings.All(finding => finding.Hint.Length > 0), Is.True);
        }
    }
    [Test]
    public void CommittedExtentSnapshotsKeepTheirRecordedNativeAndRenderingEvidence()
    {
        Assert.That(ArtifactRules.Inspect(Root), Is.Empty, "ARTIFACT-SNAPSHOT: Repair hint: preserve both qualified reports and their recorded bytes");
        Assert.That(ArtifactRules.InspectShopCohort(Root), Is.Empty, "ARTIFACT-SHOP: preserve both original six-case runs");
        var shop = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(Path.Combine(Root, ArtifactRules.ShopCohort, "manifest.json")))!;
        shop["engines"]![0]!["files"]!["Shop.trx"] = new string('0', 64);
        Assert.That(ArtifactRules.InspectShopCohort(Root, shop.ToJsonString()).Select(finding => finding.Message),
            Has.Some.Contains("Recorded bytes differ"));
        var manifest = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(Path.Combine(Root, "artifacts/reports/accepted/manifest.json")))!;
        manifest["reports"]![0]!["htmlSha256"] = new string('0', 64);
        var rejected = ArtifactRules.Inspect(Root, manifest.ToJsonString());
        Assert.That(rejected, Is.Not.Empty);
        Assert.That(rejected.All(finding => finding.Rule == "ARTIFACT-SNAPSHOT" && finding.Hint.Length > 0), Is.True);
        var wrongOriginal = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(Path.Combine(Root, "artifacts/reports/accepted/manifest.json")))!;
        wrongOriginal["reports"]![0]!["originalHtmlSha256"] = new string('0', 64);
        Assert.That(ArtifactRules.Inspect(Root, wrongOriginal.ToJsonString()), Is.Not.Empty, "ARTIFACT-SNAPSHOT: Repair hint: bind the manifest to the recoverable original, not only to the presented HTML");
        var receipt = File.ReadAllText(Path.Combine(Root, "artifacts/reports/accepted/playwright/render-acceptance.json"));
        Assert.That(ArtifactRules.InspectRendering(receipt), Is.Empty);
        foreach (var defect in new[] { "overflow", "clipping", "navigation", "missing-width" })
        {
            var broken = System.Text.Json.Nodes.JsonNode.Parse(receipt)!;
            var row = broken["metrics"]![1]!;
            if (defect == "overflow") row["tableOverflows"] = 1;
            else if (defect == "clipping") row["clippedCells"] = 1;
            else if (defect == "navigation") row["navigatorVisible"] = false;
            else row["width"] = 1440;
            var findings = ArtifactRules.InspectRendering(broken.ToJsonString());
            Assert.That(findings, Is.Not.Empty, "RENDER-READABILITY: Repair hint: reject each invalid rendering dimension independently");
            Assert.That(findings.All(finding => finding.Rule == "RENDER-READABILITY" && finding.Hint.Length > 0), Is.True);
        }
        manifest["reports"]![0]!["html"] = "playwright/index.html";
        Assert.That(ArtifactRules.Inspect(Root, manifest.ToJsonString()), Is.Not.Empty, "REPORT-NAME: Repair hint: keep report filenames explicit and canonical");
        using var active = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, "lib", "library-provenance.json")));
        manifest = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(Path.Combine(Root, "artifacts/reports/accepted/manifest.json")))!;
        manifest["reportingCoordinate"] = active.RootElement.GetProperty("libraries")[0].GetProperty("coordinate").GetString();
        manifest["reportingJarSha256"] = active.RootElement.GetProperty("libraries")[0].GetProperty("jarSha256").GetString();
        Assert.That(ArtifactRules.Inspect(Root, manifest.ToJsonString()).Any(finding => finding.Message.Contains("historical publication", StringComparison.Ordinal)),
            Is.True, "ARTIFACT-SNAPSHOT: Repair hint: keep the original version bound to the archived run");
    }
    [Test]
    public void OwnedSourcesRespectNamespaceDirectoryAndSdkBoundaries()
    {
        var findings = new List<Finding>();
        foreach (var module in BoundaryRules.Modules)
        {
            var files = BoundaryRules.SourceFiles(Root, module).Concat(BoundaryRules.SourceFiles(Root, module, checks: true));
            foreach (var file in files)
                findings.AddRange(BoundaryRules.Inspect(module, file, File.ReadAllText(Path.Combine(Root, file))));
        }
        Assert.That(findings, Is.Empty, string.Join("\n", findings));
    }
    [Test]
    public void NegativeBoundariesHaveOwnedHintsAndRealRepair()
    {
        const string uiSource = "atf-ui/src/main/Example.cs";
        const string candidate = "namespace Atf.UI; class Example {}";
        var wrong = BoundaryRules.Inspect("UI", uiSource, "using OpenQA.Selenium; " + candidate);
        Assert.That(wrong.Select(f => f.Rule), Does.Contain("SDK-OWNER"));
        Assert.That(wrong.All(f => f.Hint.Length > 0), Is.True);
        Assert.That(BoundaryRules.Inspect("UI", uiSource, "namespace Atf.UI; class Example { string example = \"OpenQA.Selenium.WebDriver\"; }"), Is.Empty);
        var localized = "namespace Atf.UI; // Observa" + (char)0x021b + "ie\nclass Example {}";
        Assert.That(BoundaryRules.Inspect("UI", uiSource, localized).Select(f => f.Rule), Does.Contain("CODE-ENGLISH"));
        var data = "namespace Atf.UI; class Example { string data = \"" + new string((char)0x021b, 15000) + "\"; }";
        Assert.That(BoundaryRules.Inspect("UI", uiSource, data), Is.Empty);
        Assert.That(BoundaryRules.Inspect("UI", "atf-ui/src/main/Other/Example.cs", candidate).Select(f => f.Rule), Does.Contain("NAMESPACE-PATH"));
        Assert.That(BoundaryRules.Inspect("UI", "src/Atf.UI/Example.cs", candidate).Select(f => f.Rule), Is.EqualTo(new[] { "MODULE-LAYOUT" }));
        Assert.That(BoundaryRules.Inspect("UI", uiSource, "using NUnit.Framework; namespace Atf.UI; class Example { [Test] public void ExampleTest(){} }").Select(f => f.Rule), Does.Contain("TEST-SCOPE"));
        Assert.That(BoundaryRules.Inspect("Reporting", "atf-reporting/src/main/Example.cs", "using AventStack.ExtentReports; namespace Atf.Reporting; class Example {}").Select(f => f.Rule), Does.Contain("LIBRARY-SOURCE"));
        foreach (var source in new[] { "using global::OpenQA.Selenium; namespace Atf.UI; class Example {}", "namespace Atf.UI; class Example { global::OpenQA.Selenium.IWebDriver driver; }" })
            Assert.That(BoundaryRules.Inspect("UI", uiSource, source).Any(f => f.Rule == "SDK-OWNER"), Is.True, "SDK-OWNER: Repair hint: normalize global qualifiers before checking ownership");
        Assert.That(BoundaryRules.InspectProject("UI", "<Project><ItemGroup><ProjectReference Include='../../foreign/Atf.Core.csproj' /></ItemGroup></Project>").Any(f => f.Rule == "PROJECT-EDGE"), Is.True, "PROJECT-EDGE: Repair hint: check the declared path, not only its basename");
        Assert.That(BoundaryRules.Inspect("NUnit", "atf-nunit/src/main/Example.cs", "namespace Atf.NUnit; class Example { [global::NUnit.Framework.TestAttribute] public void ExampleTest(){} }").Any(f => f.Rule == "TEST-SCOPE"), Is.True);
        Assert.That(BoundaryRules.InspectProject("UI", "<Project><ItemGroup><ProjectReference Include='../../../atf-core/src/main/Atf.Core.csproj' /></ItemGroup></Project>"), Is.Empty);
        Assert.That(BoundaryRules.Inspect("UI", "atf-ui/src/test/Examples/Example.cs",
            "namespace Atf.UI.Checks.Examples; class Example { [NUnit.Framework.Test] public void ExampleTest() {} }"), Is.Empty);
    }
    [Test]
    public void PhysicalReportingPairMatchesRecordedProducerProvenance()
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, "lib", "library-provenance.json"))); var libraries = json.RootElement.GetProperty("libraries"); Assert.That(libraries.GetArrayLength(), Is.EqualTo(1)); var library = libraries[0];
        var bridge = System.Xml.Linq.XDocument.Load(Path.Combine(Root, "atf-reporting", "bridge", "pom.xml")).Root!;
        var ns = bridge.Name.Namespace;
        var version = bridge.Element(ns + "properties")?.Element(ns + "atf.reporting.version")?.Value;
        Assert.That(version, Is.Not.Null.And.Not.Empty, "LIBRARY-ORIGIN: Declare the Reporting version in the bridge POM");
        Assert.That(library.GetProperty("coordinate").GetString(), Is.EqualTo($"atf.api:atf-reporting:{version}"));
        foreach (var kind in new[] { "jar", "pom" }) Assert.That(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(Path.Combine(Root, library.GetProperty(kind).GetString()!)))), Is.EqualTo(library.GetProperty(kind + "Sha256").GetString()), "LIBRARY-ORIGIN: Repair hint: restore the original publication pair");
        using var jar = ZipFile.OpenRead(Path.Combine(Root, library.GetProperty("jar").GetString()!)); Assert.That(jar.GetEntry("atf/reporting/ui/UiExtentReportSession.class"), Is.Not.Null); Assert.That(jar.Entries.Any(e => e.FullName.StartsWith("com/atf/", StringComparison.Ordinal)), Is.False);
        Assert.That(File.ReadAllText(Path.Combine(Root, "config", "atf.yaml")), Does.Contain("assertionMaxDisplayCharacters: 240"));
    }
    [Test]
    public void ApplicationPreservesTheExactNeutralSelectionForBothEngines()
    {
        var source = File.ReadAllText(Path.Combine(Root, TestInventoryRules.ShopSuite));
        Assert.That(TestInventoryRules.InspectShop(source), Is.Empty);
        Assert.That(TestInventoryRules.InspectShop(source.Replace("ConfiguredGuestCanCompletePurchase", "Invented", StringComparison.Ordinal))
            .Any(finding => finding.Rule == "TEST-SHOP" && finding.Hint.Length > 0), Is.True);
        Assert.That(TestInventoryRules.InspectShop("using global::OpenQA.Selenium;\n" + source)
            .Any(finding => finding.Message.Contains("browser SDK", StringComparison.Ordinal)), Is.True);
    }
    [Test]
    public void ProductionDependenciesAndReusableIdentitiesHaveOwnedHints()
    {
        var findings = BoundaryRules.Modules.SelectMany(module => BoundaryRules.InspectProject(module,
            File.ReadAllText(Path.Combine(Root, BoundaryRules.ProjectPath(module))))).ToArray();
        Assert.That(findings, Is.Empty, string.Join("\n", findings));
        var standalone = StandaloneRules.Inspect(Root);
        Assert.That(standalone, Is.Empty, string.Join("\n", standalone));
        var solution = File.ReadAllText(Path.Combine(Root, "Atf.slnx"));
        var files = EditionAudit.Files(Root);
        foreach (var legacy in new[] { "src/Orphan.cs", "tests/Orphan.cs", "bridge/pom.xml" })
            Assert.That(BoundaryRules.InspectLayout(files.Append(legacy).ToArray(), solution),
                Has.Some.Matches<Finding>(finding => finding.Rule == "MODULE-LAYOUT" && finding.Path == legacy && finding.Hint.Length > 0));
        const string oldProbe = "tests/Report.RenderChecks/Report.RenderChecks.csproj";
        var broken = solution.Replace("atf-reporting/src/test/Report.RenderChecks/Report.RenderChecks.csproj", oldProbe, StringComparison.Ordinal);
        Assert.That(BoundaryRules.InspectLayout(files, broken),
            Has.Some.Matches<Finding>(finding => finding.Rule == "MODULE-LAYOUT" && finding.Path == "Atf.slnx"));
    }
    [Test]
    public async Task DocumentsKeepOwnerRoutesLegendsAndCollapsedRecipes()
    {
        Assert.That(TestInventoryRules.Inspect(Root), Is.Empty, "TEST-INVENTORY: Repair hint: align native test selection and visible strategy counts");
        foreach (var module in BoundaryRules.Modules)
            Assert.That(File.Exists(Path.Combine(Root, BoundaryRules.ModuleDirectory(module), "README.md")), Is.True, "Repair hint: document the responsible module");
        var inventoryPaths = EditionAudit.Files(Root);
        var docs = inventoryPaths.Where(path => path.EndsWith(".md", StringComparison.Ordinal)).ToArray();
        var sources = inventoryPaths.Where(path => path.StartsWith("atf-", StringComparison.Ordinal)
            && path.Contains("/src/", StringComparison.Ordinal) && path.EndsWith(".cs", StringComparison.Ordinal)).ToArray();
        Assert.That(docs, Does.Contain(StrategyPath), "DOC-STRATEGY: include the canonical Markdown document in the governed inventory");
        AssertTestingStrategyRoute(Root);
        AssertMissingStrategyIsRejected();
        Assert.That(File.Exists(Path.Combine(Root, "docs/testing/ATF_TestingGuide.md")), Is.False,
            "DOC-STRATEGY: keep one Markdown owner for test-level decisions and selections.");
        var strategySource = File.ReadAllText(Path.Combine(Root, StrategyPath));
        var runner = File.ReadAllText(Path.Combine(Root, "test.ps1"));
        Assert.That(TestInventoryRules.InspectStrategy(strategySource, runner), Is.Empty);
        var drift = strategySource.Replace("[Shop](#native-selections)", "Shop", StringComparison.Ordinal);
        Assert.That(TestInventoryRules.InspectStrategy(drift, runner), Has.Some.Matches<Finding>(finding =>
            finding.Rule == "TEST-GUIDE-SELECTION" && finding.Message.Contains("atf-shop", StringComparison.Ordinal)));
        var inventory = File.ReadLines(Path.Combine(Root, StrategyPath)).Where(line => line.StartsWith("| [atf-", StringComparison.Ordinal))
            .Select(line => line[3..line.IndexOf(']')]).ToArray();
        Assert.That(inventory, Is.EquivalentTo(BoundaryRules.Modules.Select(BoundaryRules.ModuleDirectory)),
            "DOC-TEST-MATRIX: list each solution module once with its declared verification levels.");
        Assert.That(File.Exists(Path.Combine(Root, "docs/testing/ATF_TestingGuide.html")), Is.False,
            "Repair hint: publish the test strategy in Markdown and keep HTML for Extent evidence");
        var findings = docs.SelectMany(f => DocumentationRules.Inspect(f, File.ReadAllText(Path.Combine(Root, f))))
            .Concat(await SharedMarkdownLinks.InspectAsync(Root, Root, docs, cohesionSources: sources)).ToArray();
        Assert.That(findings, Is.Empty, string.Join("\n", findings.Select(f => f.ToString())));
        await AssertDiagramProfileAsync();
        await AssertDirectoryCohesionAsync();
        Assert.That(File.Exists(Path.Combine(Root, "AGENTS.md")), Is.False); Assert.That(Directory.Exists(Path.Combine(Root, "atf-atlas")), Is.False);
        var readme = File.ReadAllText(Path.Combine(Root, "README.md")); Assert.That(readme, Does.Not.Contain("main_RO")); Assert.That(readme, Does.Not.Contain("main_ro"));
    }
    private static async Task AssertDirectoryCohesionAsync()
    {
        var fixture = Directory.CreateTempSubdirectory("atf-cohesion-");
        try
        {
            Directory.CreateDirectory(Path.Combine(fixture.FullName, "docs"));
            Directory.CreateDirectory(Path.Combine(fixture.FullName, "src"));
            string[] documents = ["docs/README.md", .. Enumerable.Range(1, 7).Select(i => $"docs/Guide{i}.md")];
            var sources = Enumerable.Range(1, 8).Select(i => $"src/Example{i}.cs").ToArray();
            foreach (var path in documents)
                File.WriteAllText(Path.Combine(fixture.FullName, path), "# Contract\n\n## Overview\n\nKeep this contract readable.\n");
            foreach (var path in sources)
                File.WriteAllText(Path.Combine(fixture.FullName, path), "namespace Example;");
            var addedSource = "src/Example9.cs";
            var addedGuide = "docs/Guide8.md";
            File.WriteAllText(Path.Combine(fixture.FullName, addedSource), "namespace Example;");
            File.WriteAllText(Path.Combine(fixture.FullName, addedGuide), "# Guide\n\n## Overview\n\nRun the selected check.\n");
            var oversized = await SharedMarkdownLinks.InspectAsync(Root, fixture.FullName,
                [.. documents, addedGuide], cohesionSources: [.. sources, addedSource]);
            Assert.That(oversized.Select(finding => finding.Rule), Does.Contain("GOV-COHESION").And.Contain("DOC-DIRECTORY-SIZE"));

            Directory.CreateDirectory(Path.Combine(fixture.FullName, "docs", "examples"));
            Directory.CreateDirectory(Path.Combine(fixture.FullName, "src", "features"));
            File.Move(Path.Combine(fixture.FullName, addedSource), Path.Combine(fixture.FullName, "src/features/Example9.cs"));
            File.Move(Path.Combine(fixture.FullName, addedGuide), Path.Combine(fixture.FullName, "docs/examples/README.md"));
            File.Move(Path.Combine(fixture.FullName, documents[^1]), Path.Combine(fixture.FullName, "docs/examples/Guide7.md"));
            var repaired = await SharedMarkdownLinks.InspectAsync(Root, fixture.FullName,
                [.. documents[..^1], "docs/examples/README.md", "docs/examples/Guide7.md"],
                cohesionSources: [.. sources, "src/features/Example9.cs"]);
            Assert.That(repaired.Where(finding => finding.Rule is "GOV-COHESION" or "DOC-DIRECTORY-SIZE"
                or "DOC-DIRECTORY-INDEX" or "GOV-DOC-BRIDGE"), Is.Empty);
        }
        finally
        {
            fixture.Delete(recursive: true);
        }
    }

    private static void AssertTestingStrategyRoute(string root)
    {
        Assert.That(File.Exists(Path.Combine(root, StrategyPath)), Is.True, "DOC-STRATEGY: restore " + StrategyPath);
        Assert.That(File.ReadAllText(Path.Combine(root, "README.md")), Does.Contain("](" + StrategyPath + ")"),
            "DOC-STRATEGY: link the canonical strategy from the project README");
        Assert.That(File.ReadAllText(Path.Combine(root, "docs/Testing.md")), Does.Contain("](testing/ATF_TestingStrategy.md)"),
            "DOC-STRATEGY: keep the old guide as a route to the canonical strategy");
    }

    private static void AssertMissingStrategyIsRejected()
    {
        var fixture = Directory.CreateTempSubdirectory("atf-strategy-");
        var docs = Directory.CreateDirectory(Path.Combine(fixture.FullName, "docs"));
        var testing = Directory.CreateDirectory(Path.Combine(docs.FullName, "testing"));
        var readme = Path.Combine(fixture.FullName, "README.md");
        var guide = Path.Combine(docs.FullName, "Testing.md");
        var strategy = Path.Combine(fixture.FullName, StrategyPath);
        try
        {
            File.WriteAllText(readme, "[Strategy](" + StrategyPath + ")");
            File.WriteAllText(guide, "[Strategy](testing/ATF_TestingStrategy.md)");
            Assert.Throws<AssertionException>(() => AssertTestingStrategyRoute(fixture.FullName));
            File.WriteAllText(strategy, "# Testing strategy");
            AssertTestingStrategyRoute(fixture.FullName);
        }
        finally
        {
            File.Delete(strategy);
            File.Delete(guide);
            File.Delete(readme);
            testing.Delete();
            docs.Delete();
            fixture.Delete();
        }
    }

    private static async Task AssertDiagramProfileAsync()
    {
        const string invalidPath = "docs/InvalidDiagram.md";
        const string repairedPath = "docs/RepairedDiagram.md";
        var profile = File.ReadLines(Path.Combine(Root, "docs", "governance", "Governance.md"))
            .Single(line => line.StartsWith("%%{init:", StringComparison.Ordinal));
        var fixture = Directory.CreateTempSubdirectory("atf-diagram-");
        var documents = Directory.CreateDirectory(Path.Combine(fixture.FullName, "docs"));
        try
        {
            const string flow = """
                flowchart LR
                    Source["Source"] -->|feeds| Rule["Rule"] -->|guides| Repair["Repair"]
                ```

                <details>
                <summary>Legend</summary>

                - Source facts feed the rule.
                - The rule guides the repair.

                </details>

                <details>
                <summary>References</summary>

                - [Contract](#contract)

                </details>

                ## Contract
                """;
            var valid = "# Governed diagram\n\n```mermaid\n" + profile + "\n" + flow.ReplaceLineEndings("\n");
            var invalid = valid.Replace(profile, "%% Missing profile").Replace("-->|feeds|", "-->")
                .Replace("- The rule guides the repair.\n", "");
            await File.WriteAllTextAsync(Path.Combine(fixture.FullName, invalidPath), invalid);
            await File.WriteAllTextAsync(Path.Combine(fixture.FullName, repairedPath), valid);
            var results = await SharedMarkdownLinks.InspectAsync(Root, fixture.FullName, [invalidPath, repairedPath]);
            Assert.That(results.Select(finding => finding.Rule), Is.EquivalentTo(
                new[] { "DOC-DIAGRAM-STYLE", "DOC-DIAGRAM-EDGE", "DOC-LEGEND-BULLETS" }),
                string.Join("\n", results));
            Assert.That(results.All(finding => finding.Path == invalidPath
                && finding.Message.StartsWith("Line ", StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(finding.Hint)),
                Is.True, string.Join("\n", results));
        }
        finally
        {
            File.Delete(Path.Combine(fixture.FullName, invalidPath));
            File.Delete(Path.Combine(fixture.FullName, repairedPath));
            documents.Delete();
            fixture.Delete();
        }
    }

    [Test]
    public void PublicTechnologySummaryFollowsSelectedModels()
    {
        var findings = ReadmeRules.Inspect(Root); Assert.That(findings, Is.Empty, string.Join("\n", findings));
    }
}
