using Atf.Governance.Policy;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
namespace Atf.Governance.Evidence;

public static class ArtifactRules
{
    public const string ShopCohort = "artifacts/reports/shop-pliers-20261209";

    public static IReadOnlyList<Finding> InspectShopCohort(string root, string? suppliedManifest = null)
    {
        var findings = new List<Finding>();
        void Add(string message) => findings.Add(new("ARTIFACT-SHOP", ShopCohort, message,
            "Restore both original six-case runs and their native results, audit, HTML and qualification receipts"));
        try
        {
            var directory = Path.Combine(root, ShopCohort);
            using var manifest = JsonDocument.Parse(suppliedManifest ?? File.ReadAllText(Path.Combine(directory, "manifest.json")));
            var record = manifest.RootElement;
            var revision = record.GetProperty("sourceRevision").GetString();
            var engines = new[] { "playwright", "selenium" };
            var names = new[] { "Shop.trx", "audit.json", "extent-report.html", "qualification-inputs.json" };
            var runs = record.GetProperty("engines").EnumerateArray().ToArray();
            if (record.GetProperty("schemaVersion").GetInt32() != 1
                || !Regex.IsMatch(revision ?? "", "^[a-f0-9]{40}$")
                || !runs.Select(run => run.GetProperty("name").GetString()).Order(StringComparer.Ordinal).SequenceEqual(engines))
            {
                Add("Invalid cohort version, producing source revision or engine inventory");
                return findings;
            }
            foreach (var run in runs)
            {
                var engine = run.GetProperty("name").GetString()!;
                var folder = Path.Combine(directory, engine);
                var methods = run.GetProperty("caseMethods").EnumerateArray().Select(row => row.GetString());
                if (run.GetProperty("passed").GetInt32() != TestInventoryRules.ShopMethods.Count
                    || !new HashSet<string?>(TestInventoryRules.ShopMethods, StringComparer.OrdinalIgnoreCase).SetEquals(methods)
                    || run.GetProperty("caseMethods").GetArrayLength() != TestInventoryRules.ShopMethods.Count)
                    Add(engine + " does not declare the exact six Shop methods");
                var files = run.GetProperty("files");
                var paths = Directory.EnumerateFileSystemEntries(folder).Order(StringComparer.Ordinal).ToArray();
                if (!files.EnumerateObject().Select(file => file.Name).Order(StringComparer.Ordinal).SequenceEqual(names)
                    || !paths.Select(Path.GetFileName).SequenceEqual(names)
                    || paths.Any(path => (File.GetAttributes(path) & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != 0))
                {
                    Add(engine + " has an invalid retained file inventory");
                    continue;
                }
                foreach (var path in paths)
                {
                    using var file = File.OpenRead(path);
                    if (Convert.ToHexStringLower(SHA256.HashData(file)) != files.GetProperty(Path.GetFileName(path)).GetString())
                        Add("Recorded bytes differ for " + engine + "/" + Path.GetFileName(path));
                }
                using var inputs = JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "qualification-inputs.json")));
                if (inputs.RootElement.GetProperty("sourceRevision").GetString() != revision
                    || inputs.RootElement.GetProperty("engine").GetString() != engine)
                    Add(engine + " has an input receipt from another source or engine");
            }
            if (findings.Count == 0)
                findings.AddRange(EngineRunParity.Inspect(Path.Combine(directory, "playwright"),
                    Path.Combine(directory, "playwright", "Shop.trx"), Path.Combine(directory, "selenium"),
                    Path.Combine(directory, "selenium", "Shop.trx")));
        }
        catch (Exception failure) when (failure is IOException or JsonException or InvalidOperationException or KeyNotFoundException or FormatException)
        {
            Add("Missing or malformed cohort evidence: " + failure.Message);
        }
        return findings;
    }

    public static IReadOnlyList<Finding> Inspect(string root, string? suppliedManifest = null)
    {
        var findings = new List<Finding>();
        void Add(string message) => findings.Add(new("ARTIFACT-SNAPSHOT", "artifacts/reports/accepted", message,
            "Restore a qualified original HTML, native TRX and rendering receipt; export both engines with their tested source revision and original publication hash"));
        try
        {
            var directory = Path.Combine(root, "artifacts", "reports", "accepted");
            using var manifest = JsonDocument.Parse(suppliedManifest ?? File.ReadAllText(Path.Combine(directory, "manifest.json")));
            using var provenance = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "lib", "library-provenance.json")));
            var record = manifest.RootElement;
            var recordedHistoricalPair = provenance.RootElement.GetProperty("historicalLibraries").EnumerateArray().Any(pair =>
                pair.GetProperty("coordinate").GetString() == record.GetProperty("reportingCoordinate").GetString() &&
                pair.GetProperty("jarSha256").GetString() == record.GetProperty("reportingJarSha256").GetString());
            if (record.GetProperty("format").GetInt32() != 1 || !recordedHistoricalPair)
                Add("The historical publication identity differs from its versioned library record");
            var reports = record.GetProperty("reports").EnumerateArray().ToArray();
            if (reports.Length != 2 || !reports.Select(r => r.GetProperty("engine").GetString()).Order().SequenceEqual(new[] { "playwright", "selenium" })) Add("Exactly one accepted snapshot per engine is required");
            foreach (var report in reports)
            {
                var engine = report.GetProperty("engine").GetString()!;
                if (!Regex.IsMatch(report.GetProperty("sourceRevision").GetString() ?? "", "^[0-9a-f]{40}$")) Add("Missing tested source revision");
                if (report.GetProperty("businessScenarios").GetInt32() != 1 || report.GetProperty("businessComparisons").GetInt32() != 4) Add("The retained application scope differs");
                bool pathsValid = true;
                foreach (var item in new[] { ("html", "extent-report.html"), ("native", "native-results.trx"), ("render", "render-acceptance.json") })
                {
                    var relative = report.GetProperty(item.Item1).GetString();
                    if (relative != engine + "/" + item.Item2 || engine is not ("playwright" or "selenium")) { Add("Noncanonical snapshot path"); pathsValid = false; continue; }
                    var bytes = File.ReadAllBytes(Path.Combine(directory, relative));
                    if (Convert.ToHexStringLower(SHA256.HashData(bytes)) != report.GetProperty(item.Item1 + "Sha256").GetString()) Add("Recorded bytes differ for " + relative);
                }
                if (!pathsValid) continue;
                var native = XDocument.Load(Path.Combine(directory, report.GetProperty("native").GetString()!));
                XNamespace ns = native.Root!.Name.Namespace;
                var cases = native.Descendants(ns + "UnitTestResult").ToArray();
                var test = native.Descendants(ns + "TestMethod").SingleOrDefault();
                const string historicalMethod = "SelectedProductKeepsItsIdentityOnTheDetailPage";
                if (cases.Length != 1 || (string?)cases[0].Attribute("outcome") != "Passed" ||
                    (string?)cases[0].Attribute("testName") != historicalMethod ||
                    (string?)test?.Attribute("name") != historicalMethod ||
                    (string?)test?.Attribute("className") != "Atf.Tests.Checks.UI.CatalogUiTests")
                    Add("Native application result does not own the original passing fixture and method");
                var receipt = File.ReadAllText(Path.Combine(directory, report.GetProperty("render").GetString()!));
                findings.AddRange(InspectRendering(receipt));
                using var rendering = JsonDocument.Parse(receipt);
                var result = rendering.RootElement;
                if (result.GetProperty("status").GetString() != "PASSED" || result.GetProperty("comparisons").GetArrayLength() != 4
                    || result.GetProperty("pageErrors").GetArrayLength() != 0 || result.GetProperty("externalRequests").GetArrayLength() != 0
                    || result.GetProperty("metrics").EnumerateArray().Any(row => row.GetProperty("horizontalOverflow").GetBoolean())) Add("Rendering acceptance is incomplete");
                var html = File.ReadAllText(Path.Combine(directory, report.GetProperty("html").GetString()!));
                if (!html.Contains("data:image/png;base64,", StringComparison.Ordinal) || !html.Contains("ASSERTION", StringComparison.Ordinal)) Add("Original inline evidence is absent");
                if (result.GetProperty("htmlSha256").GetString() != report.GetProperty("htmlSha256").GetString()) Add("Rendering receipt does not own these HTML bytes");
                var presentation = Regex.Match(html, "<style id=\"atf-consumer-responsive\" data-atf-original-sha256=\"([0-9a-f]{64})\">(.*?)</style>", RegexOptions.Singleline);
                var css = File.ReadAllText(Path.Combine(root, "atf-reporting/bridge/historical/extent-responsive.css"));
                if (!presentation.Success || Regex.Matches(html, "id=\"atf-consumer-responsive\"").Count != 1 || presentation.Groups[2].Value != css) Add("The candidate must retain exactly the owned geometry profile");
                else
                {
                    var original = html.Remove(presentation.Index, presentation.Length);
                    if (Convert.ToHexStringLower(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(original))) != presentation.Groups[1].Value) Add("Published HTML changed outside the consumer profile");
                    if (report.GetProperty("originalHtmlSha256").GetString() != presentation.Groups[1].Value) Add("The manifest does not own the recoverable original HTML");
                    if (report.GetProperty("presentationSha256").GetString() != Convert.ToHexStringLower(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(css)))) Add("Presentation hash differs");
                }
            }
        }
        catch (Exception failure) when (failure is IOException or JsonException or InvalidOperationException or KeyNotFoundException or FormatException or System.Xml.XmlException)
        {
            Add("Snapshot evidence is missing or malformed: " + failure.Message);
        }
        return findings;
    }

    public static IReadOnlyList<Finding> InspectRendering(string receipt)
    {
        var findings = new List<Finding>();
        void Add(string message) => findings.Add(new("RENDER-READABILITY", "artifacts/reports/accepted", message,
            "Rerun Report.RenderChecks on the exact HTML at 1440 and 1100 px; keep navigation visible, disclosures functional and every evidence table unclipped"));
        try
        {
            using var document = JsonDocument.Parse(receipt);
            var result = document.RootElement;
            findings.AddRange(ReportEvidenceRules.Inspect(result.GetProperty("comparisons"), result.GetProperty("actions")));
            var metrics = result.GetProperty("metrics").EnumerateArray().ToArray();
            if (result.GetProperty("status").GetString() != "PASSED" || result.GetProperty("findings").GetArrayLength() != 0
                || result.GetProperty("pageErrors").GetArrayLength() != 0 || result.GetProperty("externalRequests").GetArrayLength() != 0) Add("Rendering is not accepted");
            if (metrics.Length != 2 || !metrics.Select(row => row.GetProperty("width").GetInt32()).Order().SequenceEqual(new[] { 1100, 1440 })) Add("Both distinct desktop widths are required");
            foreach (var row in metrics)
            {
                if (row.GetProperty("horizontalOverflow").GetBoolean() || !row.GetProperty("navigatorVisible").GetBoolean()
                    || row.GetProperty("tableOverflows").GetInt32() != 0 || row.GetProperty("clippedCells").GetInt32() != 0
                    || row.GetProperty("comparisonTables").GetInt32() != 4 || row.GetProperty("nativeDisclosureToggles").GetInt32() != 2) Add("Navigation, table geometry or evidence interaction differs");
                if (row.GetProperty("width").GetInt32() == 1100 && row.GetProperty("detailWidth").GetDouble() < 760) Add("The compact evidence pane is too narrow");
            }
        }
        catch (Exception failure) when (failure is JsonException or InvalidOperationException or KeyNotFoundException or FormatException) { Add("Malformed rendering receipt: " + failure.Message); }
        return findings;
    }
}
