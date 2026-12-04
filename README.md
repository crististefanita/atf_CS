# ATF — C# automation, original Java evidence

<a id="at-a-glance"></a>

## At a glance

ATF runs one Shop suite through either Playwright or Selenium. UI and HTTP observations feed named comparisons, and Extent associates the result with the original actions and supporting evidence.

- **Owns:** Ten .NET modules cover configuration, UI, API, lifecycle, Shop, reporting, retrieval and governance.
- **Boundary:** A provider owns browser mechanics. The Java Reporting JAR owns Extent rendering through a local process.
- **Verification:** [Testing strategy](docs/Testing.md) covers component contracts, the six opt-in Shop cases and historical report audits.

<a id="technology-stack"></a>

<details>
<summary><strong>Technology stack — runtime, reporting and verification</strong></summary>

Selections follow project declarations; `source` denotes a local reference. Scopes distinguish runtime, reporting and verification.

| Technology | Selection | Purpose | Declaration |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compile C# and host native checks | [Declaration](global.json) |
| NUnit | 4.3.2 | `runtime / verification` — Invocation lifecycle and native verdicts | [Declaration](Directory.Packages.props) |
| Playwright | 1.65.1 | `runtime` — Asynchronous Chromium provider | [Declaration](Directory.Packages.props) |
| Selenium | 4.54.0 | `runtime` — WebDriver Chromium provider | [Declaration](Directory.Packages.props) |
| Java | 21 | `reporting / verification` — Host the two published Java libraries | [Declaration](bridge/pom.xml) |
| Reporting | 1.0.0-j31 | `reporting` — Published evidence API and HTML inspection | [Declaration](lib/atf-reporting-1.0.0-j31.pom) |
| ExtentReports | 5.1.2 | `reporting` — HTML inside the original Java publication | [Declaration](lib/atf-reporting-1.0.0-j31.pom) |
| Governance Kit | 1.0.0-g8 | `verification` — Shared Markdown navigation rules | [Declaration](lib/governance-provenance.json) |
| Mermaid | Markdown | `documentation` — Architecture and evidence diagrams | [Declaration](docs/Architecture.md) |

</details>

## From expectation to evidence

```mermaid
flowchart LR
    Test["Shop case"] -->|calls| UI["Neutral UI"]
    UI -->|selects| Engine{"Engine"}
    Engine -->|runs| PW["Playwright"]
    Engine -->|runs| SE["Selenium"]
    PW -->|observes| Evidence["UI + HTTP evidence"]
    SE -->|observes| Evidence
    UI -->|compares| Evidence
    Evidence -->|sends| Bridge["Java bridge"]
    Bridge -->|publishes| Report["Extent HTML"]
```

<details>
<summary>Legend — execution and evidence ownership</summary>

- The Shop fixture supplies expected outcomes and selects the provider once.
- The UI port and API lane capture observations. Named comparisons record what matched.
- The Java bridge publishes those values and the original evidence in Extent.

</details>

## Module ownership

| Module | Responsibility | Details |
|---|---|---|
| Atf.Core | Immutable configuration, comparisons and preserved failures | [Core](src/Atf.Core/README.md) |
| Atf.Api | Bounded client, redacted HTTP evidence and passive capture | [API](src/Atf.Api/README.md) |
| Atf.UI | Neutral engine contract and audited operations | [UI](src/Atf.UI/README.md) |
| Atf.Playwright | Playwright browser acquisition and release | [Playwright](src/Atf.Playwright/README.md) |
| Atf.Selenium | WebDriver browser acquisition and release | [Selenium](src/Atf.Selenium/README.md) |
| Atf.Reporting | C# evidence transport to the original Java renderer | [Reporting](src/Atf.Reporting/README.md) |
| Atf.NUnit | Native invocation outcomes and cleanup ownership | [NUnit](src/Atf.NUnit/README.md) |
| Atf.Shop | Shop pages, services and the six shared scenarios | [Shop](src/Atf.Shop/README.md) |
| Atf.Rag | Read-only retrieval with source citations | [RAG](src/Atf.Rag/README.md) |
| Atf.Governance | Source, document and publication contracts | [Governance](src/Atf.Governance/README.md) |

## Run and understand

The catalog case reads the named product and compares its identity and purchase state.
The account and checkout cases use their own test data and verify the resulting state.

<details>
<summary>Build, default checks and the same Shop suite on either engine</summary>

```powershell
./build.ps1 -Locked
./test.ps1
./test.ps1 -Engine playwright -IncludeUi
./test.ps1 -Engine selenium -IncludeUi
```

</details>

Read [architecture](docs/Architecture.md), [configuration](docs/Configuration.md),
[testing strategy](docs/Testing.md) and the [reporting contract](docs/Reporting.md).
[Active feedback](docs/feedback/README.md) records work with an owner and an observable closure criterion.

## Failure ownership

The NUnit adapter attempts resource release after setup, body or reporting failure. The [lifecycle contract](docs/Architecture.md) explains how the primary cause is preserved.

## Accepted Extent reports

The retained catalog snapshots bind their original revision, native outcome and rendering evidence. Current qualification starts with a fresh execution of the selected scope.

| Engine | Qualified report | Details |
|---|---|---|
| Playwright | [Extent HTML](artifacts/reports/accepted/playwright/extent-report.html) | [Catalog and refresh](artifacts/reports/README.md) |
| Selenium | [Extent HTML](artifacts/reports/accepted/selenium/extent-report.html) | Same evidence contract |

- At 1100 px the compact navigator leaves space for evidence; [offline checks](tests/Report.RenderChecks/README.md) inspect tables and interaction.
- [Reporting](docs/Reporting.md) and [semantic governance](docs/Governance.md) retain failure/skip context without invented business success.
- The [documentation standard](docs/Documentation.md) owns visible orientation, closed inventories and verifiable claims.
