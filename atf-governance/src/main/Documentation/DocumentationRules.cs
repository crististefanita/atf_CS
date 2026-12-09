using System.Text.RegularExpressions;
namespace Atf.Governance.Documentation;

/// <summary>CS README orientation and visible sentence budgets supplement the shared documentation rules.</summary>
public static class DocumentationRules
{
    public const int MaxParagraphSentences = 3;
    public const int MaxDenseParagraphs = 2;

    public static IReadOnlyList<Finding> Inspect(string path, string text)
    {
        var content = MarkdownContent.VisibleLines(text); var findings = new List<Finding>();
        void Add(string rule, int line, string message, string hint) => findings.Add(new(rule, path, "Line " + line + ": " + message, hint));
        if (path == "README.md" || path.EndsWith("/README.md", StringComparison.Ordinal))
        {
            var sections = content.Where(line => line.Text.TrimStart().StartsWith("## ", StringComparison.Ordinal)).ToArray();
            if (content.Count(line => line.Text.TrimStart().StartsWith("# ", StringComparison.Ordinal)) != 1 || sections.Length == 0
                || sections[0].Depth != 0 || sections[0].Text.Trim() is not ("## At a glance" or "## Pe scurt"))
                Add("DOC-README-SHAPE", 1, "Owner README lacks one title and first visible orientation", "Start with one title and a visible At a glance / Pe scurt section before operational detail");
        }
        var paragraph = new List<string>(); int paragraphStart = 0, denseRun = 0, previous = 0;
        void Flush()
        {
            if (paragraph.Count == 0) return;
            var original = string.Join(" ", paragraph);
            var value = MarkdownContent.WithoutInlineCode(original);
            int sentences = Regex.Matches(value, @"[.!?](?:\s+|$)").Count;
            if (sentences > MaxParagraphSentences)
                Add("DOC-PROSE", paragraphStart, "Visible paragraph has " + sentences + " sentences",
                    "Keep visible paragraphs within " + MaxParagraphSentences + " sentences; use bullets or collapse supporting detail");
            denseRun = sentences >= 2 ? denseRun + 1 : 0;
            if (denseRun > MaxDenseParagraphs) Add("DOC-PROSE-RUN", paragraphStart, "Consecutive dense paragraphs", "Keep at most " + MaxDenseParagraphs + " dense paragraphs together; summarize the decision schematically");
            paragraph.Clear();
        }
        foreach (var line in content)
        {
            var value = line.Text.Trim();
            if (line.Number != previous + 1) { Flush(); denseRun = 0; }
            previous = line.Number;
            bool boundary = line.Depth != 0 || Regex.IsMatch(value, @"^(?:#{1,6}\s|[-+*]\s|\d+[.)]\s|\||<|>)");
            if (boundary) { Flush(); denseRun = 0; continue; }
            if (value.Length == 0) { Flush(); continue; }
            if (paragraph.Count == 0) paragraphStart = line.Number;
            paragraph.Add(value);
        }
        Flush();
        return findings;
    }
}
