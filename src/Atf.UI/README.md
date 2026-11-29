# Atf.UI

Pages call the asynchronous neutral contract. Each expectation observes state once, computes its own verdict and captures context. Completed mechanics emit ACTION; they do not create business assertions. Capture and publication failures cannot replace an existing business rejection.

```mermaid
flowchart LR
    Operation["Neutral operation"] --> Observe["One observed value"] --> Compare["Independent verdict"] --> Sink["Owned evidence sink"]
```

<details>
<summary>Legend — ownership and arrow meaning</summary>

Arrows show this module’s responsibility and observation order. They do not independently prove application acceptance.

</details>

Exactly one provider must match the requested engine before any browser opens.

| Entry | Purpose |
|---|---|
| [Project](Atf.UI.csproj) | Declared production dependencies |
| [Checks](../../tests/Atf.UI.Checks/Atf.UI.Checks.csproj) | Native contracts owned by the module |
| [Architecture](../../docs/Architecture.md) | Boundaries and lifecycle |
| [Testing](../../docs/Testing.md) | Selection and proof limits |

Failed URL observations publish exactly once through the same failure boundary as text observations. Original causes survive capture and publication issues.
