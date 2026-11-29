# Atf.Governance

Roslyn inspects namespaces, source scopes and actual SDK references without treating string data as imports. Project declarations, physical publication bytes, technologies and documentation have owned rules. Refusals include repair hints, negative controls and repaired examples. The edition CLI audits both real trees.

```mermaid
flowchart LR
    Source["Live source + documents"] --> Rules["Owned governance rules"] --> Findings["Actionable repair hints"] --> Repair["Rejected and repaired controls"]
```

<details>
<summary>Legend — ownership and arrow meaning</summary>

Arrows show this module’s responsibility and observation order. They do not independently prove application acceptance.

</details>

These bounded checks complement semantic and visual review; they are not complete language or diagram proofs.

| Entry | Purpose |
|---|---|
| [Project](Atf.Governance.csproj) | Declared production dependencies |
| [Checks](../../tests/Atf.Governance.Checks/Atf.Governance.Checks.csproj) | Native contracts owned by the module |
| [Architecture](../../docs/Architecture.md) | Boundaries and lifecycle |
| [Testing](../../docs/Testing.md) | Selection and proof limits |

The documented visible test inventory is checked against source and script. Global name qualification and matching external project filenames must not bypass ownership. Every refusal includes a repair direction.
