# ATF — C# automation, original Java evidence

<a id="at-a-glance"></a>

## At a glance

ATF runs the same NUnit business scenario through a configured Playwright or Selenium provider. Expected/actual comparisons stay independent of browser mechanics and produce auditable Extent evidence.

- **Owns:** The .NET modules own configuration, neutral UI and lifecycle; the original Java Reporting JAR owns HTML.
- **Boundary:** One retained catalog scenario; providers are interchangeable and reporting crosses an explicit process boundary.
- **Verification:** [Testing strategy](docs/Testing.md) separates component contracts, the retained browser case and offline report audits.

<a id="technology-stack"></a>

<details>
<summary><strong>Technology stack — runtime, reporting and verification</strong></summary>

Selections follow project declarations; `source` denotes a local reference. Scopes distinguish runtime, reporting and verification.

| Technology | Selection | Purpose | Declaration |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compile C# and host native checks | [Declaration](global.json) |
| NUnit | 4.3.2 | `runtime / verification` — Invocation lifecycle and native verdicts | [Declaration](Directory.Packages.props) |
| Playwright | 1.53.0 | `runtime` — Asynchronous Chromium provider | [Declaration](Directory.Packages.props) |
| Selenium | 4.54.0 | `runtime` — WebDriver Chromium provider | [Declaration](Directory.Packages.props) |
| Java | 21 | `reporting` — Host the original reporting process | [Declaration](bridge/pom.xml) |
| Reporting | 1.0.0-j26 | `reporting` — Published evidence API and HTML inspection | [Declaration](lib/atf-reporting-1.0.0-j26.pom) |
| ExtentReports | 5.1.2 | `reporting` — HTML inside the original Java publication | [Declaration](lib/atf-reporting-1.0.0-j26.pom) |
| Mermaid | Markdown | `documentation` — Architecture and evidence diagrams | [Declaration](docs/Architecture.md) |

</details>

## From expectation to evidence

```mermaid
flowchart LR
    Test["NUnit case"] -->|calls| UI["Neutral UI"]
    UI -->|selects| Engine{"Engine"}
    Engine -->|runs| PW["Playwright"]
    Engine -->|runs| SE["Selenium"]
    UI -->|records| Evidence["Comparisons + PNG"]
    Evidence -->|sends| Bridge["Java bridge"]
    Bridge -->|publishes| Report["Extent HTML"]
```

<details>
<summary>Legend — execution and evidence ownership</summary>

Arrows show calls or evidence transport. Providers execute mechanics; comparisons decide acceptance. The Java publication owns HTML and its artifact inspection. A completed click alone is not business proof.

</details>

## Module ownership

| Module | Responsibility | Details |
|---|---|---|
| Atf.Core | Immutable configuration, comparisons and preserved failures | [Core](src/Atf.Core/README.md) |
| Atf.UI | Neutral engine contract and audited operations | [UI](src/Atf.UI/README.md) |
| Atf.Playwright | Playwright browser acquisition and release | [Playwright](src/Atf.Playwright/README.md) |
| Atf.Selenium | WebDriver browser acquisition and release | [Selenium](src/Atf.Selenium/README.md) |
| Atf.Reporting | C# evidence transport to the original Java renderer | [Reporting](src/Atf.Reporting/README.md) |
| Atf.NUnit | Native invocation outcomes and cleanup ownership | [NUnit](src/Atf.NUnit/README.md) |
| Atf.Tests | Application pages and the shared catalog scenario | [Tests](src/Atf.Tests/README.md) |
| Atf.Governance | Source, document and publication contracts | [Governance](src/Atf.Governance/README.md) |

## Run and understand

The retained catalog example observes the first product, opens its detail page
and checks identity, route and purchase-action text. It reads the configured public
demo without creating accounts or changing products.

<details>
<summary>Build, default checks and the same scenario on either engine</summary>

```powershell
./build.ps1 -Locked
./test.ps1
./test.ps1 -Engine playwright -IncludeUi
./test.ps1 -Engine selenium -IncludeUi
```

</details>

Read [architecture](docs/Architecture.md), [configuration](docs/Configuration.md),
[testing strategy](docs/Testing.md) and the [reporting contract](docs/Reporting.md).
The [conversion map](docs/Conversion.md) states equivalence and platform differences;
[feedback](docs/feedback/README.md) tracks accepted work.

## Failure ownership

Evidence publication and browser release have separate owners. A reporting error cannot prevent cleanup from being attempted. The [Java/.NET comparison](docs/Comparison.md) explains preserved behavior and platform limits.

## Accepted Extent reports

Snapshots retain their tested revision and adjacent native/rendering evidence.
A qualified selection does not automatically cover later source changes.

| Engine | Qualified report | Details |
|---|---|---|
| Playwright | [Extent HTML](artifacts/reports/accepted/playwright/extent-report.html) | [Catalog and refresh](artifacts/reports/README.md) |
| Selenium | [Extent HTML](artifacts/reports/accepted/selenium/extent-report.html) | Same evidence contract |

- At 1100 px the compact navigator leaves space for evidence; [offline checks](tests/Report.RenderChecks/README.md) inspect tables and interaction.
- [Reporting](docs/Reporting.md) and [semantic governance](docs/Governance.md) retain failure/skip context without invented business success.
- The [documentation standard](docs/Documentation.md) owns visible orientation, closed inventories and verifiable claims.
