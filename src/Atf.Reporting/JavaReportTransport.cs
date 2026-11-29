using Atf.Core;
using System.Diagnostics;
using System.Text;
using System.Text.Json;
namespace Atf.Reporting;

/// <summary>One bounded, serialized JSON-lines channel to the original Java publication.</summary>
public sealed class JavaReportTransport : IAsyncDisposable
{
    private readonly Process process;
    private readonly Task<string> stderr;
    private readonly SemaphoreSlim gate = new(1, 1);
    private long sequence;
    private bool closed;
    private JavaReportTransport(Process process) { this.process = process; stderr = process.StandardError.ReadToEndAsync(); }
    public static async Task<JavaReportTransport> StartAsync(string root)
    {
        root = Path.GetFullPath(root);
        var jar = Path.Combine(root, "bridge", "target", "reporting-bridge-1.0.0.jar");
        if (!File.Exists(jar)) throw new InvalidOperationException("Java bridge is missing; run ./build.ps1 from the project root");
        var javaHome = Environment.GetEnvironmentVariable("JAVA_HOME")?.Trim();
        var java = string.IsNullOrEmpty(javaHome) ? "java" : Path.Combine(javaHome, "bin", OperatingSystem.IsWindows() ? "java.exe" : "java");
        var start = new ProcessStartInfo(java) { WorkingDirectory = root, RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true, UseShellExecute = false, StandardInputEncoding = new UTF8Encoding(false), StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8 };
        var classpath = Path.Combine("bridge", "target", "reporting-bridge-1.0.0.jar") + Path.PathSeparator + Path.Combine("bridge", "target", "lib", "*");
        foreach (var arg in new[] { "-Xmx256m", "-XX:ActiveProcessorCount=2", "-Dfile.encoding=UTF-8", "-cp", classpath, "com.atf.bridge.Bridge" }) start.ArgumentList.Add(arg);
        var process = Process.Start(start) ?? throw new InvalidOperationException("Cannot start the Java reporting process");
        var transport = new JavaReportTransport(process);
        try
        {
            var hello = await transport.SendAsync("hello", new { });
            using var provenance = JsonDocument.Parse(await File.ReadAllTextAsync(Path.Combine(root, "library-provenance.json")));
            var expected = provenance.RootElement.GetProperty("libraries")[0];
            if (hello.GetProperty("protocol").GetInt32() != 1 || hello.GetProperty("coordinate").GetString() != expected.GetProperty("coordinate").GetString() || hello.GetProperty("jarSha256").GetString() != expected.GetProperty("jarSha256").GetString()) throw new InvalidOperationException("LIBRARY-ORIGIN: Restore the pinned original reporting JAR; the loaded publication differs");
            return transport;
        }
        catch (Exception primary) { try { await transport.DisposeAsync(); } catch (Exception next) { FailurePreservation.Suppress(primary, next); } throw; }
    }
    public async Task<JsonElement> SendAsync(string operation, object payload)
    {
        await gate.WaitAsync();
        try
        {
            ObjectDisposedException.ThrowIf(closed, this);
            var id = ++sequence; var frame = JsonSerializer.Serialize(new { version = 1, id, op = operation, payload });
            if (frame.Length > 16 * 1024 * 1024) throw new ArgumentException("Reporting frame exceeds 16 MiB");
            using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(120));
            await process.StandardInput.WriteLineAsync(frame.AsMemory(), deadline.Token); await process.StandardInput.FlushAsync(deadline.Token);
            var response = await process.StandardOutput.ReadLineAsync(deadline.Token);
            if (response == null)
            {
                await process.WaitForExitAsync(deadline.Token);
                throw new IOException("Java reporting process ended before acknowledging " + operation + ": " + await stderr);
            }
            using var parsed = JsonDocument.Parse(response); var row = parsed.RootElement;
            if (row.GetProperty("version").GetInt32() != 1 || row.GetProperty("id").GetInt64() != id) throw new IOException("Reporting response does not own this request");
            if (!row.GetProperty("ok").GetBoolean()) throw new InvalidOperationException("REPORT-BRIDGE " + operation + ": " + row.GetProperty("error").GetString());
            return row.GetProperty("result").Clone();
        }
        catch (OperationCanceledException failure) { if (!process.HasExited) process.Kill(true); throw new TimeoutException("Java reporting did not acknowledge within 120 seconds; inspect Java availability and the bridge runtime", failure); }
        finally { gate.Release(); }
    }
    public async ValueTask DisposeAsync()
    {
        if (closed) return; closed = true;
        process.StandardInput.Close();
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        try { await process.WaitForExitAsync(deadline.Token); } catch (OperationCanceledException) { process.Kill(true); await process.WaitForExitAsync(); }
        var diagnostic = await stderr;
        var exit = process.ExitCode; process.Dispose();
        if (exit != 0) throw new IOException("Java reporting exited with " + exit + ": " + diagnostic);
    }
}
