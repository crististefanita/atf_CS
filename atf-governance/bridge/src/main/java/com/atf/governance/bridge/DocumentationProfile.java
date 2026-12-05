package com.atf.governance.bridge;

import atf.governance.documentation.profiled.DiagramSupportRules;
import atf.governance.documentation.tables.EvidenceTableRules;
import atf.governance.markdown.MarkdownChecks;
import atf.governance.markdown.MarkdownChecks.Check;
import atf.governance.markdown.MarkdownSource;
import atf.governance.markdown.MermaidGraph;
import java.nio.file.Path;
import java.util.ArrayList;
import java.util.List;
import java.util.Set;
import java.util.regex.Pattern;

/** The CS reading limits and command vocabulary, applied to shared Markdown and Mermaid facts. */
final class DocumentationProfile {
    private static final String COMPACT_FLOW = "%%{init: {\"theme\":\"neutral\",\"themeVariables\":{\"fontSize\":\"15px\"},\"flowchart\":{\"curve\":\"linear\",\"nodeSpacing\":24,\"rankSpacing\":20,\"padding\":8}}}%%";
    private static final Pattern COMMAND = Pattern.compile(
            "^\\s*(?:&\\s+)?(?:dotnet|mvn|\\.[/\\\\](?:build|test)\\.ps1)(?:\\s|$)", Pattern.CASE_INSENSITIVE);
    private static final Pattern PRESENTATION = Pattern.compile("(?i)<(?:style|font|div)\\b|<[^>]*\\bstyle\\s*=");
    private static final DiagramSupportRules.FlowProfile FLOW = new DiagramSupportRules.FlowProfile(
            Set.of("flowchart", "graph"), Set.of("LR"), 3, 2, 3, true);
    private static final DiagramSupportRules.SupportProfile SUPPORT = new DiagramSupportRules.SupportProfile(
            Pattern.compile("(?i)^Legend(?:ă)?\\b"), Pattern.compile("(?i)^(?:References|Referințe)\\b"),
            2, 5, 200, true, true);
    private static final Set<String> LITERAL_LANGUAGES = Set.of("markdown", "md", "html", "mermaid", "json", "xml", "yaml", "cs", "csharp", "java");

    private static final java.util.Map<String, Path> RAG_TESTS = java.util.Map.of(
            "node --test pilot.test.mjs", Path.of("atf-rag/pilot/pilot.test.mjs"),
            "SourceRetrievalTests", Path.of("atf-rag/src/test/SourceRetrievalTests.cs"),
            "NativeRunEvidenceTests", Path.of("atf-governance/src/test/NativeRunEvidenceTests.cs"),
            "ProjectGovernanceTests", Path.of("atf-governance/src/test/ProjectGovernanceTests.cs"));
    private static final List<List<String>> RAG_HEADINGS = List.of(
            List.of("Review need", "Native selector", "Test source"),
            List.of("Ce verifici", "Selector nativ", "Sursa testului"));

    private DocumentationProfile() { }

    static List<Check> inspect(Path root, String relative, MarkdownSource source) {
        var findings = new ArrayList<Check>();
        findings.addAll(MarkdownChecks.typedFences(source));
        findings.addAll(MarkdownChecks.disclosures(source));
        findings.addAll(MarkdownChecks.tables(source));
        if (relative.equals("docs/RAG.md")) findings.addAll(ragSelection(root, relative, source));
        findings.addAll(MarkdownChecks.presentation(source, PRESENTATION));
        findings.addAll(MarkdownChecks.collapsedCommands(source, COMMAND, LITERAL_LANGUAGES));
        findings.addAll(DiagramSupportRules.inspect(source, FLOW, SUPPORT));
        var visible = source.lines().stream()
                .map(line -> line.depth() == 0 ? line : new MarkdownSource.Line(line.number(), "", 0)).toList();
        findings.addAll(MarkdownChecks.prose(new MarkdownSource(visible, List.of(), List.of(), List.of()), 500));
        for (var table : source.tables()) {
            var header = table.rows().getFirst();
            int maximum = isTestLevelMatrix(relative, header) ? 6 : 4;
            int columns = header.size();
            var longCell = table.rows().stream().flatMap(List::stream).anyMatch(cell -> cell.codePointCount(0, cell.length()) > 240);
            if (columns < 2 || columns > maximum || longCell)
                findings.add(new Check("DOC-TABLE", table.start(), "Table exceeds the CS reading budget",
                        "Use 2–" + maximum + " columns and cells within 240 characters; link to deeper detail."));
        }
        for (var block : source.blocks()) if (block.language().equals("mermaid")) {
            var graph = MermaidGraph.parse(block.body());
            if (Set.of("flowchart", "graph").contains(graph.type()))
                diagramBudgets(relative, block, graph, findings);
        }
        return List.copyOf(findings);
    }

    private static List<Check> ragSelection(Path root, String path, MarkdownSource source) {
        return RAG_TESTS.keySet().stream().sorted().flatMap(selector -> {
            var selected = new EvidenceTableRules.Profile(RAG_HEADINGS, 1,
                    List.of(new EvidenceTableRules.LinkColumn(2, RAG_TESTS.get(selector)::equals)), List.of(0));
            return EvidenceTableRules.inspect(root, path, source, selected, Set.of(selector)).stream();
        }).distinct().map(finding -> new Check("DOC-RAG-SELECTION", finding.line(),
                "RAG selection table has " + finding.kind() + " for " + finding.keys(),
                "Keep one visible row for each native selector and link its defining test source.")).toList();
    }

    private static boolean isTestLevelMatrix(String relative, List<String> header) {
        return relative.equals("docs/testing/ATF_TestingGuide.md")
                && (header.equals(List.of("Module", "Unit", "Component", "Integration", "E2E", "Main verification boundary"))
                || header.equals(List.of("Modul", "Unitar", "Componentă", "Integrare", "E2E", "Granița verificată")));
    }

    private static boolean usesCompactFlow(String body) {
        return body.lines().findFirst().orElse("").strip().equals(COMPACT_FLOW)
                && body.lines().filter(line -> line.stripLeading().startsWith("%%{")).count() == 1;
    }

    private static void diagramBudgets(String relative, MarkdownSource.Block block, MermaidGraph graph, List<Check> findings) {
        if (graph.nodes().size() > 8)
            findings.add(new Check("DOC-DIAGRAM-SIZE", block.start(), "Flowchart exceeds eight named concepts",
                    "Split independent questions or use a table."));
        int maximum = relative.equals("README.md") ? 18 : 24;
        if (!usesCompactFlow(block.body()))
            findings.add(new Check("DOC-DIAGRAM-STYLE", block.start(), "Flowchart lacks the compact Mermaid profile or overrides it",
                    "Use the compact init shown in the authoring guide as the first line below the Mermaid fence."));
        for (var node : MermaidGraph.quotedNodeLabels(block.body())) {
            String label = node.label();
            if (label.codePointCount(0, label.length()) > maximum || label.toLowerCase(java.util.Locale.ROOT).contains("<br"))
                findings.add(new Check("DOC-DIAGRAM-LABEL", block.start() + node.line(),
                        "Oversized node " + node.id(), "Use one concept of at most " + maximum + " characters; move detail to the legend."));
        }
        if (graph.edges().stream().anyMatch(edge -> edge.label().length() == 1 || edge.label().length() > 16))
            findings.add(new Check("DOC-DIAGRAM-EDGE", block.start(), "Relationship label exceeds the CS reading budget",
                    "Name the relationship with a short verb of 2–16 characters."));
    }
}
