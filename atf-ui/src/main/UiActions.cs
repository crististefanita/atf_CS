using Atf.Core;
using Atf.Api;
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
    public Task SelectAsync(string title, string selector, string label) =>
        ActionAsync(title, selector, async () => { await engine.SelectAsync(selector, label); return true; });

    public Task<ElementState> ObserveAsync(string selector) => engine.ObserveAsync(selector);
    public Task CaptureTrafficAsync(Uri origin) => engine.CaptureTrafficAsync(origin);
    public Task<long> TrafficMarkerAsync() => engine.TrafficMarkerAsync();
    public Task<IReadOnlyList<NetworkExchange>> TrafficSinceAsync(long marker) => engine.TrafficSinceAsync(marker);
    public Task<IReadOnlyList<TrafficJournal.Diagnostic>> TrafficDiagnosticsSinceAsync(long marker) =>
        engine.TrafficDiagnosticsSinceAsync(marker);

    public Task<T> AwaitAsync<T>(string title, string target, Func<Task<T>> observation, Func<T, bool> condition) =>
        AwaitAsync(title, target, "readiness condition is satisfied", observation, condition);

    public async Task<T> AwaitAsync<T>(string title, string target, string expected, Func<Task<T>> observation,
        Func<T, bool> condition)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(expected);
        ArgumentNullException.ThrowIfNull(observation);
        ArgumentNullException.ThrowIfNull(condition);
        var started = Stopwatch.GetTimestamp();
        T? latest = default;
        var observed = false;
        try
        {
            do
            {
                latest = await observation();
                observed = true;
                if (condition(latest)) return latest;
                var remaining = timeout - Stopwatch.GetElapsedTime(started);
                if (remaining <= TimeSpan.Zero) break;
                await Task.Delay(TimeSpan.FromMilliseconds(Math.Min(remaining.TotalMilliseconds, 50)));
            } while (Stopwatch.GetElapsedTime(started) < timeout);

            throw new BusinessComparisonException(title + ": required observation exceeded the configured budget.");
        }
        catch (Exception failure)
        {
            var elapsed = Stopwatch.GetElapsedTime(started);
            var actual = observed ? Summarize(latest) : "no observation returned";
            var details = $"{actual} · {(long)elapsed.TotalMilliseconds} ms elapsed / {(long)timeout.TotalMilliseconds} ms budget";
            var diagnosis = new Comparison("Readiness condition", expected, details, false);
            await EmitAsync(new(AuditKind.FAILURE, title, target, [diagnosis], await CaptureAsync(failure),
                Nanos(started), failure), failure);
            throw;
        }
    }

    public async Task CheckpointAsync(string title, string target, IReadOnlyList<Comparison> comparisons,
        IReadOnlyList<NetworkValidation>? exchanges = null)
    {
        ArgumentNullException.ThrowIfNull(comparisons);
        if (comparisons.Count == 0) throw new ArgumentException("A checkpoint requires explicit comparisons.", nameof(comparisons));
        var started = Stopwatch.GetTimestamp();
        var network = exchanges?.ToArray() ?? [];
        var rows = comparisons.ToArray();
        var rejected = rows.Concat(network.SelectMany(validation => validation.Comparisons))
            .FirstOrDefault(comparison => !comparison.Passed);
        var failure = rejected is null ? null : Rejected(rejected);
        await EmitAsync(new(AuditKind.VALIDATION, title, target, rows, await CaptureAsync(failure),
            Nanos(started), failure, network), failure);
        if (failure is not null) throw failure;
    }

    public Task ExpectNonBlankAsync(string title, string? actual) => ValidateAsync(Comparison.NonBlank(title, actual), "observed text", Stopwatch.GetTimestamp());
    public async Task ExpectTextAsync(string title, string css, string expected)
    {
        var started = Stopwatch.GetTimestamp(); string actual;
        try { actual = await engine.TextAsync(css); } catch (Exception failure) { await FailureAsync(title, css, started, failure); throw; }
        await ValidateAsync(Comparison.Text(title, expected, actual), css, started);
    }
    public async Task ExpectPathPrefixAsync(string title, string prefix)
    {
        var started = Stopwatch.GetTimestamp();
        var expected = "path starts with " + prefix;
        var actual = await AwaitAsync(title, "page URL", expected, async () => (await engine.CurrentUrlAsync()).AbsolutePath,
            path => path.StartsWith(prefix, StringComparison.Ordinal));
        await ValidateAsync(new(title, expected, actual, actual.StartsWith(prefix, StringComparison.Ordinal)), "page URL", started);
    }
    private async Task<T> ActionAsync<T>(string title, string target, Func<Task<T>> operation)
    {
        var started = Stopwatch.GetTimestamp(); T value;
        try { value = await operation(); } catch (Exception failure) { await FailureAsync(title, target, started, failure); throw; }
        await sink.AcceptAsync(new(AuditKind.ACTION, title, target, [], null, Nanos(started), null)); return value;
    }
    private async Task ValidateAsync(Comparison comparison, string target, long started)
    {
        Exception? rejected = comparison.Passed ? null : Rejected(comparison);
        var image = await CaptureAsync(rejected);
        await EmitAsync(new(AuditKind.VALIDATION, comparison.Name, target, [comparison], image, Nanos(started), rejected), rejected);
        if (rejected != null) ExceptionDispatchInfo.Capture(rejected).Throw();
    }
    private async Task FailureAsync(string title, string target, long started, Exception primary) => await EmitAsync(new(AuditKind.FAILURE, title, target, [], await CaptureAsync(primary), Nanos(started), primary), primary);
    private async Task<byte[]> CaptureAsync(Exception? primary) { try { return await sink.CaptureAsync(engine.ScreenshotAsync); } catch (Exception next) { if (primary == null) throw; FailurePreservation.Suppress(primary, next); return []; } }
    private async Task EmitAsync(UiAuditEvent observation, Exception? primary) { try { await sink.AcceptAsync(observation); } catch (Exception next) { if (primary == null) throw; FailurePreservation.Suppress(primary, next); } }
    private static long Nanos(long started) => (long)(Stopwatch.GetElapsedTime(started).TotalMilliseconds * 1_000_000);

    private static BusinessComparisonException Rejected(Comparison comparison) =>
        new(comparison.Name + ": expected [" + comparison.Expected + "] but observed [" + comparison.Actual + "]");

    private static string Summarize<T>(T? value) => value switch
    {
        ElementState state => $"matches={state.Count}, visible={state.Visible}, enabled={state.Enabled}, text present={!string.IsNullOrWhiteSpace(state.Text)}",
        bool condition => $"condition={condition}",
        System.Collections.ICollection rows => $"observed entries={rows.Count}",
        null => "observation returned no value",
        _ => "observation returned a value"
    };
}
