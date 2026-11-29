using Atf.Core;
using System.Diagnostics;
using System.Runtime.ExceptionServices;
namespace Atf.UI;

public sealed class BusinessComparisonException(string message) : Exception(message);
/// <summary>Observe once and publish the caller's independent business verdict.</summary>
public sealed class UiActions
{
    private readonly IUiEngine engine;
    private readonly IUiAuditSink sink;
    private readonly TimeSpan timeout;
    public UiActions(IUiEngine engine, IUiAuditSink sink, TimeSpan timeout)
    {
        this.engine = engine ?? throw new ArgumentNullException(nameof(engine));
        this.sink = sink ?? throw new ArgumentNullException(nameof(sink));
        this.timeout = timeout > TimeSpan.Zero ? timeout : throw new ArgumentException("UI timeout must be positive");
    }
    public Task OpenAsync(Uri url) => ActionAsync("Open page", url.ToString(), async () => { await engine.NavigateAsync(url); return true; });
    public Task ClickAsync(string title, string css) => ActionAsync(title, css, async () => { await engine.ClickAsync(css); return true; });
    public Task FillAsync(string title, string css, string value) => ActionAsync(title, css, async () => { await engine.FillAsync(css, value); return true; });
    public Task<string> ReadTextAsync(string title, string css) => ActionAsync(title, css, () => engine.TextAsync(css));
    public Task ExpectNonBlankAsync(string title, string? actual) => ValidateAsync(Comparison.NonBlank(title, actual), "observed text", Stopwatch.GetTimestamp());
    public async Task ExpectTextAsync(string title, string css, string expected)
    {
        var started = Stopwatch.GetTimestamp(); string actual;
        try { actual = await engine.TextAsync(css); } catch (Exception failure) { await FailureAsync(title, css, started, failure); throw; }
        await ValidateAsync(Comparison.Text(title, expected, actual), css, started);
    }
    public async Task ExpectPathPrefixAsync(string title, string prefix)
    {
        if (timeout <= TimeSpan.Zero) throw new ArgumentException("UI timeout must be positive");
        var started = Stopwatch.GetTimestamp(); string actual;
        try
        {
            do { actual = (await engine.CurrentUrlAsync()).AbsolutePath; if (actual.StartsWith(prefix, StringComparison.Ordinal) || Stopwatch.GetElapsedTime(started) >= timeout) break; await Task.Delay(TimeSpan.FromMilliseconds(Math.Min(50, Math.Max(1, (timeout - Stopwatch.GetElapsedTime(started)).TotalMilliseconds)))); } while (true);
        }
        catch (Exception failure) { await FailureAsync(title, "page URL", started, failure); throw; }
        await ValidateAsync(new(title, "path starts with " + prefix, actual, actual.StartsWith(prefix, StringComparison.Ordinal)), "page URL", started);
    }
    private async Task<T> ActionAsync<T>(string title, string target, Func<Task<T>> operation)
    {
        var started = Stopwatch.GetTimestamp(); T value;
        try { value = await operation(); } catch (Exception failure) { await FailureAsync(title, target, started, failure); throw; }
        await sink.AcceptAsync(new(AuditKind.ACTION, title, target, [], null, Nanos(started), null)); return value;
    }
    private async Task ValidateAsync(Comparison comparison, string target, long started)
    {
        Exception? rejected = comparison.Passed ? null : new BusinessComparisonException(comparison.Name + ": expected [" + comparison.Expected + "] but observed [" + comparison.Actual + "]");
        var image = await CaptureAsync(rejected);
        await EmitAsync(new(AuditKind.VALIDATION, comparison.Name, target, [comparison], image, Nanos(started), rejected), rejected);
        if (rejected != null) ExceptionDispatchInfo.Capture(rejected).Throw();
    }
    private async Task FailureAsync(string title, string target, long started, Exception primary) => await EmitAsync(new(AuditKind.FAILURE, title, target, [], await CaptureAsync(primary), Nanos(started), primary), primary);
    private async Task<byte[]> CaptureAsync(Exception? primary) { try { return await engine.ScreenshotAsync(); } catch (Exception next) { if (primary == null) throw; FailurePreservation.Suppress(primary, next); return []; } }
    private async Task EmitAsync(UiAuditEvent observation, Exception? primary) { try { await sink.AcceptAsync(observation); } catch (Exception next) { if (primary == null) throw; FailurePreservation.Suppress(primary, next); } }
    private static long Nanos(long started) => (long)(Stopwatch.GetElapsedTime(started).TotalMilliseconds * 1_000_000);
}
