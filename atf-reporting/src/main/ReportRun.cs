using Atf.Core;
namespace Atf.Reporting;

public sealed class ReportRun : IAsyncDisposable
{
    public const string FileName = "extent-report.html";
    private readonly JavaReportTransport transport;
    private readonly string projectRoot;
    private readonly object lifecycle = new();
    private ReportCase? active;
    private bool closed;
    private Task? disposal;
    public string Path { get; }
    public string RunId => System.IO.Path.GetFileName(System.IO.Path.GetDirectoryName(Path))!;
    public string AuditPath => System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Path)!, "audit.json");
    private ReportRun(JavaReportTransport transport, string path, string projectRoot) { this.transport = transport; Path = path; this.projectRoot = projectRoot; }
    public static async Task<ReportRun> OpenAsync(RunConfiguration configuration, string suite)
    {
        var transport = await JavaReportTransport.StartAsync(configuration.ProjectRoot);
        try
        {
            var opened = await transport.SendAsync("open", new { root = configuration.ProjectRoot, engine = configuration.Engine.ToString().ToLowerInvariant(), headless = configuration.Headless, timeoutNanos = configuration.Timeout.Ticks * 100, width = configuration.Width, height = configuration.Height, baseUrl = configuration.BaseUrl.ToString(), directory = configuration.ReportDirectory, suite });
            return new(transport, opened.GetProperty("path").GetString()!, configuration.ProjectRoot);
        }
        catch (Exception primary) { try { await transport.DisposeAsync(); } catch (Exception next) { FailurePreservation.Suppress(primary, next); } throw; }
    }
    public async Task<ReportCase> OpenCaseAsync(string testClass, string testPackage, string title, string? method = null)
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref closed), this);
        if (active?.Finished == false) throw new InvalidOperationException("Finish the active invocation before starting another");
        await transport.SendAsync("case", new { testClass, testPackage, title, method });
        active = new(transport); return active;
    }
    public async Task FlushAsync()
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref closed), this);
        _ = await transport.SendAsync("flush", new { });
    }
    public Task<System.Text.Json.JsonElement> InspectCandidateAsync(string path)
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref closed), this);
        return transport.SendAsync("audit", new { path = System.IO.Path.GetFullPath(path, projectRoot) });
    }
    public ValueTask DisposeAsync()
    {
        lock (lifecycle)
        {
            if (disposal == null) { Volatile.Write(ref closed, true); disposal = ReleaseAsync(); }
            return new ValueTask(disposal);
        }
    }
    private async Task ReleaseAsync()
    {
        Exception? primary = null;
        try { if (active?.Finished == false) await active.DisposeAsync(); await transport.SendAsync("close", new { }); } catch (Exception next) { primary = next; }
        try { await transport.DisposeAsync(); } catch (Exception next) { if (primary == null) primary = next; else FailurePreservation.Suppress(primary, next); }
        if (primary != null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(primary).Throw();
    }
}
public sealed class ReportCase : IReportCase
{
    private readonly JavaReportTransport transport;
    private bool cleanup;
    private Outcome finalOutcome;
    public bool Finished { get; private set; }
    internal ReportCase(JavaReportTransport transport) { this.transport = transport; }
    public async Task ReadyAsync(string browser) => _ = await transport.SendAsync("ready", new { browser });
    public async Task BeginPreparationAsync(string browser) => _ = await transport.SendAsync("begin-preparation", new { browser });
    public async Task CompletePreparationAsync() => _ = await transport.SendAsync("complete-preparation", new { });
    public async Task AcceptAsync(UiAuditEvent observation) => _ = await transport.SendAsync("event", new
    {
        kind = observation.Kind.ToString(),
        title = observation.Title,
        target = observation.Target,
        comparisons = observation.Comparisons.Select(PublishComparison),
        exchanges = observation.Exchanges.Select(validation => new
        {
            comparisons = validation.Comparisons.Select(PublishComparison),
            method = validation.Exchange.Method,
            url = validation.Exchange.Url.OriginalString,
            status = validation.Exchange.Status,
            requestJson = validation.Exchange.RequestJson,
            responseJson = validation.Exchange.ResponseJson,
            contentType = validation.Exchange.ContentType,
            elapsedNanos = validation.Exchange.ElapsedNanos,
            sequence = validation.Exchange.Sequence
        }),
        screenshot = Convert.ToBase64String(observation.Screenshot),
        elapsedNanos = observation.ElapsedNanos,
        failure = observation.Failure?.ToString()
    });

    private static object PublishComparison(Comparison row) => new
        { name = row.Name, expected = row.Expected, actual = row.Actual, passed = row.Passed };
    public async Task FailureAsync(string title, Exception cause, byte[]? screenshot = null) => _ = await transport.SendAsync("failure", new { title, failure = cause.ToString(), screenshot = Convert.ToBase64String(screenshot ?? []) });
    public async Task SkippedAsync(string reason) => _ = await transport.SendAsync("skip", new { reason });
    public async Task BeginCleanupAsync(Outcome outcome) { await transport.SendAsync("cleanup", new { outcome = outcome.ToString() }); cleanup = true; }
    public async Task ReleasedAsync(string browser) => _ = await transport.SendAsync("released", new { browser });
    public async Task<Outcome> FinishAsync(Outcome requested)
    {
        if (Finished) return finalOutcome;
        var response = await transport.SendAsync("finish", new { outcome = requested.ToString() });
        finalOutcome = Enum.Parse<Outcome>(response.GetProperty("outcome").GetString()!); Finished = true; return finalOutcome;
    }
    public async ValueTask DisposeAsync()
    {
        if (Finished) return;
        await FailureAsync("Invocation was not completed", new InvalidOperationException("A report case must receive its terminal outcome"));
        if (!cleanup) await BeginCleanupAsync(Outcome.FAIL);
        await FinishAsync(Outcome.FAIL);
    }
}
