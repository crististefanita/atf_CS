using System.Text.Json;
using Atf.Core;
using Atf.Rag;
namespace Atf.Governance;

internal static class Program
{
    private static async Task<int> Main(string[] args)
    {
        if (args is ["--test-changes", .. var review])
        {
            var result = await TestChangeReview.RunAsync(RunConfiguration.FindRoot(), review);
            if (result.Output.Length > 0) Console.WriteLine(result.Output.TrimEnd());
            if (result.Error.Length > 0) Console.Error.WriteLine(result.Error.TrimEnd());
            return result.ExitCode;
        }
        if (args is ["--verify-run", var engine, var report, var native])
            return EvidenceResult(NativeRunEvidence.Inspect(engine, report, native),
                "PASSED: original Shop application evidence");
        if (args is ["--verify-selection", var selectionEngine, var selectionTrx])
        {
            var admission = NativeRunEvidence.InspectSelection(selectionEngine, RunConfiguration.Load().ReportDirectory,
                selectionTrx, out var runId);
            return EvidenceResult(admission, runId ?? "");
        }
        if (args is ["--compare-runs", var playwrightReport, var playwrightTrx, var seleniumReport, var seleniumTrx])
            return EvidenceResult(EngineRunParity.Inspect(playwrightReport, playwrightTrx, seleniumReport, seleniumTrx),
                "PASSED: same ordered business evidence on both providers");
        if (args is ["--retrieve", var query])
        {
            try
            {
                var citations = SourceRetrieval.Retrieve(RunConfiguration.FindRoot(), query, 12);
                var result = new { status = "ADVISORY", citations };
                Console.WriteLine(JsonSerializer.Serialize(result, new JsonSerializerOptions(JsonSerializerDefaults.Web)));
                return 0;
            }
            catch (Exception failure) when (failure is ArgumentException or IOException or InvalidOperationException)
            {
                Console.Error.WriteLine(failure.Message);
                return 1;
            }
        }
        if (args is ["--test-inventory"])
        {
            Console.WriteLine(JsonSerializer.Serialize(TestInventoryRules.Selected(RunConfiguration.FindRoot())));
            return 0;
        }
        if (args is not ["--audit-editions", var en, var ro])
        {
            Console.Error.WriteLine("Usage: Atf.Governance --audit-editions EN_ROOT RO_ROOT | --test-changes MODE BASE EVIDENCE_DIRECTORY [PROOF_ARGUMENTS] | --test-inventory | --retrieve QUERY | --verify-run ENGINE REPORT_DIRECTORY NATIVE_TRX | --verify-selection ENGINE NATIVE_TRX | --compare-runs PLAYWRIGHT_REPORT PLAYWRIGHT_TRX SELENIUM_REPORT SELENIUM_TRX");
            return 2;
        }
        var findings = await EditionAudit.CompareAsync(Path.GetFullPath(en), Path.GetFullPath(ro));
        foreach (var finding in findings) Console.Error.WriteLine(finding);
        Console.WriteLine(findings.Count == 0 ? "PASSED: paired paths, shared source, Romanian narrative, technology claims and document structure" : "FAILED: edition/document findings require repair");
        return findings.Count == 0 ? 0 : 1;
    }

    private static int EvidenceResult(IReadOnlyList<Finding> findings, string success)
    {
        foreach (var finding in findings) Console.Error.WriteLine(finding);
        Console.WriteLine(findings.Count == 0 ? success : "FAILED: repair current Shop evidence");
        return findings.Count == 0 ? 0 : 1;
    }
}
