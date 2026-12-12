# Atf.Selenium

<a id="at-a-glance"></a>

## At a glance

Adapt the neutral UI contract to WebDriver operations. Bounded explicit waits and viewport adjustment preserve the configured observation boundary.

- **Owns:** ChromeDriverService, ChromeDriver, visibility waits and viewport observations.
- **Boundary:** Browser/driver compatibility is configured; application tests never import WebDriver.
- **Verification:** [Native checks](src/test/Atf.Selenium.Checks.csproj) cover admission and release. The [local browser contract](src/test/BrowserComponentTests.cs) checks input and selection.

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
| Selenium.WebDriver | 4.54.0 | `runtime` — ChromeDriver and service ownership | [Declaration](src/main/Atf.Selenium.csproj) |
| Selenium.Support | 4.54.0 | `runtime` — Bounded visibility and clickability waits | [Declaration](src/main/Atf.Selenium.csproj) |
| NUnit | 4.3.2 | `verification` — Invocation lifecycle and native verdicts | [Declaration](src/test/Atf.Selenium.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Discover NUnit checks in the native runner | [Declaration](src/test/Atf.Selenium.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Host native execution and TRX results | [Declaration](src/test/Atf.Selenium.Checks.csproj) |

</details>

## Flow and ownership

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Action["Click or fill"] -->|locates| Match["First CSS match"]
    Match -->|checks| Ready["Explicit wait"]
    Ready -->|acts in| Browser["Chrome"]
```

<details>
<summary><strong>Legend — relationships and limits</strong></summary>

- WebDriver uses the first CSS match. The wait checks visibility and enablement. Filling also requires an editable input.
- The adapter owns the driver and releases the session. ChromeDriver applies the configured navigation timeout.
- The command transport allows at least three minutes and leaves five seconds beyond longer browser deadlines.
- After the action, the scenario waits for application state and makes the comparison.

</details>

<details>
<summary>References</summary>

- [atf-ui](../atf-ui/README.md)
- [Configuration](../docs/Configuration.md)

</details>

<a id="ui-provider-behavior"></a>

## UI adapter behavior

Start with the [shared catalog](../atf-ui/README.md#ui-interactions). Use the [product search](../atf-ui/README.md#ui-catalog-example) for click and result checking or the [native selection](../atf-ui/README.md#ui-select-example) for choosing by label.

| Operation | Browser behavior |
|---|---|
| Navigation | WebDriver opens the URI. Use a DOM observation to check application readiness. |
| Click and fill | Explicit waits check visibility and enablement. Filling also requires an editable input. |
| Read and select | Text waits for visibility and native selection uses the option’s visible label. A DOM snapshot inspects the first match. |

When an element remains hidden or disabled, check the state the scenario is waiting for. If WebDriver finds the element but click fails, inspect what is covering the target.

[Adapter implementation](src/main/SeleniumEngine.cs).

| Entry | Purpose |
|---|---|
| [Project](src/main/Atf.Selenium.csproj) | Declared production dependencies |
| [Checks](src/test/Atf.Selenium.Checks.csproj) | Native contracts owned by the module |
| [Architecture](../docs/Architecture.md) | Boundaries and lifecycle |
| [Testing](../docs/Testing.md) | Selection and proof limits |

Quit closes and disposes WebDriver under the [Selenium contract](https://www.selenium.dev/selenium/docs/api/dotnet/webdriver/OpenQA.Selenium.WebDriver.html). The adapter does not repeat driver Dispose; service release is independently attempted even when Quit fails.

See the [documentation standard](../docs/governance/Documentation.md).
