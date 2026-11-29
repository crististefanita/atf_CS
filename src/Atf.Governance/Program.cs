using Atf.Governance;
namespace Atf.Governance;

internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Length != 3 || args[0] != "--audit-editions") { Console.Error.WriteLine("Usage: Atf.Governance --audit-editions EN_ROOT RO_ROOT"); return 2; }
        var findings = EditionAudit.Compare(Path.GetFullPath(args[1]), Path.GetFullPath(args[2]));
        foreach (var finding in findings) Console.Error.WriteLine(finding);
        Console.WriteLine(findings.Count == 0 ? "PASSED: paired paths, shared source, Romanian narrative, technology claims and document structure" : "FAILED: edition/document findings require repair");
        return findings.Count == 0 ? 0 : 1;
    }
}
