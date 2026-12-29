# ATF C# testing strategy

[Choose the test level](#choose-test-level) · [Module matrix](#module-test-matrix) · [Native selections](#native-selections) · [UI proof](#ui-operation-proof)

## At a glance

ATF C# uses the shared Shop contract through Playwright and Selenium. The [verification inventory](../Testing.md) lists the selections and native case counts.

<a id="choose-test-level"></a>

## Select the proof

| Level | Scope |
| --- | --- |
| Unit | Deterministic calculations, request construction and configuration rules. |
| Component | Owned contracts with controlled inputs, including local checkout and browser provider checks. |
| Integration | Real collaboration, such as the .NET reporting adapter invoking the JVM bridge and reconciling its output. |
| E2E | Explicit Shop journeys against the configured application with a prepared account fixture where needed. |

Select the smallest check that can detect the failure. Run the application on each relevant provider when a change affects the real browser or the end-to-end journey.

## Keep the evidence

- Native NUnit results identify the actual selection and verdict.
- Extent records the case, expected and observed behavior, and original comparisons.
- Check saved HTML and its audit against the archived source and run identity.

Read the [governance rules](../governance/Governance.md) and [report catalog](../../artifacts/reports/README.md) for admission and retained versions.

<a id="module-test-matrix"></a>

## Module matrix

Module ownership follows [Atf.slnx](../../Atf.slnx).

Read the [native selection declarations](#native-selections) to choose the required proof.

| Module | Default coverage | Opt-in | Boundary checked |
| --- | --- | --- | --- |
| [atf-core](../../atf-core/README.md) | Unit · Component | — | Configuration, root-relative paths and preserved failures |
| [atf-api](../../atf-api/README.md) | Unit · Component | — | HTTP request admission, redaction and passive evidence |
| [atf-ui](../../atf-ui/README.md) | Component | — | Observations, validation and passive traffic diagnostics |
| [atf-playwright](../../atf-playwright/README.md) | Component | [Local](#native-selections) | Playwright capture, resource release and browser operations |
| [atf-selenium](../../atf-selenium/README.md) | Component | [Local](#native-selections) | Selenium capture, driver ownership and browser operations |
| [atf-reporting](../../atf-reporting/README.md) | Component · Integration | — | Extent publisher, audit values and terminal outcomes |
| [atf-nunit](../../atf-nunit/README.md) | Unit · Component · Integration | — | Native runner, setup, skip and deferred cleanup |
| [atf-shop-contracts](../../atf-shop-contracts/README.md) | Unit | — | Order expectations, totals and API evidence rules |
| [atf-shop](../../atf-shop/README.md) | Component | [Shop](#native-selections) | Account and checkout components, deployed purchase journeys |
| [atf-rag](../../atf-rag/README.md) | Component | — | Source scope, byte identity and citation ranges |
| [atf-governance](../../atf-governance/README.md) | Unit · Component · Integration | — | Ownership, documentation and retained evidence admission |

- `Local` selects browser integration against a controlled page.
- `Shop` selects the application scenarios on one of the two engines.
- The module owns its parameterized checks and fixtures. The runner selection determines which cases execute.

<a id="native-selections"></a>

## Native selections

| Purpose | Selection | Evidence |
|---|---|---|
| Local contracts | [`test.ps1`](../../test.ps1) | Native module results |
| Browser integration | [`-ProviderBrowser`](../../test.ps1) | [Playwright](../../atf-playwright/src/test/BrowserComponentTests.cs) · [Selenium](../../atf-selenium/src/test/BrowserComponentTests.cs) |
| Shop application | [`-IncludeUi`](../../test.ps1) | Native result, audit and Extent report for the engine |

The [selection check](../../atf-governance/src/main/Policy/TestInventoryRules.cs) verifies the module inventory and the routes to these declarations.

<a id="ui-operation-proof"></a>

## UI proof

In a UI + API case, correlate the original response with the displayed invoice.

[Shop contracts](../../atf-shop/README.md).
