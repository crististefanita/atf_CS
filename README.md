# ATF — C# automation, original Java evidence

<a id="at-a-glance"></a>

## At a glance

ATF runs one Shop suite through either Playwright or Selenium. UI and HTTP observations feed named comparisons, and Extent associates the result with the original actions and supporting evidence.

- **Owns:** Eleven .NET modules cover configuration, UI, API, lifecycle, Shop, reporting, retrieval and governance.
- **Boundary:** A provider owns browser mechanics. The Java Reporting JAR owns Extent rendering through a local process.
- **Verification:** [Testing](docs/Testing.md) specifies how to admit the six Shop cases and reconcile the native result with its original report.

<a id="technology-stack"></a>

<details>
<summary><strong>Technology stack — runtime, reporting and verification</strong></summary>

Selections follow project declarations; `source` denotes a local reference. Scopes distinguish runtime, reporting and verification.

| Technology | Selection | Purpose | Declaration |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compile C# and host native checks | [Declaration](global.json) |
| NUnit | 4.3.2 | `runtime / verification` — Invocation lifecycle and native verdicts | [Declaration](config/dotnet/Packages.props) |
| Playwright | 1.65.1 | `runtime` — Asynchronous Chromium provider | [Declaration](config/dotnet/Packages.props) |
| Selenium | 4.54.0 | `runtime` — WebDriver Chromium provider | [Declaration](config/dotnet/Packages.props) |
| Java | 21 | `reporting / verification` — Host the two published Java libraries | [Declaration](atf-reporting/bridge/pom.xml) |
| Reporting | 1.0.0-j35 | `reporting` — Published evidence API and HTML inspection | [Declaration](lib/atf-reporting-1.0.0-j35.pom) |
| ExtentReports | 5.1.2 | `reporting` — HTML inside the original Java publication | [Declaration](lib/atf-reporting-1.0.0-j35.pom) |
| Governance Kit | 1.0.0-g19 | `verification` — Shared Markdown links and test-change governance | [Declaration](lib/governance-provenance.json) |
| Mermaid | Markdown | `documentation` — Architecture and evidence diagrams | [Declaration](docs/Architecture.md) |

</details>

## From expectation to evidence

The same Shop case produces a verdict and an explanation in the report.

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Runner["NUnit"] -->|runs| Case["Shop case"]
    Case -->|collects| Observed["Observations"]
    Observed -->|feed| Check["Comparison"]
    Check -->|supports| Native["Native verdict"]
    Check -->|explains| Report["Extent HTML"]
```

<details>
<summary><strong>Legend — execution and evidence ownership</strong></summary>

- NUnit starts the configured Playwright or Selenium engine. The Shop case uses the shared UI contract.
- The Shop case owns expected values and attaches API evidence only when the scenario requires it.
- The native result records the verdict. The run ID binds the original Extent HTML and audit to that selection.

</details>

<details>
<summary>References</summary>

- [Architecture](docs/Architecture.md)
- [Testing strategy](docs/testing/ATF_TestingStrategy.md) · [Test selections and evidence](docs/Testing.md)

</details>

## Module ownership

Each folder sits at the repository root and owns its README, production sources and checks.

| Folder | Responsibility | Details |
|---|---|---|
| `atf-core` | Immutable configuration, comparisons and preserved failures | [Core](atf-core/README.md) |
| `atf-api` | Bounded client, redacted HTTP evidence and passive capture | [API](atf-api/README.md) |
| `atf-ui` | Neutral engine contract and audited operations | [UI](atf-ui/README.md) |
| `atf-playwright` | Playwright browser acquisition and release | [Playwright](atf-playwright/README.md) |
| `atf-selenium` | WebDriver browser acquisition and release | [Selenium](atf-selenium/README.md) |
| `atf-reporting` | C# evidence transport to the original Java renderer | [Reporting](atf-reporting/README.md) |
| `atf-nunit` | Native invocation outcomes and cleanup ownership | [NUnit](atf-nunit/README.md) |
| `atf-shop-contracts` | Shop API rules and independent order expectations | [Contracts](atf-shop-contracts/README.md) |
| `atf-shop` | Shop pages, services and the six shared scenarios | [Shop](atf-shop/README.md) |
| `atf-rag` | Read-only retrieval with source citations | [RAG](atf-rag/README.md) |
| `atf-governance` | Source, document and publication contracts | [Governance](atf-governance/README.md) |

## Run and understand

The catalog case reads the named product and compares its identity and purchase state.
The account and checkout cases use their own test data and verify the resulting state.

<details>
<summary><strong>Build, default checks and the same Shop suite on either engine</strong></summary>

```powershell
./build.ps1 -Locked
./test.ps1
./test.ps1 -Engine playwright -IncludeUi
./test.ps1 -Engine selenium -IncludeUi
```

</details>

Read [architecture](docs/Architecture.md), [configuration](docs/Configuration.md),
[testing strategy](docs/testing/ATF_TestingStrategy.md) and the [reporting contract](docs/Reporting.md).
[Active feedback](docs/feedback/README.md) records work with an owner and an observable closure criterion.

## Failure ownership

The NUnit adapter attempts resource release after setup, body or reporting failure. The [lifecycle contract](docs/Architecture.md) explains how the primary cause is preserved.

## Accepted Extent reports

The retained catalog snapshots bind their original revision, native outcome and rendering evidence. Current qualification starts with a fresh execution of the selected scope.

| Engine | Qualified report | Details |
|---|---|---|
| Playwright | [Extent HTML](artifacts/reports/accepted/playwright/extent-report.html) | [Catalog and refresh](artifacts/reports/README.md) |
| Selenium | [Extent HTML](artifacts/reports/accepted/selenium/extent-report.html) | Same evidence contract |

- At 1100 px the compact navigator leaves space for evidence; [offline checks](atf-reporting/src/test/Report.RenderChecks/README.md) inspect tables and interaction.
- [Reporting](docs/Reporting.md) and [semantic governance](docs/governance/Governance.md) retain failure/skip context without invented business success.
- The [documentation standard](docs/governance/Documentation.md) owns visible orientation, closed inventories and verifiable claims.
