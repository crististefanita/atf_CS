# Architecture and ownership

NUnit runs each Shop invocation with one browser adapter. The scenario sets the expectation, and UI and API supply the observed values.

[Modules](#architecture-modules) · [Invocation lifecycle](#architecture-lifecycle) · [Comparisons](#architecture-evidence) · [LangGraph review](governance/RAG.md#langgraph-review)

<a id="architecture-modules"></a>

## Who owns each boundary?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Checks["Shop checks"] -.->|compose| Shop["Shop module"]
    Checks -.->|select| Providers["UI providers"]
    Checks -.->|use| Runtime["NUnit adapter"]
    Shop -->|uses| Port["UI contract"]
    Providers -->|implement| Port
    Runtime -->|publishes via| Reporting["Reporting"]
    Port -->|uses| Api["HTTP evidence"]
```

<details>
<summary><strong>Legend — dependencies and test composition</strong></summary>

- Dashed arrows show test composition. The fixture selects the configured adapter.
- Solid arrows show production dependencies. Both providers implement the shared UI contract.
- The map follows Shop execution modules. The inventory also covers supporting responsibilities.

</details>

<details>
<summary><strong>References — project declarations</strong></summary>

- [Shop checks](../atf-shop/src/test/Atf.Shop.Checks.csproj)
- [UI](../atf-ui/src/main/Atf.UI.csproj) · [NUnit](../atf-nunit/src/main/Atf.NUnit.csproj) · [Playwright](../atf-playwright/src/main/Atf.Playwright.csproj) · [Selenium](../atf-selenium/src/main/Atf.Selenium.csproj)

</details>

<details>
<summary><strong>Full module inventory</strong></summary>

| Owner | Production dependencies | Responsibility |
|---|---|---|
| [Core](../atf-core/README.md) | .NET base library | Settings, comparisons, network observations and original causes |
| [API](../atf-api/README.md) | Core | Bounded HTTP and passive traffic evidence |
| [UI](../atf-ui/README.md) | Core, API | Neutral operations, observation and independent comparisons |
| [Playwright](../atf-playwright/README.md) / [Selenium](../atf-selenium/README.md) | Core, API, UI, owned SDK | Browser acquisition, observation and release |
| [Reporting](../atf-reporting/README.md) | Core | Typed evidence and owned process transport |
| [NUnit](../atf-nunit/README.md) | Core, UI, Reporting, NUnit | Setup, native outcome and cleanup |
| [Shop contracts](../atf-shop-contracts/README.md) | Core | API comparisons and order expectations |
| [Shop](../atf-shop/README.md) | Core, API, UI, ShopContracts | Application pages and services. Native composition stays in checks |
| [RAG](../atf-rag/README.md) | .NET base library | Bounded read-only source retrieval |
| [Governance](../atf-governance/README.md) | Core, RAG, Roslyn, published verification tool | Source, document and evidence contracts |

</details>

<a id="architecture-lifecycle"></a>

## When can the test body run?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Setup["Setup"] -->|admits| Body["Shop scenario"]
    Setup -->|on failure| Release["Release resources"]
    Body -->|always| Release
    Release -->|reconciles| Outcome["Native + report"]
```

<details>
<summary><strong>Legend — admission and release</strong></summary>

- Setup captures settings, opens the selected browser and admits the test body.
- Setup and body failures reach the same release path.
- NUnit records the native outcome. The report retains the original error and its context.
- If a timed-out browser read remains active, the lifecycle records deferred release and closes the browser when the read exits.

</details>

<details>
<summary>References</summary>

- [atf-nunit](../atf-nunit/README.md)
- [Reporting](Reporting.md)

</details>

<a id="architecture-evidence"></a>

## What reaches a comparison?

| Input | Owner | What it supplies |
|---|---|---|
| Expectation | [Shop](../atf-shop/README.md) | Expected value independent of the observation |
| UI state | [UI contract](../atf-ui/README.md) | Value observed in the invocation browser |
| HTTP evidence | [API contract](../atf-api/README.md) | Direct response or correlated passive traffic when the case requires it |

[Reporting](Reporting.md) preserves the comparison name and the expected and observed values.

## Repository layout

The solution collects the root modules. Each module has the same source and test layout.

```text
atf-<module>/
├── README.md
└── src/
    ├── main/
    │   └── Atf.<Module>.csproj
    └── test/
        └── Atf.<Module>.Checks.csproj
```

The two Java bridges live under their owners in `atf-reporting/bridge` and `atf-governance/bridge`.

## Failure and publication

- Invalid settings and parallel overrides fail before resource allocation.
- Setup failure prevents the business body and attempts release of acquired resources.
- Body failure stays primary; cleanup and reporting issues remain separately observable.
- A report rejection can fail native success; completed mechanics cannot create business PASS.

| Boundary | Owner |
|---|---|
| Setup and release | [NUnit adapter](../atf-nunit/src/main/BaseUiTest.cs) orchestrates the invocation |
| Publication | [Reporting bridge](../atf-reporting/bridge/README.md) transports the observations. The JAR owns rendering, assets, redaction and inspection |
| Documentation governance | The governance bridge loads a separate JAR for shared Markdown checks |
| Original reports and review | [Reporting](Reporting.md) explains transport and the catalog. [RAG](governance/RAG.md#langgraph-review) reviews an existing result |

The historical catalog keeps its original bytes and CSS profile. [Testing](Testing.md) separates the native outcome from rendering verification.
