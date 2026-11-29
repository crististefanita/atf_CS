using Atf.Core;
using Atf.Reporting;
using System.Text.RegularExpressions;
namespace Atf.Reporting.Checks;

[NonParallelizable]
public sealed class ReportAdapterTests
{
    private static RunConfiguration Configuration() => new(RunConfiguration.FindRoot(), Engine.Playwright, true, TimeSpan.FromSeconds(2), 800, 600, new Uri("https://component.example.invalid"), null, null, Path.Combine(RunConfiguration.FindRoot(), "artifacts/test-results/components", Guid.NewGuid().ToString("N")));
    private static byte[] Png() => Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jKZkAAAAASUVORK5CYII=");
    private static UiAuditEvent Validation(string title, string expected, string actual) => new(AuditKind.VALIDATION, title, "#value", [Comparison.Text(title, expected, actual)], Png(), 1, null);
    [Test]
    public async Task OriginalPublicationRetainsFullComparisonAndViewportEvidence()
    {
        await using var run = await ReportRun.OpenAsync(Configuration(), "Report contract"); var item = await run.OpenCaseAsync("ComparisonProbe", "Atf.Component", "Full comparison"); await item.ReadyAsync("Recording component port"); var value = string.Concat(Enumerable.Repeat("detail ", 100)); await item.AcceptAsync(Validation("Caller comparison", value, value)); await item.BeginCleanupAsync(Outcome.PASS); Assert.That(await item.FinishAsync(Outcome.PASS), Is.EqualTo(Outcome.PASS)); await run.FlushAsync(); var html = await File.ReadAllTextAsync(run.Path); Assert.That(html, Does.Contain("Caller comparison")); Assert.That(html, Does.Contain("base64")); Assert.That(html, Does.Contain("ASSERTION"));
        var inspection = await run.InspectCandidateAsync(run.Path); var row = inspection.GetProperty("comparisons")[0]; Assert.That(row[1].GetString()!.Length, Is.EqualTo(240)); Assert.That(row[2].GetString(), Is.EqualTo(row[1].GetString())); Assert.That(row[1].GetString(), Does.EndWith("…"));
        var altered = html.Replace("✅", "❌", StringComparison.Ordinal).Replace("&#9989;", "&#10060;", StringComparison.Ordinal); Assert.That(altered, Is.Not.EqualTo(html)); var candidate = run.Path + ".altered.html"; await File.WriteAllTextAsync(candidate, altered); Assert.ThrowsAsync<InvalidOperationException>(async () => await run.InspectCandidateAsync(candidate)); Assert.That((await run.InspectCandidateAsync(run.Path)).GetProperty("inspected").GetBoolean(), Is.True);
    }
    [Test]
    public async Task FailedComparisonsAndCleanupCannotBePromotedToPass()
    {
        await using var run = await ReportRun.OpenAsync(Configuration(), "Sticky failure"); var item = await run.OpenCaseAsync("RejectedProbe", "Atf.Component", "Independent rejection"); await item.ReadyAsync("Recording component port"); await item.AcceptAsync(Validation("Rejected comparison", "required", "observed")); await item.BeginCleanupAsync(Outcome.FAIL); await item.FailureAsync("Cleanup diagnostic", new InvalidOperationException("cleanup cause")); Assert.That(await item.FinishAsync(Outcome.PASS), Is.EqualTo(Outcome.FAIL));
    }
    [Test]
    public async Task MissingValidationAndUnfinishedInvocationFailWhileSkipStaysDistinct()
    {
        await using var run = await ReportRun.OpenAsync(Configuration(), "Terminal outcomes");
        var empty = await run.OpenCaseAsync("EmptyProbe", "Atf.Component", "Missing comparison"); await empty.ReadyAsync("Recording component port"); await empty.BeginCleanupAsync(Outcome.PASS); Assert.That(await empty.FinishAsync(Outcome.PASS), Is.EqualTo(Outcome.FAIL));
        var unfinished = await run.OpenCaseAsync("UnfinishedProbe", "Atf.Component", "Unfinished invocation"); await unfinished.ReadyAsync("Recording component port"); await unfinished.DisposeAsync(); Assert.That(await unfinished.FinishAsync(Outcome.PASS), Is.EqualTo(Outcome.FAIL));
        var skip = await run.OpenCaseAsync("SkipProbe", "Atf.Component", "Native skip"); await skip.ReadyAsync("Recording component port"); await skip.SkippedAsync("Intentional skip"); await skip.BeginCleanupAsync(Outcome.SKIP); Assert.That(await skip.FinishAsync(Outcome.SKIP), Is.EqualTo(Outcome.SKIP));
    }
    [Test]
    public async Task CompletedActionsHaveOneCheckpointOwnerAndProtocolRejectsInvalidOrdering()
    {
        var portable = Directory.CreateTempSubdirectory("atf-bridge-Ω-").FullName;
        try
        {
            var root = RunConfiguration.FindRoot();
            var target = System.IO.Path.Combine(portable, "bridge", "target");
            Directory.CreateDirectory(System.IO.Path.Combine(target, "lib"));
            File.Copy(System.IO.Path.Combine(root, "bridge", "target", "reporting-bridge-1.0.0.jar"), System.IO.Path.Combine(target, "reporting-bridge-1.0.0.jar"));
            foreach (var dependency in Directory.GetFiles(System.IO.Path.Combine(root, "bridge", "target", "lib"))) File.Copy(dependency, System.IO.Path.Combine(target, "lib", System.IO.Path.GetFileName(dependency)));
            File.Copy(System.IO.Path.Combine(root, "library-provenance.json"), System.IO.Path.Combine(portable, "library-provenance.json"));
            var previousJavaHome = Environment.GetEnvironmentVariable("JAVA_HOME");
            try
            {
                Environment.SetEnvironmentVariable("JAVA_HOME", " \t ");
                await using var relocated = await JavaReportTransport.StartAsync(portable);
                Assert.That((await relocated.SendAsync("hello", new { })).GetProperty("protocol").GetInt32(), Is.EqualTo(1), "Repair hint: keep JVM classpath arguments relative to the captured working directory and treat blank JAVA_HOME as PATH discovery");
            }
            finally { Environment.SetEnvironmentVariable("JAVA_HOME", previousJavaHome); }
        }
        finally { Directory.Delete(portable, true); }
        await using (var channel = await JavaReportTransport.StartAsync(RunConfiguration.FindRoot()))
        {
            Assert.ThrowsAsync<InvalidOperationException>(async () => await channel.SendAsync("unknown", new { })); Assert.ThrowsAsync<InvalidOperationException>(async () => await channel.SendAsync("ready", new { browser = "not acquired" })); Assert.That((await channel.SendAsync("hello", new { })).GetProperty("protocol").GetInt32(), Is.EqualTo(1));
        }
        var run = await ReportRun.OpenAsync(Configuration(), "Action ownership"); var item = await run.OpenCaseAsync("ActionProbe", "Atf.Component", "Checkpoint ownership"); await item.ReadyAsync("Recording component port");
        await item.AcceptAsync(new(AuditKind.ACTION, "Open page", "https://example.invalid", [], null, 1, null)); await item.AcceptAsync(new(AuditKind.ACTION, "Observe value", "#value", [], null, 1, null)); await item.AcceptAsync(Validation("First checkpoint", "one", "one")); await item.AcceptAsync(new(AuditKind.ACTION, "Open detail", "#detail", [], null, 1, null)); await item.AcceptAsync(Validation("Second checkpoint", "two", "two")); await item.BeginCleanupAsync(Outcome.PASS); await item.FinishAsync(Outcome.PASS); await run.FlushAsync(); var inspection = await run.InspectCandidateAsync(run.Path); var actions = inspection.GetProperty("actions"); Assert.That(actions.GetArrayLength(), Is.EqualTo(2)); Assert.That(actions[0].GetProperty("rows").GetArrayLength(), Is.EqualTo(2)); Assert.That(actions[1].GetProperty("rows").GetArrayLength(), Is.EqualTo(1)); Assert.That(actions.EnumerateArray().All(a => a.GetProperty("collapsed").GetBoolean()), Is.True); Assert.That(inspection.GetProperty("comparisons").GetArrayLength(), Is.EqualTo(2)); await run.DisposeAsync();
    }
}
