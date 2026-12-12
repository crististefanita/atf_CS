using Atf.Governance.Documentation;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Text.RegularExpressions;
namespace Atf.Governance.Policy;

/// <summary>Bind the native selections to the runner and the visible strategy table.</summary>
public static class TestInventoryRules
{
    private const string Application = "Application";
    private const string ProviderBrowserMethod = "VerifyLocalProviderContract";
    public const string ShopSuite = "atf-shop/src/test/UI/ShopUiTests.cs";
    internal static IReadOnlyList<string> ShopMethods { get; } = Array.AsReadOnly(new[]
    {
        "SelectedProductKeepsItsIdentityOnTheDetailPage",
        "ExistingAccountCanCompletePurchase",
        "NewAccountCanCompletePurchase",
        "ConfiguredGuestCanCompletePurchase",
        "ConfiguredGuestCompletesOneUiOnlyFlow",
        "ConfiguredGuestCanCompletePurchaseWithUiEvidenceOnly"
    });

    public static IReadOnlyDictionary<string, int> Selected(string root)
    {
        var result = new Dictionary<string, int>();
        var application = 0;
        foreach (var module in BoundaryRules.Modules)
        {
            var declarations = BoundaryRules.SourceFiles(root, module, checks: true)
                .SelectMany(file => Cases(File.ReadAllText(Path.Combine(root, file)))).ToArray();
            if (module != "Shop" && declarations.Any(test => test.Ui))
                throw new InvalidOperationException("TEST-INVENTORY: move application UI selections to the Shop owner");
            var providerCases = declarations.Where(test => test.ProviderBrowser).ToArray();
            string[] expectedProviderMethods = module switch
            {
                "Playwright" => [ProviderBrowserMethod],
                "Selenium" => ["AStalledPageReturnsTheNativeNavigationTimeout", ProviderBrowserMethod],
                _ => []
            };
            if (providerCases.Any(test => test.Ui || !test.Explicit || test.Count != 1) ||
                !providerCases.Select(test => test.Name).Order(StringComparer.Ordinal).SequenceEqual(expectedProviderMethods))
                throw new InvalidOperationException(
                    $"TEST-INVENTORY: {module} must own exactly these explicit ProviderBrowser cases: {string.Join(", ", expectedProviderMethods)}.");
            result[module] = declarations.Where(test => !test.Ui && !test.ProviderBrowser).Sum(test => test.Count);
            application += declarations.Where(test => test.Ui).Sum(test => test.Count);
        }
        result.Add(Application, application);
        return result;
    }

    public static IReadOnlyList<Finding> Inspect(string script, string strategy, IReadOnlyDictionary<string, int> selected)
    {
        var findings = new List<Finding>();
        void Add(string message) => findings.Add(new("TEST-INVENTORY", "docs/Testing.md", message,
            "Align the visible owner rows and test.ps1 with the annotated native cases. Select default checks, local browser proof and Shop UI separately"));
        var declaration = Regex.Match(script, @"\$taskSelection\s*=\s*\[ordered\]@\{([^}]+)\}");
        var scriptRows = new Dictionary<string, int>();
        foreach (Match match in Regex.Matches(declaration.Groups[1].Value, @"(\w+)\s*=\s*(\d+)"))
        {
            if (!int.TryParse(match.Groups[2].Value, out var count) || !scriptRows.TryAdd(match.Groups[1].Value, count))
                Add("Duplicate or invalid script selection for " + match.Groups[1].Value);
        }
        var application = Regex.Match(script, @"\$taskUiSelection\s*=\s*(\d+)");
        if (!script.Contains("if ($IncludeUi)", StringComparison.Ordinal) || !application.Success
            || !script.Contains("TestCategory=UI", StringComparison.Ordinal) || !script.Contains("TestCategory!=UI", StringComparison.Ordinal))
            Add("Shop component and application opt-in filters must select distinct UI categories");
        else if (!int.TryParse(application.Groups[1].Value, out var count) || !scriptRows.TryAdd(Application, count))
            Add("Invalid application selection count");

        var rows = MarkdownContent.VisibleLines(strategy).Where(line => line.Depth == 0 && line.Text.TrimStart().StartsWith('|'))
            .Select(line => line.Text.Trim().Split('|')).Where(cells => cells.Length >= 4).ToArray();
        if (selected.ContainsKey("Playwright") || selected.ContainsKey("Selenium"))
        {
            var browser = Regex.Match(script, @"\$taskProviderSelection\s*=\s*(\d+)");
            var browserRows = rows.Where(cells => cells[1].Trim() is "Local browser" or "Browser local").ToArray();
            if (browser.Groups[1].Value != "1" || !script.Contains("if ($ProviderBrowser)", StringComparison.Ordinal) ||
                !script.Contains("TestCategory!=ProviderBrowser", StringComparison.Ordinal) ||
                !script.Contains("TestCategory=ProviderBrowser&FullyQualifiedName=", StringComparison.Ordinal) ||
                !script.Contains("Checks.BrowserComponentTests." + ProviderBrowserMethod, StringComparison.Ordinal) ||
                browserRows.Length != 1 || !Regex.IsMatch(browserRows[0][2].Trim(), @"^1\b"))
                Add("Local browser opt-in must select one provider case and keep it outside the default lane");
        }
        foreach (var item in selected)
        {
            if (!scriptRows.TryGetValue(item.Key, out var actual) || actual != item.Value)
                Add("Script selection differs for " + item.Key);
            var matches = rows.Where(cells => cells[1].Trim() == item.Key || item.Key == Application && cells[1].Trim() == "Aplicație").ToArray();
            if (matches.Length != 1 || !Regex.IsMatch(matches[0][2].Trim(), "^" + item.Value + @"\b"))
                Add("Visible strategy count differs for " + item.Key);
        }
        if (scriptRows.Keys.Except(selected.Keys).Any())
            Add("Script contains an unowned test selection");
        return findings;
    }

    public static IReadOnlyList<Finding> Inspect(string root) => Inspect(File.ReadAllText(Path.Combine(root, "test.ps1")),
        File.ReadAllText(Path.Combine(root, "docs", "Testing.md")), Selected(root));

    public static IReadOnlyList<Finding> InspectGuide(string guide, string script)
    {
        const string file = "docs/testing/ATF_TestingGuide.md";
        const string laneAnchor = "(#native-selections)";
        var rows = MarkdownContent.VisibleLines(guide).Where(line => line.Depth == 0 && line.Text.StartsWith('|'))
            .Select(line => line.Text.Split('|', StringSplitOptions.TrimEntries)).ToArray();
        var findings = new List<Finding>();
        void Add(string issue) => findings.Add(new("TEST-GUIDE-SELECTION", file, issue,
            "Route the matrix to the native selection table and link the runner and provider sources"));
        foreach (var (module, column, label) in new[] {
                     ("atf-playwright", 4, "Local"), ("atf-selenium", 4, "Local"), ("atf-shop", 5, "Shop") })
        {
            var owner = rows.Where(cells => cells.Length == 8 && cells[1].StartsWith("[" + module + "]", StringComparison.Ordinal)).ToArray();
            if (owner.Length != 1 || owner[0][column] != "[" + label + "]" + laneAnchor)
                Add($"Link {module} {label} to the native selections");
        }
        foreach (var (selection, declared) in new[] {
                     ("test.ps1", "$taskSelection"), ("-ProviderBrowser", "$ProviderBrowser"), ("-IncludeUi", "$IncludeUi") })
        {
            var link = "[\u0060" + selection + "\u0060](../../test.ps1)";
            var routed = rows.Count(cells => cells.Length == 5 && cells[2] == link);
            if (routed != 1 || !script.Contains(declared, StringComparison.Ordinal))
                Add($"Link the declared {selection} selection exactly once");
        }
        var providers = new[]
        {
            "../../atf-playwright/src/test/BrowserComponentTests.cs",
            "../../atf-selenium/src/test/BrowserComponentTests.cs"
        };
        var local = rows.Where(cells => cells.Length == 5 &&
            cells[2] == "[\u0060-ProviderBrowser\u0060](../../test.ps1)").ToArray();
        if (local.Length != 1 || providers.Any(path => !local[0][3].Contains("(" + path + ")", StringComparison.Ordinal)))
            Add("Link both native provider checks in the local browser row");
        return findings;
    }

    public static IReadOnlyList<Finding> InspectShop(string source)
    {
        var cases = Cases(source).ToArray();
        var findings = new List<Finding>();
        void Add(string message) => findings.Add(new("TEST-SHOP", ShopSuite, message,
            "Use the six named application tests, one UI category and a common scenario flow for both providers"));
        if (cases.Any(test => !test.Ui || test.ProviderBrowser || test.Count != 1) ||
            !cases.Select(test => test.Name).Order(StringComparer.Ordinal).SequenceEqual(ShopMethods.Order(StringComparer.Ordinal)))
            Add("The Shop fixture must declare exactly the six owned native methods once each");
        var syntax = CSharpSyntaxTree.ParseText(source).GetRoot();
        if (syntax.DescendantNodes().OfType<UsingDirectiveSyntax>().Any(uses =>
                uses.Name?.ToString().Replace("global::", "", StringComparison.Ordinal) is "OpenQA.Selenium" or "Microsoft.Playwright") ||
            syntax.DescendantNodes().OfType<QualifiedNameSyntax>().Any(name =>
                name.ToString().Replace("global::", "", StringComparison.Ordinal) is "OpenQA.Selenium" or "Microsoft.Playwright"))
            Add("Shop scenarios reference a concrete browser SDK");
        return findings;
    }

    private static IEnumerable<NativeCase> Cases(string source)
    {
        var syntax = CSharpSyntaxTree.ParseText(source).GetRoot();
        foreach (var method in syntax.DescendantNodes().OfType<MethodDeclarationSyntax>())
        {
            var attributes = method.AttributeLists.SelectMany(list => list.Attributes).ToArray();
            if (attributes.Any(attribute => Name(attribute) == "TestCaseSource"))
                throw new InvalidOperationException("TEST-INVENTORY: use a native case inventory for dynamic data; a static source count cannot prove TestCaseSource");
            var count = attributes.Count(attribute => Name(attribute) == "TestCase");
            if (count == 0 && attributes.Any(attribute => Name(attribute) == "Test")) count = 1;
            if (count == 0) continue;

            var owners = method.Ancestors().OfType<TypeDeclarationSyntax>().SelectMany(type => type.AttributeLists)
                .SelectMany(list => list.Attributes);
            var nativeAttributes = attributes.Concat(owners).ToArray();
            var categories = nativeAttributes.Where(attribute => Name(attribute) == "Category")
                .Select(attribute => attribute.ArgumentList?.Arguments.FirstOrDefault()?.Expression)
                .OfType<LiteralExpressionSyntax>().Select(literal => literal.Token.ValueText).ToArray();
            yield return new NativeCase(method.Identifier.ValueText, count, categories.Contains("UI"),
                categories.Contains("ProviderBrowser"), nativeAttributes.Any(attribute => Name(attribute) == "Explicit"));
        }
    }

    private static string Name(AttributeSyntax attribute) => attribute.Name.ToString().Split('.', ':').Last()
        .Replace("Attribute", "", StringComparison.Ordinal);

    private sealed record NativeCase(string Name, int Count, bool Ui, bool ProviderBrowser, bool Explicit);
}
