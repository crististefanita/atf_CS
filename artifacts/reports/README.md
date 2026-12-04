# Report catalog

## At a glance

The retained catalog method has one qualified HTML snapshot per engine. Each selection
keeps its native outcome, rendered evidence and tested revision together.

| Engine | Versioned HTML | Adjacent proof |
|---|---|---|
| Playwright | [Extent report](accepted/playwright/extent-report.html) | Native TRX and render receipt |
| Selenium | [Extent report](accepted/selenium/extent-report.html) | Native TRX and render receipt |

The [manifest](accepted/manifest.json) binds the tested revision, original publication,
presentation profile and exact HTML/native/render hashes. Both editions retain identical
snapshots; a later source change is not automatically covered by an older receipt.

## Qualify a current selection

1. Retain the native result for each selected Shop method.
2. Verify the Extent HTML against the case evidence and its publisher digest.
3. Inspect the saved report and bind any rendering receipt to the exact HTML.
4. Publish the evidence with the actual source revision, provider and selected scope.

Current execution files go under the configured `artifacts/runs`; module TRX files go under
`artifacts/test-results`. [Testing](../../docs/Testing.md) and [reporting](../../docs/Reporting.md)
define the evidence required before accepting a new release.
