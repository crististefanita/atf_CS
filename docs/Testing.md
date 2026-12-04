# Test strategy and acceptance boundaries

Default checks verify local contracts. Browser opt-in proves provider operations on a controlled page. Application opt-in requires a prepared browser, fixture and demo service.

## Which lane proves what?

```mermaid
flowchart LR
    Run["Explicit selection"] -->|default| Components["Component checks"]
    Run -->|provider opt-in| Browser["Local browser"]
    Run -->|UI opt-in| UI["Six Shop cases"]
    Components -->|record| Native["Native outcomes"]
    Browser -->|records| Native
    UI -->|records| Native
    UI -->|publishes| HTML["Extent HTML"]
    HTML -->|inspect offline| Render["Render receipt"]
```

<details>
<summary><strong>Legend — selection and evidence</strong></summary>

- The default lane runs local unit, component, integration and governance checks.
- Provider opt-in runs one shared contract against a local page in the selected browser.
- Application opt-in runs the same six methods through one selected provider.
- TRX establishes execution outcomes. Extent retains named observations and comparisons.

</details>

## Detailed module × test level matrix

Rows link to the modules declared in the [.NET solution](../Atf.slnx). The [HTML view](testing/ATF_TestingGuide.html) gives each level its own column.

| Module | Default levels | Opt-in levels | Main verification boundary |
|---|---|---|---|
| [atf-core](../atf-core/README.md) | Unit, Component | — | Configuration, root-relative paths and preserved failures |
| [atf-api](../atf-api/README.md) | Unit, Component | — | HTTP request admission, redaction and passive evidence |
| [atf-ui](../atf-ui/README.md) | Component | — | Observations, validation and passive traffic diagnostics |
| [atf-playwright](../atf-playwright/README.md) | Component | Integration · local browser | Playwright capture, resource release and browser operations |
| [atf-selenium](../atf-selenium/README.md) | Component | Integration · local browser | Selenium capture, driver ownership and browser operations |
| [atf-reporting](../atf-reporting/README.md) | Component, Integration | — | Extent publisher, audit values and terminal outcomes |
| [atf-nunit](../atf-nunit/README.md) | Unit, Component, Integration | — | Native runner, setup, skip and deferred cleanup |
| [atf-shop-contracts](../atf-shop-contracts/README.md) | Unit | — | Order expectations, totals and API evidence rules |
| [atf-shop](../atf-shop/README.md) | Component | E2E · Shop | Account and checkout components, deployed purchase journeys |
| [atf-rag](../atf-rag/README.md) | Component | — | Source scope, byte identity and citation ranges |
| [atf-governance](../atf-governance/README.md) | Unit, Component, Integration | — | Ownership, documentation and retained evidence admission |

<details>
<summary>Legend — levels and selections</summary>

- `—` — the module declares no check for that selection.
- Unit — an isolated rule. Component — the module’s public boundary with controlled inputs and collaborators.
- Integration — a real collaboration, such as a native runner, the reporting library or a browser. The local browser checks require explicit selection.
- `Shop` — explicit E2E selection against the demo application. The same methods run with Playwright or Selenium.

</details>

The catalog names the retained method and revision. The manifest binds native outcomes and rendering evidence. [Evidence catalog](../artifacts/reports/README.md).

## Native selections

| Lane | Selection |
|---|---|
| Core | 11 checks |
| Api | 12 checks |
| UI | 16 checks |
| Playwright | 5 checks |
| Selenium | 3 checks |
| Reporting | 12 checks |
| NUnit | 9 checks |
| ShopContracts | 7 checks |
| Shop | 6 checks |
| Rag | 4 checks |
| Governance | 30 checks |
| Local browser | 1 contract per engine |
| Application | 6 cases |

## Which Shop cases run?

| Case | Expected outcome | Evidence |
|---|---|---|
| Catalog | Selected product retains its name and route on the detail page | UI state |
| Existing account | Prepared customer signs in and completes a purchase | UI plus login, cart and order exchanges |
| New account | Fresh customer registers, signs in and completes a purchase | UI plus registration, login and order exchanges |
| Configured guest purchase | Requested quantity and payment lead to an order | UI plus service evidence |
| Configured guest UI only | Checkout reaches the expected confirmation | UI checks by stage |
| Configured guest single flow | The continuous UI journey reaches the expected confirmation | Compound action and UI comparison |

## Keep proof levels distinct

- Each module owns its component checks in `src/test`. Nested NUnit probes exercise expected faults.
- The [runner selection](../test.ps1) checks exact case totals and original TRX outcomes.
- The [reporting contract](Reporting.md) binds evidence to the observed case.
- The [test-change register](governance/ATF_Test_Changes_Baseline.md) documents exact-base review and native proof for protected paths.
- [Governance](Governance.md) checks ownership, required evidence modes and parity between provider runs.

<details>
<summary><strong>Build prerequisites and reproducible lane commands</strong></summary>

Use the SDK from global.json, Java 21 and Maven. The JAR/POM pairs and NuGet locks are versioned.

```powershell
./build.ps1 -Locked
./test.ps1
./test.ps1 -Engine playwright -ProviderBrowser
./test.ps1 -Engine selenium -ProviderBrowser
dotnet run --project atf-shop/src/main -c Release --no-build -- --prepare-fixture
./test.ps1 -Engine playwright -IncludeUi
./test.ps1 -Engine selenium -IncludeUi
```

Prepare the matching browser binaries for the local lane. It opens the same in-memory HTML page headlessly and records one native TRX result.

Prepare the synthetic existing-account fixture once before the explicit application run. See [configuration](Configuration.md) for the account file and browser prerequisites.

</details>

## Accept and retain the executed scope

| Evidence | Required interpretation | Owner |
|---|---|---|
| Module TRX | Exact selection and native outcome | Runner |
| Inner probe XML | Expected fault within a passing outer check | Component |
| Application result | Six named methods and their observed values | Native UI run |
| Render receipt | Saved HTML, interactions and geometry | [Offline auditor](../atf-reporting/src/test/Report.RenderChecks/README.md) |
| Accepted snapshot | Exact bytes and tested revision | [Report catalog](../artifacts/reports/README.md) |

The [historical catalog artifacts](../artifacts/README.md) record their original one-case scope.
Current Shop evidence belongs to the new execution and its native results.
