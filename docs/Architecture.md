# Architecture and ownership

Each NUnit invocation uses a Shop workflow and one selected browser provider.
The test owns the expected result. The UI port and API layer return the observed values
used by the report, and the renderer publishes the resulting evidence.

## When can the test body run?

```mermaid
flowchart LR
    Setup["Setup"] -->|admits| Body["Business body"]
    Setup -->|on failure| Release["Release resources"]
    Body -->|always| Release
    Release -->|reconciles| Outcome["Native + report"]
```

<details>
<summary>Legend — admission and release</summary>

- Setup captures settings, opens the selected browser and admits the test body.
- Setup and body failures reach the same release path.
- NUnit records the native outcome. The report retains the original error and its context.

</details>

## Who owns each boundary?

| Owner | Production dependencies | Responsibility |
|---|---|---|
| [Core](../src/Atf.Core/README.md) | .NET base library | Settings, comparisons, network observations and original causes |
| [API](../src/Atf.Api/README.md) | Core | Bounded HTTP and passive traffic evidence |
| [UI](../src/Atf.UI/README.md) | Core, API | Neutral operations, observation and independent comparisons |
| [Playwright](../src/Atf.Playwright/README.md) / [Selenium](../src/Atf.Selenium/README.md) | Core, API, UI, owned SDK | Browser acquisition, observation and release |
| [Reporting](../src/Atf.Reporting/README.md) | Core | Typed evidence and owned process transport |
| [NUnit](../src/Atf.NUnit/README.md) | Core, UI, Reporting, NUnit | Setup, native outcome and cleanup |
| [Shop](../src/Atf.Shop/README.md) | Core, API, UI | Application pages and services. Native composition stays in checks |
| [RAG](../src/Atf.Rag/README.md) | .NET base library | Bounded read-only source retrieval |
| [Governance](../src/Atf.Governance/README.md) | Core, RAG, Roslyn, published verification tool | Source, document and evidence contracts |

## How does a Shop expectation reach Extent?

```mermaid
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
<summary>Legend — expectations and observations</summary>

- The scenario supplies independent expectations for UI and API results.
- Traffic belongs to the provider and the observed invocation.
- Reporting preserves each comparison with its name, expected value and actual value.

</details>

## Failure and publication

- Invalid settings and parallel overrides fail before resource allocation.
- Setup failure prevents the business body and attempts release of acquired resources.
- Body failure stays primary; cleanup and reporting issues remain separately observable.
- A report rejection can fail native success; completed mechanics cannot create business PASS.

The [lifecycle adapter](../src/Atf.NUnit/BaseUiTest.cs) owns orchestration.
[Reporting](Reporting.md) explains the separate evidence and transport contracts;
[testing](Testing.md) identifies the checks that exercise these boundaries.

<details>
<summary>Java composition and publication boundary</summary>

The [bridge](../bridge/README.md) transports caller evidence to the Reporting JAR.
The publication owns rendering, assets, redaction and artifact inspection.
The governance bridge loads a separate JAR for shared Markdown checks.

One consumer CSS profile changes compact geometry. Original bytes remain recoverable;
native execution and offline rendering have separate evidence receipts.

</details>
