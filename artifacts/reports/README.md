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

## Refresh a selection

1. Qualify the retained method's native result and four observed comparisons.
2. Close and inspect original Extent evidence, then run offline interaction/geometry acceptance.
3. Retain original bytes and the profile recovery hash beside the new receipts.
4. Update the manifest only for the selected passing scope; preserve the previous selection.

Generated current exports remain under ignored current/playwright or current/selenium.
They become versioned evidence only through qualification. [Testing](../../docs/Testing.md)
and [reporting](../../docs/Reporting.md) explain the independent acceptance layers.
