# Atf.Selenium

The provider owns ChromeDriverService and ChromeDriver. Implicit waiting is disabled; one bounded explicit wait observes visibility or clickability. Locale and device scale are explicit. Window adjustment preserves the requested inner viewport rather than confusing outer window size with captured page size.

```mermaid
flowchart LR
    Config["Admitted browser / driver"] --> Service["Owned driver service"] --> Wait["Bounded explicit wait"] --> Evidence["Full viewport observation"]
```

<details>
<summary>Legend — ownership and arrow meaning</summary>

Arrows show this module’s responsibility and observation order. They do not independently prove application acceptance.

</details>

Use compatible browser and driver binaries through configuration; application tests never import WebDriver.

| Entry | Purpose |
|---|---|
| [Project](Atf.Selenium.csproj) | Declared production dependencies |
| [Checks](../../tests/Atf.Selenium.Checks/Atf.Selenium.Checks.csproj) | Native contracts owned by the module |
| [Architecture](../../docs/Architecture.md) | Boundaries and lifecycle |
| [Testing](../../docs/Testing.md) | Selection and proof limits |

Quit closes and disposes WebDriver under the [Selenium contract](https://www.selenium.dev/selenium/docs/api/dotnet/webdriver/OpenQA.Selenium.WebDriver.html). The adapter does not repeat driver Dispose; service release is independently attempted even when Quit fails.
