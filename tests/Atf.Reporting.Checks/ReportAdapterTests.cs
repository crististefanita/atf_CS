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
        Assert.That(System.IO.Path.GetFileName(run.Path), Is.EqualTo("extent-report.html"), "REPORT-NAME: Repair hint: publish an explicit report filename in the bridge and configuration");
        var css = await File.ReadAllTextAsync(System.IO.Path.Combine(RunConfiguration.FindRoot(), "bridge/src/main/resources/com/atf/bridge/extent-responsive.css"));
        Assert.That(html, Does.Contain(css));
        Assert.That(Regex.Matches(html, "id=\"atf-consumer-responsive\""), Has.Count.EqualTo(1), "REPORT-PRESENTATION: Repair hint: append exactly one owned geometry profile");
        var inspection = await run.InspectCandidateAsync(run.Path); var row = inspection.GetProperty("comparisons")[0]; Assert.That(row[1].GetString()!.Length, Is.EqualTo(240)); Assert.That(row[2].GetString(), Is.EqualTo(row[1].GetString())); Assert.That(row[1].GetString(), Does.EndWith("…"));
        var altered = html.Replace("✅", "❌", StringComparison.Ordinal).Replace("&#9989;", "&#10060;", StringComparison.Ordinal); Assert.That(altered, Is.Not.EqualTo(html)); var candidate = run.Path + ".altered.html"; await File.WriteAllTextAsync(candidate, altered); Assert.ThrowsAsync<InvalidOperationException>(async () => await run.InspectCandidateAsync(candidate)); Assert.That((await run.InspectCandidateAsync(run.Path)).GetProperty("inspected").GetBoolean(), Is.True);
        var changedPresentation = html.Replace("width: 220px", "width: 222px", StringComparison.Ordinal);
        Assert.That(changedPresentation, Is.Not.EqualTo(html));
        var presentationCandidate = run.Path + ".presentation.html";
        await File.WriteAllTextAsync(presentationCandidate, changedPresentation);
        Assert.ThrowsAsync<InvalidOperationException>(async () => await run.InspectCandidateAsync(presentationCandidate));
        Assert.That((await run.InspectCandidateAsync(run.Path)).GetProperty("inspected").GetBoolean(), Is.True);
    }
    [Test]
    public async Task ConcurrentRunDisposalWaitsForTheSameOwnedRelease()
    {
        var run = await ReportRun.OpenAsync(Configuration(), "Shared release");
        try
        {
            var item = await run.OpenCaseAsync("ReleaseProbe", "Atf.Component", "One release owner");
            await item.ReadyAsync("Recording component port");
            await item.AcceptAsync(Validation("Recorded comparison", "one", "one"));
            await item.BeginCleanupAsync(Outcome.PASS);
            await item.FinishAsync(Outcome.PASS);
            var first = run.DisposeAsync().AsTask();
            var second = run.DisposeAsync().AsTask();
            Assert.That(second, Is.SameAs(first), "REPORT-RELEASE: Repair hint: concurrent callers must await the same complete report and process release");
            // Closing includes a 120-second publication request, then 15 + 5 seconds of process release.
            await Task.WhenAll(first, second).WaitAsync(TimeSpan.FromSeconds(150));
            Assert.That(run.DisposeAsync().AsTask(), Is.SameAs(first));
        }
        finally { await run.DisposeAsync(); }
    }
    [Test]
    public async Task CandidateInspectionUsesTheCapturedRootAfterWorkingDirectoryChanges()
    {
        var configuration = Configuration();
        await using var run = await ReportRun.OpenAsync(configuration, "Portable inspection");
        var item = await run.OpenCaseAsync("PathProbe", "Atf.Component", "Captured report root");
        await item.ReadyAsync("Recording component port");
        await item.AcceptAsync(Validation("Recorded comparison", "one", "one"));
        await item.BeginCleanupAsync(Outcome.PASS);
        await item.FinishAsync(Outcome.PASS);
        await run.FlushAsync();
        var relative = System.IO.Path.GetRelativePath(configuration.ProjectRoot, run.Path);
        var previous = Environment.CurrentDirectory;
        var unrelated = Directory.CreateTempSubdirectory("atf-inspection Ω-").FullName;
        try
        {
            Environment.CurrentDirectory = unrelated;
            var result = await run.InspectCandidateAsync(relative);
            Assert.That(result.GetProperty("inspected").GetBoolean(), Is.True, "REPORT-PATH: Repair hint: resolve candidate paths against the captured project root");
        }
        finally { Environment.CurrentDirectory = previous; Directory.Delete(unrelated); }
    }
    [Test]
    public async Task FailedComparisonsAndCleanupCannotBePromotedToPass()
    {
        await using var run = await ReportRun.OpenAsync(Configuration(), "Sticky failure"); var item = await run.OpenCaseAsync("RejectedProbe", "Atf.Component", "Independent rejection"); await item.ReadyAsync("Recording component port"); await item.AcceptAsync(Validation("Rejected comparison", "required", "observed")); await item.BeginCleanupAsync(Outcome.FAIL); await item.FailureAsync("Cleanup diagnostic", new InvalidOperationException("cleanup cause")); Assert.That(await item.FinishAsync(Outcome.PASS), Is.EqualTo(Outcome.FAIL));
    }
    [Test]
    public async Task PendingMechanicsRemainOwnedWhenFailureOrCleanupPreventsTheirCheckpoint()
    {
        foreach (var mode in new[] { "cleanup", "failure", "skip" })
        {
            await using var run = await ReportRun.OpenAsync(Configuration(), "Unconsumed mechanics");
            var item = await run.OpenCaseAsync("PendingProbe", "Atf.Component", "Every completed mechanic has an evidence owner");
            await item.ReadyAsync("Recording component port");
            await item.AcceptAsync(Validation("Earlier comparison", "one", "one"));
            await item.AcceptAsync(new(AuditKind.ACTION, "Open unvalidated detail", "#detail", [], null, 1, null));
            if (mode == "failure") await item.AcceptAsync(new(AuditKind.FAILURE, "Read detail failed", "#name", [], Png(), 1, new InvalidOperationException("Original observation failure")));
            var requested = mode == "skip" ? Outcome.SKIP : Outcome.PASS;
            if (mode == "skip") await item.SkippedAsync("The existing invocation was intentionally skipped");
            await item.BeginCleanupAsync(requested);
            Assert.That(await item.FinishAsync(requested), Is.EqualTo(mode == "skip" ? Outcome.SKIP : Outcome.FAIL), "ACTION-OWNER: Repair hint: retain completed mechanics without promoting partial execution or replacing intentional skip");
            await run.FlushAsync();
            var inspection = await run.InspectCandidateAsync(run.Path);
            var groups = inspection.GetProperty("actions");
            Assert.That(groups.GetArrayLength(), Is.EqualTo(mode == "skip" ? 0 : 1));
            if (mode != "skip")
            {
                Assert.That(groups[0].GetProperty("rows").GetArrayLength(), Is.EqualTo(1));
                Assert.That(groups[0].GetProperty("rows")[0].GetString(), Does.Contain("Open unvalidated detail"));
            }
            var html = await File.ReadAllTextAsync(run.Path);
            Assert.That(html, Does.Contain(mode == "failure" ? "Original observation failure" : mode == "skip" ? "Skipped completed mechanic #1" : "Completed actions have no following business comparison"));
            if (mode == "skip") { Assert.That(html, Does.Contain("Not evaluated: invocation skipped")); Assert.That(html, Does.Contain("Open unvalidated detail")); }
        }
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
            var configuration = Configuration();
            await channel.SendAsync("open", new { root = configuration.ProjectRoot, engine = "playwright", headless = true, timeoutNanos = configuration.Timeout.Ticks * 100, width = configuration.Width, height = configuration.Height, baseUrl = configuration.BaseUrl.ToString(), directory = configuration.ReportDirectory, suite = "Bridge audit admission" });
            await channel.SendAsync("case", new { testClass = "AdmissionProbe", testPackage = "Atf.Component", title = "Reject contradictory mechanics" });
            await channel.SendAsync("ready", new { browser = "Recording component port" });
            Assert.ThrowsAsync<InvalidOperationException>(async () => await channel.SendAsync("event", new { kind = "ACTION", title = "Rejected action", target = "#button", comparisons = Array.Empty<object>(), screenshot = "", elapsedNanos = 0, failure = "A completed action cannot carry this failure" }));
            Assert.That((await channel.SendAsync("hello", new { })).GetProperty("protocol").GetInt32(), Is.EqualTo(1));
            await channel.SendAsync("cleanup", new { outcome = "SKIP" });
            await channel.SendAsync("finish", new { outcome = "SKIP" });
            await channel.SendAsync("close", new { });
        }
        var run = await ReportRun.OpenAsync(Configuration(), "Action ownership"); var item = await run.OpenCaseAsync("ActionProbe", "Atf.Component", "Checkpoint ownership"); await item.ReadyAsync("Recording component port");
        await item.AcceptAsync(new(AuditKind.ACTION, "Open page", "https://example.invalid", [], null, 1, null)); await item.AcceptAsync(new(AuditKind.ACTION, "Observe value", "#value", [], null, 1, null)); await item.AcceptAsync(Validation("First checkpoint", "one", "one")); await item.AcceptAsync(new(AuditKind.ACTION, "Open detail", "#detail", [], null, 1, null)); await item.AcceptAsync(Validation("Second checkpoint", "two", "two")); await item.BeginCleanupAsync(Outcome.PASS); await item.FinishAsync(Outcome.PASS); await run.FlushAsync(); var inspection = await run.InspectCandidateAsync(run.Path); var actions = inspection.GetProperty("actions"); Assert.That(actions.GetArrayLength(), Is.EqualTo(2)); Assert.That(actions[0].GetProperty("rows").GetArrayLength(), Is.EqualTo(2)); Assert.That(actions[1].GetProperty("rows").GetArrayLength(), Is.EqualTo(1)); Assert.That(actions.EnumerateArray().All(a => a.GetProperty("collapsed").GetBoolean()), Is.True); Assert.That(inspection.GetProperty("comparisons").GetArrayLength(), Is.EqualTo(2)); await run.DisposeAsync();
    }
}
