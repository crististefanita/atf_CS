package com.atf.governance.bridge;

import atf.governance.ProjectScope;
import atf.governance.documentation.DocumentationGovernanceSupport.Violation;
import atf.governance.documentation.links.DocumentationLocalLinks;
import atf.governance.markdown.MarkdownSource;
import com.fasterxml.jackson.databind.ObjectMapper;
import java.io.BufferedReader;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.ArrayList;
import java.util.List;

/** Bridges an explicit Markdown inventory to the original shared link and publication verifiers. */
public final class MarkdownLinkAudit {
    private static final ObjectMapper JSON = new ObjectMapper();

    record Request(String root, List<String> documents) { }
    record Finding(String rule, String path, String message, String hint) { }
    record Result(String coordinate, int documents, List<Finding> findings) { }

    private MarkdownLinkAudit() { }

    public static void main(String[] args) throws Exception {
        GovernancePublication.verify(DocumentationLocalLinks.class, JSON);

        var input = new BufferedReader(new InputStreamReader(System.in, StandardCharsets.UTF_8));
        var request = JSON.readValue(input.readLine(), Request.class);
        var root = Path.of(request.root()).toRealPath();
        var scope = ProjectScope.required(root, request.documents());
        var findings = new ArrayList<Violation>();
        for (var file : scope.files()) {
            if (!file.getFileName().toString().endsWith(".md"))
                throw new IllegalArgumentException("GOV-DOC-SCOPE: only Markdown files belong in this audit");
            var source = MarkdownSource.parse(Files.readString(file));
            DocumentationLocalLinks.validate(file, root, source.visibleLines(), DocumentationLocalLinks.Profile.references(), findings);
        }
        var result = new Result(GovernancePublication.KIT, scope.files().size(), findings.stream().map(finding -> new Finding(
                finding.code(), finding.file().toString().replace('\\', '/'), "Line " + finding.line() + ": " + finding.finding(), finding.fix())).toList());
        JSON.writeValue(new OutputStreamWriter(System.out, StandardCharsets.UTF_8), result);
    }
}
