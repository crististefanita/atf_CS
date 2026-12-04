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

/** Runs shared documentation rules over an explicit CS document inventory. */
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
        var findings = new ArrayList<Finding>();
        for (var file : scope.files()) {
            if (!file.getFileName().toString().endsWith(".md"))
                throw new IllegalArgumentException("GOV-DOC-SCOPE: only Markdown files belong in this audit");
            var source = MarkdownSource.parse(Files.readString(file));
            String relative = root.relativize(file).toString().replace('\\', '/');
            DocumentationProfile.inspect(relative, source).forEach(check -> findings.add(new Finding(check.code(), relative,
                    "Line " + check.line() + ": " + check.observed(), check.hint())));
            var links = new ArrayList<Violation>();
            DocumentationLocalLinks.validate(file, root, source.visibleLines(), DocumentationLocalLinks.Profile.references(), links);
            links.forEach(link -> findings.add(new Finding(link.code(), link.file().toString().replace('\\', '/'),
                    "Line " + link.line() + ": " + link.finding(), link.fix())));
        }
        var result = new Result(GovernancePublication.KIT, scope.files().size(), List.copyOf(findings));
        JSON.writeValue(new OutputStreamWriter(System.out, StandardCharsets.UTF_8), result);
    }
}
