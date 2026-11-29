# Architecture and ownership

One NUnit invocation connects neutral application pages, a selected browser provider
and auditable evidence. Modules keep mechanics, business verdicts and HTML publication
under separate owners.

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

Successful setup admits the body. Setup failure follows the release path directly; completed or failed bodies also reach release. Reporting failures cannot prevent browser release from being attempted.

</details>

## Who owns each boundary?

| Owner | Production dependencies | Responsibility |
|---|---|---|
| [Core](../src/Atf.Core/README.md) | .NET base library | Immutable settings, comparisons and original causes |
| [UI](../src/Atf.UI/README.md) | Core | Neutral operations and independent comparisons |
| [Playwright](../src/Atf.Playwright/README.md) / [Selenium](../src/Atf.Selenium/README.md) | Core, UI, owned SDK | Browser acquisition, observation and release |
| [Reporting](../src/Atf.Reporting/README.md) | Core | Typed evidence and owned process transport |
| [NUnit](../src/Atf.NUnit/README.md) | Core, UI, Reporting, NUnit | Setup, native outcome and cleanup |
| [Tests](../src/Atf.Tests/README.md) | UI | Application pages; composition stays in checks |
| [Governance](../src/Atf.Governance/README.md) | Core, Roslyn | Source, document and evidence contracts |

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

The [bridge](../bridge/README.md) is a separate Java build. It transports and composes
caller evidence; it does not execute application UI. The original publication owns
rendering, assets, redaction and artifact inspection.

One consumer CSS profile changes compact geometry. Original bytes remain recoverable;
native execution and offline rendering have separate evidence receipts.

</details>
