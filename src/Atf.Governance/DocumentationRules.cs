using System.Text.RegularExpressions;
namespace Atf.Governance;

/// <summary>Bounded Markdown checks; semantic accuracy and rendered geometry have separate acceptance.</summary>
public static class DocumentationRules
{
    public const int MaxParagraphCharacters = 500;
    public const int MaxParagraphSentences = 3;
    public const int MaxDenseParagraphs = 2;
    public const int MaxTableCellCharacters = 240;
    public const int MaxNodeCharacters = 24;
    public const int MaxRootNodeCharacters = 18;
    public const int MaxEdgeCharacters = 16;

    public static IReadOnlyList<Finding> Inspect(string root, string path, string text)
    {
        var content = MarkdownContent.Parse(text); var findings = new List<Finding>();
        var sourceLines = text.Replace("\r\n", "\n").Split('\n');
        void Add(string rule, int line, string message, string hint) => findings.Add(new(rule, path, "Line " + line + ": " + message, hint));
        if (path == "README.md" || path.EndsWith("/README.md", StringComparison.Ordinal))
        {
            var sections = content.Lines.Where(line => line.Text.TrimStart().StartsWith("## ", StringComparison.Ordinal)).ToArray();
            if (content.Lines.Count(line => line.Text.TrimStart().StartsWith("# ", StringComparison.Ordinal)) != 1 || sections.Length == 0
                || sections[0].Depth != 0 || sections[0].Text.Trim() is not ("## At a glance" or "## Pe scurt"))
                Add("DOC-README-SHAPE", 1, "Owner README lacks one title and first visible orientation", "Start with one title and a visible At a glance / Pe scurt section before operational detail");
        }
        foreach (var block in content.Blocks)
        {
            if (!block.Closed || block.Language.Length == 0) Add("DOC-FENCE", block.Start, "Unclosed or untyped code fence", "Use a typed fence and close it with the same marker, without trailing content");
            if (block.Depth == 0 && block.Language is "powershell" or "pwsh" or "shell" or "bash" or "sh")
                Add("DOC-COMMAND", block.Start, "Visible operational recipe", "Put the entire operational block in closed details; keep strategy and acceptance visible");
            if (block.Language != "mermaid" || !Regex.IsMatch(block.Body, @"(?:flowchart|graph)\s+")) continue;
            if (Regex.IsMatch(block.Body, @"(?:flowchart|graph)\s+(?:TD|TB|BT)\b")) Add("DOC-DIRECTION", block.Start, "Vertical understanding flowchart", "Use flowchart LR and reduce secondary detail before changing orientation");
            var body = string.Join("\n", block.Body.Split('\n').Where(line => !line.TrimStart().StartsWith("%%", StringComparison.Ordinal)));
            var nodes = Regex.Matches(body, "\\b(?<id>[A-Za-z][A-Za-z0-9_]*)\\s*[\\[({]\\s*(?:\"(?<label>[^\"]*)\"|(?<label>[^\\]})\\r\\n]+))\\s*[\\]})]");
            var count = nodes.Select(node => node.Groups["id"].Value).Distinct().Count();
            if (count < 3 || count > 8) Add("DOC-DIAGRAM-SIZE", block.Start, "Flowchart has " + count + " named nodes", "Use 3–8 useful concepts; split independent questions or use a table");
            var maximum = path == "README.md" ? MaxRootNodeCharacters : MaxNodeCharacters;
            foreach (Match node in nodes)
                if (node.Groups["label"].Value.Trim().Length > maximum || Regex.IsMatch(node.Groups["label"].Value, @"<br\b", RegexOptions.IgnoreCase))
                    Add("DOC-DIAGRAM-LABEL", block.Start, "Oversized node " + node.Groups["id"].Value, "Use one concept of at most " + maximum + " characters; move full vocabulary to the legend");
            var arrows = Regex.Matches(body, @"-->|-\.->|==>"); var labels = Regex.Matches(body, @"(?:-->|-\.->|==>)\s*\|([^|]+)\|");
            if (arrows.Count != labels.Count || labels.Any(label => label.Groups[1].Value.Trim().Length is < 2 or > MaxEdgeCharacters))
                Add("DOC-DIAGRAM-EDGE", block.Start, "Missing or oversized relationship labels", "Label each arrow directly as -->|short verb|; keep the label within " + MaxEdgeCharacters + " characters");
            var adjacent = content.Lines.Where(line => line.Number > block.End && line.Text.Trim().Length > 0).Take(2).ToArray();
            if (adjacent.Length != 2 || adjacent[0].Text.Trim() != "<details>" || adjacent[0].Depth != block.Depth
                || !Regex.IsMatch(adjacent[1].Text.Trim(), @"^<summary>(?:<strong>)?Legend(?:ă)?\b.+</summary>$"))
                Add("DOC-LEGEND", block.End, "Diagram has no immediately adjacent collapsed legend", "After the diagram, place one closed details block with a descriptive Legend/Legendă summary; explain arrows, owners and proof limits there");
        }
        var paragraph = new List<string>(); int paragraphStart = 0, denseRun = 0, previous = 0;
        void Flush()
        {
            if (paragraph.Count == 0) return;
            var original = string.Join(" ", paragraph);
            var value = MarkdownContent.WithoutInlineCode(original);
            int sentences = Regex.Matches(value, @"[.!?](?:\s+|$)").Count;
            if (original.Length > MaxParagraphCharacters || sentences > MaxParagraphSentences)
                Add("DOC-PROSE", paragraphStart, "Visible paragraph has " + original.Length + " characters and " + sentences + " sentences",
                    "Keep visible paragraphs within " + MaxParagraphCharacters + " characters and " + MaxParagraphSentences + " sentences; use bullets, a table or a diagram, and collapse rationale");
            denseRun = sentences >= 2 ? denseRun + 1 : 0;
            if (denseRun > MaxDenseParagraphs) Add("DOC-PROSE-RUN", paragraphStart, "Consecutive dense paragraphs", "Keep at most " + MaxDenseParagraphs + " dense paragraphs together; summarize the decision schematically");
            paragraph.Clear();
        }
        foreach (var line in content.Lines)
        {
            var value = line.Text.Trim(); var structural = MarkdownContent.WithoutInlineCode(value);
            if (line.Number != previous + 1) { Flush(); denseRun = 0; }
            previous = line.Number;
            if (line.Depth < 0) Add("DOC-DISCLOSURE", line.Number, "Unmatched closing disclosure", "Match every details opening and closing tag");
            if (Regex.IsMatch(structural, @"<details\b[^>]*\bopen\b", RegexOptions.IgnoreCase)) Add("DOC-DISCLOSURE", line.Number, "Disclosure opens by default", "Remove open and keep the primary story outside details");
            if (Regex.IsMatch(structural, @"<(?:style|font|div)\b|\bstyle\s*=", RegexOptions.IgnoreCase)) Add("DOC-STYLE", line.Number, "Presentation markup in maintained Markdown", "Use semantic headings, bullets, tables and disclosures; let the renderer own fonts and page layout");
            if (Regex.IsMatch(structural, @"^<summary>.+</summary>$") && line.Number < sourceLines.Length && sourceLines[line.Number].Trim().Length > 0)
                Add("DOC-DISCLOSURE", line.Number, "Summary has no following blank line", "Add a blank line after summary so Markdown content renders inside the disclosure");
            if (line.Depth == 0 && Regex.IsMatch(value, @"^(?:&\s+)?(?:dotnet |mvn |\./(?:build|test)\.ps1)")) Add("DOC-COMMAND", line.Number, "Visible operational recipe", "Place commands in a closed details block and keep strategy visible");
            bool boundary = line.Depth != 0 || Regex.IsMatch(value, @"^(?:#{1,6}\s|[-+*]\s|\d+[.)]\s|\||<|>)");
            if (boundary) { Flush(); denseRun = 0; continue; }
            if (value.Length == 0) { Flush(); continue; }
            if (paragraph.Count == 0) paragraphStart = line.Number;
            paragraph.Add(value);
        }
        Flush();
        if (content.FinalDepth != 0) Add("DOC-DISCLOSURE", 1, "Unbalanced disclosure", "Match every details opening and closing tag");
        for (int index = 0; index < content.Lines.Count; index++)
        {
            if (!content.Lines[index].Text.TrimStart().StartsWith('|')) continue;
            var table = new List<MarkdownLine> { content.Lines[index] };
            while (index + 1 < content.Lines.Count && content.Lines[index + 1].Number == table[^1].Number + 1 && content.Lines[index + 1].Text.TrimStart().StartsWith('|')) table.Add(content.Lines[++index]);
            string[] Cells(string line) => Regex.Split(line.Trim().Trim('|'), @"(?<!\\)\|").Select(cell => cell.Trim()).ToArray();
            var columns = Cells(table[0].Text).Length;
            if (table.Count < 2 || columns is < 2 or > 4 || Cells(table[1].Text).Length != columns || Cells(table[1].Text).Any(cell => !Regex.IsMatch(cell, @"^:?-{3,}:?$"))
                || table.Any(row => Cells(row.Text).Length != columns || Cells(row.Text).Any(cell => cell.Length > MaxTableCellCharacters)))
                Add("DOC-TABLE", table[0].Number, "Malformed or oversized table", "Use 2–4 consistent columns, a valid separator and cells within " + MaxTableCellCharacters + " characters; link to deeper detail");
        }
        foreach (var line in content.Lines)
            foreach (Match link in Regex.Matches(line.Text, @"\[[^\]]*\]\(([^)]+)\)"))
            {
                var target = link.Groups[1].Value.Split('#')[0]; if (target.Length == 0 || target.StartsWith("https://", StringComparison.Ordinal)) continue;
                if (Uri.TryCreate(target, UriKind.Absolute, out _) || Path.IsPathRooted(target)) { Add("DOC-LINK", line.Number, "Machine-specific link", "Use a project-relative link"); continue; }
                var file = Path.GetFullPath(target, Path.GetDirectoryName(Path.Combine(root, path))!);
                var relative = Path.GetRelativePath(Path.GetFullPath(root), file);
                if (relative == ".." || relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal) || Path.IsPathRooted(relative))
                    Add("DOC-LINK", line.Number, "Local link escapes the project", "Keep owner links inside the project; use an explicit external HTTPS reference for other projects");
                else if (!File.Exists(file) && !Directory.Exists(file)) Add("DOC-LINK", line.Number, "Missing local target " + target, "Link to the maintained owner document or source");
            }
        return findings;
    }
}
