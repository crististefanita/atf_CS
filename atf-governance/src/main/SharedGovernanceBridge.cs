using System.Diagnostics;
using System.Text;
namespace Atf.Governance;

/// <summary>Run the published JVM governance entry points through one bounded transport.</summary>
internal static class SharedGovernanceBridge
{
    internal const string Directory = "atf-governance/bridge";
    private const string Bridge = Directory + "/cli/target/governance-bridge-1.0.0.jar";

    internal static async Task<(int ExitCode, string Output, string Error)> RunAsync(
        string owner, string mainClass, IReadOnlyList<string> arguments, TimeSpan timeout, string? request = null)
    {
        owner = Path.GetFullPath(owner);
        if (!File.Exists(Path.Combine(owner, Bridge)))
            throw new InvalidOperationException("Governance bridge is missing. Run ./build.ps1 -Locked");

        var home = Environment.GetEnvironmentVariable("JAVA_HOME")?.Trim();
        var java = string.IsNullOrEmpty(home) ? "java" : Path.Combine(home, "bin", OperatingSystem.IsWindows() ? "java.exe" : "java");
        var start = new ProcessStartInfo(java)
        {
            WorkingDirectory = owner,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = request != null,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardInputEncoding = request == null ? null : new UTF8Encoding(false),
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };
        var classpath = string.Join(Path.PathSeparator, Bridge, Directory + "/cli/target/lib/*");
        foreach (var argument in new[] { "-Xmx192m", "-XX:ActiveProcessorCount=2", "-cp", classpath, mainClass })
            start.ArgumentList.Add(argument);
        foreach (var argument in arguments)
            start.ArgumentList.Add(argument);

        using var process = Process.Start(start) ?? throw new InvalidOperationException("Cannot start the governance bridge");
        using var deadline = new CancellationTokenSource(timeout);
        var output = process.StandardOutput.ReadToEndAsync(deadline.Token);
        var errors = process.StandardError.ReadToEndAsync(deadline.Token);
        try
        {
            if (request != null)
            {
                await process.StandardInput.WriteLineAsync(request.AsMemory(), deadline.Token);
                process.StandardInput.Close();
            }

            await process.WaitForExitAsync(deadline.Token);
            return (process.ExitCode, await output, await errors);
        }
        finally
        {
            if (!process.HasExited)
                process.Kill(entireProcessTree: true);
        }
    }
}
