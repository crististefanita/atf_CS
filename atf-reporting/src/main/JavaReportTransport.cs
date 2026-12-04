using Atf.Core;
using System.Diagnostics;
using System.Text;
using System.Text.Json;
namespace Atf.Reporting;

/// <summary>One correlated channel; a terminal I/O fault cannot be reused as a healthy session.</summary>
public sealed class JavaReportTransport : IAsyncDisposable
{
    private readonly Process process;
    private readonly Task<string> stderr;
    private readonly SemaphoreSlim gate = new(1, 1);
    private readonly CancellationTokenSource stopping = new();
    private readonly object lifecycle = new();
    private readonly TimeSpan requestTimeout;
    private readonly TimeSpan shutdownTimeout;
    private long sequence;
    private int closing;
    private Exception? terminalFailure;
    private Task? disposal;

    internal JavaReportTransport(Process process, TimeSpan requestTimeout, TimeSpan shutdownTimeout)
    {
        if (requestTimeout <= TimeSpan.Zero || shutdownTimeout <= TimeSpan.Zero) throw new ArgumentException("Transport budgets must be positive");
        this.process = process;
        this.requestTimeout = requestTimeout;
        this.shutdownTimeout = shutdownTimeout;
        stderr = process.StandardError.ReadToEndAsync();
    }
    public static async Task<JavaReportTransport> StartAsync(string root)
    {
        root = Path.GetFullPath(root);
        var bridgeOutput = Path.Combine("atf-reporting", "bridge", "target");
        var jar = Path.Combine(bridgeOutput, "reporting-bridge-1.0.0.jar");
        if (!File.Exists(Path.Combine(root, jar))) throw new InvalidOperationException("Java bridge is missing; run ./build.ps1 from the project root");
        var javaHome = Environment.GetEnvironmentVariable("JAVA_HOME")?.Trim();
        var java = string.IsNullOrEmpty(javaHome) ? "java" : Path.Combine(javaHome, "bin", OperatingSystem.IsWindows() ? "java.exe" : "java");
        var start = new ProcessStartInfo(java) { WorkingDirectory = root, RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true, UseShellExecute = false, StandardInputEncoding = new UTF8Encoding(false), StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8 };
        var classpath = jar + Path.PathSeparator + Path.Combine(bridgeOutput, "lib", "*");
        foreach (var arg in new[] { "-Xmx256m", "-XX:ActiveProcessorCount=2", "-Dfile.encoding=UTF-8", "-cp", classpath, "com.atf.reporting.bridge.Bridge" }) start.ArgumentList.Add(arg);
        var process = Process.Start(start) ?? throw new InvalidOperationException("Cannot start the Java reporting process");
        var transport = new JavaReportTransport(process, TimeSpan.FromSeconds(120), TimeSpan.FromSeconds(15));
        try
        {
            var hello = await transport.SendAsync("hello", new { });
            using var provenance = JsonDocument.Parse(await File.ReadAllTextAsync(Path.Combine(root, "lib", "library-provenance.json")));
            var expected = provenance.RootElement.GetProperty("libraries")[0];
            if (hello.GetProperty("protocol").GetInt32() != 1 || hello.GetProperty("coordinate").GetString() != expected.GetProperty("coordinate").GetString() || hello.GetProperty("jarSha256").GetString() != expected.GetProperty("jarSha256").GetString()) throw new InvalidOperationException("LIBRARY-ORIGIN: Restore the pinned original reporting JAR; the loaded publication differs");
            return transport;
        }
        catch (Exception primary) { try { await transport.DisposeAsync(); } catch (Exception next) { FailurePreservation.Suppress(primary, next); } throw; }
    }
    public async Task<JsonElement> SendAsync(string operation, object payload, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref closing) != 0, this);
        using var deadline = new CancellationTokenSource(requestTimeout);
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(deadline.Token, cancellationToken, stopping.Token);
        bool entered = false, dispatched = false;
        try
        {
            await gate.WaitAsync(cancellation.Token);
            entered = true;
            ObjectDisposedException.ThrowIf(Volatile.Read(ref closing) != 0, this);
            if (terminalFailure != null) throw new IOException("REPORT-SESSION: channel is faulted; start a new report run", terminalFailure);
            var id = sequence + 1;
            var frame = JsonSerializer.Serialize(new { version = 1, id, op = operation, payload });
            if (frame.Length > 16 * 1024 * 1024) throw new ArgumentException("Reporting frame exceeds 16 MiB");
            sequence = id;
            dispatched = true;
            await process.StandardInput.WriteLineAsync(frame.AsMemory(), cancellation.Token);
            await process.StandardInput.FlushAsync(cancellation.Token);
            var response = await process.StandardOutput.ReadLineAsync(cancellation.Token);
            if (response == null)
            {
                await process.WaitForExitAsync(cancellation.Token);
                throw new IOException("Java reporting process ended before acknowledging " + operation + ": " + await stderr.WaitAsync(cancellation.Token));
            }
            return ReadAcknowledgement(response, id);
        }
        catch (OperationCanceledException failure)
        {
            if (stopping.IsCancellationRequested)
            {
                if (!dispatched) throw new ObjectDisposedException(nameof(JavaReportTransport));
                var interrupted = new IOException("REPORT-SESSION: disposal interrupted an unacknowledged request", failure);
                Fault(interrupted); throw interrupted;
            }
            if (cancellationToken.IsCancellationRequested)
            {
                var cancelled = new OperationCanceledException("Reporting request was cancelled by its caller", failure, cancellationToken);
                if (dispatched) Fault(cancelled);
                throw cancelled;
            }
            var timeout = new TimeoutException("REPORT-DEADLINE: request exceeded its admission and I/O budget of " + requestTimeout.TotalSeconds + " seconds", failure);
            if (dispatched) Fault(timeout);
            throw timeout;
        }
        catch (IOException failure)
        {
            if (dispatched) Fault(failure);
            throw;
        }
        finally { if (entered) gate.Release(); }
    }

    private static JsonElement ReadAcknowledgement(string response, long id)
    {
        if (response.Length > 16 * 1024 * 1024) throw new IOException("REPORT-PROTOCOL: acknowledgement exceeds 16 MiB");
        try
        {
            using var parsed = JsonDocument.Parse(response);
            var row = parsed.RootElement;
            if (row.ValueKind != JsonValueKind.Object
                || !row.TryGetProperty("version", out var version) || version.ValueKind != JsonValueKind.Number || !version.TryGetInt32(out var number) || number != 1
                || !row.TryGetProperty("id", out var owner) || owner.ValueKind != JsonValueKind.Number || !owner.TryGetInt64(out var actual) || actual != id
                || !row.TryGetProperty("ok", out var ok) || ok.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
                throw new IOException("REPORT-PROTOCOL: acknowledgement does not own this versioned request");
            if (!ok.GetBoolean())
            {
                if (!row.TryGetProperty("error", out var error) || error.ValueKind != JsonValueKind.String)
                    throw new IOException("REPORT-PROTOCOL: refusal has no owned diagnostic");
                throw new InvalidOperationException("REPORT-BRIDGE: " + error.GetString());
            }
            if (!row.TryGetProperty("result", out var result) || result.ValueKind != JsonValueKind.Object)
                throw new IOException("REPORT-PROTOCOL: successful acknowledgement has no result object");
            return result.Clone();
        }
        catch (JsonException failure) { throw new IOException("REPORT-PROTOCOL: acknowledgement is not valid JSON", failure); }
    }

    private void Fault(Exception failure)
    {
        Interlocked.CompareExchange(ref terminalFailure, failure, null);
        try { if (!process.HasExited) process.Kill(entireProcessTree: true); }
        catch (Exception abortFailure) { FailurePreservation.Suppress(terminalFailure!, abortFailure); }
    }

    public ValueTask DisposeAsync()
    {
        lock (lifecycle)
        {
            if (disposal == null)
            {
                Volatile.Write(ref closing, 1);
                stopping.Cancel();
                disposal = ShutdownAsync();
            }
            return new ValueTask(disposal);
        }
    }

    private async Task ShutdownAsync()
    {
        bool entered = false;
        using var graceful = new CancellationTokenSource(shutdownTimeout);
        try
        {
            await gate.WaitAsync(graceful.Token);
            entered = true;
            if (terminalFailure == null && !process.HasExited)
            {
                try { process.StandardInput.Close(); }
                catch (IOException) when (process.HasExited) { }
            }
            await process.WaitForExitAsync(graceful.Token);
            var diagnostic = await stderr.WaitAsync(graceful.Token);
            if (process.ExitCode != 0 && terminalFailure == null) throw new IOException("Java reporting exited with " + process.ExitCode + ": " + diagnostic);
        }
        catch (OperationCanceledException failure)
        {
            var timeout = new TimeoutException("REPORT-SHUTDOWN: graceful release budget expired; the owned child was aborted", failure);
            Fault(timeout);
            using var aborted = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            if (!entered) { await gate.WaitAsync(aborted.Token); entered = true; }
            await process.WaitForExitAsync(aborted.Token);
            await stderr.WaitAsync(aborted.Token);
            throw timeout;
        }
        finally
        {
            if (entered) { process.Dispose(); gate.Release(); }
        }
    }
}
