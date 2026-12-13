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
    private readonly TimeProvider clock;
    private readonly AsyncLocal<ObservationLease?> observationLease = new();
    private readonly object releaseGate = new();
    private readonly HashSet<Task> activeBrowserOperations = [];
    private ExpiredObservation? expiredObservation;
    private BusinessComparisonException? reportedReadinessDeadlineFailure;
    private Task<bool>? browserRelease;

    public UiActions(IUiEngine engine, IUiAuditSink sink, TimeSpan timeout) : this(engine, sink, timeout, TimeProvider.System) { }

    internal UiActions(IUiEngine engine, IUiAuditSink sink, TimeSpan timeout, TimeProvider clock)
    {
        this.engine = engine ?? throw new ArgumentNullException(nameof(engine));
        this.sink = sink ?? throw new ArgumentNullException(nameof(sink));
        this.timeout = timeout > TimeSpan.Zero ? timeout : throw new ArgumentException("UI timeout must be positive");
        this.clock = clock;
    }

    public BusinessComparisonException? ReportedReadinessDeadlineFailure => Volatile.Read(ref reportedReadinessDeadlineFailure);
    public bool CanCaptureBrowserEvidence
    {
        get
        {
            lock (releaseGate) return activeBrowserOperations.Count == 0
                && Volatile.Read(ref expiredObservation)?.Read is null && browserRelease is null;
        }
    }

    /// <summary>Returns true if release completed now, or false if ownership was handed off until an active read ends.</summary>
    public Task<bool> ReleaseBrowserAsync()
    {
        RequireOutsideObservation();
        lock (releaseGate) return browserRelease ??= ReleaseOwnedBrowserAsync();
    }

    public Task OpenAsync(Uri url) => ActionAsync("Open page", url.ToString(), async () => { await engine.NavigateAsync(url); return true; });
    public Task ClickAsync(string title, string css) => ActionAsync(title, css, async () => { await engine.ClickAsync(css); return true; });
    public Task FillAsync(string title, string css, string value) => ActionAsync(title, css, async () => { await engine.FillAsync(css, value); return true; });
    public Task<string> ReadTextAsync(string title, string css) => ActionAsync(title, css, () => engine.TextAsync(css));
    public Task SelectAsync(string title, string selector, string label) =>
        ActionAsync(title, selector, async () => { await engine.SelectAsync(selector, label); return true; });

    public Task<ElementState> ObserveAsync(string selector) => ReadEngineAsync(() => engine.ObserveAsync(selector));
    public Task CaptureTrafficAsync(Uri origin)
    {
        RequireBrowserAction();
        return TrackBrowserOperationAsync(async () => { await engine.CaptureTrafficAsync(origin); return true; });
    }
    public Task<long> TrafficMarkerAsync() => ReadEngineAsync(engine.TrafficMarkerAsync);
    public Task<IReadOnlyList<NetworkExchange>> TrafficSinceAsync(long marker) => ReadEngineAsync(() => engine.TrafficSinceAsync(marker));
    public Task<IReadOnlyList<TrafficJournal.Diagnostic>> TrafficDiagnosticsSinceAsync(long marker) =>
        ReadEngineAsync(() => engine.TrafficDiagnosticsSinceAsync(marker));

    public Task<T> AwaitAsync<T>(string title, string target, Func<Task<T>> observation, Func<T, bool> condition) =>
        AwaitAsync(title, target, "readiness condition is satisfied", observation, condition);

    public async Task<T> AwaitAsync<T>(string title, string target, string expected, Func<Task<T>> observation,
        Func<T, bool> condition)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(expected);
        ArgumentNullException.ThrowIfNull(observation);
        ArgumentNullException.ThrowIfNull(condition);
        RequireBrowserAction();
        Volatile.Write(ref expiredObservation, null);
        Volatile.Write(ref reportedReadinessDeadlineFailure, null);
        var started = clock.GetTimestamp();
        using var deadline = new CancellationTokenSource(timeout, clock);
        var signal = deadline.Token;
        Task<(T Value, bool Ready)>? poll = null;
        CompletedRead<T>? latest = null;

        string DescribeLatest() => Volatile.Read(ref latest) is { } completed
            ? Summarize(completed.Value)
            : "no observation returned";

        TimeSpan Remaining()
        {
            var remaining = timeout - clock.GetElapsedTime(started);
            if (signal.IsCancellationRequested || remaining <= TimeSpan.Zero) throw new OperationCanceledException(signal);
            return remaining;
        }

        var lease = new ObservationLease(signal, Remaining);
        try
        {
            while (true)
            {
                Remaining();
                poll = Task.Run(async () =>
                {
                    observationLease.Value = lease;
                    Remaining();
                    try
                    {
                        var value = await observation();
                        Remaining();
                        Volatile.Write(ref latest, new CompletedRead<T>(value));
                        var ready = condition(value);
                        Remaining();
                        return (value, ready);
                    }
                    catch
                    {
                        Remaining();
                        throw;
                    }
                }, signal);
                var result = await poll.WaitAsync(signal);
                var remaining = Remaining();
                if (result.Ready) return result.Value;
                await Task.Delay(TimeSpan.FromMilliseconds(Math.Min(remaining.TotalMilliseconds, 50)), clock, signal);
            }
        }
        catch (OperationCanceledException expired) when (expired.CancellationToken == signal)
        {
            var read = lease.Stop();
            if (poll is not null) _ = ObserveLateFaultAsync(poll);
            var failure = new BusinessComparisonException(title + ": required observation exceeded the configured budget.");
            Volatile.Write(ref expiredObservation, new ExpiredObservation(failure, read));
            if (await PublishReadinessFailureAsync(title, target, expected, started, DescribeLatest(),
                failure, [], read is { IsCompleted: false }))
                Volatile.Write(ref reportedReadinessDeadlineFailure, failure);
            throw failure;
        }
        catch (Exception failure)
        {
            await PublishReadinessFailureAsync(title, target, expected, started, DescribeLatest(),
                failure, await CaptureAsync(failure), false);
            throw;
        }
        finally { _ = lease.Stop(); }
    }

    public async Task CheckpointAsync(string title, string target, IReadOnlyList<Comparison> comparisons,
        IReadOnlyList<NetworkValidation>? exchanges = null)
    {
        RequireOutsideObservation();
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
        RequireBrowserAction();
        var started = Stopwatch.GetTimestamp(); string actual;
        try { actual = await TrackBrowserOperationAsync(() => engine.TextAsync(css)); } catch (Exception failure) { await FailureAsync(title, css, started, failure); throw; }
        await ValidateAsync(Comparison.Text(title, expected, actual), css, started);
    }
    public Task<Uri> CurrentUrlAsync() => ReadEngineAsync(engine.CurrentUrlAsync);

    public async Task ExpectPathPrefixAsync(string title, string prefix)
    {
        var started = Stopwatch.GetTimestamp();
        var expected = "path starts with " + prefix;
        var actual = await AwaitAsync(title, "page URL", expected, async () => (await ReadEngineAsync(engine.CurrentUrlAsync)).AbsolutePath,
            path => path.StartsWith(prefix, StringComparison.Ordinal));
        await ValidateAsync(new(title, expected, actual, actual.StartsWith(prefix, StringComparison.Ordinal)), "page URL", started);
    }
    private async Task<T> ActionAsync<T>(string title, string target, Func<Task<T>> operation)
    {
        RequireBrowserAction();
        var started = Stopwatch.GetTimestamp(); T value;
        try { value = await TrackBrowserOperationAsync(operation); } catch (Exception failure) { await FailureAsync(title, target, started, failure); throw; }
        await sink.AcceptAsync(new(AuditKind.ACTION, title, target, [], null, Nanos(started), null)); return value;
    }
    private async Task ValidateAsync(Comparison comparison, string target, long started)
    {
        RequireOutsideObservation();
        Exception? rejected = comparison.Passed ? null : Rejected(comparison);
        var image = await CaptureAsync(rejected);
        await EmitAsync(new(AuditKind.VALIDATION, comparison.Name, target, [comparison], image, Nanos(started), rejected), rejected);
        if (rejected != null) ExceptionDispatchInfo.Capture(rejected).Throw();
    }
    private async Task FailureAsync(string title, string target, long started, Exception primary) => await EmitAsync(new(AuditKind.FAILURE, title, target, [], await CaptureAsync(primary), Nanos(started), primary), primary);
    private async Task<byte[]> CaptureAsync(Exception? primary)
    {
        if (!CanCaptureBrowserEvidence) return [];
        try { RequireBrowserAction(); return await TrackBrowserOperationAsync(() => sink.CaptureAsync(engine.ScreenshotAsync)); }
        catch (Exception next) { if (primary == null) throw; FailurePreservation.Suppress(primary, next); return []; }
    }
    private async Task<bool> EmitAsync(UiAuditEvent observation, Exception? primary)
    {
        try { await sink.AcceptAsync(observation); return true; }
        catch (Exception next) { if (primary == null) throw; FailurePreservation.Suppress(primary, next); return false; }
    }
    private static long Nanos(long started) => (long)(Stopwatch.GetElapsedTime(started).TotalMilliseconds * 1_000_000);

    private async Task<bool> PublishReadinessFailureAsync(string title, string target, string expected, long started, string actual,
        Exception failure, byte[] image, bool activeRead)
    {
        var elapsed = clock.GetElapsedTime(started);
        var details = $"{actual} · {(long)elapsed.TotalMilliseconds} ms elapsed / {(long)timeout.TotalMilliseconds} ms budget";
        if (activeRead) details += " · browser release waits for active read";
        var diagnosis = new Comparison("Readiness condition", expected, details, false);
        return await EmitAsync(new(AuditKind.FAILURE, title, target, [diagnosis], image,
            (long)(elapsed.TotalMilliseconds * 1_000_000), failure), failure);
    }

    private Task<T> ReadEngineAsync<T>(Func<Task<T>> read)
    {
        if (observationLease.Value is { } lease) return lease.ReadAsync(() => TrackBrowserOperationAsync(read));
        RequireBrowserAction();
        return TrackBrowserOperationAsync(read);
    }

    private async Task<T> TrackBrowserOperationAsync<T>(Func<Task<T>> operation)
    {
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        lock (releaseGate)
        {
            RequireBrowserAvailable();
            activeBrowserOperations.Add(completion.Task);
        }
        try { return await operation(); }
        finally
        {
            lock (releaseGate)
            {
                activeBrowserOperations.Remove(completion.Task);
                completion.SetResult();
            }
        }
    }

    private void RequireBrowserAction()
    {
        RequireOutsideObservation();
        RequireBrowserAvailable();
    }

    private void RequireBrowserAvailable()
    {
        if (Volatile.Read(ref expiredObservation) is { Read: not null, Failure: var failure })
            throw new InvalidOperationException("The browser is unavailable after the readiness deadline.", failure);
        if (Volatile.Read(ref browserRelease) is not null)
            throw new ObjectDisposedException(nameof(UiActions));
    }

    private void RequireOutsideObservation()
    {
        if (observationLease.Value is not null)
            throw new InvalidOperationException("Readiness observations can only read browser state.");
    }

    private async Task<bool> ReleaseOwnedBrowserAsync()
    {
        var pending = activeBrowserOperations.ToList();
        if (Volatile.Read(ref expiredObservation)?.Read is { IsCompleted: false } read) pending.Add(read);
        if (pending.Count > 0)
        {
            _ = Task.Run(() => ReleaseWhenIdleAsync(Task.WhenAll(pending)));
            return false;
        }
        await engine.DisposeAsync();
        return true;
    }

    private async Task ReleaseWhenIdleAsync(Task read)
    {
        await read.ConfigureAwait(false);
        try { await engine.DisposeAsync(); }
        catch (Exception failure) { Trace.TraceWarning("Deferred browser release failed ({0}).", failure.GetType().Name); }
    }

    private static async Task ObserveLateFaultAsync(Task poll)
    {
        try { await poll.ConfigureAwait(false); }
        catch (Exception failure) { Trace.TraceInformation("Expired readiness observation ended with {0}.", failure.GetType().Name); }
    }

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

    private sealed record ExpiredObservation(BusinessComparisonException Failure, Task? Read);
    private sealed record CompletedRead<T>(T Value);

    private sealed class ObservationLease(CancellationToken signal, Func<TimeSpan> remaining)
    {
        private readonly object gate = new();
        private TaskCompletionSource? active;
        private bool stopped;

        public async Task<T> ReadAsync<T>(Func<Task<T>> read)
        {
            TaskCompletionSource completion;
            lock (gate)
            {
                if (stopped || signal.IsCancellationRequested) throw new OperationCanceledException(signal);
                remaining();
                if (active is not null) throw new InvalidOperationException("Readiness browser reads must be sequential.");
                active = completion = new(TaskCreationOptions.RunContinuationsAsynchronously);
            }
            try { return await read(); }
            finally
            {
                lock (gate)
                {
                    active = null;
                    completion.SetResult();
                }
            }
        }

        public Task? Stop()
        {
            lock (gate)
            {
                stopped = true;
                return active?.Task;
            }
        }
    }
}
