# Architecture and ownership

Each NUnit invocation uses a Shop workflow and one selected browser provider.
The test owns the expected result. The UI port and API layer return the observed values
used by the report, and the renderer publishes the resulting evidence.

## When can the test body run?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Setup["Setup"] -->|admits| Body["Business body"]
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

## Who owns each boundary?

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

## How does a Shop expectation reach Extent?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Scenario["Shop scenario"] -->|acts through| Port["UI port"]
    Port -->|opens| Browser["Selected browser"]
    Browser -->|observes| Traffic["Passive HTTP traffic"]
    Scenario -->|queries| Api["Owned HTTP API"]
    Traffic -->|supplies| Check["Named comparisons"]
    Api -->|supplies| Check
    Port -->|supplies| Check
    Check -->|records| Report["Extent evidence"]
```

<details>
<summary><strong>Legend — expectations and observations</strong></summary>

- The scenario supplies independent expectations for UI and API results.
- Traffic belongs to the provider and the observed invocation.
- Reporting preserves each comparison with its name, expected value and actual value.

</details>

<details>
<summary>References</summary>

- [atf-ui](../atf-ui/README.md)
- [atf-shop](../atf-shop/README.md)

</details>

## Failure and publication

- Invalid settings and parallel overrides fail before resource allocation.
- Setup failure prevents the business body and attempts release of acquired resources.
- Body failure stays primary; cleanup and reporting issues remain separately observable.
- A report rejection can fail native success; completed mechanics cannot create business PASS.

The [lifecycle adapter](../atf-nunit/src/main/BaseUiTest.cs) owns orchestration.
[Reporting](Reporting.md) explains the separate evidence and transport contracts;
[testing](Testing.md) identifies the checks that exercise these boundaries.

<details>
<summary><strong>Java composition and publication boundary</strong></summary>

The [bridge](../atf-reporting/bridge/README.md) transports caller evidence to the Reporting JAR.
The publication owns rendering, assets, redaction and artifact inspection.
The governance bridge loads a separate JAR for shared Markdown checks.

The historical catalog preserves its compact CSS profile and original bytes.
Native execution and offline rendering have separate evidence receipts.

</details>
