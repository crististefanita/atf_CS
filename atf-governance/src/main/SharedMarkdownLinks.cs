using System.Diagnostics;
using System.Text;
using System.Text.Json;
namespace Atf.Governance;

/// <summary>Adapt the qualified library to a single bounded audit of an explicit Markdown inventory.</summary>
public static class SharedMarkdownLinks
{
    private const string Coordinate = "atf.api:atf-governance-kit:1.0.0-g8";
    private const string BridgeDirectory = "atf-governance/bridge";
    private const string Bridge = BridgeDirectory + "/cli/target/governance-bridge-1.0.0.jar";
    private static readonly TimeSpan ProcessTimeout = TimeSpan.FromMinutes(2);
    private static readonly JsonSerializerOptions Protocol = new(JsonSerializerDefaults.Web);

    public static async Task<IReadOnlyList<Finding>> InspectAsync(string owner, string root, IReadOnlyList<string> documents)
    {
        owner = Path.GetFullPath(owner);
        if (!File.Exists(Path.Combine(owner, Bridge)))
            return [Unavailable("Governance bridge is missing")];

        var home = Environment.GetEnvironmentVariable("JAVA_HOME")?.Trim();
        var java = string.IsNullOrEmpty(home) ? "java" : Path.Combine(home, "bin", OperatingSystem.IsWindows() ? "java.exe" : "java");
        var start = new ProcessStartInfo(java)
        {
            WorkingDirectory = owner,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardInputEncoding = new UTF8Encoding(false),
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };
        var classpath = string.Join(Path.PathSeparator, Bridge, BridgeDirectory + "/cli/target/lib/*");
        foreach (var argument in new[] { "-Xmx192m", "-XX:ActiveProcessorCount=2", "-cp", classpath, "com.atf.governance.bridge.MarkdownLinkAudit" })
            start.ArgumentList.Add(argument);

        try
        {
            using var process = Process.Start(start) ?? throw new InvalidOperationException("Cannot start the governance bridge");
            using var deadline = new CancellationTokenSource(ProcessTimeout);
            var output = process.StandardOutput.ReadToEndAsync(deadline.Token);
            var errors = process.StandardError.ReadToEndAsync(deadline.Token);
            try
            {
                var request = JsonSerializer.Serialize(new { root = Path.GetFullPath(root), documents }, Protocol);
                await process.StandardInput.WriteLineAsync(request.AsMemory(), deadline.Token);
                process.StandardInput.Close();
                await process.WaitForExitAsync(deadline.Token);
                if (process.ExitCode != 0)
                    return [Unavailable((await errors).Trim())];
                var result = JsonSerializer.Deserialize<Audit>(await output, Protocol);
                if (result?.Coordinate != Coordinate || result.Documents != documents.Count || result.Findings == null)
                    return [Unavailable("Bridge response does not own the selected document inventory")];
                return result.Findings;
            }
            finally
            {
                if (!process.HasExited)
                    process.Kill(entireProcessTree: true);
            }
        }
        catch (OperationCanceledException)
        {
            return [new("GOV-LINK-BRIDGE", BridgeDirectory, "Markdown link audit exceeded the two-minute process budget",
                "Check Java startup and local repository load, then rerun the documentation audit")];
        }
        catch (Exception failure) when (failure is IOException or InvalidOperationException or
            System.ComponentModel.Win32Exception or JsonException)
        {
            return [Unavailable(failure.Message)];
        }
    }

    private static Finding Unavailable(string message) => new("GOV-LINK-BRIDGE", BridgeDirectory, message,
        "Build with ./build.ps1 and restore the pinned governance pair before auditing the explicit document scope");

    private sealed record Audit(string Coordinate, int Documents, Finding[] Findings);
}
