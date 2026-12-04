package com.atf.governance.bridge;

import atf.core.files.AtfJavaSourceReferences;
import atf.governance.LibraryIdentity;
import atf.governance.ProjectScope;
import atf.governance.documentation.DocumentationGovernanceSupport.Violation;
import atf.governance.documentation.links.DocumentationLocalLinks;
import atf.governance.markdown.MarkdownSource;
import atf.governance.publication.PublishedLibrary;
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
    private static final String KIT = "atf.api:atf-governance-kit:1.0.0-g8";
    private static final String CORE = "atf.api:atf-core:1.0.0-c6";

    record Request(String root, List<String> documents) { }
    record Pins(PublishedLibrary.Pair governance, PublishedLibrary.Pair lexicalCore) { }
    record Finding(String rule, String path, String message, String hint) { }
    record Result(String coordinate, int documents, List<Finding> findings) { }

    private MarkdownLinkAudit() { }

    public static void main(String[] args) throws Exception {
        var owner = Path.of("").toRealPath();
        var pins = JSON.readValue(owner.resolve("lib/governance-provenance.json").toFile(), Pins.class);
        if (!KIT.equals(pins.governance().coordinate()) || !CORE.equals(pins.lexicalCore().coordinate()))
            throw new IllegalArgumentException("GOV-PUBLICATION: select the declared Governance Kit and lexical Core pairs");
        PublishedLibrary.verifyPair(owner, pins.governance(), LibraryIdentity.loaded(DocumentationLocalLinks.class));
        PublishedLibrary.verifyPair(owner, pins.lexicalCore(), LibraryIdentity.loaded(AtfJavaSourceReferences.class));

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
        var result = new Result(KIT, scope.files().size(), findings.stream().map(finding -> new Finding(
                finding.code(), finding.file().toString().replace('\\', '/'), "Line " + finding.line() + ": " + finding.finding(), finding.fix())).toList());
        JSON.writeValue(new OutputStreamWriter(System.out, StandardCharsets.UTF_8), result);
    }
}
