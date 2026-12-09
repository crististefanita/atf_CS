using Atf.Governance.Documentation;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Xml.Linq;
namespace Atf.Governance.Policy;

public static class BoundaryRules
{
    public static IReadOnlyList<string> Modules { get; } = Array.AsReadOnly(new[] { "Core", "Api", "UI", "Playwright", "Selenium", "Reporting", "NUnit", "ShopContracts", "Shop", "Rag", "Governance" });
    private static readonly string[] ProbeDirectories =
    [
        "atf-reporting/src/test/Report.RenderChecks",
        "atf-reporting/src/test/Transport.Probes",
        "atf-nunit/src/test/Lifecycle.Probes"
    ];

    public static string ModuleDirectory(string module) => module == "ShopContracts" ? "atf-shop-contracts" : "atf-" + module.ToLowerInvariant();

    private static string SourceDirectory(string module, bool checks) => ModuleDirectory(module) + (checks ? "/src/test" : "/src/main");

    public static string ProjectPath(string module, bool checks = false) =>
        SourceDirectory(module, checks) + "/Atf." + module + (checks ? ".Checks" : "") + ".csproj";

    public static IEnumerable<string> SourceFiles(string root, string module, bool checks = false)
    {
        var directory = SourceDirectory(module, checks);
        return EditionAudit.Files(Path.Combine(root, directory))
            .Where(file => file.EndsWith(".cs", StringComparison.Ordinal))
            .Select(file => directory + "/" + file)
            .Where(file => !checks || !ProbeDirectories.Any(probe => file.StartsWith(probe + "/", StringComparison.Ordinal)));
    }

    public static IReadOnlyList<Finding> InspectLayout(IReadOnlyCollection<string> files, string solution)
    {
        var findings = new List<Finding>();
        var known = Modules.SelectMany(module => new[] { ProjectPath(module), ProjectPath(module, checks: true) })
            .Concat(ProbeDirectories.Select(probe => probe + "/" + Path.GetFileName(probe) + ".csproj"))
            .ToHashSet(StringComparer.Ordinal);
        var declared = XDocument.Parse(solution).Descendants("Project")
            .Select(node => ((string?)node.Attribute("Path") ?? "").Replace('\\', '/')).ToArray();
        var declarations = declared.ToHashSet(StringComparer.Ordinal);
        if (declared.Length != declarations.Count || !known.SetEquals(declarations))
            findings.Add(new("MODULE-LAYOUT", "Atf.slnx", "Solution project paths differ from the root module inventory",
                "Declare each module's src/main and src/test projects and each owned test probe exactly once"));

        foreach (var missing in known.Except(files))
            findings.Add(new("MODULE-LAYOUT", missing, "Owned project is missing from its module lane",
                "Restore this project to its canonical module path"));
        foreach (var path in files)
        {
            var rootFolder = path.Split('/')[0].ToLowerInvariant();
            if (rootFolder is "src" or "tests" or "bridge" || path.EndsWith(".csproj", StringComparison.Ordinal) && !known.Contains(path))
                findings.Add(new("MODULE-LAYOUT", path, "Maintained file is outside its root module",
                    "Move source, checks or bridge files under the responsible atf-* module"));
        }
        return findings;
    }

    public static IReadOnlyList<Finding> Inspect(string module, string path, string source)
    {
        var findings = new List<Finding>(); var tree = CSharpSyntaxTree.ParseText(source); var syntax = tree.GetRoot();
        void Add(string rule, string message, string hint) => findings.Add(new(rule, path, message, hint));
        if (tree.GetDiagnostics().Any(d => d.Severity == DiagnosticSeverity.Error)) Add("SOURCE-PARSE", "Source cannot be parsed", "Repair syntax before evaluating module ownership");
        var ns = syntax.DescendantNodes().OfType<BaseNamespaceDeclarationSyntax>().FirstOrDefault()?.Name.ToString();
        if (ns == null || !(ns == "Atf." + module || ns.StartsWith("Atf." + module + ".", StringComparison.Ordinal))) Add("NAMESPACE-OWNER", "Namespace differs from the module", "Use Atf." + module + " and matching subdirectories");
        var normalized = path.Replace('\\', '/');
        var mainPrefix = SourceDirectory(module, checks: false) + "/";
        var testPrefix = SourceDirectory(module, checks: true) + "/";
        var production = normalized.StartsWith(mainPrefix, StringComparison.Ordinal);
        var checks = normalized.StartsWith(testPrefix, StringComparison.Ordinal);
        if (!production && !checks)
            Add("MODULE-LAYOUT", "Source is outside its owner lanes", "Use " + mainPrefix + " or " + testPrefix);
        else if (ns != null)
        {
            var prefix = production ? mainPrefix : testPrefix;
            var parent = Path.GetDirectoryName(normalized[prefix.Length..])?.Replace('\\', '.').Replace('/', '.');
            var expected = "Atf." + module + (checks ? ".Checks" : "") + (string.IsNullOrEmpty(parent) ? "" : "." + parent);
            if (ns != expected) Add("NAMESPACE-PATH", "Namespace and source directory diverge", "Use " + expected + " for this path");
        }
        var names = syntax.DescendantNodes().OfType<UsingDirectiveSyntax>().Select(u => u.Name?.ToString() ?? "").Concat(syntax.DescendantNodes().OfType<QualifiedNameSyntax>().Select(n => n.ToString())).Select(name => name.Replace("global::", "", StringComparison.Ordinal)).ToArray();
        bool Uses(string name) => names.Any(n => n == name || n.StartsWith(name + ".", StringComparison.Ordinal));
        if ((Uses("Microsoft.Playwright") && module != "Playwright") || (Uses("OpenQA.Selenium") && module != "Selenium")) Add("SDK-OWNER", "Browser SDK escaped its provider", "Depend on Atf.UI; keep the browser SDK in its own module");
        if (production && module != "NUnit" && Uses("NUnit.Framework")) Add("TEST-SCOPE", "Test runner escaped the lifecycle adapter", "Keep test attributes in checks and lifecycle integration in Atf.NUnit");
        if (production && syntax.DescendantNodes().OfType<AttributeSyntax>().Any(a => new[] { "Test", "TestCase", "TestCaseSource" }.Contains(a.Name.ToString().Replace("global::", "", StringComparison.Ordinal).Split('.').Last().Replace("Attribute", "", StringComparison.Ordinal)))) Add("TEST-SCOPE", "Executable test is in production source", "Move the annotated test to the corresponding checks project");
        if (Uses("AventStack.ExtentReports")) Add("LIBRARY-SOURCE", "A second renderer was introduced", "Consume the original Java publication through Atf.Reporting");
        foreach (var token in syntax.DescendantTokens()) if (token.IsKind(SyntaxKind.IdentifierToken) && token.ValueText.Any(c => c > 127)) Add("CODE-ENGLISH", "Non-English identifier", "Write identifiers and comments in English; localized product data belongs in literals");
        foreach (var trivia in syntax.DescendantTrivia().Where(t => t.IsKind(SyntaxKind.SingleLineCommentTrivia) || t.IsKind(SyntaxKind.MultiLineCommentTrivia) || t.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia))) if (trivia.ToString().Any(c => c > 127 && char.IsLetter(c))) Add("CODE-ENGLISH", "Localized code comment", "Write code comments in English; translate documentation separately");
        return findings;
    }
    public static IReadOnlyList<Finding> InspectProject(string module, string xml)
    {
        var findings = new List<Finding>(); var model = XDocument.Parse(xml);
        var edges = new Dictionary<string, string[]>
        {
            ["Core"] = [],
            ["Api"] = ["Core"],
            ["UI"] = ["Core", "Api"],
            ["Playwright"] = ["Core", "UI", "Api"],
            ["Selenium"] = ["Core", "UI", "Api"],
            ["Reporting"] = ["Core"],
            ["NUnit"] = ["Core", "UI", "Reporting"],
            ["Shop"] = ["Core", "UI", "Api", "ShopContracts"],
            ["ShopContracts"] = ["Core"],
            ["Rag"] = [],
            ["Governance"] = ["Core", "Rag"]
        };
        foreach (var edge in model.Descendants("ProjectReference"))
        {
            var include = ((string?)edge.Attribute("Include") ?? "").Replace('\\', '/');
            var name = Path.GetFileNameWithoutExtension(include).Replace("Atf.", "");
            if (!edges[module].Contains(name) || include != "../../../" + ProjectPath(name))
                findings.Add(new("PROJECT-EDGE", module, "Unexpected production dependency " + name,
                    "Use the neutral owner contract via ../../../atf-owner/src/main/Atf.Owner.csproj; see docs/Architecture.md"));
        }
        foreach (var package in model.Descendants("PackageReference").Select(n => (string)n.Attribute("Include")!))
        {
            var owner = package.StartsWith("Microsoft.Playwright", StringComparison.Ordinal) ? "Playwright" : package.StartsWith("Selenium.", StringComparison.Ordinal) ? "Selenium" : package == "NUnit" ? "NUnit" : package == "Microsoft.CodeAnalysis.CSharp" ? "Governance" : "";
            if (owner != module) findings.Add(new("PACKAGE-OWNER", module, "Unexpected production package " + package, "Move the package to its provider, lifecycle adapter or checks project"));
        }
        return findings;
    }
}
