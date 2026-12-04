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

- The default lane runs component and governance checks.
- Provider opt-in runs one shared contract against a local page in the selected browser.
- Application opt-in runs the same six methods through one selected provider.
- TRX establishes execution outcomes. Extent retains named observations and comparisons.

</details>

| Lane | Selection | Proof |
|---|---|---|
| Core | 11 checks | Admission, root-relative paths and preserved failures |
| Api | 12 checks | Bounded HTTP, redaction and passive evidence |
| UI | 16 checks | Observations, deadlines and passive traffic diagnostics |
| Playwright | 5 checks | Configuration, passive capture and ordered release |
| Selenium | 3 checks | Driver/service release and capture ownership |
| Reporting | 12 checks | Loaded JAR, transport and terminal evidence |
| NUnit | 9 checks | Setup, deferred cleanup, skip and native outcomes |
| ShopContracts | 7 checks | API evidence rules, totals and invoice identifiers |
| Shop | 6 checks | Account and checkout flows, preparation and evidence composition |
| Rag | 4 checks | Source scope, UTF-8 bytes and citation ranges |
| Governance | 30 checks | Ownership, portable paths and test-change integration |
| Local browser | 1 contract per engine | Input, refusal and repair, label selection, first match and release |
| Application | 6 cases | Same named Shop expectations on either provider |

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
