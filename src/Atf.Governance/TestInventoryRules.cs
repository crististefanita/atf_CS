using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Text.RegularExpressions;
namespace Atf.Governance;

/// <summary>Bind the maintained unparameterized selection to its script and visible strategy table.</summary>
public static class TestInventoryRules
{
    public static IReadOnlyDictionary<string, int> Selected(string root)
    {
        var result = new Dictionary<string, int>();
        foreach (var module in BoundaryRules.Modules)
        {
            int count = 0;
            var directory = Path.Combine(root, "tests", "Atf." + module + ".Checks");
            foreach (var file in Directory.EnumerateFiles(directory, "*.cs", SearchOption.AllDirectories)
                .Where(file => !Path.GetRelativePath(directory, file).Split(Path.DirectorySeparatorChar).Any(part => part is "bin" or "obj")))
            {
                var syntax = CSharpSyntaxTree.ParseText(File.ReadAllText(file)).GetRoot();
                foreach (var method in syntax.DescendantNodes().OfType<MethodDeclarationSyntax>())
                {
                    var names = method.AttributeLists.SelectMany(list => list.Attributes)
                        .Select(attribute => attribute.Name.ToString().Replace("global::", "", StringComparison.Ordinal).Split('.').Last().Replace("Attribute", "", StringComparison.Ordinal)).ToArray();
                    if (names.Contains("TestCaseSource")) throw new InvalidOperationException("TEST-INVENTORY: use a native case inventory for dynamic data; do not infer a TestCaseSource count");
                    var cases = names.Count(name => name == "TestCase");
                    count += cases > 0 ? cases : names.Contains("Test") ? 1 : 0;
                }
            }
            result[module] = count;
        }
        return result;
    }

    public static IReadOnlyList<Finding> Inspect(string script, string strategy, IReadOnlyDictionary<string, int> selected)
    {
        var findings = new List<Finding>();
        void Add(string message) => findings.Add(new("TEST-INVENTORY", "docs/Testing.md", message,
            "Align the visible per-owner strategy rows and test.ps1 selection with annotated tests; keep the application lane explicit"));
        var declaration = Regex.Match(script, @"\$taskSelection\s*=\s*\[ordered\]@\{([^}]+)\}");
        var scriptRows = new Dictionary<string, int>();
        foreach (Match match in Regex.Matches(declaration.Groups[1].Value, @"(\w+)\s*=\s*(\d+)"))
        {
            if (!int.TryParse(match.Groups[2].Value, out var count) || !scriptRows.TryAdd(match.Groups[1].Value, count))
                Add("Duplicate or invalid script selection for " + match.Groups[1].Value);
        }
        var application = Regex.Match(script, @"\$taskSelection\['Tests'\]\s*=\s*(\d+)");
        if (!script.Contains("if ($IncludeUi)", StringComparison.Ordinal) || !application.Success) Add("Application lane is not explicitly selected");
        else if (int.TryParse(application.Groups[1].Value, out var count)) scriptRows["Tests"] = count;
        else Add("Invalid application selection count");
        foreach (var item in selected)
        {
            if (!scriptRows.TryGetValue(item.Key, out var actual) || actual != item.Value) Add("Script selection differs for " + item.Key);
            var rows = strategy.Split('\n').Select(line => line.Trim()).Where(line => line.StartsWith('|'))
                .Select(line => line.Split('|')).Where(cells => cells.Length >= 4)
                .Where(cells => cells[1].Trim() == item.Key || item.Key == "Tests" && cells[1].Trim() is "Application" or "Aplicație").ToArray();
            if (rows.Length != 1 || !Regex.IsMatch(rows[0][2].Trim(), "^" + item.Value + @"\b")) Add("Visible strategy count differs for " + item.Key);
        }
        if (scriptRows.Keys.Except(selected.Keys).Any()) Add("Script contains an unowned test selection");
        return findings;
    }

    public static IReadOnlyList<Finding> Inspect(string root) => Inspect(File.ReadAllText(Path.Combine(root, "test.ps1")),
        File.ReadAllText(Path.Combine(root, "docs", "Testing.md")), Selected(root));
}
