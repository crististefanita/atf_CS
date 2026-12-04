# Atf.Selenium

<a id="at-a-glance"></a>

## At a glance

Adapt the neutral UI contract to WebDriver operations. Bounded explicit waits and viewport adjustment preserve the configured observation boundary.

- **Owns:** ChromeDriverService, ChromeDriver, visibility waits and viewport observations.
- **Boundary:** Browser/driver compatibility is configured; application tests never import WebDriver.
- **Verification:** [Native checks](../../tests/Atf.Selenium.Checks/Atf.Selenium.Checks.csproj) verify engine admission and preserve driver/service release without double disposal.

<a id="technology-stack"></a>

<details>
<summary><strong>Technology stack — runtime, reporting and verification</strong></summary>

Selections follow project declarations; `source` denotes a local reference. Scopes distinguish runtime, reporting and verification.

| Technology | Selection | Purpose | Declaration |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compile C# and host native checks | [Declaration](../../global.json) |
| Atf.Api | source | `runtime` — Use the bounded HTTP and passive evidence APIs | [Declaration](../Atf.Api/Atf.Api.csproj) |
| Atf.Core | source | `runtime` — Configuration, comparisons and failure ownership | [Declaration](../Atf.Core/Atf.Core.csproj) |
| Atf.UI | source | `runtime` — Neutral browser and expectation contracts | [Declaration](../Atf.UI/Atf.UI.csproj) |
| Selenium.WebDriver | 4.54.0 | `runtime` — ChromeDriver and service ownership | [Declaration](Atf.Selenium.csproj) |
| Selenium.Support | 4.54.0 | `runtime` — Bounded visibility and clickability waits | [Declaration](Atf.Selenium.csproj) |
| NUnit | 4.3.2 | `verification` — Invocation lifecycle and native verdicts | [Declaration](../../tests/Atf.Selenium.Checks/Atf.Selenium.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Discover NUnit checks in the native runner | [Declaration](../../tests/Atf.Selenium.Checks/Atf.Selenium.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Host native execution and TRX results | [Declaration](../../tests/Atf.Selenium.Checks/Atf.Selenium.Checks.csproj) |

</details>

## Flow and ownership

```mermaid
flowchart LR
    Config["Browser settings"] -->|starts| Service["Driver service"] -->|creates| Driver["WebDriver"] -->|observes| Viewport["Configured viewport"]
```

<details>
<summary>Legend — relationships and limits</summary>

Configured binaries start an owned service and driver. Bounded explicit waits precede observations; release still attempts the service if driver shutdown fails.

</details>

| Entry | Purpose |
|---|---|
| [Project](Atf.Selenium.csproj) | Declared production dependencies |
| [Checks](../../tests/Atf.Selenium.Checks/Atf.Selenium.Checks.csproj) | Native contracts owned by the module |
| [Architecture](../../docs/Architecture.md) | Boundaries and lifecycle |
| [Testing](../../docs/Testing.md) | Selection and proof limits |

Quit closes and disposes WebDriver under the [Selenium contract](https://www.selenium.dev/selenium/docs/api/dotnet/webdriver/OpenQA.Selenium.WebDriver.html). The adapter does not repeat driver Dispose; service release is independently attempted even when Quit fails.

See the [documentation standard](../../docs/Documentation.md).
