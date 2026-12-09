# Report catalog

## At a glance

Open the original reports for the six qualified Shop scenarios or the historical catalog identity check.

<a id="shop-pliers-20261209"></a>

## Six Shop scenarios on Playwright and Selenium

The December 9, 2026 cohort passed 6/6 on each engine at revision `c934bb4`. Runs used two in-stock Pliers and a fresh synthetic account in the isolated Toolshop Sprint 5 deployment.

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
