# Atf.Reporting

<a id="at-a-glance"></a>

## At a glance

Transport typed .NET observations to the original Java Reporting publication. The publication renders and inspects Extent HTML.

- **Owns:** Serialized protocol, loaded-JAR identity, report sessions and candidate audit.
- **Boundary:** Core is the only production project reference; Java owns rendering and artifact inspection.
- **Verification:** [Native checks](src/test/Atf.Reporting.Checks.csproj) exercise the real JAR, protocol refusals and preserved terminal evidence.

<a id="technology-stack"></a>

<details>
<summary><strong>Technology stack — runtime, reporting and verification</strong></summary>

Selections follow project declarations; `source` denotes a local reference. Scopes distinguish runtime, reporting and verification.

| Technology | Selection | Purpose | Declaration |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compile C# and host native checks | [Declaration](../global.json) |
| Atf.Core | source | `runtime` — Configuration, comparisons and failure ownership | [Declaration](../atf-core/src/main/Atf.Core.csproj) |
| Transport.Probes | source | `verification` — Local process-protocol fault controls | [Declaration](src/test/Atf.Reporting.Checks.csproj) |
| NUnit | 4.3.2 | `verification` — Invocation lifecycle and native verdicts | [Declaration](src/test/Atf.Reporting.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Discover NUnit checks in the native runner | [Declaration](src/test/Atf.Reporting.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Host native execution and TRX results | [Declaration](src/test/Atf.Reporting.Checks.csproj) |
| Java | 21 | `reporting` — Host the original reporting process | [Declaration](bridge/pom.xml) |
| Reporting | 1.0.0-j31 | `reporting` — Published evidence API and HTML inspection | [Declaration](../lib/atf-reporting-1.0.0-j31.pom) |
| ExtentReports | 5.1.2 | `reporting` — HTML inside the original Java publication | [Declaration](../lib/atf-reporting-1.0.0-j31.pom) |

</details>

## Flow and ownership

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Evidence["Typed observations"] -->|serializes| Protocol["JSON-lines"] -->|calls| Publication["Original Java JAR"] -->|renders| HTML["Extent HTML"]
```

<details>
<summary><strong>Legend — relationships and limits</strong></summary>

- Serialization carries the caller’s observations to the original Java renderer.
- A transport acknowledgement confirms receipt. Business proof remains in the comparison.

</details>

<details>
<summary>References</summary>

- [Reporting](../docs/Reporting.md)
- [Evidence catalog](../artifacts/reports/README.md)

</details>

The publication owns CSS and interaction. Each run binds the original HTML and method-keyed evidence to its digest.

| Entry | Purpose |
|---|---|
| [Project](src/main/Atf.Reporting.csproj) | Declared production dependencies |
| [Checks](src/test/Atf.Reporting.Checks.csproj) | Native contracts owned by the module |
| [Architecture](../docs/Architecture.md) | Boundaries and lifecycle |
| [Testing](../docs/Testing.md) | Selection and proof limits |

## Transport and terminal evidence

- EOF, corrupt replies and cancellation after dispatch make a session unusable; correlated operation refusals remain recoverable.
- Concurrent release awaits one completion; candidate paths resolve against the captured root.
- extent-report.html is the published name; [render acceptance](src/test/Report.RenderChecks/README.md) inspects the saved artifact.
- Pending mechanics stay with failure or skip; the [reporting contract](../docs/Reporting.md) rejects PASS without validation.

See the [documentation standard](../docs/governance/Documentation.md).
