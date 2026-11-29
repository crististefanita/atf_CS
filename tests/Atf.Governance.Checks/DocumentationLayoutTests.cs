using Atf.Core;
using Atf.Governance;
namespace Atf.Governance.Checks;

public sealed class DocumentationLayoutTests
{
    private static IReadOnlyList<Finding> Inspect(string text) => DocumentationRules.Inspect(RunConfiguration.FindRoot(), "docs/Testing.md", text);
    private const string Diagram = "```mermaid\nflowchart LR\nA[Source] -->|captures| B[Contract] -->|verifies| C[Evidence]\n```\n\n<details>\n<summary>Legend — source and proof</summary>\n\nArrows show the named relationships; evidence has its own owner.\n\n</details>\n";
    private static void Reject(string invalid, string rule, string repaired)
    {
        var findings = Inspect(invalid);
        Assert.That(findings.Any(finding => finding.Rule == rule), Is.True, rule + ": Repair hint: reject the specific changed document contract\n" + invalid);
        Assert.That(findings.All(finding => finding.Hint.Length > 0 && finding.Message.StartsWith("Line ", StringComparison.Ordinal)), Is.True);
        Assert.That(Inspect(repaired), Is.Empty, "Repair hint: restoring a useful document must remove the finding");
    }
    [Test]
    public void WrappedParagraphsAndConsecutiveDenseProseCannotBypassReadableLimits()
    {
        const string repaired = "One short explanation.\n\n- Configuration owns admission.\n- Native results own their verdict.\n";
        Reject("First statement.\nSecond statement.\nThird statement.\nFourth statement.", "DOC-PROSE", repaired);
        Reject(string.Join("\n", Enumerable.Repeat(new string('x', 110), 5)), "DOC-PROSE", repaired);
        Reject("`" + new string('x', 501) + "`", "DOC-PROSE", repaired);
        Reject("First point. Second point.\n\nThird point. Fourth point.\n\nFifth point. Sixth point.", "DOC-PROSE-RUN", repaired);
        Assert.That(Inspect(".NET 10 selects the runtime. `Module.Owner` remains technical vocabulary.\n\n- Use clear owners."), Is.Empty);
    }
    [Test]
    public void FlowchartsNeedCompactConceptsExplicitRelationshipsAndTheirOwnImmediateLegend()
    {
        Reject(Diagram.Replace("A[Source]", "A[An unnecessarily oversized inventory of implementation classes]", StringComparison.Ordinal), "DOC-DIAGRAM-LABEL", Diagram);
        Reject(Diagram.Replace("-->|captures|", "-->", StringComparison.Ordinal), "DOC-DIAGRAM-EDGE", Diagram);
        Reject(Diagram.Replace("|captures|", "|a relationship explained with a full sentence|", StringComparison.Ordinal), "DOC-DIAGRAM-EDGE", Diagram);
        Reject(Diagram.Replace("\n<details>", "\nA paragraph separates the legend.\n\n<details>", StringComparison.Ordinal), "DOC-LEGEND", Diagram);
        Reject(Diagram.Replace("\n<details>", "\n## A different question\n\n<details>", StringComparison.Ordinal), "DOC-LEGEND", Diagram);
        Reject(Diagram.Replace("flowchart LR", "flowchart TB", StringComparison.Ordinal), "DOC-DIRECTION", Diagram);
        Assert.That(Inspect("````markdown\n" + Diagram + "\n````\n\n<!--\n" + Diagram.Replace("-->", "--&gt;", StringComparison.Ordinal) + "\n-->"), Is.Empty);
    }
    [Test]
    public void TablesRecipesAndPresentationMarkupHaveBoundedConstructiveAdmission()
    {
        const string table = "| Owner | Contract |\n|---|---|\n| UI | Observe once; preserve A \\| B as data |\n";
        Reject(table.Replace("|---|---|", "|---|bad|", StringComparison.Ordinal), "DOC-TABLE", table);
        Reject(table.Replace("| UI |", "| UI | extra |", StringComparison.Ordinal), "DOC-TABLE", table);
        Reject(table.Replace("Observe once", new string('x', 241), StringComparison.Ordinal), "DOC-TABLE", table);
        const string recipe = "~~~powershell\n& dotnet test\n~~~\n";
        const string closed = "<details>\n<summary>Native command</summary>\n\n" + recipe + "\n</details>\n";
        Reject(recipe, "DOC-COMMAND", closed);
        Reject(closed.Replace("</summary>\n\n", "</summary>\n", StringComparison.Ordinal), "DOC-DISCLOSURE", closed);
        Reject("<div style=\"font-size:30px\">A custom document font</div>", "DOC-STYLE", table);
        Assert.That(Inspect("````markdown\n" + recipe + "\n[Literal example](missing.md)\n````"), Is.Empty);
        Reject("````markdown\nexample\n```\n", "DOC-FENCE", "````markdown\nexample\n```\n````\n");
        var root = RunConfiguration.FindRoot();
        Assert.That(DocumentationRules.Inspect(root, "lib/README.md", "# Library\n\n## Operations\n").Any(finding => finding.Rule == "DOC-README-SHAPE"), Is.True);
        Assert.That(DocumentationRules.Inspect(root, "lib/README.md", "# Library\n\n## At a glance\n\nThe publication owns evidence rendering.\n"), Is.Empty);
    }
}
