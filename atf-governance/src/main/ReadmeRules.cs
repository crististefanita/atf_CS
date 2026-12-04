using System.Text.RegularExpressions;
namespace Atf.Governance;

/// <summary>Protect the orientation and secondary technology inventory of each owner README.</summary>
public static class ReadmeRules
{
    private sealed record Line(int Number, string Text, int Depth);
    private sealed class Disclosure(int start, int depth, bool open)
    {
        public int Start { get; } = start;
        public int Depth { get; } = depth;
        public bool Open { get; } = open;
        public int End { get; set; }
        public string Summary { get; set; } = "";
    }

    public static IReadOnlyList<Finding> Inspect(string root, string? language = null)
    {
        var findings = new List<Finding>();
        foreach (var module in new[] { "" }.Concat(BoundaryRules.Modules))
        {
            var path = module.Length == 0 ? "README.md" : BoundaryRules.ModuleDirectory(module) + "/README.md";
            if (!File.Exists(Path.Combine(root, path)))
            {
                findings.Add(new("DOC-README-ORIENTATION", path, "Missing owner README", "Restore the owner map before adding technical details"));
                continue;
            }
            var choices = module.Length == 0 ? TechnologyRules.Selected(root) : TechnologyRules.ForModule(root, module);
            var verification = module.Length == 0 ? "docs/Testing.md"
                : Path.GetRelativePath(BoundaryRules.ModuleDirectory(module), BoundaryRules.ProjectPath(module, checks: true)).Replace('\\', '/');
            findings.AddRange(Inspect(path, File.ReadAllText(Path.Combine(root, path)), choices, verification, language));
        }
        return findings;
    }

    public static IReadOnlyList<Finding> Inspect(string path, string text, IReadOnlyDictionary<string, TechnologySelection> choices,
        string verification, string? language = null)
    {
        var findings = new List<Finding>();
        void Add(string rule, string message, string hint) => findings.Add(new(rule, path, message, hint));
        var lines = new List<Line>(); var disclosures = new List<Disclosure>(); var stack = new Stack<Disclosure>(); string? fence = null;
        // Preserve line numbers while excluding literal examples and HTML comments from the contract.
        var content = Regex.Replace(text, @"(?s)<!--.*?-->", match => new string('\n', match.Value.Count(c => c == '\n')));
        var source = content.Replace("\r\n", "\n").Split('\n');
        for (int i = 0; i < source.Length; i++)
        {
            var line = source[i].Trim(); var marker = Regex.Match(line, @"^(`{3,}|~{3,})(.*)$");
            if (marker.Success)
            {
                if (fence == null) fence = marker.Groups[1].Value;
                else if (marker.Groups[1].Value[0] == fence[0] && marker.Groups[1].Length >= fence.Length && marker.Groups[2].Value.Trim().Length == 0) fence = null;
                continue;
            }
            if (fence != null) continue;
            lines.Add(new(i + 1, line, stack.Count));
            var opening = Regex.Match(line, @"^<details\b([^>]*)>$", RegexOptions.IgnoreCase);
            if (opening.Success)
            {
                var disclosure = new Disclosure(i + 1, stack.Count, Regex.IsMatch(opening.Groups[1].Value, @"\bopen\b", RegexOptions.IgnoreCase));
                disclosures.Add(disclosure); stack.Push(disclosure);
            }
            else if (line.StartsWith("<summary>", StringComparison.OrdinalIgnoreCase) && stack.Count > 0) stack.Peek().Summary = line;
            else if (line.Equals("</details>", StringComparison.OrdinalIgnoreCase) && stack.Count > 0) stack.Pop().End = i + 1;
        }
        var romanian = language == "ro" || language == null && lines.Any(line => line.Text == "## Pe scurt");
        var heading = romanian ? "## Pe scurt" : "## At a glance";
        var orientations = lines.Where(line => line.Text is "## Pe scurt" or "## At a glance").ToArray();
        var sections = lines.Where(line => line.Text.StartsWith("## ", StringComparison.Ordinal)).ToArray();
        if (lines.Count(line => line.Text.StartsWith("# ", StringComparison.Ordinal)) != 1 || orientations.Length != 1
            || sections.Length == 0 || sections[0].Text != heading || sections[0].Depth != 0)
            Add("DOC-README-ORIENTATION", "Missing, duplicated, hidden or misplaced orientation",
                "Keep one title and make " + heading + " the first visible section; put purpose, ownership, boundary and verification before details");
        var first = sections.FirstOrDefault(); var next = sections.Skip(1).FirstOrDefault();
        var overview = lines.Where(line => first != null && line.Number > first.Number && (next == null || line.Number < next.Number)).ToArray();
        foreach (var (anchor, before) in new[] { ("at-a-glance", first?.Number ?? 0), ("technology-stack", next?.Number ?? int.MaxValue) })
        {
            var anchors = lines.Where(line => line.Text == "<a id=\"" + anchor + "\"></a>").ToArray();
            if (anchors.Length != 1 || anchors[0].Depth != 0 || anchors[0].Number >= before)
                Add("DOC-README-ANCHOR", "Missing or misplaced stable anchor: " + anchor,
                    "Keep one visible <a id=\"" + anchor + "\"></a> before its section or disclosure in both editions");
        }
        var labels = romanian ? new[] { "Responsabilitate", "Graniță", "Verificare" } : new[] { "Owns", "Boundary", "Verification" };
        foreach (var label in labels)
        {
            var facts = overview.Where(line => line.Text.StartsWith("- **" + label + ":** ", StringComparison.Ordinal)).ToArray();
            if (facts.Length != 1 || facts[0].Depth != 0 || facts[0].Text.Length > 240 || facts[0].Text.Length < label.Length + 25
                || label == labels[2] && !facts[0].Text.Contains("(" + verification + ")", StringComparison.Ordinal))
                Add("DOC-README-FACTS", "Missing, hidden, dense or unowned orientation fact: " + label,
                    "Use one visible " + label + " bullet (at most 240 characters); verification links to " + verification + " and names the acceptance criterion");
        }
        var summary = romanian ? "Tehnologii — execuție, raportare și verificare" : "Technology stack — runtime, reporting and verification";
        var inventories = disclosures.Where(item => Regex.Replace(item.Summary, "<[^>]+>", "") == summary).ToArray();
        if (inventories.Length != 1)
        {
            Add("DOC-README-STACK", "Missing or duplicate technology disclosure", "Keep one closed <details> with <summary><strong>" + summary + "</strong></summary> in the orientation");
            return findings;
        }
        var inventory = inventories[0];
        if (inventory.Open || inventory.Depth != 0 || inventory.End == 0 || first == null || inventory.Start < first.Number
            || next != null && inventory.End >= next.Number || inventory.Summary != "<summary><strong>" + summary + "</strong></summary>")
            Add("DOC-README-STACK", "Technology inventory is open, nested, unclosed or outside orientation", "Close the secondary inventory by default and place it after visible orientation facts, before the next section");
        var technologyAnchors = lines.Where(line => line.Text == "<a id=\"technology-stack\"></a>").ToArray();
        if (technologyAnchors.Length != 1 || first == null || technologyAnchors[0].Number <= first.Number || technologyAnchors[0].Number >= inventory.Start
            || overview.Where(line => labels.Any(label => line.Text.StartsWith("- **" + label + ":** ", StringComparison.Ordinal))).Any(line => line.Number >= inventory.Start))
            Add("DOC-README-STACK", "Inventory precedes orientation facts or its stable anchor is misplaced", "Place technology-stack immediately before the closed inventory, after ownership, boundary and verification");
        var tableLines = lines.Where(line => line.Number > inventory.Start && line.Number < inventory.End && line.Text.StartsWith('|')).ToArray();
        bool IsInventoryRow(Line line)
        {
            var cells = line.Text.Split('|');
            return cells.Length == 6 && choices.ContainsKey(cells[1].Trim())
                && Regex.IsMatch(cells[3].Trim(), @"^`[a-z]+(?: / [a-z]+)?` — ");
        }
        if (lines.Any(line => (line.Number <= inventory.Start || line.Number >= inventory.End) && IsInventoryRow(line)))
            Add("DOC-README-TABLE", "Selected technology rows appear outside the owned inventory", "Keep each selection once, inside the named closed technology disclosure");
        if (lines.Any(line => Regex.IsMatch(line.Text, @"\b(?:Allure|AventStack)\b", RegexOptions.IgnoreCase)))
            Add("DOC-TECHNOLOGY", "Unselected reporting implementation", "Describe the selected original Java Extent publication and its .NET transport");
        var headers = romanian ? "| Tehnologie | Selecție | Rol | Declarație |" : "| Technology | Selection | Purpose | Declaration |";
        if (tableLines.Length < 3 || tableLines[0].Text != headers || !Regex.IsMatch(tableLines[1].Text, @"^\|\s*:?-{3,}:?\s*\|\s*:?-{3,}:?\s*\|\s*:?-{3,}:?\s*\|\s*:?-{3,}:?\s*\|$") || tableLines.Where((line, index) => line.Number != tableLines[0].Number + index).Any()
            || tableLines.Any(line => line.Depth != 1 || line.Text.Split('|').Length != 6 || line.Text.Split('|').Any(cell => cell.Trim().Length > 160)))
            Add("DOC-README-TABLE", "Inventory is not one compact four-column table", "Use Technology, Selection, Purpose and Declaration; keep each cell at most 160 characters and link deeper explanations to the owner");
        findings.AddRange(TechnologyRules.Inspect(string.Join("\n", tableLines.Select(line => line.Text)), choices, path));
        return findings;
    }
}
