using System.Text.RegularExpressions;
namespace Atf.Governance;

internal sealed record MarkdownLine(int Number, string Text, int Depth);
internal sealed record MarkdownBlock(int Start, int End, int Depth, string Language, string Body, string Source, bool Closed);
internal sealed record MarkdownContent(IReadOnlyList<MarkdownLine> Lines, IReadOnlyList<MarkdownBlock> Blocks, int FinalDepth)
{
    public static MarkdownContent Parse(string text)
    {
        var lines = new List<MarkdownLine>(); var blocks = new List<MarkdownBlock>();
        var source = text.Replace("\r\n", "\n").Split('\n');
        string? fence = null; string language = ""; int start = 0, depth = 0, blockDepth = 0;
        var body = new List<string>(); var original = new List<string>(); bool comment = false;
        for (int i = 0; i < source.Length; i++)
        {
            var line = source[i];
            if (fence != null)
            {
                original.Add(line);
                if (Regex.IsMatch(line.Trim(), "^" + Regex.Escape(fence[..1]) + "{" + fence.Length + @",}\s*$"))
                {
                    blocks.Add(new(start, i + 1, blockDepth, language, string.Join("\n", body), string.Join("\n", original), true));
                    fence = null; body.Clear(); original.Clear();
                }
                else body.Add(line);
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
                fence = opening.Groups[1].Value; language = opening.Groups[2].Value.Trim().Split(' ')[0];
                start = i + 1; blockDepth = depth; original.Add(source[i]); continue;
            }
            lines.Add(new(i + 1, visible, depth));
            var structural = WithoutInlineCode(visible);
            depth += Regex.Matches(structural, @"<details(?:\s[^>]*)?>", RegexOptions.IgnoreCase).Count
                - Regex.Matches(structural, @"</details\s*>", RegexOptions.IgnoreCase).Count;
        }
        if (fence != null) blocks.Add(new(start, source.Length, blockDepth, language, string.Join("\n", body), string.Join("\n", original), false));
        return new(lines, blocks, depth);
    }

    public static string WithoutInlineCode(string text) => Regex.Replace(text, @"(`+).*?\1", "code");
}
