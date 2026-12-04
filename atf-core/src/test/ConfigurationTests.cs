using Atf.Core;
namespace Atf.Core.Checks;

[NonParallelizable]
public sealed class ConfigurationTests
{
    private static Dictionary<string, string> Settings() => new() { ["ui.engine"] = "playwright", ["ui.headless"] = "true", ["ui.timeout.seconds"] = "20", ["ui.viewport.width"] = "1440", ["ui.viewport.height"] = "900", ["app.base.url"] = "https://example.invalid", ["reports.directory"] = "artifacts/runs" };
    [Test]
    public void EngineAndPathsAreCapturedWithoutAllocatingResources()
    {
        var values = Settings(); values["ui.engine"] = " SELENIUM "; var root = Path.GetFullPath("portable source Ω"); var configuration = RunConfiguration.From(root, values); values["ui.engine"] = "playwright";
        Assert.That(configuration.Engine, Is.EqualTo(Engine.Selenium)); Assert.That(configuration.ReportDirectory, Is.EqualTo(Path.Combine(root, "artifacts", "runs"))); Assert.That(configuration.Timeout.TotalSeconds, Is.EqualTo(20));
    }
    [Test]
    public void MalformedConfigurationNamesItsOwnedBoundary()
    {
        foreach (var row in new[] { ("ui.engine", "edge"), ("ui.headless", "yes"), ("ui.timeout.seconds", "0"), ("ui.viewport.width", "12"), ("reports.directory", "../escape"), ("app.base.url", "file:///local"), ("app.base.url", "https://invalid host.example"), ("ui.unrecognized", "value") })
        {
            var values = Settings(); values[row.Item1] = row.Item2; var failure = Assert.Throws<ArgumentException>(() => RunConfiguration.From(".", values)); Assert.That(failure!.Message, Does.Contain(row.Item1));
        }
    }
    [Test]
    public void DirectConstructionCannotBypassUrlAndOutputAdmission()
    {
        foreach (var url in new[] { new Uri("file:///local"), new Uri("https://user:password@example.invalid"), new Uri("relative", UriKind.Relative) }) Assert.Throws<ArgumentException>(() => new RunConfiguration(".", Engine.Playwright, true, TimeSpan.FromSeconds(1), 800, 600, url, null, null, "reports"));
        Assert.Throws<ArgumentException>(() => new RunConfiguration(".", Engine.Playwright, true, TimeSpan.FromSeconds(1), 800, 600, new Uri("https://example.invalid"), null, null, "../escape"));
    }
    [Test]
    public void DirectRelativePathsUseCapturedRootAndRejectMissingBinaries()
    {
        var root = Directory.CreateTempSubdirectory("atf-root-").FullName;
        try { File.WriteAllText(Path.Combine(root, "browser.bin"), "component file, never executed"); var configuration = new RunConfiguration(root, Engine.Playwright, true, TimeSpan.FromSeconds(1), 800, 600, new Uri("https://example.invalid"), "browser.bin", null, "reports/current"); Assert.That(configuration.BrowserBinary, Is.EqualTo(Path.Combine(root, "browser.bin"))); Assert.That(configuration.ReportDirectory, Is.EqualTo(Path.Combine(root, "reports", "current"))); Assert.Throws<ArgumentException>(() => new RunConfiguration(root, Engine.Selenium, true, TimeSpan.FromSeconds(1), 800, 600, new Uri("https://example.invalid"), null, "missing-driver.bin", "reports")); }
        finally { Directory.Delete(root, true); }
    }
    [Test]
    public void ComparisonsRetainFullValuesAndIndependentNegativeResults()
    {
        var full = string.Concat(Enumerable.Repeat("detail ", 100)); Assert.That(Comparison.Text("Full", full, full).Actual, Is.EqualTo(full)); Assert.That(Comparison.Text("Mismatch", "required", "observed").Passed, Is.False); Assert.That(Comparison.NonBlank("Absent", " ").Passed, Is.False); Assert.That(Comparison.NonBlank("Present", "value").Passed, Is.True);
    }
    [Test]
    public void CleanupClosesEveryResourceAndPreservesFirstCause()
    {
        var primary = new InvalidOperationException("first close"); var secondary = new ArgumentException("second close"); bool closed = false;
        var observed = Assert.ThrowsAsync<InvalidOperationException>(async () => await FailurePreservation.CloseAllAsync(new Resource(() => throw primary), new Resource(() => throw secondary), new Resource(() => closed = true)));
        Assert.That(observed, Is.SameAs(primary)); Assert.That(((List<Exception>)primary.Data["Atf.Suppressed"]!)[0], Is.SameAs(secondary)); Assert.That(closed, Is.True);
    }
    [Test]
    public void AuditEventsDoNotRetainMutableImagesOrComparisonLists()
    {
        var rows = new List<Comparison> { Comparison.Text("Name", "a", "a") }; byte[] image = [1, 2, 3]; var observation = new UiAuditEvent(AuditKind.VALIDATION, "Name", "target", rows, image, 1, null); rows.Clear(); image[0] = 9; var copy = observation.Screenshot; copy[0] = 8;
        Assert.That(observation.Comparisons, Has.Count.EqualTo(1)); Assert.That(observation.Screenshot[0], Is.EqualTo(1)); Assert.Throws<ArgumentException>(() => new UiAuditEvent(AuditKind.ACTION, "Action", "target", observation.Comparisons, null, 0, null));
    }
    [Test]
    public void BlankRootOverridesUseDiscoveryAndPaddedExplicitRootsAreCaptured()
    {
        var root = RunConfiguration.FindRoot();
        var previous = Environment.GetEnvironmentVariable("ATF_PROJECT_ROOT");
        try
        {
            Environment.SetEnvironmentVariable("ATF_PROJECT_ROOT", " \t ");
            var moduleSource = Path.Combine(root, "atf-core", "src", "main");
            Assert.That(Directory.Exists(moduleSource), Is.True);
            Assert.That(RunConfiguration.FindRoot(moduleSource), Is.EqualTo(root));
            Environment.SetEnvironmentVariable("ATF_PROJECT_ROOT", "  " + root + "  ");
            Assert.That(RunConfiguration.FindRoot(), Is.EqualTo(root));
        }
        finally { Environment.SetEnvironmentVariable("ATF_PROJECT_ROOT", previous); }
    }
    [Test]
    public async Task ExistingFailureRetainsAllSynchronousAndAsynchronousReleaseCauses()
    {
        var original = new InvalidOperationException("existing operation failure");
        var first = new ArgumentException("synchronous release failure");
        var second = new IOException("asynchronous release failure");
        var completed = false;
        await FailurePreservation.SuppressReleaseAsync(original,
            () => throw first,
            () => new ValueTask(Task.FromException(second)),
            () => { completed = true; return ValueTask.CompletedTask; });
        Assert.That(original.Message, Is.EqualTo("existing operation failure"));
        Assert.That(original.Data["Atf.Suppressed"], Is.EqualTo(new Exception[] { first, second }));
        Assert.That(completed, Is.True);
    }
    [Test]
    public void NullComparisonRowsAreRejectedAtTheAuditBoundary()
    {
        var failure = Assert.Throws<ArgumentException>(() => new UiAuditEvent(AuditKind.VALIDATION, "State", "#state", new Comparison[] { null! }, null, 0, null));
        Assert.That(failure!.Message, Does.Contain("comparison").IgnoreCase);
    }
    [Test]
    public void CompletedMechanicsAndFailureEventsCannotCarryContradictoryEvidence()
    {
        var cause = new InvalidOperationException("operation failed");
        Assert.Throws<ArgumentException>(() => new UiAuditEvent(AuditKind.ACTION, "Click", "#button", [], null, 0, cause), "AUDIT-KIND: Repair hint: a completed action cannot carry a failure");
        Assert.Throws<ArgumentException>(() => new UiAuditEvent(AuditKind.FAILURE, "Click", "#button", [], null, 0, null));
        Assert.Throws<ArgumentException>(() => new UiAuditEvent(AuditKind.FAILURE, "Click", "#button", [Comparison.Text("State", "one", "one")], null, 0, cause));
        Assert.DoesNotThrow(() => new UiAuditEvent(AuditKind.ACTION, "Click", "#button", [], null, 0, null));
        Assert.DoesNotThrow(() => new UiAuditEvent(AuditKind.FAILURE, "Click", "#button", [], null, 0, cause));
    }
    private sealed class Resource(Action close) : IAsyncDisposable { public ValueTask DisposeAsync() { close(); return ValueTask.CompletedTask; } }
}
