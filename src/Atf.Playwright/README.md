# Atf.Playwright

The provider owns the SDK runtime, Chromium browser, context and page. It applies en-US locale, explicit timeouts and the configured viewport. Locator operations target the first match; screenshots retain the full viewport. Setup rejection releases acquired browser resources.

```mermaid
flowchart LR
    Config["Captured configuration"] --> Runtime["Playwright runtime"] --> Context["Owned browser context"] --> Page["Neutral page operations"]
```

<details>
<summary>Legend — ownership and arrow meaning</summary>

Arrows show this module’s responsibility and observation order. They do not independently prove application acceptance.

</details>

A wrong engine is rejected before SDK creation. Browser mechanics remain outside application pages.

| Entry | Purpose |
|---|---|
| [Project](Atf.Playwright.csproj) | Declared production dependencies |
| [Checks](../../tests/Atf.Playwright.Checks/Atf.Playwright.Checks.csproj) | Native contracts owned by the module |
| [Architecture](../../docs/Architecture.md) | Boundaries and lifecycle |
| [Testing](../../docs/Testing.md) | Selection and proof limits |

Context, browser and runtime release are attempted in order even when an earlier step fails. Runtime disposal cannot replace the first cause. SDK-interface controls check order and idempotence without allocating a browser.
