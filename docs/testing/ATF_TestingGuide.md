# Testing guide

## At a glance

The matrix follows the modules declared in [Atf.slnx](../../Atf.slnx). [Test strategy](../Testing.md) · [Retained evidence](../../artifacts/reports/README.md).

## Detailed module × test level matrix

A check mark identifies a level covered by default for the module. A dash marks a level with no declared check.

| Module | Unit | Component | Integration | E2E | Main verification boundary |
|---|:---:|:---:|:---:|:---:|---|
| [atf-core](../../atf-core/README.md) | ✓ | ✓ | — | — | Configuration, root-relative paths and preserved failures |
| [atf-api](../../atf-api/README.md) | ✓ | ✓ | — | — | HTTP request admission, redaction and passive evidence |
| [atf-ui](../../atf-ui/README.md) | — | ✓ | — | — | Observations, validation and passive traffic diagnostics |
| [atf-playwright](../../atf-playwright/README.md) | — | ✓ | Local | — | Playwright capture, resource release and browser operations |
| [atf-selenium](../../atf-selenium/README.md) | — | ✓ | Local | — | Selenium capture, driver ownership and browser operations |
| [atf-reporting](../../atf-reporting/README.md) | — | ✓ | ✓ | — | Extent publisher, audit values and terminal outcomes |
| [atf-nunit](../../atf-nunit/README.md) | ✓ | ✓ | ✓ | — | Native runner, setup, skip and deferred cleanup |
| [atf-shop-contracts](../../atf-shop-contracts/README.md) | ✓ | — | — | — | Order expectations, totals and API evidence rules |
| [atf-shop](../../atf-shop/README.md) | — | ✓ | — | Shop | Account and checkout components, deployed purchase journeys |
| [atf-rag](../../atf-rag/README.md) | — | ✓ | — | — | Source scope, byte identity and citation ranges |
| [atf-governance](../../atf-governance/README.md) | ✓ | ✓ | ✓ | — | Ownership, documentation and retained evidence admission |

- `Local` selects browser integration against a controlled page.
- `Shop` selects the application scenarios on one of the two engines.
- The module owns its parameterized checks and fixtures. The runner selection determines which cases execute.

## Existing selections

| Purpose | Selection | Evidence |
|---|---|---|
| Local contracts | `test.ps1` | Native module results |
| Browser integration | `-ProviderBrowser` | Provider contract on a local page |
| Shop application | `-IncludeUi` | Native result, audit and Extent report for the engine |

[Test strategy](../Testing.md) · [Evidence admission](../Reporting.md) · [Test change register](../governance/ATF_Test_Changes_Baseline.md).
