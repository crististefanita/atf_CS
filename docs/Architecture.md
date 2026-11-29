# Architecture and ownership

Core contains immutable values. UI defines the engine contract; each provider owns
its browser SDK. Application pages import only neutral UI. NUnit composes an
invocation, while Reporting transports evidence to the original Java publication.

```mermaid
flowchart LR
    Config["Validate captured settings"] --> Report["Start Java evidence session"]
    Report --> Browser["Acquire selected browser"]
    Browser --> Body["Run shared NUnit body"]
    Body --> Cleanup["Release invocation resources"]
    Cleanup --> Verdict["Reconcile native + evidence outcome"]
    Verdict --> Inspect["Close and inspect original HTML"]
```

<details>
<summary>Legend — lifecycle, not build dependencies</summary>

Arrows show execution order. Invalid configuration and parallel overrides fail before resource allocation. Setup failure prevents the body; cleanup still releases acquired resources. Report closure inspects a caller-authored inventory.

</details>

## Dependency direction

| Owner | Production dependencies | Boundary |
|---|---|---|
| Core | .NET base library | No browser or test runner |
| UI | Core | Neutral asynchronous mechanics |
| Playwright / Selenium | Core, UI and owned SDK | Browser implementations |
| Reporting | Core | Process boundary; no UI or NUnit dependency |
| NUnit | Core, UI, Reporting and NUnit | Invocation lifecycle |
| Tests | UI | Pages; runner/providers belong in checks |
| Governance | Core and Roslyn | Source and document inspection |

The bridge is a separate Java build, not a .NET dependency cycle. It contains
transport and consumer composition only. The original publication owns rendering,
assets, redaction and artifact contracts. An explicit consumer CSS profile adjusts
compact geometry without rewriting published evidence. Java source never executes application UI.

## Release independently of publication

Each publication attempt is isolated. A failed diagnostic, phase transition or terminal publication cannot prevent browser release from being attempted. IReportCase defines the invocation publication boundary; its default implementation uses the same Java publication. NUnit preserves body failure and adds teardown issues.

The transport serializes both requests and release. A corrupt acknowledgement cannot become a new business observation; the session retains its first terminal error. An operation refusal with the correct owner ID is distinct from losing the channel.
