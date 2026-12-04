using Atf.Governance;
namespace Atf.Governance.Checks;

public sealed class DocumentationLayoutTests
{
    private static IReadOnlyList<Finding> Inspect(string text) => DocumentationRules.Inspect("docs/Testing.md", text);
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
        Reject("First point. Second point.\n\nThird point. Fourth point.\n\nFifth point. Sixth point.", "DOC-PROSE-RUN", repaired);
        Assert.That(Inspect(".NET 10 selects the runtime. `Module.Owner` remains technical vocabulary.\n\n- Use clear owners."), Is.Empty);
    }
}
