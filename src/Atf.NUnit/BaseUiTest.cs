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
    private ReportRun? run;
    private ReportCase? report;
    private IUiEngine? engine;
    private UiActions? actions;
    protected RunConfiguration Configuration { get; private set; } = null!;
    protected UiActions UI => actions ?? throw new InvalidOperationException("No active UI invocation; execute through NUnit");
    protected Uri BaseUrl => Configuration.BaseUrl;
    protected abstract Task<IUiEngine> OpenEngineAsync(RunConfiguration configuration);
    public static void RequireSequential(Type fixture)
    {
        static bool EnablesParallel(IEnumerable<object> attributes) => attributes.OfType<ParallelizableAttribute>().Any(attribute => attribute.Scope != ParallelScope.None);
        if (EnablesParallel(fixture.GetCustomAttributes(typeof(ParallelizableAttribute), true)) || fixture.GetMethods().Any(m => EnablesParallel(m.GetCustomAttributes(typeof(ParallelizableAttribute), true))) || EnablesParallel(fixture.Assembly.GetCustomAttributes(typeof(ParallelizableAttribute), false)))
            throw new InvalidOperationException("UI lifecycle requires sequential NUnit execution; remove Parallelizable from assembly, fixture and test methods");
    }
    [OneTimeSetUp]
    public async Task OpenReportAsync()
    {
        RequireSequential(GetType()); Configuration = RunConfiguration.Load();
        run = await ReportRun.OpenAsync(Configuration, GetType().Name);
    }
    [SetUp]
    public async Task AcquireBrowserAsync()
    {
        var test = TestContext.CurrentContext.Test;
        var title = test.Properties.Get("Description")?.ToString();
        report = await run!.OpenCaseAsync(GetType().Name, GetType().Namespace ?? "Atf.Tests", string.IsNullOrWhiteSpace(title) ? test.Name : title);
        try
        {
            engine = await OpenEngineAsync(Configuration); actions = new(engine, report, Configuration.Timeout);
            await report.ReadyAsync(engine.Description);
        }
        catch (Exception primary)
        {
            try { await report.FailureAsync("Browser setup failed; test body was not executed", primary); await report.BeginCleanupAsync(Outcome.FAIL); } catch (Exception next) { FailurePreservation.Suppress(primary, next); }
            if (engine != null) try { await engine.DisposeAsync(); } catch (Exception next) { FailurePreservation.Suppress(primary, next); }
            try { await report.FinishAsync(Outcome.FAIL); } catch (Exception next) { FailurePreservation.Suppress(primary, next); }
            engine = null; actions = null; report = null; throw;
        }
    }
    [TearDown]
    public async Task ReleaseBrowserAsync()
    {
        if (report == null) return;
        var native = TestContext.CurrentContext.Result;
        var body = native.Outcome.Status == TestStatus.Failed ? Outcome.FAIL : native.Outcome.Status == TestStatus.Skipped ? Outcome.SKIP : Outcome.PASS;
        Exception? secondary = null;
        try
        {
            if (body == Outcome.SKIP) await report.SkippedAsync(native.Message ?? "NUnit skipped the invocation");
            if (body == Outcome.FAIL)
            {
                byte[]? image = null; try { if (engine != null) image = await engine.ScreenshotAsync(); } catch (Exception next) { secondary = next; }
                await report.FailureAsync("Test failure diagnostic", new InvalidOperationException(native.Message + "\n" + native.StackTrace), image);
            }
            await report.BeginCleanupAsync(body);
            if (engine != null) try { await engine.DisposeAsync(); } catch (Exception next) { if (secondary == null) secondary = next; else FailurePreservation.Suppress(secondary, next); await report.FailureAsync("Browser cleanup failed", next); }
            var outcome = await report.FinishAsync(secondary == null ? body : Outcome.FAIL);
            if (outcome == Outcome.FAIL && body != Outcome.FAIL && secondary == null) secondary = new AssertionException("The report contains a rejected or missing auditable comparison");
        }
        catch (Exception next) { if (secondary == null) secondary = next; else FailurePreservation.Suppress(secondary, next); }
        finally
        {
            try { await report.DisposeAsync(); } catch (Exception next) { if (secondary == null) secondary = next; else FailurePreservation.Suppress(secondary, next); }
            report = null; engine = null; actions = null;
        }
        if (secondary != null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(secondary).Throw();
    }
    [OneTimeTearDown]
    public async Task CloseReportAsync()
    {
        if (run == null) return;
        var path = run.Path; await run.DisposeAsync(); TestContext.AddTestAttachment(path, "Original Java Extent report"); run = null;
    }
}
