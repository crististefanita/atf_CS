using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Xml.Linq;
namespace Atf.Governance;

public static class BoundaryRules
{
    public static IReadOnlyList<string> Modules { get; } = Array.AsReadOnly(new[] { "Core", "Api", "UI", "Playwright", "Selenium", "Reporting", "NUnit", "Shop", "Rag", "Governance" });
    public static IReadOnlyList<Finding> Inspect(string module, string path, string source)
    {
        var findings = new List<Finding>(); var tree = CSharpSyntaxTree.ParseText(source); var syntax = tree.GetRoot();
        void Add(string rule, string message, string hint) => findings.Add(new(rule, path, message, hint));
        if (tree.GetDiagnostics().Any(d => d.Severity == DiagnosticSeverity.Error)) Add("SOURCE-PARSE", "Source cannot be parsed", "Repair syntax before evaluating module ownership");
        var ns = syntax.DescendantNodes().OfType<BaseNamespaceDeclarationSyntax>().FirstOrDefault()?.Name.ToString();
        if (ns == null || !(ns == "Atf." + module || ns.StartsWith("Atf." + module + ".", StringComparison.Ordinal))) Add("NAMESPACE-OWNER", "Namespace differs from the module", "Use Atf." + module + " and matching subdirectories");
        var prefix = path.Replace('\\', '/').StartsWith("src/", StringComparison.Ordinal) ? "src/Atf." + module + "/" : "tests/Atf." + module + ".Checks/";
        if (path.Replace('\\', '/').StartsWith(prefix, StringComparison.Ordinal) && ns != null)
        {
            var relative = path.Replace('\\', '/')[prefix.Length..]; var parent = Path.GetDirectoryName(relative)?.Replace('\\', '.').Replace('/', '.');
            var expected = "Atf." + module + (prefix.StartsWith("tests/", StringComparison.Ordinal) ? ".Checks" : "") + (string.IsNullOrEmpty(parent) ? "" : "." + parent);
            if (ns != expected) Add("NAMESPACE-PATH", "Namespace and source directory diverge", "Use " + expected + " for this path");
        }
        var names = syntax.DescendantNodes().OfType<UsingDirectiveSyntax>().Select(u => u.Name?.ToString() ?? "").Concat(syntax.DescendantNodes().OfType<QualifiedNameSyntax>().Select(n => n.ToString())).Select(name => name.Replace("global::", "", StringComparison.Ordinal)).ToArray();
        bool Uses(string name) => names.Any(n => n == name || n.StartsWith(name + ".", StringComparison.Ordinal));
        if ((Uses("Microsoft.Playwright") && module != "Playwright") || (Uses("OpenQA.Selenium") && module != "Selenium")) Add("SDK-OWNER", "Browser SDK escaped its provider", "Depend on Atf.UI; keep the browser SDK in its own module");
        if (path.StartsWith("src/", StringComparison.Ordinal) && module != "NUnit" && Uses("NUnit.Framework")) Add("TEST-SCOPE", "Test runner escaped the lifecycle adapter", "Keep test attributes in checks and lifecycle integration in Atf.NUnit");
        if (path.StartsWith("src/", StringComparison.Ordinal) && syntax.DescendantNodes().OfType<AttributeSyntax>().Any(a => new[] { "Test", "TestCase", "TestCaseSource" }.Contains(a.Name.ToString().Replace("global::", "", StringComparison.Ordinal).Split('.').Last().Replace("Attribute", "", StringComparison.Ordinal)))) Add("TEST-SCOPE", "Executable test is in production source", "Move the annotated test to the corresponding checks project");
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
            ["Shop"] = ["Core", "UI", "Api"],
            ["Rag"] = [],
            ["Governance"] = ["Core", "Rag"]
        };
        foreach (var edge in model.Descendants("ProjectReference"))
        {
            var include = ((string?)edge.Attribute("Include") ?? "").Replace('\\', '/');
            var name = Path.GetFileNameWithoutExtension(include).Replace("Atf.", "");
            if (!edges[module].Contains(name) || include != "../Atf." + name + "/Atf." + name + ".csproj") findings.Add(new("PROJECT-EDGE", module, "Unexpected production dependency " + name, "Use the neutral owner contract and canonical ../Atf.Owner/Atf.Owner.csproj path; check docs/Architecture.md"));
        }
        foreach (var package in model.Descendants("PackageReference").Select(n => (string)n.Attribute("Include")!))
        {
            var owner = package.StartsWith("Microsoft.Playwright", StringComparison.Ordinal) ? "Playwright" : package.StartsWith("Selenium.", StringComparison.Ordinal) ? "Selenium" : package == "NUnit" ? "NUnit" : package == "Microsoft.CodeAnalysis.CSharp" ? "Governance" : "";
            if (owner != module) findings.Add(new("PACKAGE-OWNER", module, "Unexpected production package " + package, "Move the package to its provider, lifecycle adapter or checks project"));
        }
        return findings;
    }
}
