using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
namespace Atf.Governance;

public static class ArtifactRules
{
    public static IReadOnlyList<Finding> Inspect(string root, string? suppliedManifest = null)
    {
        var findings = new List<Finding>();
        void Add(string message) => findings.Add(new("ARTIFACT-SNAPSHOT", "artifacts/reports/accepted", message,
            "Restore a qualified original HTML, native TRX and rendering receipt; export both engines with their tested source revision and original publication hash"));
        try
        {
            var directory = Path.Combine(root, "artifacts", "reports", "accepted");
            using var manifest = JsonDocument.Parse(suppliedManifest ?? File.ReadAllText(Path.Combine(directory, "manifest.json")));
            using var provenance = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "library-provenance.json")));
            var selected = provenance.RootElement.GetProperty("libraries")[0];
            var record = manifest.RootElement;
            if (record.GetProperty("format").GetInt32() != 1 || record.GetProperty("reportingCoordinate").GetString() != selected.GetProperty("coordinate").GetString()
                || record.GetProperty("reportingJarSha256").GetString() != selected.GetProperty("jarSha256").GetString()) Add("Publication identity differs");
            var reports = record.GetProperty("reports").EnumerateArray().ToArray();
            if (reports.Length != 2 || !reports.Select(r => r.GetProperty("engine").GetString()).Order().SequenceEqual(new[] { "playwright", "selenium" })) Add("Exactly one accepted snapshot per engine is required");
            foreach (var report in reports)
            {
                var engine = report.GetProperty("engine").GetString()!;
                if (!Regex.IsMatch(report.GetProperty("sourceRevision").GetString() ?? "", "^[0-9a-f]{40}$")) Add("Missing tested source revision");
                if (report.GetProperty("businessScenarios").GetInt32() != 1 || report.GetProperty("businessComparisons").GetInt32() != 4) Add("The retained application scope differs");
                bool pathsValid = true;
                foreach (var item in new[] { ("html", "index.html"), ("native", "native-results.trx"), ("render", "render-acceptance.json") })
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
                if (cases.Length != 1 || (string?)cases[0].Attribute("outcome") != "Passed" || (string?)cases[0].Attribute("testName") != "SelectedProductKeepsItsIdentityOnTheDetailPage") Add("Native application result is not the retained passing method");
                using var rendering = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, report.GetProperty("render").GetString()!)));
                var result = rendering.RootElement;
                if (result.GetProperty("status").GetString() != "PASSED" || result.GetProperty("comparisons").GetArrayLength() != 4
                    || result.GetProperty("pageErrors").GetArrayLength() != 0 || result.GetProperty("externalRequests").GetArrayLength() != 0
                    || result.GetProperty("metrics").EnumerateArray().Any(row => row.GetProperty("horizontalOverflow").GetBoolean())) Add("Rendering acceptance is incomplete");
                var html = File.ReadAllText(Path.Combine(directory, report.GetProperty("html").GetString()!));
                if (!html.Contains("data:image/png;base64,", StringComparison.Ordinal) || !html.Contains("ASSERTION", StringComparison.Ordinal)) Add("Original inline evidence is absent");
            }
        }
        catch (Exception failure) when (failure is IOException or JsonException or InvalidOperationException or KeyNotFoundException or System.Xml.XmlException)
        {
            Add("Snapshot evidence is missing or malformed: " + failure.Message);
        }
        return findings;
    }
}
