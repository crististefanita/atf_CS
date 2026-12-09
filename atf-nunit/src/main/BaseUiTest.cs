using System.Diagnostics;
using System.Runtime.ExceptionServices;
using Atf.Core;
using Atf.Reporting;
using Atf.UI;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
namespace Atf.NUnit;

/// <summary>NUnit owns native outcomes; reporting cannot promote rejected evidence to success.</summary>
[NonParallelizable]
public abstract class BaseUiTest
{
    private UiReportPublication? publication;
    private bool ownsPublication;
    private IReportCase? report;
    private IUiEngine? engine;
    private UiActions? actions;
    private string? browserDescription;
    private InvocationTiming? timing;
    protected RunConfiguration Configuration { get; private set; } = null!;
    protected UiActions UI => actions ?? throw new InvalidOperationException("No active UI invocation; execute through NUnit");
    protected Uri BaseUrl => Configuration.BaseUrl;
    protected abstract Task<IUiEngine> OpenEngineAsync(RunConfiguration configuration);
    protected virtual Task PrepareScenarioAsync() => Task.CompletedTask;
    protected virtual IReportCase AdaptReportCase(ReportCase candidate) => candidate;
    public static void RequireSequential(Type fixture)
    {
        static bool EnablesParallel(IEnumerable<object> attributes) => attributes.OfType<ParallelizableAttribute>().Any(attribute => attribute.Scope != ParallelScope.None);
        if (EnablesParallel(fixture.GetCustomAttributes(typeof(ParallelizableAttribute), true)) || fixture.GetMethods().Any(m => EnablesParallel(m.GetCustomAttributes(typeof(ParallelizableAttribute), true))) || EnablesParallel(fixture.Assembly.GetCustomAttributes(typeof(ParallelizableAttribute), false)))
            throw new InvalidOperationException("UI lifecycle requires sequential NUnit execution; remove Parallelizable from assembly, fixture and test methods");
    }
    [OneTimeSetUp]
    public async Task OpenReportAsync()
    {
        RequireSequential(GetType());
        var shared = UiReportSession.Find(GetType().Assembly);
        ownsPublication = shared is null;
        publication = await (shared ?? UiReportPublication.OpenAsync(GetType().Name));
        Configuration = publication.Configuration;
    }
    [SetUp]
    public async Task AcquireBrowserAsync()
    {
        var test = TestContext.CurrentContext.Test;
        var run = publication!.Run;
        var title = test.Properties.Get("Description")?.ToString();
        TestContext.Out.WriteLine("ATF_REPORT_RUN " + run.RunId);
        if (Environment.GetEnvironmentVariable("ATF_SOURCE_INPUT_SHA256") is { Length: 64 } input && input.All(char.IsAsciiHexDigitLower))
            TestContext.Out.WriteLine("ATF_SOURCE_INPUTS " + input);
        report = AdaptReportCase(await run.OpenCaseAsync(GetType().Name, GetType().Namespace ?? "Atf",
            string.IsNullOrWhiteSpace(title) ? test.Name : title, test.MethodName ?? test.Name));
        timing = new($"{GetType().FullName}#{test.MethodName ?? test.Name}");
        publication.Invocations.Add(timing);
        var preparedBrowser = false;
        var started = Stopwatch.GetTimestamp();
        try
        {
            try { engine = await OpenEngineAsync(Configuration); }
            finally { timing.AcquireMillis = Elapsed(started); }
            preparedBrowser = true;
            started = Stopwatch.GetTimestamp();
            try
            {
                actions = new(engine, report, Configuration.Timeout);
                browserDescription = engine.Description;
                await report.BeginPreparationAsync(browserDescription);
                await PrepareScenarioAsync();
                await report.CompletePreparationAsync();
            }
            finally { timing.PrepareMillis = Elapsed(started); }
        }
        catch (Exception original)
        {
            var primary = original is IgnoreException
                ? new InvalidOperationException("Setup cannot skip the NUnit invocation", original) : original;
            var failure = preparedBrowser ? "Scenario preparation failed; test body was not executed" : "Browser setup failed; test body was not executed";
            if (!ReferenceEquals(actions?.ReportedReadinessDeadlineFailure, primary))
                try { await report.FailureAsync(failure, primary); } catch (Exception next) { FailurePreservation.Suppress(primary, next); }
            try { await report.BeginCleanupAsync(Outcome.FAIL); } catch (Exception next) { FailurePreservation.Suppress(primary, next); }
            if (engine is not null)
                try
                {
                    if (await ReleaseInvocationBrowserAsync())
                        await report.ReleasedAsync(browserDescription ?? "Browser");
                }
                catch (Exception next) { FailurePreservation.Suppress(primary, next); }
            try { await report.FinishAsync(Outcome.FAIL); } catch (Exception next) { FailurePreservation.Suppress(primary, next); }
            engine = null; actions = null; browserDescription = null; report = null; timing = null;
            ExceptionDispatchInfo.Capture(primary).Throw();
        }
    }
    [TearDown]
    public async Task ReleaseBrowserAsync()
    {
        if (report == null) return;
        var current = report;
        var native = TestContext.CurrentContext.Result;
        var body = native.Outcome.Status == TestStatus.Failed ? Outcome.FAIL : native.Outcome.Status == TestStatus.Skipped ? Outcome.SKIP : Outcome.PASS;
        Exception? secondary = null;
        void Preserve(Exception next)
        {
            if (secondary == null) secondary = next;
            else FailurePreservation.Suppress(secondary, next);
        }
        async Task Attempt(Func<Task> operation)
        {
            try { await operation(); }
            catch (Exception next) { Preserve(next); }
        }
        try
        {
            if (body == Outcome.SKIP) await Attempt(() => current.SkippedAsync(native.Message ?? "NUnit skipped the invocation"));
            if (body == Outcome.FAIL && !IsReportedDeadline(native.Message))
            {
                byte[]? image = null;
                try
                {
                    if (engine != null && actions?.CanCaptureBrowserEvidence != false)
                        image = await engine.ScreenshotAsync();
                }
                catch (Exception next) { Preserve(next); }
                await Attempt(() => current.FailureAsync("Test failure diagnostic", new InvalidOperationException(native.Message + "\n" + native.StackTrace), image));
            }
            await Attempt(() => current.BeginCleanupAsync(body));
            if (engine is not null)
            {
                try
                {
                    if (await ReleaseInvocationBrowserAsync())
                        await Attempt(() => current.ReleasedAsync(browserDescription ?? "Browser"));
                    else if (body != Outcome.FAIL)
                    {
                        var failure = new InvalidOperationException("Browser release is waiting for an active operation");
                        Preserve(failure);
                        await Attempt(() => current.FailureAsync("Browser cleanup is incomplete", failure));
                    }
                }
                catch (Exception next)
                {
                    Preserve(next);
                    await Attempt(() => current.FailureAsync("Browser cleanup failed", next));
                }
            }
            await Attempt(async () =>
            {
                var outcome = await current.FinishAsync(secondary == null ? body : Outcome.FAIL);
                if (outcome == Outcome.FAIL && body != Outcome.FAIL && secondary == null)
                    throw new AssertionException("The report contains a rejected or missing auditable comparison");
            });
        }
        finally
        {
            await Attempt(() => current.DisposeAsync().AsTask());
            report = null; engine = null; actions = null; browserDescription = null; timing = null;
        }
        if (secondary != null) ExceptionDispatchInfo.Capture(secondary).Throw();
    }

    private bool IsReportedDeadline(string? nativeMessage)
    {
        if (actions?.ReportedReadinessDeadlineFailure is not { } failure || nativeMessage is null) return false;
        var firstLine = nativeMessage.Split('\n', 2)[0].TrimEnd('\r');
        return firstLine == failure.Message || firstLine == failure.GetType().FullName + " : " + failure.Message;
    }

    private async Task<bool> ReleaseInvocationBrowserAsync()
    {
        var current = timing!;
        var started = Stopwatch.GetTimestamp();
        try
        {
            bool released = true;
            if (actions is not null) released = await actions.ReleaseBrowserAsync();
            else await engine!.DisposeAsync();
            current.ReleaseStatus = released ? "RELEASED" : "DEFERRED";
            return released;
        }
        catch
        {
            current.ReleaseStatus = "FAILED";
            throw;
        }
        finally { current.ReleaseMillis = Elapsed(started); }
    }

    [OneTimeTearDown]
    public async Task CloseReportAsync()
    {
        var current = publication;
        publication = null;
        if (ownsPublication && current is not null) await current.CloseAsync();
    }

    private static double Elapsed(long started) => Stopwatch.GetElapsedTime(started).TotalMilliseconds;
}
