namespace Atf.Governance.Policy;

/// <summary>Supply local paths and keep the test-change decision in the published governance kit.</summary>
public static class TestChangeReview
{
    public const string Feedback = "docs/feedback";
    public const string Baseline = "docs/governance/ATF_Test_Changes_Baseline.md";
    public const string ProtectedPaths = "config/test-change-paths.txt";
    public const string BaseVariable = "ATF_TEST_CHANGE_BASE_REF";
    public const string ArchiveVariable = "ATF_TEST_CHANGE_EVIDENCE_DIRECTORY";
    public const string StampVariable = "ATF_TEST_CHANGE_RUN_STAMP";
    private static readonly TimeSpan ProcessTimeout = TimeSpan.FromMinutes(6);

    public static async Task<(int ExitCode, string Output, string Error)> RunAsync(string root, string[] arguments)
    {
        if (arguments is not [var operation, var baseRef, var archive, .. var proof])
            return (2, "", "TEST-CHANGE-INPUT: supply check, prepare or record, an exact Git base and an evidence directory or '-'.");

        try
        {
            return await SharedGovernanceBridge.RunAsync(root, "com.atf.governance.bridge.TestChangeAudit",
                [operation, Path.GetFullPath(root), baseRef, Feedback, Baseline, ProtectedPaths, archive, .. proof], ProcessTimeout);
        }
        catch (OperationCanceledException)
        {
            return (1, "", "TEST-CHANGE-BRIDGE: the shared review exceeded the six-minute process budget. Check Java and Git, then rerun the same scope.");
        }
        catch (Exception failure) when (failure is IOException or InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            return (1, "", $"TEST-CHANGE-BRIDGE: {failure.Message}. Check Java 21 and run ./build.ps1 -Locked.");
        }
    }
}
