using Atf.Governance.Evidence;
using Atf.Governance.Policy;
namespace Atf.Governance.Documentation;

public static class EditionAudit
{
    public static string[] Files(string root) => Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)
        .Select(file => Path.GetRelativePath(root, file).Replace('\\', '/'))
        .Where(file => !file.EndsWith(".local.properties", StringComparison.OrdinalIgnoreCase)
            && !file.Split('/').Any(part => part is ".git" or "bin" or "obj" or "target" or "runs" or "current" or "test-results"))
        .Order(StringComparer.Ordinal).ToArray();
    public static async Task<IReadOnlyList<Finding>> CompareAsync(string enRoot, string roRoot)
    {
        var findings = new List<Finding>(); var en = Files(enRoot); var ro = Files(roRoot);
        if (!en.SequenceEqual(ro)) findings.Add(new("EDITION-PATH", ".", "Document/source inventory differs", "Keep the same relative paths in both editions"));
        foreach (var file in en.Intersect(ro))
        {
            var a = File.ReadAllBytes(Path.Combine(enRoot, file)); var b = File.ReadAllBytes(Path.Combine(roRoot, file));
            if (!file.EndsWith(".md", StringComparison.Ordinal)) { if (!a.SequenceEqual(b)) findings.Add(new("EDITION-CODE", file, "Shared bytes differ", "Translate Markdown only and preserve executable inputs")); continue; }
            var english = System.Text.Encoding.UTF8.GetString(a); var romanian = System.Text.Encoding.UTF8.GetString(b);
            findings.AddRange(DocumentationRules.Inspect(file, english)); findings.AddRange(DocumentationRules.Inspect(file, romanian));
        }
        findings.AddRange(ReadmeRules.Inspect(enRoot, "en"));
        findings.AddRange(ReadmeRules.Inspect(roRoot, "ro"));
        var englishDocuments = en.Where(IsMarkdown).ToArray();
        var romanianDocuments = ro.Where(IsMarkdown).ToArray();
        findings.AddRange(await SharedMarkdownLinks.InspectAsync(enRoot, enRoot, englishDocuments));
        var pairedEnglish = englishDocuments.SequenceEqual(romanianDocuments) ? enRoot : null;
        findings.AddRange(await SharedMarkdownLinks.InspectAsync(enRoot, roRoot, romanianDocuments, pairedEnglish));
        findings.AddRange(StandaloneRules.Inspect(enRoot));
        findings.AddRange(StandaloneRules.Inspect(roRoot));
        findings.AddRange(TestInventoryRules.Inspect(enRoot));
        findings.AddRange(TestInventoryRules.Inspect(roRoot));
        findings.AddRange(ArtifactRules.Inspect(enRoot));
        findings.AddRange(ArtifactRules.Inspect(roRoot));
        return findings;
    }

    private static bool IsMarkdown(string path) => path.EndsWith(".md", StringComparison.Ordinal);
}
