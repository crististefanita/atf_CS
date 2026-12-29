# Report catalog

<a id="at-a-glance"></a>
<a id="read-shop-report"></a>

## At a glance

### How to read a Shop report

Download the Extent report from the [Shop results](#shop-pliers-flow-parity) and open it in your browser. Find the scenario by title.

- **Actions.** Follow the browser steps from setup to the test body. Locate the first failed event when a run is interrupted.
- **Validations.** Compare expected and observed values for each assertion. The single UI-only flow groups its comparisons in one validation.
- **API evidence.** In scenarios with API checks, read the browser request, response and the comparisons made on them.
- **Verdict.** Match the scenario to its entry in NUnit TRX. Audit JSON preserves the ordered steps and comparisons for independent inspection.

<a id="shop-configured-product"></a>

## Shop with a configured product

The six scenarios passed on each engine. Purchases used two in-stock Hammer units. Each engine used a fresh synthetic account and passed source verification.

[Run manifest](shop-configured-product/manifest.json)

| Engine | Report | Native result | Audit and timing |
| --- | --- | --- | --- |
| Playwright · 6/6 | [Extent](shop-configured-product/playwright/playwright-20261218-141121825-9de07508/extent-report.html) | [NUnit TRX](shop-configured-product/playwright/playwright-20261218-141121825-9de07508/Shop.trx) | [Audit JSON](shop-configured-product/playwright/playwright-20261218-141121825-9de07508/audit.json) · [Lifecycle](shop-configured-product/playwright/playwright-20261218-141121825-9de07508/lifecycle.json) |
| Selenium · 6/6 | [Extent](shop-configured-product/selenium/selenium-20261218-142048869-a3b487e6/extent-report.html) | [NUnit TRX](shop-configured-product/selenium/selenium-20261218-142048869-a3b487e6/Shop.trx) | [Audit JSON](shop-configured-product/selenium/selenium-20261218-142048869-a3b487e6/audit.json) · [Lifecycle](shop-configured-product/selenium/selenium-20261218-142048869-a3b487e6/lifecycle.json) |

<a id="shop-pliers-flow-parity"></a>

## Shop flow qualification

The six scenarios passed on each engine. Purchases used two in-stock Pliers and the account scenarios used fresh synthetic accounts. The source of each run was verified.

[Run manifest](shop-pliers-flow-parity/manifest.json)

| Engine | Extent | Native result | Audit and timing |
| --- | --- | --- | --- |
| Playwright | [Extent](shop-pliers-flow-parity/playwright/playwright-20261213-101442803-2a0425ae/extent-report.html) | [NUnit TRX](shop-pliers-flow-parity/playwright/playwright-20261213-101442803-2a0425ae/Shop.trx) | [Audit JSON](shop-pliers-flow-parity/playwright/playwright-20261213-101442803-2a0425ae/audit.json) · [Lifecycle](shop-pliers-flow-parity/playwright/playwright-20261213-101442803-2a0425ae/lifecycle.json) |
| Selenium | [Extent](shop-pliers-flow-parity/selenium/selenium-20261213-102822987-d117ac20/extent-report.html) | [NUnit TRX](shop-pliers-flow-parity/selenium/selenium-20261213-102822987-d117ac20/Shop.trx) | [Audit JSON](shop-pliers-flow-parity/selenium/selenium-20261213-102822987-d117ac20/audit.json) · [Lifecycle](shop-pliers-flow-parity/selenium/selenium-20261213-102822987-d117ac20/lifecycle.json) |

<a id="shop-pliers-verified-source"></a>

## Shop on verified source

The existing Shop selection uses in-stock Pliers and a fresh account per engine. The run receipt identifies the producing source and binds the native result to Extent.

[Run manifest](shop-pliers-verified-source/manifest.json)

| Engine | Extent | Native result | Audit and timing |
| --- | --- | --- | --- |
| Playwright · 6/6 | [Extent](shop-pliers-verified-source/playwright/playwright-20261212-205656355-598706e1/extent-report.html) | [Native](shop-pliers-verified-source/playwright/playwright-20261212-205656355-598706e1/Shop.trx) | [Audit JSON](shop-pliers-verified-source/playwright/playwright-20261212-205656355-598706e1/audit.json) · [Lifecycle](shop-pliers-verified-source/playwright/playwright-20261212-205656355-598706e1/lifecycle.json) |
| Selenium · 6/6 | [Extent](shop-pliers-verified-source/selenium/selenium-20261212-210813901-7ff56412/extent-report.html) | [Native](shop-pliers-verified-source/selenium/selenium-20261212-210813901-7ff56412/Shop.trx) | [Audit JSON](shop-pliers-verified-source/selenium/selenium-20261212-210813901-7ff56412/audit.json) · [Lifecycle](shop-pliers-verified-source/selenium/selenium-20261212-210813901-7ff56412/lifecycle.json) |

<a id="selenium-stalled-page"></a>

## Selenium component probe with a stalled page

A loopback page accepts the connection and sends no response. The component probe confirms that ChromeDriver returns a native navigation timeout to Selenium after the 15-second page-load deadline.

[Component test](../../atf-selenium/src/test/BrowserComponentTests.cs) · [NUnit TRX for main](selenium-stalled-page/main.trx) · [NUnit TRX for main_RO](selenium-stalled-page/main-ro.trx) · [Run manifest](selenium-stalled-page/manifest.json)

<a id="shop-pliers-native-evidence"></a>

## Shop evidence by browser

All six scenarios passed on each engine, with in-stock Pliers and a fresh synthetic account for each run.

Each Shop selection retains one Extent report, its original NUnit TRX and the lifecycle record.

Source verification confirmed that the result came from the recorded code and runtime. [Run manifest](shop-pliers-native-evidence/manifest.json)

| Engine | Extent | NUnit result | Lifecycle and source |
| --- | --- | --- | --- |
| Playwright | [Extent](shop-pliers-native-evidence/playwright/playwright-20261209-191951968-5353f134/extent-report.html) | [TRX](shop-pliers-native-evidence/playwright/playwright-20261209-191951968-5353f134/Shop.trx) | [Lifecycle](shop-pliers-native-evidence/playwright/playwright-20261209-191951968-5353f134/lifecycle.json) · [Source](shop-pliers-native-evidence/playwright/playwright-20261209-191951968-5353f134/source-receipt.json) |
| Selenium | [Extent](shop-pliers-native-evidence/selenium/selenium-20261209-195811166-f41ea6ae/extent-report.html) | [TRX](shop-pliers-native-evidence/selenium/selenium-20261209-195811166-f41ea6ae/Shop.trx) | [Lifecycle](shop-pliers-native-evidence/selenium/selenium-20261209-195811166-f41ea6ae/lifecycle.json) · [Source](shop-pliers-native-evidence/selenium/selenium-20261209-195811166-f41ea6ae/source-receipt.json) |

<a id="shop-pliers-current-source-20261209"></a>

## Pliers with committed execution evidence

The six existing Shop scenarios passed on each engine at revision `733c343`. Each run used two in-stock Pliers and a fresh synthetic account.

`--current-source` verified the producing source and materialized runtime. [Manifest and file digests](shop-pliers-current-source-20261209/manifest.json)

| Engine | Extent | Native result and source proof |
|---|---|---|
| Playwright | [Extent](shop-pliers-current-source-20261209/playwright/playwright-20261209-162130152-b15cb4de/extent-report.html) | [TRX](shop-pliers-current-source-20261209/playwright/playwright-20261209-162130152-b15cb4de/Shop.trx) · [SHA-256](shop-pliers-current-source-20261209/playwright/playwright-20261209-162130152-b15cb4de/source-receipt.json) |
| Selenium | [Extent](shop-pliers-current-source-20261209/selenium/selenium-20261209-163122630-3768bacf/extent-report.html) | [TRX](shop-pliers-current-source-20261209/selenium/selenium-20261209-163122630-3768bacf/Shop.trx) · [SHA-256](shop-pliers-current-source-20261209/selenium/selenium-20261209-163122630-3768bacf/source-receipt.json) |

<a id="shop-pliers-20261209"></a>

## Six Shop scenarios on Playwright and Selenium

The archived Pliers qualification passed 6/6 on each engine at revision `c934bb4`. Each run used two in-stock Pliers and a fresh synthetic account in isolated Toolshop.

The [manifest](shop-pliers-20261209/manifest.json) binds the original files, revision and execution inputs.

| Engine | Extent report | Comparisons | Native result |
| --- | --- | --- | --- |
| Playwright | [Extent](shop-pliers-20261209/playwright/extent-report.html) | [Audit](shop-pliers-20261209/playwright/audit.json) | [6/6](shop-pliers-20261209/playwright/Shop.trx) |
| Selenium | [Extent](shop-pliers-20261209/selenium/extent-report.html) | [Audit](shop-pliers-20261209/selenium/audit.json) | [6/6](shop-pliers-20261209/selenium/Shop.trx) |

## Historical catalog identity check

These reports retain the catalog product identity check at revision `2c17624` for each engine. The [test strategy](../../docs/Testing.md) also describes the full application selection.

| Engine | Versioned HTML | Adjacent proof |
|---|---|---|
| Playwright | [Extent report](accepted/playwright/extent-report.html) | Native TRX and render receipt |
| Selenium | [Extent report](accepted/selenium/extent-report.html) | Native TRX and render receipt |

The [manifest](accepted/manifest.json) binds the tested revision, original publication, presentation profile and exact HTML/native/render hashes.

Both editions retain identical snapshots; a later source change is not automatically covered by an older receipt.

## Qualify a current selection

1. Retain the native result for each selected Shop method.
2. Verify the Extent HTML against the case evidence and its publisher digest.
3. Inspect the saved report and bind any rendering receipt to the exact HTML.
4. Publish the evidence with the actual source revision, provider and selected scope.

Current execution files go under the configured `artifacts/runs`; module TRX files go under
`artifacts/test-results`. [Testing](../../docs/Testing.md) and [reporting](../../docs/Reporting.md)
define the evidence required before accepting a new release.

<a id="shop-shared-pliers"></a>

## Pliers on both engines

One ToolShop instance, one product and a fresh account per engine. The manifest connects all 12 verdicts to the original files and producing source. [Run manifest](shop-shared-pliers/manifest.json)

<a id="shop-pliers-driver-trace"></a>

## Pliers and browser shutdown

[Run manifest](shop-pliers-driver-trace/manifest.json)

<a id="shop-checkpoint-parity"></a>

## Shop checkpoint parity

Both engines pass the six Shop cases against the same checkpoint and API contract. [Native receipts](shop-checkpoint-parity/manifest.json)
