using System.Text.Json;
namespace Atf.Governance.Documentation;

/// <summary>Adapt the qualified library to a single bounded audit of Markdown structure, diagrams and links.</summary>
public static class SharedMarkdownLinks
{
    private const string Coordinate = "atf.api:atf-governance-kit:1.0.0-g19";
    private static readonly JsonSerializerOptions Protocol = new(JsonSerializerDefaults.Web);
    private static readonly TimeSpan ProcessTimeout = TimeSpan.FromMinutes(2);

    public static async Task<IReadOnlyList<Finding>> InspectAsync(string owner, string root, IReadOnlyList<string> documents, string? englishRoot = null, IReadOnlyList<string>? cohesionSources = null)
    {
        try
        {
            var request = JsonSerializer.Serialize(new { root = Path.GetFullPath(root), documents, englishRoot = englishRoot is null ? null : Path.GetFullPath(englishRoot), cohesionSources }, Protocol);
            var (exitCode, output, errors) = await SharedGovernanceBridge.RunAsync(
                owner, "com.atf.governance.bridge.MarkdownLinkAudit", [], ProcessTimeout, request);
            if (exitCode != 0)
                return [Unavailable(errors.Trim())];
            var result = JsonSerializer.Deserialize<Audit>(output, Protocol);
            if (result?.Coordinate != Coordinate || result.Documents != documents.Count || result.Findings == null)
                return [Unavailable("Bridge response does not own the selected document inventory")];
            return result.Findings;
        }
        catch (OperationCanceledException)
        {
            return [new("GOV-LINK-BRIDGE", SharedGovernanceBridge.Directory, "Shared Markdown audit exceeded the two-minute process budget",
                "Check Java startup and local repository load, then rerun the documentation audit")];
        }
        catch (Exception failure) when (failure is IOException or InvalidOperationException or
            System.ComponentModel.Win32Exception or JsonException)
        {
            return [Unavailable(failure.Message)];
        }
    }

    private static Finding Unavailable(string message) => new("GOV-LINK-BRIDGE", SharedGovernanceBridge.Directory, message,
        "Build with ./build.ps1 and restore the pinned governance pair before auditing the explicit document scope");

    private sealed record Audit(string Coordinate, int Documents, Finding[] Findings);
}
