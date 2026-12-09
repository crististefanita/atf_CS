using System.Collections.Concurrent;
using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using Atf.Core;
using Atf.Reporting;
using NUnit.Framework;

namespace Atf.NUnit;

/// <summary>Derive an assembly-level SetUpFixture from this class to publish one report for the selection.</summary>
public abstract class UiReportSession
{
    private static readonly ConcurrentDictionary<Assembly, UiReportSession> Active = new();
    private readonly object gate = new();
    private Task<UiReportPublication>? publication;
    private bool registered;

    protected virtual string ReportTitle => "NUnit browser session";

    internal static Task<UiReportPublication>? Find(Assembly assembly) =>
        Active.TryGetValue(assembly, out var session) ? session.GetOrOpen() : null;

    private Task<UiReportPublication> GetOrOpen()
    {
        lock (gate) return publication ??= UiReportPublication.OpenAsync(ReportTitle);
    }

    [OneTimeSetUp]
    public void RegisterSession()
    {
        var assembly = GetType().Assembly;
        if (!Active.TryAdd(assembly, this))
            throw new InvalidOperationException("Register one NUnit browser report session per assembly");
        registered = true;
    }

    [OneTimeTearDown]
    public async Task CloseSessionReportAsync()
    {
        try
        {
            if (publication is { IsCompletedSuccessfully: true } current) await current.Result.CloseAsync();
        }
        finally
        {
            publication = null;
            if (registered) Active.TryRemove(GetType().Assembly, out _);
        }
    }
}

internal sealed class UiReportPublication(RunConfiguration configuration, ReportRun run, double openMillis)
{
    internal RunConfiguration Configuration { get; } = configuration;
    internal ReportRun Run { get; } = run;
    internal List<InvocationTiming> Invocations { get; } = [];

    internal static async Task<UiReportPublication> OpenAsync(string title)
    {
        var configuration = RunConfiguration.Load();
        var started = Stopwatch.GetTimestamp();
        var run = await ReportRun.OpenAsync(configuration, title);
        return new(configuration, run, Stopwatch.GetElapsedTime(started).TotalMilliseconds);
    }

    internal async Task CloseAsync()
    {
        var started = Stopwatch.GetTimestamp();
        await Run.DisposeAsync();
        var receipt = JsonSerializer.SerializeToUtf8Bytes(new
        {
            SchemaVersion = 2,
            Engine = Configuration.Engine.ToString().ToLowerInvariant(),
            Clock = "Stopwatch.GetTimestamp",
            ReportOpenMillis = openMillis,
            ReportCloseMillis = Stopwatch.GetElapsedTime(started).TotalMilliseconds,
            Invocations
        }, JsonSerializerOptions.Web);
        var lifecycle = Path.Combine(Path.GetDirectoryName(Run.Path)!, "lifecycle.json");
        await using (var file = File.Open(lifecycle, FileMode.CreateNew, FileAccess.Write))
            await file.WriteAsync(receipt);
        TestContext.AddTestAttachment(Run.Path, "Original Java Extent report");
        TestContext.AddTestAttachment(Run.AuditPath, "Source-authored browser audit");
        TestContext.AddTestAttachment(lifecycle, "NUnit lifecycle measurements");
    }
}

internal sealed record InvocationTiming(string Identity)
{
    public double AcquireMillis { get; set; }
    public double PrepareMillis { get; set; }
    public double ReleaseMillis { get; set; }
    public string ReleaseStatus { get; set; } = "NOT_ACQUIRED";
}
