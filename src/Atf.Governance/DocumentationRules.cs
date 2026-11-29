using System.Text.RegularExpressions;
namespace Atf.Governance;

public static partial class DocumentationRules
{
    public static IReadOnlyList<Finding> Inspect(string root, string path, string text)
    {
        var findings = new List<Finding>(); int depth = 0; string? fence = null; var diagram = new List<string>(); bool mermaid = false;
        var lines = text.Replace("\r\n", "\n").Split('\n');
        void Add(string rule, string message, string hint) => findings.Add(new(rule, path, message, hint));
        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim(); var marker = Fence().Match(line);
            if (marker.Success)
            {
                var current = marker.Groups[1].Value;
                if (fence == null) { fence = current; mermaid = marker.Groups[2].Value.Trim() == "mermaid"; diagram.Clear(); }
                else if (current[0] == fence[0] && current.Length >= fence.Length)
                {
                    if (mermaid)
                    {
                        var body = string.Join("\n", diagram);
                        if (Regex.IsMatch(body, @"(?:flowchart|graph)\s+(?:TD|TB|BT)\b")) Add("DOC-DIRECTION", "Vertical understanding flowchart", "Prefer flowchart LR and keep labels concise");
                        if (Regex.IsMatch(body, @"(?:flowchart|graph)\s+"))
                        {
                            if (Regex.Matches(body, @"\b([A-Za-z][A-Za-z0-9_]*)\s*[\[({]").Select(m => m.Groups[1].Value).Distinct().Count() < 3) Add("DOC-DIAGRAM-SIZE", "Diagram has fewer than three named nodes", "Explain a useful relationship with at least three nodes, or use prose/table instead");
                            var adjacent = string.Join("\n", lines.Skip(i + 1).TakeWhile(l => !l.StartsWith('#') && !Fence().IsMatch(l.Trim())));
                            if (!Regex.IsMatch(adjacent, "Legend|Legendă")) Add("DOC-LEGEND", "This diagram has no adjacent legend", "Give each diagram its own arrow, ownership and proof explanation");
                        }
                    }
                    fence = null; mermaid = false;
                }
                continue;
            }
            if (Regex.IsMatch(line, @"^(?:dotnet |mvn |\./(?:build|test)\.ps1)") && depth == 0) Add("DOC-COMMAND", "Visible operational recipe", "Place commands in a closed details block and keep strategy visible");
            if (fence != null) { if (mermaid) diagram.Add(line); continue; }
            var structural = Regex.Replace(line, "`[^`]*`", "");
            if (Regex.IsMatch(structural, @"<details\b[^>]*\bopen\b")) Add("DOC-DISCLOSURE", "Disclosure opens by default", "Remove open; preserve the main story outside operational details");
            depth += Regex.Matches(structural, @"<details(?:\s[^>]*)?>").Count - Regex.Matches(structural, "</details>").Count;
            if (depth < 0) { Add("DOC-DISCLOSURE", "Unbalanced disclosure", "Match opening and closing details tags"); depth = 0; }
            if (line.Length > 500 && !line.StartsWith('|') && !line.StartsWith('<')) Add("DOC-PROSE", "Dense prose line", "Use concise paragraphs, an explained diagram or a balanced table");
        }
        if (fence != null) Add("DOC-FENCE", "Unclosed code fence", "Close the same fence before returning to narrative");
        if (depth != 0) Add("DOC-DISCLOSURE", "Unclosed disclosure", "Close every details block");
        foreach (Match link in Regex.Matches(text, @"\[[^\]]*\]\(([^)]+)\)"))
        {
            var target = link.Groups[1].Value.Split('#')[0]; if (target.Length == 0 || target.StartsWith("https://", StringComparison.Ordinal)) continue;
            if (Uri.TryCreate(target, UriKind.Absolute, out _) || Path.IsPathRooted(target)) { Add("DOC-LINK", "Machine-specific link", "Use a project-relative link"); continue; }
            var file = Path.GetFullPath(target, Path.GetDirectoryName(Path.Combine(root, path))!);
            var relative = Path.GetRelativePath(Path.GetFullPath(root), file);
            if (relative == ".." || relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal) || Path.IsPathRooted(relative))
            {
                Add("DOC-LINK", "Local link escapes the project", "Keep local owner links inside the project; use an explicit external HTTPS reference for other projects");
                continue;
            }
            if (!File.Exists(file) && !Directory.Exists(file)) Add("DOC-LINK", "Missing local target " + target, "Link to the maintained owner document or source");
        }
        return findings;
    }
    [GeneratedRegex(@"^(`{3,}|~{3,})(.*)$")] private static partial Regex Fence();
}
