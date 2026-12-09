package com.atf.governance.bridge;

import atf.governance.documentation.profiled.DiagramSupportRules;
import atf.governance.documentation.tables.EvidenceTableRules;
import atf.governance.markdown.MarkdownChecks;
import atf.governance.markdown.MarkdownChecks.Check;
import atf.governance.markdown.MarkdownSource;
import atf.governance.markdown.MermaidGraph;
import java.io.IOException;
import java.nio.file.Files;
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
    private static final int COMPACT_PROSE_CHARACTERS = 224;
    private static final Pattern READING_LINK = Pattern.compile("\\[([^\\]]+)\\]\\([^\\n)]+\\)");
    private static final Pattern PRESENTATION = Pattern.compile("(?i)<(?:style|font|div)\\b|<[^>]*\\bstyle\\s*=");
    private static final DiagramSupportRules.FlowProfile FLOW = new DiagramSupportRules.FlowProfile(
            Set.of("flowchart", "graph"), Set.of("LR"), 3, 2, 3, true);
    private static final DiagramSupportRules.SupportProfile SUPPORT = new DiagramSupportRules.SupportProfile(
            Pattern.compile("(?i)^Legend(?:ă)?\\b"), Pattern.compile("(?i)^(?:References|Referințe)\\b"),
            2, 5, 200, true, true);
    private static final Set<String> LITERAL_LANGUAGES = Set.of("markdown", "md", "html", "mermaid", "json", "xml", "yaml", "cs", "csharp", "java");

    private static final String UI_GUIDE = "atf-ui/README.md";
    private static final EvidenceTableRules.Profile UI_OPERATIONS = new EvidenceTableRules.Profile(
            List.of(List.of("Task", "UiActions", "When to use it"), List.of("Acțiune", "UiActions", "Când o folosești")),
            1, List.of(), List.of(0, 2));
    private static final Pattern UI_METHOD = Pattern.compile(
            "(?m)^    public\\h+(?:async\\h+|<[^>]+>\\h+)?[\\w.<>,?\\h]+?\\h+(\\w+)(?:<[^>]+>)?\\h*\\(");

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
        if (relative.equals(UI_GUIDE)) findings.addAll(uiOperations(root, source));
        if (relative.equals("docs/governance/RAG.md")) findings.addAll(ragSelection(root, relative, source));
        findings.addAll(MarkdownChecks.presentation(source, PRESENTATION));
        findings.addAll(MarkdownChecks.collapsedCommands(source, COMMAND, LITERAL_LANGUAGES));
        findings.addAll(DiagramSupportRules.inspect(source, FLOW, SUPPORT));
        if (relative.equals("README.md")) findings.addAll(openingFlow(source));
        findings.addAll(compactProse(source));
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

    private static List<Check> compactProse(MarkdownSource source) {
        var lines = source.lines().stream().map(line -> new MarkdownSource.Line(line.number(),
                line.text().stripLeading().startsWith(">") ? "" : READING_LINK.matcher(line.text()).replaceAll("$1"),
                line.depth())).toList();
        return MarkdownChecks.prose(new MarkdownSource(lines, List.of(), List.of(), List.of()), COMPACT_PROSE_CHARACTERS).stream()
                .map(check -> new Check(check.code(), check.line(), check.observed(),
                        "Keep one decision per paragraph. Use a table for comparisons, a list for steps, and a horizontal diagram with a legend for flow.")).toList();
    }

    private static List<Check> uiOperations(Path root, MarkdownSource source) {
        String hint = "List each public page operation from UiActions once in the visible UI catalog.";
        Set<String> methods;
        try {
            methods = UI_METHOD.matcher(Files.readString(root.resolve("atf-ui/src/main/UiActions.cs")))
                    .results().map(match -> match.group(1)).filter(method -> !Set.of("ReleaseBrowserAsync").contains(method))
                    .collect(java.util.stream.Collectors.toUnmodifiableSet());
        } catch (IOException error) {
            methods = Set.of();
        }
        if (methods.isEmpty()) return List.of(new Check("DOC-UI-OPERATIONS", 1,
                "Cannot read the public UiActions operation declarations", "Check the UiActions source path and declarations."));
        var findings = new ArrayList<Check>();
        for (var finding : EvidenceTableRules.inspect(root, UI_GUIDE, source, UI_OPERATIONS, methods))
            findings.add(new Check("DOC-UI-OPERATIONS", finding.line(), finding.kind() + " " + finding.keys(), hint));
        var methodCells = methods.stream().map(method -> "`" + method + "`").collect(java.util.stream.Collectors.toSet());
        for (var table : source.tables()) {
            if (!UI_OPERATIONS.headings().contains(table.rows().getFirst())) continue;
            for (int row = 2; row < table.rows().size(); row++) {
                var cells = table.rows().get(row);
                if (cells.size() == 3 && !methodCells.contains(cells.get(1)))
                    findings.add(new Check("DOC-UI-OPERATIONS", table.start() + row,
                            "Unsupported or combined operation " + cells.get(1), hint));
            }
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

    private static List<Check> openingFlow(MarkdownSource source) {
        return source.blocks().stream().filter(block -> block.language().equals("mermaid")).findFirst()
                .filter(block -> {
                    var graph = MermaidGraph.parse(block.body());
                    return Set.of("flowchart", "graph").contains(graph.type())
                            && (graph.nodes().size() > 6 || hasSixStageWalk(graph));
                }).map(block -> List.of(new Check("DOC-DIAGRAM-OVERVIEW", block.start(),
                        "Opening flow has more than six nodes or spans six stages",
                        "Keep one question and at most five left-to-right stages. Combine sibling details in the legend; split a second question into its own diagram.")))
                .orElseGet(List::of);
    }

    private static boolean hasSixStageWalk(MermaidGraph graph) {
        var destinations = graph.nodes();
        for (int link = 0; link < 5; link++) {
            var previous = destinations;
            destinations = graph.edges().stream().filter(edge -> previous.contains(edge.from()))
                    .map(MermaidGraph.Edge::to).collect(java.util.stream.Collectors.toUnmodifiableSet());
            if (destinations.isEmpty()) return false;
        }
        return true;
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
