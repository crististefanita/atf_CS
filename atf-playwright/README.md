# Atf.Playwright

<a id="at-a-glance"></a>

## At a glance

Adapt the neutral UI contract to asynchronous Playwright operations. One invocation owns its Chromium runtime, browser, context and page.

- **Owns:** Browser acquisition, explicit timeouts, locale, viewport and ordered release.
- **Boundary:** Application pages use neutral operations and never reference the Playwright SDK.
- **Verification:** [Native checks](src/test/Atf.Playwright.Checks.csproj) verify admission and release order. The [local browser contract](src/test/BrowserComponentTests.cs) qualifies real Chromium operations on a controlled page.

<a id="technology-stack"></a>

<details>
<summary><strong>Technology stack — runtime, reporting and verification</strong></summary>

Selections follow project declarations; `source` denotes a local reference. Scopes distinguish runtime, reporting and verification.

| Technology | Selection | Purpose | Declaration |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compile C# and host native checks | [Declaration](../global.json) |
| Atf.Api | source | `runtime` — Use the bounded HTTP and passive evidence APIs | [Declaration](../atf-api/src/main/Atf.Api.csproj) |
| Atf.Core | source | `runtime` — Configuration, comparisons and failure ownership | [Declaration](../atf-core/src/main/Atf.Core.csproj) |
| Atf.UI | source | `runtime` — Neutral browser and expectation contracts | [Declaration](../atf-ui/src/main/Atf.UI.csproj) |
| Microsoft.Playwright | 1.65.1 | `runtime` — Chromium runtime and page operations | [Declaration](src/main/Atf.Playwright.csproj) |
| NUnit | 4.3.2 | `verification` — Invocation lifecycle and native verdicts | [Declaration](src/test/Atf.Playwright.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Discover NUnit checks in the native runner | [Declaration](src/test/Atf.Playwright.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Host native execution and TRX results | [Declaration](src/test/Atf.Playwright.Checks.csproj) |

</details>

## Flow and ownership

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Config["Captured settings"] -->|starts| Runtime["Playwright runtime"] -->|launches| Browser["Chromium"] -->|creates| Context["Browser context"] -->|exposes| Page["Neutral page"]
```

<details>
<summary><strong>Legend — relationships and limits</strong></summary>

- The provider acquires runtime, browser and context before exposing the neutral page.
- Release follows reverse ownership order and preserves the first cause.

</details>

<details>
<summary>References</summary>

- [atf-ui](../atf-ui/README.md)
- [Configuration](../docs/Configuration.md)

</details>

<a id="ui-provider-behavior"></a>

## UI adapter behavior

Scenarios use the [shared interaction catalog](../atf-ui/README.md#ui-interactions). The adapter below executes those operations in the browser.

| Operation | Browser behavior |
|---|---|
| Navigation | Waits for `DOMContentLoaded`. Use a DOM observation to check when the application is ready. |
| Click and fill | Playwright waits for the actionability required by the operation on the first CSS match. |
| Read and select | Text waits for visibility. Selection uses the option’s visible label. A DOM snapshot can show an absent first match. |

[Adapter implementation](src/main/PlaywrightEngine.cs).

| Entry | Purpose |
|---|---|
| [Project](src/main/Atf.Playwright.csproj) | Declared production dependencies |
| [Checks](src/test/Atf.Playwright.Checks.csproj) | Native contracts owned by the module |
| [Architecture](../docs/Architecture.md) | Boundaries and lifecycle |
| [Testing](../docs/Testing.md) | Selection and proof limits |

Context, browser and runtime release are attempted in order even when an earlier step fails. Runtime disposal cannot replace the first cause. SDK-interface controls check order and idempotence without allocating a browser.

- Completed HTTP mutations trigger an immediate read of the original response.
- Capture retains the same request identity and reports evidence loss when the original body is unavailable.

See the [documentation standard](../docs/governance/Documentation.md).
