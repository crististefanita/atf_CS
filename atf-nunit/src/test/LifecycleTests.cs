using Atf.Core;
using Atf.NUnit;
using System.Diagnostics;
using System.Text.Json;
using System.Xml.Linq;
namespace Atf.NUnit.Checks;

[NonParallelizable]
public sealed class LifecycleTests
{
    [Test] public async Task NativeBusinessFailureRemainsVisibleWhenCleanupAlsoFails() { var result = await Execute("FailureCleanupProbe"); Assert.That(result.Exit, Is.Not.Zero); Assert.That(result.Xml, Does.Contain("Original business rejection")); Assert.That(result.Xml, Does.Contain("Original cleanup rejection")); Assert.That(result.Closed, Is.EqualTo(1)); }
    [Test]
    public async Task TwoFixturesShareOneReportAndKeepTheirNativeOutcomes()
    {
        var result = await Execute("SuccessProbe", additionalFixture: "SkipProbe");
        Assert.That(result.Exit, Is.Zero);
        Assert.That(result.Closed, Is.EqualTo(2));
        var path = Directory.GetFiles(result.Directory, "audit.json", SearchOption.AllDirectories).Single();
        using var audit = JsonDocument.Parse(await File.ReadAllTextAsync(path));
        var runId = audit.RootElement.GetProperty("runId").GetString();
        var native = XDocument.Parse(result.Xml).Descendants("test-case").ToDictionary(
            row => (string)row.Attribute("methodname")!, row => row);
        Assert.That((string?)native["Success"].Attribute("result"), Is.EqualTo("Passed"));
        Assert.That((string?)native["Skip"].Attribute("result"), Is.EqualTo("Skipped"));
        foreach (var row in native.Values)
            Assert.That(row.Element("output")?.Value, Does.Contain("ATF_REPORT_RUN " + runId));
        Assert.That(audit.RootElement.GetProperty("cases").EnumerateArray().Select(row => row.GetProperty("method").GetString()),
            Is.EquivalentTo(new[] { "Success", "Skip" }));
        var file = Directory.GetFiles(result.Directory, "lifecycle.json", SearchOption.AllDirectories).Single();
        using var lifecycle = JsonDocument.Parse(await File.ReadAllTextAsync(file));
        var timings = lifecycle.RootElement.GetProperty("invocations").EnumerateArray().ToArray();
        Assert.That(timings.Select(row => row.GetProperty("identity").GetString()), Is.EquivalentTo(new[]
        {
            "Atf.Lifecycle.Probes.SuccessProbe#Success", "Atf.Lifecycle.Probes.SkipProbe#Skip"
        }));
        Assert.That(timings.All(row => row.GetProperty("releaseStatus").GetString() == "RELEASED"), Is.True);
    }
    [Test] public void FixtureParallelOverrideFailsBeforeAllocation() { var failure = Assert.Throws<InvalidOperationException>(() => BaseUiTest.RequireSequential(typeof(ParallelFixture))); Assert.That(failure!.Message, Does.Contain("sequential")); }
    [Test] public void MethodParallelOverrideCannotBypassSequentialFixtureAdmission() { Assert.Throws<InvalidOperationException>(() => BaseUiTest.RequireSequential(typeof(ParallelMethodFixture))); Assert.DoesNotThrow(() => BaseUiTest.RequireSequential(typeof(SequentialFixture))); }
    [Test] public async Task CleanupOnlyFailureOrEmptyBodyCannotProduceNativeSuccess() { foreach (var name in new[] { "CleanupProbe", "EmptyProbe" }) { var result = await Execute(name); Assert.That(result.Exit, Is.Not.Zero); Assert.That(result.Result, Is.EqualTo("Failed")); Assert.That(result.Closed, Is.EqualTo(1)); } }
    [Test]
    public async Task SetupFailureKeepsBodyUnexecutedAndDoesNotPublishSuccess()
    {
        var failed = await Execute("SetupFailureProbe");
        var skip = await Execute("SetupSkipProbe");
        Assert.That(failed.Exit, Is.Not.Zero);
        Assert.That(failed.Xml, Does.Contain("Original setup rejection"));
        Assert.That(failed.Xml, Does.Not.Contain("BODY-WAS-EXECUTED"));
        Assert.That(failed.Closed, Is.Zero);
        Assert.That(skip.Exit, Is.Not.Zero);
        Assert.That(skip.Result, Is.EqualTo("Failed"));
        Assert.That(skip.Xml, Does.Contain("Setup requested an invalid skip"));
        Assert.That(skip.Xml, Does.Not.Contain("BODY-WAS-EXECUTED"));
        Assert.That(skip.Closed, Is.EqualTo(1));
        await CheckTiming(failed, "SetupFailureProbe#NeverExecuted", "NOT_ACQUIRED");
        await CheckTiming(skip, "SetupSkipProbe#NeverExecuted", "RELEASED");
    }
    [Test]
    public async Task DiagnosticPublicationFailureStillReleasesBrowserAndKeepsBodyFailure()
    {
        var result = await Execute("DiagnosticPublicationProbe");
        Assert.That(result.Exit, Is.Not.Zero);
        Assert.That(result.Result, Is.EqualTo("Failed"));
        Assert.That(result.Xml, Does.Contain("Original business rejection"));
        Assert.That(result.Xml, Does.Contain("Injected diagnostic publication failure"));
        Assert.That(result.Closed, Is.EqualTo(1), "CLEANUP-OWNER: Repair hint: diagnostic publication must not gate browser release");
    }
    [Test]
    public async Task CleanupPublicationFailureStillReleasesBrowserAndRejectsSuccess()
    {
        var result = await Execute("CleanupPublicationProbe");
        Assert.That(result.Exit, Is.Not.Zero);
        Assert.That(result.Result, Is.EqualTo("Failed"));
        Assert.That(result.Xml, Does.Contain("Injected cleanup publication failure"));
        Assert.That(result.Closed, Is.EqualTo(1), "CLEANUP-OWNER: Repair hint: release the browser even when the report phase cannot start");
    }

    [Test]
    public async Task DeferredReleaseRejectsAnOtherwisePassingInvocation()
    {
        var result = await Execute("DeferredReleaseProbe");
        Assert.That(result.Exit, Is.Not.Zero);
        Assert.That(result.Result, Is.EqualTo("Failed"));
        Assert.That(result.Xml, Does.Contain("Browser release is waiting for an active operation"));
        Assert.That(result.Closed, Is.EqualTo(1));
        await CheckTiming(result, "DeferredReleaseProbe#LeaveAReadActive", "DEFERRED");
    }

    [Test]
    public async Task BlockedReadinessKeepsOneNativeFailureAndReleasesOnlyAfterTheReadEnds()
    {
        var result = await Execute("BlockedReadinessProbe", "2");
        Assert.That(result.Exit, Is.Not.Zero);
        Assert.That(result.Result, Is.EqualTo("Failed"));
        Assert.That(result.Xml, Does.Contain("Blocked component read: required observation exceeded the configured budget"));
        Assert.That(result.Closed, Is.EqualTo(1));
        Assert.That(File.Exists(Path.Combine(result.Directory, "read-drained.txt")), Is.True);

        var path = Directory.GetFiles(result.Directory, "audit.json", SearchOption.AllDirectories).Single();
        using var audit = JsonDocument.Parse(await File.ReadAllTextAsync(path));
        var events = audit.RootElement.GetProperty("cases").EnumerateArray().Single().GetProperty("events");
        var failure = events.EnumerateArray().Single(row => row.GetProperty("kind").GetString() == "FAILURE");
        Assert.That(failure.GetProperty("title").GetString(), Is.EqualTo("Blocked component read"));
        Assert.That(failure.GetProperty("screenshotSha256").GetString(), Is.Empty);
        Assert.That(failure.GetProperty("comparisons").EnumerateArray().Single().GetProperty("actual").GetString(),
            Does.Contain("browser release waits for active read"));
    }

    private static async Task CheckTiming(ProbeResult result, string identity, string release)
    {
        var file = Directory.GetFiles(result.Directory, "lifecycle.json", SearchOption.AllDirectories).Single();
        using var document = JsonDocument.Parse(await File.ReadAllTextAsync(file));
        var run = document.RootElement;
        var row = run.GetProperty("invocations").EnumerateArray().Single();
        Assert.That(run.GetProperty("schemaVersion").GetInt32(), Is.EqualTo(2));
        Assert.That(run.GetProperty("reportOpenMillis").GetDouble(), Is.GreaterThanOrEqualTo(0));
        Assert.That(run.GetProperty("reportCloseMillis").GetDouble(), Is.GreaterThanOrEqualTo(0));
        Assert.That(row.GetProperty("identity").GetString(), Is.EqualTo("Atf.Lifecycle.Probes." + identity));
        Assert.That(row.GetProperty("releaseStatus").GetString(), Is.EqualTo(release));
        foreach (var phase in new[] { "acquireMillis", "prepareMillis", "releaseMillis" })
            Assert.That(row.GetProperty(phase).GetDouble(), Is.GreaterThanOrEqualTo(0));
    }

    private sealed record ProbeResult(int Exit, string Result, string Xml, int Closed, string Directory);
    private static async Task<ProbeResult> Execute(string fixture, string? timeout = null, string? additionalFixture = null)
    {
        var root = RunConfiguration.FindRoot(); var directory = Path.Combine(root, "artifacts/test-results/lifecycle", Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory);
        var configuration = typeof(LifecycleTests).Assembly.Location.Contains(Path.DirectorySeparatorChar + "Release" + Path.DirectorySeparatorChar, StringComparison.Ordinal) ? "Release" : "Debug";
        var probe = Path.Combine(root, "atf-nunit/src/test/Lifecycle.Probes/bin", configuration, "net10.0/Lifecycle.Probes.dll"); var output = Path.Combine(directory, "native.xml");
        var executable = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet"; var start = new ProcessStartInfo(executable) { WorkingDirectory = root, UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
        var fixtures = "Atf.Lifecycle.Probes." + fixture;
        if (additionalFixture is not null) fixtures += ",Atf.Lifecycle.Probes." + additionalFixture;
        foreach (var arg in new[] { probe, "--test=" + fixtures, "--result=" + output, "--workers=0", "--noheader" }) start.ArgumentList.Add(arg);
        start.Environment["ATF_PROJECT_ROOT"] = root; start.Environment["ATF_REPORTS_DIRECTORY"] = directory; start.Environment["ATF_APP_BASE_URL"] = "https://component.example.invalid";
        if (timeout is not null) start.Environment["ATF_UI_TIMEOUT_SECONDS"] = timeout;
        using var process = Process.Start(start)!; var stdout = process.StandardOutput.ReadToEndAsync(); var stderr = process.StandardError.ReadToEndAsync(); using var deadline = new CancellationTokenSource(TimeSpan.FromMinutes(3));
        try { await process.WaitForExitAsync(deadline.Token); } catch { process.Kill(true); throw; }
        await File.WriteAllTextAsync(Path.Combine(directory, "stdout.log"), await stdout); await File.WriteAllTextAsync(Path.Combine(directory, "stderr.log"), await stderr);
        Assert.That(File.Exists(output), Is.True, "The actual NUnit runner must execute and publish its native XML"); var xml = await File.ReadAllTextAsync(output); var parsed = XDocument.Parse(xml); var cases = parsed.Descendants("test-case").ToArray(); Assert.That(cases, Has.Length.EqualTo(additionalFixture is null ? 1 : 2)); Assert.That(Directory.GetFiles(directory, Atf.Reporting.ReportRun.FileName, SearchOption.AllDirectories), Has.Length.EqualTo(1));
        return new(process.ExitCode, (string)cases[0].Attribute("result")!, xml, File.Exists(Path.Combine(directory, "closed.txt")) ? File.ReadAllLines(Path.Combine(directory, "closed.txt")).Length : 0, directory);
    }
    [Parallelizable] private sealed class ParallelFixture;
    private sealed class ParallelMethodFixture { [Parallelizable] public void Example() { } }
    private sealed class SequentialFixture : BaseUiTest
    {
        protected override Task<Atf.UI.IUiEngine> OpenEngineAsync(RunConfiguration configuration) => throw new Exception("Admission cannot allocate a browser");
    }
}
