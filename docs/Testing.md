# Test strategy and acceptance boundaries

[Testing strategy](testing/ATF_TestingStrategy.md) defines selection and evidence boundaries. This guide keeps the available selections, commands and report reading steps.

Default checks verify local contracts. Browser opt-in proves provider operations on a controlled page. Application opt-in requires a prepared browser, fixture and demo service.

## Which lane proves what?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Run["Test selection"] -->|default| Components["Local contracts"]
    Run -->|provider opt-in| Browser["Local browser"]
    Run -->|UI opt-in| UI["Shop cases"]
    Components -->|records| Native["Native TRX"]
    Browser -->|records| Native
    UI -->|records| Native
    UI -->|publishes| HTML["Extent HTML"]
    HTML -->|inspect| Render["Render receipt"]
```

<details>
<summary><strong>Legend — selection and evidence</strong></summary>

- The default lane runs local unit, component, integration and governance checks.
- Provider opt-in runs one shared contract against a local page in the selected browser.
- Application opt-in runs the same six methods through one selected provider.
- TRX establishes execution outcomes. Extent retains named observations and comparisons.

</details>

<details>
<summary>References</summary>

- [Module and test levels](testing/ATF_TestingStrategy.md#module-test-matrix)
- [Evidence catalog](../artifacts/reports/README.md)

</details>

## Verification map

The [module matrix](testing/ATF_TestingStrategy.md#module-test-matrix) maps each module to its test levels, selection and verification boundary.

## Native selections

| Lane | Selection |
|---|---|
| Core | 11 checks |
| Api | 12 checks |
| UI | 16 checks |
| Playwright | 5 checks |
| Selenium | 3 checks |
| Reporting | 12 checks |
| NUnit | 10 checks |
| ShopContracts | 8 checks |
| Shop | 12 checks |
| Rag | 4 checks |
| Governance | 28 checks |
| Local browser | 1 contract per engine |
| Application | 6 cases |

The local browser selection runs the common contract. The Selenium timeout diagnostic has its own native selection and retained evidence.

## Which Shop cases run?

| Case | Expected outcome | Evidence |
|---|---|---|
| Catalog | Selected product retains its name and route on the detail page | UI state |
| Existing account | Prepared customer signs in and completes a purchase | UI plus login, cart and order exchanges |
| New account | Fresh customer registers, signs in and completes a purchase | UI plus registration, login and order exchanges |
| Configured guest purchase | Requested quantity and payment lead to an order | UI plus service evidence |
| Configured guest UI only | Checkout reaches the expected confirmation | UI checks by stage |
| Configured guest single flow | The continuous UI journey reaches the expected confirmation | Compound action and UI comparison |

- **API.** Search falls back to the URL for a missing or null JSON query. Orders require a nonblank string ID. [Shop comparisons](../atf-shop-contracts/src/main/ShopApiRules.cs)
- **Purchase.** Set `ATF_SHOP_PRODUCT_NAME` to the exact name of an in-stock product. Use the same product and quantity on both engines and retain the selected identity with the original results.
- **Catalog.** Read the product heading and ECO badge separately. Check the exact name, route and API identity.

## Keep proof levels distinct

- Each module owns its component checks in `src/test`. Nested NUnit probes exercise expected faults.
- The [runner selection](../test.ps1) checks exact case totals and original TRX outcomes.
- The [reporting contract](Reporting.md) binds evidence to the observed case.
- The [test-change register](governance/ATF_Test_Changes_Baseline.md) documents exact-base review and native proof for protected paths.
- [Governance](governance/Governance.md) checks ownership, required evidence modes and parity between provider runs.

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
