# Atf.NUnit

One fixture owns its report run; each invocation receives a fresh browser and report case. Sequential admission rejects assembly, fixture and method overrides before allocation. Setup failure prevents the body. Cleanup and evidence rejection can fail native success; intentional skip remains distinct.

```mermaid
flowchart LR
    Setup["Acquire invocation"] --> Body["Native NUnit body"] --> Cleanup["Release browser"] --> Verdict["Reconcile evidence verdict"]
```

<details>
<summary>Legend — ownership and arrow meaning</summary>

Arrows show this module’s responsibility and observation order. They do not independently prove application acceptance.

</details>

Native NUnit preserves body and teardown issues. Inner component probes are separately executed and their original XML is inspected.

| Entry | Purpose |
|---|---|
| [Project](Atf.NUnit.csproj) | Declared production dependencies |
| [Checks](../../tests/Atf.NUnit.Checks/Atf.NUnit.Checks.csproj) | Native contracts owned by the module |
| [Architecture](../../docs/Architecture.md) | Boundaries and lifecycle |
| [Testing](../../docs/Testing.md) | Selection and proof limits |

IReportCase separates invocation publication from browser ownership. Native controls exercise diagnostic and cleanup-transition errors around the actual Java publication. In both cases the runner rejects success and the resource port closes exactly once.
