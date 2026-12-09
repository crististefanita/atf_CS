using System.Text.RegularExpressions;
namespace Atf.Governance.Documentation;

internal sealed record MarkdownLine(int Number, string Text, int Depth);
internal static class MarkdownContent
{
    public static IReadOnlyList<MarkdownLine> VisibleLines(string text)
    {
        var lines = new List<MarkdownLine>();
        var source = text.Replace("\r\n", "\n").Split('\n');
        string? fence = null;
        int depth = 0;
        bool comment = false;
        for (int i = 0; i < source.Length; i++)
        {
            var line = source[i];
            if (fence != null)
            {
                if (Regex.IsMatch(line.Trim(), "^" + Regex.Escape(fence[..1]) + "{" + fence.Length + @",}\s*$"))
                    fence = null;
                continue;
            }
            var visible = "";
            while (line.Length > 0)
            {
                int marker = line.IndexOf(comment ? "-->" : "<!--", StringComparison.Ordinal);
                if (marker < 0) { if (!comment) visible += line; break; }
                if (!comment) visible += line[..marker];
                line = line[(marker + (comment ? 3 : 4))..]; comment = !comment;
            }
            var opening = Regex.Match(visible, @"^ {0,3}(`{3,}|~{3,})(.*)$");
            if (opening.Success)
            {
                fence = opening.Groups[1].Value;
                continue;
            }
            lines.Add(new(i + 1, visible, depth));
            var structural = WithoutInlineCode(visible);
            depth += Regex.Matches(structural, @"<details(?:\s[^>]*)?>", RegexOptions.IgnoreCase).Count
                - Regex.Matches(structural, @"</details\s*>", RegexOptions.IgnoreCase).Count;
        }
        return lines;
    }

    public static string WithoutInlineCode(string text) => Regex.Replace(text, @"(`+).*?\1", "code");
}
