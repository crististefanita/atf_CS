using Atf.Governance.Policy;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Atf.Governance.Evidence;

/// <summary>Checks an admitted Shop archive against its original source and native verdicts.</summary>
public static class QualifiedShopCohort
{
    public const string CatalogPath = "artifacts/reports/shop-pliers-current-source-20261209";
    private static readonly string[] Engines = ["playwright", "selenium"];
    private static readonly string[] Originals = ["Shop.trx", "audit.json", "extent-report.html",
        "lifecycle.json", "source-inputs.json", "source-receipt.json"];

    public static IReadOnlyList<Finding> Inspect(string directory, string? suppliedManifest = null)
    {
        try
        {
            RequireEntries(directory, [".gitattributes", "manifest.json", .. Engines], Engines);
            using var manifest = JsonDocument.Parse(suppliedManifest ?? File.ReadAllText(Path.Combine(directory, "manifest.json")));
            var revision = manifest.RootElement.GetProperty("sourceRevision").GetString();
            var runs = manifest.RootElement.GetProperty("engines").EnumerateArray().ToArray();
            if (manifest.RootElement.GetProperty("schemaVersion").GetInt32() != 2
                || !Regex.IsMatch(revision ?? "", "^[a-f0-9]{40}$")
                || !runs.Select(run => run.GetProperty("engine").GetString()).Order(StringComparer.Ordinal).SequenceEqual(Engines))
                throw new InvalidDataException("Invalid cohort version, producing revision or engine inventory");

            var reports = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var run in runs)
            {
                var engine = run.GetProperty("engine").GetString()!;
                var id = run.GetProperty("runId").GetString() ?? "";
                var methods = run.GetProperty("caseMethods").EnumerateArray().Select(item => item.GetString()).ToArray();
                if (!Regex.IsMatch(id, "^" + engine + "-[0-9]{8}-[0-9]{9}-[a-f0-9]{8}$")
                    || run.GetProperty("currentSource").GetString() != "PASSED"
                    || run.GetProperty("passed").GetInt32() != TestInventoryRules.ShopMethods.Count
                    || methods.Length != TestInventoryRules.ShopMethods.Count
                    || !new HashSet<string?>(TestInventoryRules.ShopMethods, StringComparer.OrdinalIgnoreCase).SetEquals(methods))
                    throw new InvalidDataException(engine + " declares the wrong run identity or Shop selection");

                var folder = Path.Combine(directory, engine);
                var report = Path.Combine(folder, id);
                RequireEntries(folder, ["qualification-inputs.json", id], [id]);
                RequireEntries(report, Originals, []);
                var inputFile = engine + "/qualification-inputs.json";
                var originals = Originals.Select(file => engine + "/" + id + "/" + file).Append(inputFile);
                var files = run.GetProperty("files").EnumerateObject().ToDictionary(row => row.Name, row => row.Value.GetString());
                if (!new HashSet<string>(files.Keys, StringComparer.Ordinal).SetEquals(originals))
                    throw new InvalidDataException(engine + " declares the wrong original file inventory");
                foreach (var (name, digest) in files)
                {
                    using var stream = File.OpenRead(Path.Combine(directory, name));
                    if (Convert.ToHexStringLower(SHA256.HashData(stream)) != digest)
                        throw new InvalidDataException("Recorded bytes differ for " + name);
                }

                using var inputs = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, inputFile)));
                using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(report, "source-inputs.json")));
                using var lifecycle = JsonDocument.Parse(File.ReadAllText(Path.Combine(report, "lifecycle.json")));
                var phases = lifecycle.RootElement.GetProperty("invocations").EnumerateArray().ToArray();
                if (inputs.RootElement.GetProperty("sourceRevision").GetString() != revision
                    || inputs.RootElement.GetProperty("engine").GetString() != engine
                    || source.RootElement.GetProperty("sourceCommit").GetString() != revision
                    || lifecycle.RootElement.GetProperty("engine").GetString() != engine
                    || phases.Any(row => row.GetProperty("releaseStatus").GetString() != "RELEASED")
                    || !phases.Select(row => row.GetProperty("identity").GetString()!.Split('#').Last())
                        .Order(StringComparer.Ordinal).SequenceEqual(TestInventoryRules.ShopMethods.Order(StringComparer.Ordinal)))
                    throw new InvalidDataException(engine + " has a mismatched source or lifecycle receipt");
                reports.Add(engine, report);
            }
            return EngineRunParity.Inspect(reports["playwright"], Path.Combine(reports["playwright"], "Shop.trx"),
                reports["selenium"], Path.Combine(reports["selenium"], "Shop.trx"));
        }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException or JsonException or ArgumentException
            or InvalidOperationException or KeyNotFoundException or FormatException or System.Xml.XmlException)
        {
            return [new Finding("ARTIFACT-SHOP", directory, error.Message,
                "Restore the admitted cohort and its original files, source and native receipts")];
        }
    }

    private static void RequireEntries(string directory, IEnumerable<string> names, string[] directories)
    {
        if ((File.GetAttributes(directory) & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != FileAttributes.Directory)
            throw new InvalidDataException("Noncanonical cohort directory " + directory);
        var entries = Directory.EnumerateFileSystemEntries(directory).ToArray();
        if (!new HashSet<string?>(entries.Select(Path.GetFileName), StringComparer.Ordinal).SetEquals(names))
            throw new InvalidDataException("Unexpected file inventory in " + directory);
        foreach (var entry in entries)
        {
            var required = directories.Contains(Path.GetFileName(entry), StringComparer.Ordinal) ? FileAttributes.Directory : 0;
            if ((File.GetAttributes(entry) & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != required)
                throw new InvalidDataException("Noncanonical cohort entry " + entry);
        }
    }
}
