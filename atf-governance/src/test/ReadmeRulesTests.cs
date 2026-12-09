using Atf.Core;
using Atf.Governance;
using Atf.Governance.Documentation;
using Atf.Governance.Policy;
using System.Xml.Linq;
namespace Atf.Governance.Checks;

public sealed class ReadmeRulesTests
{
    private const string Verification = "src/test/Atf.Core.Checks.csproj";
    private static readonly IReadOnlyDictionary<string, TechnologySelection> Choices = new Dictionary<string, TechnologySelection>
    {
        [".NET SDK"] = new("10.0.404", "../global.json", "build")
    };
    private static string Example(string language)
    {
        var ro = language == "ro";
        var heading = ro ? "Pe scurt" : "At a glance";
        var owns = ro ? "Responsabilitate" : "Owns";
        var boundary = ro ? "Graniță" : "Boundary";
        var verify = ro ? "Verificare" : "Verification";
        var summary = ro ? "Tehnologii — execuție, raportare și verificare" : "Technology stack — runtime, reporting and verification";
        var headers = ro ? "| Tehnologie | Selecție | Rol | Declarație |" : "| Technology | Selection | Purpose | Declaration |";
        return "# Owner\n\n<a id=\"at-a-glance\"></a>\n## " + heading + "\n\n"
            + "A concise module contract.\n\n- **" + owns + ":** Immutable configuration and observations.\n"
            + "- **" + boundary + ":** External browser SDKs belong to providers.\n"
            + "- **" + verify + ":** [Native contracts](" + Verification + ") reject invalid settings.\n\n"
            + "<a id=\"technology-stack\"></a>\n<details>\n<summary><strong>" + summary + "</strong></summary>\n\n"
            + headers + "\n|---|---|---|---|\n| .NET SDK | 10.0.404 | `build` — Compile the C# owner | [SDK](../global.json) |\n\n</details>\n\n## Flow\n\nSee the owner.\n";
    }

    [Test]
    public void OrientationAndSecondaryInventoryRejectIndependentDefectsWithRepairHints()
    {
        const string path = "atf-core/README.md";
        foreach (var language in new[] { "en", "ro" })
        {
            var valid = Example(language);
            var heading = language == "en" ? "At a glance" : "Pe scurt";
            var owns = language == "en" ? "Owns" : "Responsabilitate";
            var boundary = language == "en" ? "Boundary" : "Graniță";
            var verify = language == "en" ? "Verification" : "Verificare";
            var wrong = new (string Text, string Rule)[]
            {
                (valid.Replace("## " + heading, "## Overview", StringComparison.Ordinal), "DOC-README-ORIENTATION"),
                (valid + "\n## " + heading, "DOC-README-ORIENTATION"),
                (valid.Replace("## " + heading, "## Internals\n\n## " + heading, StringComparison.Ordinal), "DOC-README-ORIENTATION"),
                (valid.Replace("## " + heading, "<details>\n<summary>Hidden</summary>\n\n## " + heading, StringComparison.Ordinal) + "\n</details>", "DOC-README-ORIENTATION"),
                (valid.Replace("- **" + owns + ":**", "- **Other:**", StringComparison.Ordinal), "DOC-README-FACTS"),
                (valid.Replace("- **" + boundary + ":**", "<details>\n<summary>Hidden</summary>\n\n- **" + boundary + ":**", StringComparison.Ordinal).Replace("\n- **" + verify, "\n</details>\n\n- **" + verify, StringComparison.Ordinal), "DOC-README-FACTS"),
                (valid.Replace("Immutable configuration and observations.", new string('x', 241), StringComparison.Ordinal), "DOC-README-FACTS"),
                (valid.Replace("(" + Verification + ")", "(../docs/Architecture.md)", StringComparison.Ordinal), "DOC-README-FACTS"),
                (valid.Replace("<details>", "<details open>", StringComparison.Ordinal), "DOC-README-STACK"),
                (valid.Replace("<strong>", "", StringComparison.Ordinal).Replace("</strong>", "", StringComparison.Ordinal), "DOC-README-STACK"),
                (valid.Replace("<a id=\"technology-stack\"></a>", "## Internals\n\n<a id=\"technology-stack\"></a>", StringComparison.Ordinal), "DOC-README-STACK"),
                (valid.Replace("<a id=\"at-a-glance\"></a>", "", StringComparison.Ordinal), "DOC-README-ANCHOR"),
                (valid.Replace("<a id=\"technology-stack\"></a>", "", StringComparison.Ordinal), "DOC-README-ANCHOR"),
                (valid + "\n<a id=\"technology-stack\"></a>", "DOC-README-ANCHOR"),
                (valid.Replace("Compile the C# owner", new string('x', 161), StringComparison.Ordinal), "DOC-README-TABLE"),
                (valid.Replace("|---|---|---|---|", "|bad|bad|bad|bad|", StringComparison.Ordinal), "DOC-README-TABLE"),
                (valid.Replace("10.0.404 |", "0.0.0 |", StringComparison.Ordinal), "DOC-TECHNOLOGY"),
                (valid.Replace("`build`", "`runtime`", StringComparison.Ordinal), "DOC-TECHNOLOGY"),
                (valid.Replace("(../global.json)", "(src/main/Atf.Core.csproj)", StringComparison.Ordinal), "DOC-TECHNOLOGY"),
                (valid + "\n| .NET SDK | 10.0.404 | `build` — A repeated row | [SDK](../global.json) |", "DOC-README-TABLE"),
                (valid + "\nAllure renders these reports.", "DOC-TECHNOLOGY"),
                ("```markdown\n" + valid + "\n```", "DOC-README-ORIENTATION"),
                ("<!--\n" + valid + "\n-->", "DOC-README-ORIENTATION")
            };
            foreach (var (text, rule) in wrong)
            {
                var findings = ReadmeRules.Inspect(path, text, Choices, Verification, language);
                Assert.That(findings.Any(finding => finding.Rule == rule), Is.True, rule + ": Repair hint: reject the independently changed contract\n" + text);
                Assert.That(findings.All(finding => finding.Path == path && finding.Hint.Length > 0), Is.True);
                Assert.That(ReadmeRules.Inspect(path, valid, Choices, Verification, language), Is.Empty, "Repair hint: restoring the owned contract must pass");
            }
            Assert.That(ReadmeRules.Inspect(path, valid + "\n````markdown\n" + valid + "\n```text\nexample\n```\n````\n~~~markdown\n" + valid + "\n~~~\n<!--\n" + valid + "\n-->", Choices, Verification, language), Is.Empty, "Literal examples cannot duplicate real sections");
            Assert.That(ReadmeRules.Inspect(path, valid, Choices, Verification, language == "en" ? "ro" : "en"), Is.Not.Empty, "Edition headings and disclosures must follow the declared language");
            var catalogue = "\n| Tool | Report | Evidence |\n|---|---|---|\n| .NET SDK | [Result](../global.json) | Native receipt |\n\n| Tool | Report | Revision | Evidence |\n|---|---|---|---|\n| .NET SDK | [Result](../global.json) | selected | Native receipt |\n";
            Assert.That(ReadmeRules.Inspect(path, valid + catalogue, Choices, Verification, language), Is.Empty, "A report catalogue owns different columns from a selected technology inventory");
        }
    }

    [Test]
    public void ModuleInventoriesFollowPhysicalDependenciesAndVerificationScopes()
    {
        var root = RunConfiguration.FindRoot(); var temporary = Directory.CreateTempSubdirectory("atf-readme-models-").FullName;
        try
        {
            var files = new[] { "global.json", "config/dotnet/Packages.props", TechnologyRules.ReportingPom(root),
                    "lib/library-provenance.json", "lib/governance-provenance.json", "atf-reporting/bridge/pom.xml", "atf-governance/bridge/pom.xml" }
                .Concat(BoundaryRules.Modules.SelectMany(module => new[] { BoundaryRules.ProjectPath(module), BoundaryRules.ProjectPath(module, checks: true) }));
            foreach (var file in files) { var target = Path.Combine(temporary, file); Directory.CreateDirectory(Path.GetDirectoryName(target)!); File.Copy(Path.Combine(root, file), target); }
            var core = TechnologyRules.ForModule(temporary, "Core");
            Assert.That(core.Keys, Is.EquivalentTo(new[] { ".NET SDK", "NUnit", "NUnit3TestAdapter", "Microsoft.NET.Test.Sdk" }));
            Assert.That(core["NUnit"].Scope, Is.EqualTo("verification"));
            Assert.That(core["NUnit"].Owner, Is.EqualTo("src/test/Atf.Core.Checks.csproj"));
            Assert.That(TechnologyRules.ForModule(temporary, "Shop")["Atf.Playwright"].Scope, Is.EqualTo("verification"));
            Assert.That(TechnologyRules.ForModule(temporary, "Shop")["Atf.Core"].Owner, Is.EqualTo("../atf-core/src/main/Atf.Core.csproj"));
            Assert.That(TechnologyRules.ForModule(temporary, "Reporting")["ExtentReports"].Scope, Is.EqualTo("reporting"));
            Assert.That(TechnologyRules.ForModule(temporary, "Reporting")["Java"].Owner, Is.EqualTo("bridge/pom.xml"));
            var declaration = Path.Combine(temporary, BoundaryRules.ProjectPath("Core"));
            var project = XDocument.Load(declaration);
            project.Root!.Add(new XElement("ItemGroup", new XElement("PackageReference", new XAttribute("Include", "Microsoft.Playwright"), new XAttribute("VersionOverride", "9.8.7"))));
            project.Save(declaration);
            var changed = TechnologyRules.ForModule(temporary, "Core");
            Assert.That(changed["Microsoft.Playwright"], Is.EqualTo(new TechnologySelection("9.8.7", "src/main/Atf.Core.csproj", "runtime")));
            Assert.That(core.ContainsKey("Microsoft.Playwright"), Is.False, "The original source model must not change with a later projection");
            var checksFile = Path.Combine(temporary, BoundaryRules.ProjectPath("Shop", checks: true));
            var checks = XDocument.Load(checksFile);
            checks.Descendants("ProjectReference").Single(element => ((string)element.Attribute("Include")!).Contains("Atf.Playwright", StringComparison.Ordinal)).Remove();
            checks.Save(checksFile);
            Assert.That(TechnologyRules.ForModule(temporary, "Shop").ContainsKey("Atf.Playwright"), Is.False);
        }
        finally { Directory.Delete(temporary, true); }
    }
}
