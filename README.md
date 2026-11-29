# ATF — C# automation, original Java evidence

ATF keeps business expectations independent of browser mechanics. The same NUnit
scenario runs through Playwright or Selenium, selected before browser setup.
Each invocation owns its resources and records explicit expected/actual comparisons.

The original published Java Reporting JAR renders Extent HTML. A small local
process bridge transports observations; it does not reproduce the renderer in C#.

## From expectation to evidence

```mermaid
flowchart LR
    Test["Same NUnit test"] --> UI["Neutral UI contract"]
    UI --> Engine{"ui.engine"}
    Engine --> PW["Playwright .NET"]
    Engine --> SE["Selenium .NET"]
    UI --> Evidence["Owned comparisons + full PNG"]
    Evidence --> Bridge["JSON-lines → Java"]
    Bridge --> Report["Original Reporting JAR → Extent"]
```

<details>
<summary>Legend — execution and evidence ownership</summary>

Arrows show calls or evidence transport. Providers execute mechanics; comparisons decide acceptance. The Java publication owns HTML and its artifact inspection. A completed click alone is not business proof.

</details>

<a id="technology-stack"></a>

## Technology stack

Selections below follow the SDK file, central NuGet versions and original POM.
Java 21 and Maven are build prerequisites for the reporting bridge.

| Technology | Default selection | Role | Owner |
|---|---|---|---|
| .NET SDK | 10.0.404 | C# compilation and native test hosting | [SDK](global.json) |
| NUnit | 4.3.2 | Invocation lifecycle and native verdicts | [Lifecycle](src/Atf.NUnit/README.md) |
| Playwright | 1.53.0 | Asynchronous Chromium provider | [Provider](src/Atf.Playwright/README.md) |
| Selenium | 4.54.0 | WebDriver Chromium provider | [Provider](src/Atf.Selenium/README.md) |
| Java | 21 | Process hosting the original renderer | [Bridge](bridge/README.md) |
| Reporting | 1.0.0-j26 | Published evidence API and HTML inspection | [Adapter](src/Atf.Reporting/README.md) |
| ExtentReports | 5.1.2 | HTML inside the selected Java publication | [Published POM](lib/atf-reporting-1.0.0-j26.pom) |
| Mermaid | Markdown | Architecture and evidence diagrams | [Architecture](docs/Architecture.md) |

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

Open the qualified versioned snapshots: [Playwright](artifacts/reports/accepted/playwright/extent-report.html) and [Selenium](artifacts/reports/accepted/selenium/extent-report.html). Each represents the tested revision recorded in its manifest, with adjacent native and rendering evidence. The [catalog](artifacts/reports/README.md) explains selection and refresh.

At 1100 px the report keeps a compact navigator and a wider evidence pane. The [offline rendering checks](tests/Report.RenderChecks/README.md) govern readable tables, owned steps and functional disclosures.

Auditable steps preserve completed mechanics when an observation fails or an invocation is skipped. [Reporting ownership](docs/Reporting.md) and [semantic governance](docs/Governance.md) explain why completion alone cannot prove business acceptance.
