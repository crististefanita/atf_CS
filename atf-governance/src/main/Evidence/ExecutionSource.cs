using Atf.Governance.Policy;
using System.Security.Cryptography;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;

namespace Atf.Governance.Evidence;

internal static class ExecutionSource
{
    private const string InputsFile = "source-inputs.json";
    private const string ReceiptFile = "source-receipt.json";
    private const string Stamp = "ATF_SOURCE_INPUTS ";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        AllowDuplicateProperties = false
    };

    private sealed record Snapshot(string InputPolicy, string SourceCommit, string Selection,
        SortedDictionary<string, string> SourceInputs, SortedDictionary<string, string> RuntimeInputs);

    private sealed record Receipt(int SchemaVersion, string Engine, string RunId, string InputsSha256,
        string NativeSha256, string HtmlSha256, string AuditSha256, string LifecycleSha256);

    internal static async Task CaptureAsync(string root, string output, bool sourceOnly, string? baseline)
    {
        var source = await AuditAsync(root, baseline is null ? null : ReadSnapshot(baseline, allowSourceOnly: true),
            sourceOnly, baseline is not null);
        WriteNew(output, source);
    }

    internal static async Task SealAsync(string root, string engine, string directory, string runId, string trx, string baseline)
    {
        var bytes = File.ReadAllBytes(baseline);
        var source = ReadSnapshot(bytes);
        var receipt = Bind(engine, directory, runId, trx, Convert.ToHexStringLower(SHA256.HashData(bytes)));
        await AuditAsync(root, source);
        WriteNew(Path.Combine(directory, InputsFile), bytes);
        WriteNew(Path.Combine(directory, ReceiptFile), JsonSerializer.SerializeToUtf8Bytes(receipt, Json));
    }

    internal static bool DeclaresSource(XDocument native) => NativeOutputs(native)
        .Any(output => output.Any(line => line.StartsWith(Stamp, StringComparison.Ordinal)));

    internal static void VerifyRetained(string engine, string directory, string runId, string trx, bool required)
    {
        if (!HasProof(directory))
        {
            if (required) throw new InvalidDataException("REPORT-SOURCE: the original NUnit run declares a missing source receipt.");
            return;
        }
        var inputs = Path.Combine(directory, InputsFile);
        _ = ReadSnapshot(inputs);
        var seal = JsonSerializer.Deserialize<Receipt>(File.ReadAllBytes(Path.Combine(directory, ReceiptFile)), Json);
        if (seal != Bind(engine, directory, runId, trx, Digest(inputs)))
            throw new InvalidDataException("REPORT-SOURCE: the source snapshot does not own the original NUnit and Extent files.");
    }

    internal static async Task VerifyCurrentAsync(string root, string directory)
    {
        if (!HasProof(directory))
            throw new InvalidDataException("REPORT-SOURCE: qualify a new run with a committed execution snapshot.");
        await AuditAsync(root, ReadSnapshot(Path.Combine(directory, InputsFile)));
    }

    internal static bool Equivalent(string left, string right)
    {
        if (!HasProof(left) && !HasProof(right)) return true;
        if (!HasProof(left) || !HasProof(right)) return false;
        var first = ReadSnapshot(Path.Combine(left, InputsFile));
        var second = ReadSnapshot(Path.Combine(right, InputsFile));
        return first.SourceCommit == second.SourceCommit && first.SourceInputs.SequenceEqual(second.SourceInputs)
            && first.RuntimeInputs.SequenceEqual(second.RuntimeInputs);
    }

    private static bool HasProof(string directory) =>
        File.Exists(Path.Combine(directory, InputsFile)) || File.Exists(Path.Combine(directory, ReceiptFile));

    private static async Task<byte[]> AuditAsync(string root, Snapshot? expected, bool sourceOnly = false, bool afterBuild = false)
    {
        var request = JsonSerializer.Serialize(new { root, selection = "shop", expected, sourceOnly, afterBuild }, Json);
        var result = await SharedGovernanceBridge.RunAsync(root, "com.atf.governance.bridge.SourceInputAudit", [],
            TimeSpan.FromMinutes(3), request);
        if (result.ExitCode != 0) throw new InvalidDataException(result.Error.Trim());
        var bytes = System.Text.Encoding.UTF8.GetBytes(result.Output);
        _ = ReadSnapshot(bytes, allowSourceOnly: sourceOnly);
        return bytes;
    }

    private static Snapshot ReadSnapshot(string path, bool allowSourceOnly = false) =>
        ReadSnapshot(File.ReadAllBytes(path), allowSourceOnly);

    private static Snapshot ReadSnapshot(byte[] bytes, bool allowSourceOnly = false)
    {
        var snapshot = JsonSerializer.Deserialize<Snapshot>(bytes, Json);
        if (snapshot is null || snapshot.Selection != "shop" || snapshot.InputPolicy != "selected-owner-inputs-v2"
            || snapshot.SourceCommit is null || !Hex(snapshot.SourceCommit) || snapshot.SourceCommit.Length is < 40 or > 64
            || snapshot.SourceInputs is null || snapshot.SourceInputs.Count == 0
            || snapshot.RuntimeInputs is null || (!allowSourceOnly && snapshot.RuntimeInputs.Count == 0)
            || snapshot.SourceInputs.Concat(snapshot.RuntimeInputs).Any(row => !ValidDigest(row.Value) || !ValidPath(row.Key)))
            throw new InvalidDataException("REPORT-SOURCE: restore the original committed source and runtime inventory.");
        return snapshot;
    }

    private static bool Hex(string value) => value.All(char.IsAsciiHexDigitLower);
    private static bool ValidDigest(string? hash) => hash is { Length: 64 } && Hex(hash);
    private static bool ValidPath(string path) => !path.Contains('\\') && !path.Contains(':')
        && path.Split('/').All(part => part is not ("" or "." or ".."));

    private static Receipt Bind(string engine, string directory, string runId, string trx, string snapshotHash)
    {
        using var origin = File.OpenRead(trx);
        using var reader = XmlReader.Create(origin, new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
            MaxCharactersInDocument = 16 * 1024 * 1024
        });
        var native = XDocument.Load(reader);
        var outputs = NativeOutputs(native).ToArray();
        if (outputs.Length != TestInventoryRules.ShopMethods.Count || outputs.Any(lines =>
            !lines.Where(line => line.StartsWith(Stamp, StringComparison.Ordinal)).SequenceEqual([Stamp + snapshotHash])))
            throw new InvalidDataException("REPORT-SOURCE: every native Shop result must own the pre-run input digest.");
        return new(1, engine, runId, snapshotHash, Digest(trx), Digest(Path.Combine(directory, "extent-report.html")),
            Digest(Path.Combine(directory, "audit.json")), Digest(Path.Combine(directory, "lifecycle.json")));
    }

    private static IEnumerable<IEnumerable<string>> NativeOutputs(XDocument document)
    {
        var ns = document.Root!.Name.Namespace;
        return document.Descendants(ns + "UnitTestResult").Select(row =>
            (row.Element(ns + "Output")?.Element(ns + "StdOut")?.Value ?? "").Split('\n').Select(line => line.TrimEnd('\r')));
    }

    private static string Digest(string path)
    {
        using var file = File.OpenRead(path);
        return Convert.ToHexStringLower(SHA256.HashData(file));
    }

    private static void WriteNew(string path, byte[] content)
    {
        using var file = File.Open(path, FileMode.CreateNew, FileAccess.Write);
        file.Write(content);
    }
}
