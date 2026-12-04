using Atf.Core;
using Atf.Reporting;
using System.Diagnostics;
namespace Atf.Reporting.Checks;

[NonParallelizable]
public sealed class TransportTests
{
    [Test]
    public async Task OwnedRefusalIsRecoverableButUncorrelatedAcknowledgementPoisonsTheSession()
    {
        await using (var healthy = await Fixture.StartAsync("reject-once"))
        {
            Assert.ThrowsAsync<InvalidOperationException>(async () => await healthy.Transport.SendAsync("probe", new { }));
            Assert.That((await healthy.Transport.SendAsync("probe", new { })).GetProperty("accepted").GetBoolean(), Is.True);
        }
        foreach (var mode in new[] { "wrong-id", "malformed", "version-text" })
        {
            await using var broken = await Fixture.StartAsync(mode);
            var first = Assert.ThrowsAsync<IOException>(async () => await broken.Transport.SendAsync("probe", new { }));
            var second = Assert.ThrowsAsync<IOException>(async () => await broken.Transport.SendAsync("probe", new { }));
            Assert.That(second!.InnerException, Is.SameAs(first), "REPORT-SESSION: Repair hint: keep the original terminal cause and reject channel reuse");
        }
    }

    [Test]
    public async Task UnexpectedEofRetainsItsDiagnosticAndRejectsReuse()
    {
        await using var fixture = await Fixture.StartAsync("exit");
        var first = Assert.ThrowsAsync<IOException>(async () => await fixture.Transport.SendAsync("probe", new { }));
        Assert.That(first!.Message, Does.Contain("Owned transport fixture terminated"));
        var second = Assert.ThrowsAsync<IOException>(async () => await fixture.Transport.SendAsync("probe", new { }));
        Assert.That(second!.InnerException, Is.SameAs(first));
    }

    [Test]
    public async Task QueuedCancellationSendsNoFrameAndConcurrentDisposalInterruptsOwnedIo()
    {
        await using var fixture = await Fixture.StartAsync("hold", TimeSpan.FromSeconds(8));
        var pending = fixture.Transport.SendAsync("probe", new { });
        await fixture.WaitForAsync("received.txt");
        using var cancelled = new CancellationTokenSource(); cancelled.Cancel();
        Assert.ThrowsAsync<OperationCanceledException>(async () => await fixture.Transport.SendAsync("cancelled", new { }, cancelled.Token).WaitAsync(TimeSpan.FromSeconds(2)));
        Assert.That(File.ReadAllLines(Path.Combine(fixture.Directory, "received.txt")), Has.Length.EqualTo(1));
        await Task.WhenAll(fixture.Transport.DisposeAsync().AsTask(), fixture.Transport.DisposeAsync().AsTask()).WaitAsync(TimeSpan.FromSeconds(5));
        Assert.ThrowsAsync<IOException>(async () => await pending.WaitAsync(TimeSpan.FromSeconds(2)));
        Assert.That(fixture.ChildExited, Is.True);
    }

    [Test]
    public async Task TheRequestDeadlineIncludesTimeWaitingForAdmission()
    {
        await using var fixture = await Fixture.StartAsync("delay", TimeSpan.FromMilliseconds(400));
        var watch = Stopwatch.StartNew();
        var attempts = Enumerable.Range(0, 8).Select(async _ =>
        {
            try { await fixture.Transport.SendAsync("probe", new { }); return (Exception?)null; }
            catch (Exception failure) { return failure; }
        });
        var outcomes = await Task.WhenAll(attempts).WaitAsync(TimeSpan.FromSeconds(4));
        Assert.That(outcomes.Any(f => f is TimeoutException), Is.True, "REPORT-DEADLINE: Repair hint: start the request budget before waiting for the single channel owner");
        Assert.That(watch.Elapsed, Is.LessThan(TimeSpan.FromSeconds(3)));
    }

    private sealed class Fixture : IAsyncDisposable
    {
        private readonly int processId;
        private readonly DateTime started;
        public JavaReportTransport Transport { get; }
        public string Directory { get; }
        private Fixture(Process process, JavaReportTransport transport, string directory) { processId = process.Id; started = process.StartTime; Transport = transport; Directory = directory; }
        public bool ChildExited
        {
            get
            {
                try { using var child = Process.GetProcessById(processId); return child.StartTime != started || child.HasExited; }
                catch (ArgumentException) { return true; }
            }
        }
        public static async Task<Fixture> StartAsync(string mode, TimeSpan? timeout = null)
        {
            var root = RunConfiguration.FindRoot();
            var directory = Path.Combine(root, "artifacts/test-results/transport", Guid.NewGuid().ToString("N"));
            System.IO.Directory.CreateDirectory(directory);
            var configuration = typeof(TransportTests).Assembly.Location.Contains(Path.DirectorySeparatorChar + "Release" + Path.DirectorySeparatorChar, StringComparison.Ordinal) ? "Release" : "Debug";
            var executable = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet";
            var start = new ProcessStartInfo(executable) { WorkingDirectory = root, UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true };
            foreach (var argument in new[] { Path.Combine(root, "atf-reporting/src/test/Transport.Probes/bin", configuration, "net10.0/Transport.Probes.dll"), mode, directory }) start.ArgumentList.Add(argument);
            var process = Process.Start(start)!;
            var fixture = new Fixture(process, new JavaReportTransport(process, timeout ?? TimeSpan.FromSeconds(3), TimeSpan.FromSeconds(2)), directory);
            await fixture.WaitForAsync("ready.txt"); return fixture;
        }
        public async Task WaitForAsync(string name)
        {
            using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            while (!File.Exists(Path.Combine(Directory, name))) await Task.Delay(10, deadline.Token);
        }
        public async ValueTask DisposeAsync()
        {
            // Fault controls may deliberately abort the owned child; always preserve its diagnostic.
            try { await Transport.DisposeAsync(); }
            catch (Exception diagnostic) { await File.WriteAllTextAsync(Path.Combine(Directory, "dispose.txt"), diagnostic.ToString()); }
            finally
            {
                if (!ChildExited)
                {
                    using var child = Process.GetProcessById(processId);
                    if (child.StartTime == started) { child.Kill(true); await child.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(3)); }
                }
            }
        }
    }
}
