using Atf.Governance.Documentation;
using Atf.Governance.Evidence;
using Atf.Governance.Policy;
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
        if (args.FirstOrDefault() is "--verify-run" or "--verify-selection" or "--compare-runs" or "--capture-source")
            return await ShopEvidenceAsync(args);
        if (args is ["--catalog", var directory])
        {
            var cohort = QualifiedShopCohort.Inspect(directory);
            foreach (var finding in cohort) Console.Error.WriteLine(finding);
            if (cohort.Count == 0) Console.WriteLine("PASSED: original Shop evidence on both engines");
            return cohort.Count == 0 ? 0 : 1;
        }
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
            Console.Error.WriteLine("Usage: Atf.Governance --audit-editions EN_ROOT RO_ROOT | --test-changes MODE BASE EVIDENCE_DIRECTORY [PROOF_ARGUMENTS] | --test-inventory | --retrieve QUERY | --verify-run ENGINE REPORT_DIRECTORY NATIVE_TRX [--current-source] | --verify-selection ENGINE NATIVE_TRX [--seal-source BASELINE] | --compare-runs PLAYWRIGHT_REPORT PLAYWRIGHT_TRX SELENIUM_REPORT SELENIUM_TRX [--current-source] | --catalog COHORT_DIRECTORY");
            return 2;
        }
        var findings = await EditionAudit.CompareAsync(Path.GetFullPath(en), Path.GetFullPath(ro));
        foreach (var finding in findings) Console.Error.WriteLine(finding);
        Console.WriteLine(findings.Count == 0 ? "PASSED: paired paths, shared source, Romanian narrative, technology claims and document structure" : "FAILED: edition/document findings require repair");
        return findings.Count == 0 ? 0 : 1;
    }

    private static async Task<int> ShopEvidenceAsync(string[] args)
    {
        try
        {
            if (args is ["--capture-source", var output, .. var capture])
            {
                if (capture is not ["--source-only"] and not ["--after-build", _])
                    throw new ArgumentException("Supply --capture-source OUTPUT --source-only or --after-build BASELINE.");
                await ExecutionSource.CaptureAsync(RunConfiguration.FindRoot(), output, capture.Length == 1,
                    capture.Length == 2 ? capture[1] : null);
                return 0;
            }
            if (args is ["--verify-run", var engine, var report, var native, .. var verify]
                && (verify.Length == 0 || verify is ["--current-source"]))
            {
                var findings = NativeRunEvidence.Inspect(engine, report, native);
                if (findings.Count == 0 && verify.Length == 1)
                    await ExecutionSource.VerifyCurrentAsync(RunConfiguration.FindRoot(), report);
                return EvidenceResult(findings, "PASSED: original Shop application evidence");
            }
            if (args is ["--verify-selection", var selectionEngine, var selectionTrx, .. var seal]
                && (seal.Length == 0 || seal is ["--seal-source", _]))
            {
                var configuration = RunConfiguration.Load();
                var findings = NativeRunEvidence.InspectSelection(selectionEngine, configuration.ReportDirectory,
                    selectionTrx, out var runId, sealing: seal.Length == 2);
                if (findings.Count == 0 && seal.Length == 2)
                    await ExecutionSource.SealAsync(configuration.ProjectRoot, selectionEngine,
                        Path.Combine(configuration.ReportDirectory, runId!), runId!, selectionTrx, seal[1]);
                return EvidenceResult(findings, runId ?? "");
            }
            if (args is ["--compare-runs", var playwright, var playwrightTrx, var selenium, var seleniumTrx, .. var compare]
                && (compare.Length == 0 || compare is ["--current-source"]))
            {
                var findings = EngineRunParity.Inspect(playwright, playwrightTrx, selenium, seleniumTrx);
                if (findings.Count == 0 && compare.Length == 1)
                {
                    var root = RunConfiguration.FindRoot();
                    await ExecutionSource.VerifyCurrentAsync(root, playwright);
                    await ExecutionSource.VerifyCurrentAsync(root, selenium);
                }
                return EvidenceResult(findings, "PASSED: same ordered business evidence on both providers");
            }
            throw new ArgumentException("Supply the expected native run, report directories and source options.");
        }
        catch (Exception failure) when (failure is ArgumentException or IOException or InvalidDataException
            or InvalidOperationException or JsonException or OperationCanceledException)
        {
            Console.Error.WriteLine(failure.Message);
            return 1;
        }
    }

    private static int EvidenceResult(IReadOnlyList<Finding> findings, string success)
    {
        foreach (var finding in findings) Console.Error.WriteLine(finding);
        Console.WriteLine(findings.Count == 0 ? success : "FAILED: repair current Shop evidence");
        return findings.Count == 0 ? 0 : 1;
    }
}
