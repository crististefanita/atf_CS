# Atf.Reporting

<a id="at-a-glance"></a>

## At a glance

Transport typed .NET observations to the original Java Reporting publication. The publication renders and inspects Extent HTML.

- **Owns:** Serialized protocol, loaded-JAR identity, report sessions and candidate audit.
- **Boundary:** Core is the only production project reference; Java owns rendering and artifact inspection.
- **Verification:** [Native checks](../../tests/Atf.Reporting.Checks/Atf.Reporting.Checks.csproj) exercise the real JAR, protocol refusals and preserved terminal evidence.

<a id="technology-stack"></a>

<details>
<summary><strong>Technology stack — runtime, reporting and verification</strong></summary>

Selections follow project declarations; `source` denotes a local reference. Scopes distinguish runtime, reporting and verification.

| Technology | Selection | Purpose | Declaration |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compile C# and host native checks | [Declaration](../../global.json) |
| Atf.Core | source | `runtime` — Configuration, comparisons and failure ownership | [Declaration](../Atf.Core/Atf.Core.csproj) |
| Transport.Probes | source | `verification` — Local process-protocol fault controls | [Declaration](../../tests/Atf.Reporting.Checks/Atf.Reporting.Checks.csproj) |
| NUnit | 4.3.2 | `verification` — Invocation lifecycle and native verdicts | [Declaration](../../tests/Atf.Reporting.Checks/Atf.Reporting.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Discover NUnit checks in the native runner | [Declaration](../../tests/Atf.Reporting.Checks/Atf.Reporting.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Host native execution and TRX results | [Declaration](../../tests/Atf.Reporting.Checks/Atf.Reporting.Checks.csproj) |
| Java | 21 | `reporting` — Host the original reporting process | [Declaration](../../bridge/pom.xml) |
| Reporting | 1.0.0-j26 | `reporting` — Published evidence API and HTML inspection | [Declaration](../../lib/atf-reporting-1.0.0-j26.pom) |
| ExtentReports | 5.1.2 | `reporting` — HTML inside the original Java publication | [Declaration](../../lib/atf-reporting-1.0.0-j26.pom) |

</details>

## Flow and ownership

```mermaid
flowchart LR
    Evidence["C# comparisons + PNG"] --> Protocol["Versioned JSON-lines"] --> Publication["Original Java JAR"] --> HTML["Inspected Extent HTML"]
```

<details>
<summary>Legend — ownership and arrow meaning</summary>

Arrows show this module’s responsibility and observation order. They do not independently prove application acceptance.

</details>

The publication owns original CSS and interaction. One byte-bound consumer profile adjusts compact geometry; no .NET renderer is selected.

| Entry | Purpose |
|---|---|
| [Project](Atf.Reporting.csproj) | Declared production dependencies |
| [Checks](../../tests/Atf.Reporting.Checks/Atf.Reporting.Checks.csproj) | Native contracts owned by the module |
| [Architecture](../../docs/Architecture.md) | Boundaries and lifecycle |
| [Testing](../../docs/Testing.md) | Selection and proof limits |

An EOF, corrupt reply or cancelled dispatched request prevents session reuse. A correlated operation refusal still allows valid requests. Channel access and shutdown have one owner; component controls also exercise concurrent disposal.

Report release is shared by concurrent callers. Candidate paths resolve against the captured project root. The published filename is extent-report.html. See the [render audit](../../tests/Report.RenderChecks/README.md).

Interrupted observations retain completed mechanics under failure evidence. A trailing unvalidated action rejects PASS; intentional skip retains its context and remains SKIP. See the [reporting contract](../../docs/Reporting.md).

See the [documentation standard](../../docs/Documentation.md).
