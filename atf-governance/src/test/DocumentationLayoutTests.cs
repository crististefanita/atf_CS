using Atf.Governance;
using Atf.Core;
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
    public async Task WrappedParagraphsAndConsecutiveDenseProseCannotBypassReadableLimits()
    {
        const string repaired = "One short explanation.\n\n- Configuration owns admission.\n- Native results own their verdict.\n";
        Reject("First statement.\nSecond statement.\nThird statement.\nFourth statement.", "DOC-PROSE", repaired);
        Reject("First point. Second point.\n\nThird point. Fourth point.\n\nFifth point. Sixth point.", "DOC-PROSE-RUN", repaired);
        Assert.That(Inspect(".NET 10 selects the runtime. `Module.Owner` remains technical vocabulary.\n\n- Use clear owners."), Is.Empty);
        var fixture = Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "compact-prose-" + Guid.NewGuid().ToString("N")));
        var guide = Path.Combine(fixture.FullName, "README.md");
        try
        {
            File.WriteAllText(guide, string.Concat(Enumerable.Repeat("Name the adapter before starting a browser operation.\n", 5)));
            var root = RunConfiguration.FindRoot();
            var invalid = await SharedMarkdownLinks.InspectAsync(root, fixture.FullName, ["README.md"]);
            Assert.That(invalid.Any(finding => finding.Rule == "DOC-READING" &&
                finding.Hint.Contains("table for comparisons", StringComparison.Ordinal) &&
                finding.Hint.Contains("diagram with a legend", StringComparison.Ordinal)), Is.True,
                string.Join("\n", invalid));
            File.WriteAllText(guide, "| Boundary | Owner |\n|---|---|\n| Browser lifetime | Adapter |\n\n" +
                "See [the ownership guide](https://example.invalid/" + string.Concat(Enumerable.Repeat("owner/", 50)) + ") for details.");
            var repairedGuide = await SharedMarkdownLinks.InspectAsync(root, fixture.FullName, ["README.md"]);
            Assert.That(repairedGuide, Is.Empty, string.Join("\n", repairedGuide));
        }
        finally
        {
            File.Delete(guide);
            fixture.Delete();
        }
    }
}
