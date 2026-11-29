using System.Security.Cryptography;
using System.Text.RegularExpressions;
namespace Atf.Governance;

public static class EditionAudit
{
    public static string[] Files(string root) => Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories).Where(file => !Path.GetRelativePath(root, file).Split(Path.DirectorySeparatorChar).Any(part => new[] { ".git", "bin", "obj", "target", "runs", "current", "test-results" }.Contains(part))).Select(f => Path.GetRelativePath(root, f).Replace('\\', '/')).Order(StringComparer.Ordinal).ToArray();
    public static IReadOnlyList<Finding> Compare(string enRoot, string roRoot)
    {
        var findings = new List<Finding>(); var en = Files(enRoot); var ro = Files(roRoot);
        if (!en.SequenceEqual(ro)) findings.Add(new("EDITION-PATH", ".", "Document/source inventory differs", "Keep the same relative paths in both editions"));
        foreach (var file in en.Intersect(ro))
        {
            var a = File.ReadAllBytes(Path.Combine(enRoot, file)); var b = File.ReadAllBytes(Path.Combine(roRoot, file));
            if (!file.EndsWith(".md", StringComparison.Ordinal)) { if (!a.SequenceEqual(b)) findings.Add(new("EDITION-CODE", file, "Shared bytes differ", "Translate Markdown only and preserve executable inputs")); continue; }
            var english = System.Text.Encoding.UTF8.GetString(a); var romanian = System.Text.Encoding.UTF8.GetString(b);
            findings.AddRange(DocumentationRules.Inspect(enRoot, file, english)); findings.AddRange(DocumentationRules.Inspect(roRoot, file, romanian));
            findings.AddRange(InspectTranslation(file, english, romanian));
        }
        findings.AddRange(TechnologyRules.Inspect(File.ReadAllText(Path.Combine(enRoot, "README.md")), TechnologyRules.Selected(enRoot)));
        findings.AddRange(TechnologyRules.Inspect(File.ReadAllText(Path.Combine(roRoot, "README.md")), TechnologyRules.Selected(roRoot)));
        findings.AddRange(TestInventoryRules.Inspect(enRoot));
        findings.AddRange(TestInventoryRules.Inspect(roRoot));
        findings.AddRange(ArtifactRules.Inspect(enRoot));
        findings.AddRange(ArtifactRules.Inspect(roRoot));
        return findings;
    }
    public static IReadOnlyList<Finding> InspectTranslation(string file, string english, string romanian)
    {
        var findings = new List<Finding>();
        void Add(string rule, string message) => findings.Add(new(rule, file, message, "Translate the narrative; preserve code, diagrams, command recipes and local link targets"));
        if (english == romanian || !Regex.IsMatch(romanian, "[ăâîșțĂÂÎȘȚ]")) Add("EDITION-LANGUAGE", "Romanian narrative is absent");
        string[] Blocks(string text) => Regex.Matches(text, @"(?ms)^```[^\n]*\n(.*?)^```").Select(m => m.Value).ToArray();
        string[] Targets(string text) => Regex.Matches(text, @"\[[^\]]*\]\(([^)]+)\)").Select(m => m.Groups[1].Value).ToArray();
        if (!Blocks(english).SequenceEqual(Blocks(romanian)) || !Targets(english).SequenceEqual(Targets(romanian))) Add("EDITION-STRUCTURE", "Executable blocks or link targets differ");
        var stripped = Regex.Replace(english, @"(?ms)^```.*?^```[^\n]*", "");
        foreach (var line in stripped.Split('\n').Select(l => l.Trim()).Where(l => l.Length >= 90 && !l.StartsWith('|') && !l.StartsWith('<') && !l.StartsWith('#'))) if (romanian.Contains(line, StringComparison.Ordinal)) { Add("EDITION-LANGUAGE", "Long English narrative remains untranslated"); break; }
        return findings;
    }
}
