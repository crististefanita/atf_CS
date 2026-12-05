using Atf.Core;
using Atf.UI;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Text.RegularExpressions;

namespace Atf.Governance.Checks;

public sealed class UiCatalogExamplesTests
{
    [Test]
    public void DocumentedExamplesCompileAgainstTheLiveNeutralUi()
    {
        var root = RunConfiguration.FindRoot();
        var catalog = File.ReadAllText(Path.Combine(root, "atf-ui", "README.md"));
        var examples = Regex.Matches(catalog, @"(?m)^\x60{3}csharp\r?\n([\s\S]*?)^\x60{3}\s*$");
        Assert.That(examples, Is.Not.Empty, "Repair hint: restore the executable UI examples.");
        foreach (Match example in examples)
        {
            var errors = Compile(example.Groups[1].Value);
            var line = 1 + catalog[..example.Index].Count(character => character == '\n');
            Assert.That(errors, Is.Empty, $"DOC-UI-EXAMPLE atf-ui/README.md:{line}: use current UiActions names and parameters.");
        }
        RejectChangedCall(examples, "ui.ExpectTextAsync(", "ui.ExpectMissingTextAsync(");
        RejectChangedCall(examples, "countryCss, countryLabel);", "countryCss, 42);");
    }

    private static void RejectChangedCall(MatchCollection examples, string original, string changed)
    {
        var snippet = examples.Select(example => example.Groups[1].Value)
            .FirstOrDefault(body => body.Contains(original, StringComparison.Ordinal));
        Assert.That(snippet, Is.Not.Null, "Repair hint: restore the example call " + original);
        Assert.That(Compile(snippet!.Replace(original, changed, StringComparison.Ordinal)), Is.Not.Empty,
            "Repair hint: compilation must reject UI call drift: " + changed);
    }

    [Test]
    public void BothProvidersRouteReadersToTheSharedExamples()
    {
        var root = RunConfiguration.FindRoot();
        foreach (var provider in new[] { "atf-playwright", "atf-selenium" })
        {
            var markdown = File.ReadAllText(Path.Combine(root, provider, "README.md"));
            foreach (var anchor in new[] { "ui-catalog-example", "ui-select-example" })
                Assert.That(markdown, Does.Contain("../atf-ui/README.md#" + anchor),
                    $"DOC-UI-EXAMPLE: Restore the shared example link in {provider}/README.md.");
        }
    }

    private static string[] Compile(string snippet)
    {
        var example = CSharpSyntaxTree.ParseText("""
            using System;
            using System.Threading.Tasks;
            using Atf.UI;
            internal class UiGuideProbe {
                internal async Task Example(UiActions ui, Uri catalogUri, string productId, string expectedName, string countryLabel) {
            """ + "\n" + snippet + "\n    }\n}\n", path: "atf-ui/README.md");
        var platform = (string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!;
        var references = platform.Split(Path.PathSeparator)
            .Concat([typeof(UiActions).Assembly.Location, typeof(ElementState).Assembly.Location,
                typeof(Atf.Api.TrafficJournal).Assembly.Location])
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(file => MetadataReference.CreateFromFile(file));
        var compilation = CSharpCompilation.Create("UiGuideProbe", [example],
            references, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        return compilation.GetDiagnostics().Where(item => item.Severity == DiagnosticSeverity.Error)
            .Select(item => item.ToString()).ToArray();
    }
}
