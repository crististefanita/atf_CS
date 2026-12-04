# Atf.Governance

<a id="at-a-glance"></a>

## At a glance

Inspect live source, project declarations, documentation and publication evidence. Findings name the responsible contract and a repair direction.

- **Owns:** Roslyn boundary analysis, document contracts, selected inventories and paired-edition audit.
- **Boundary:** Bounded static checks complement semantic review and visual report inspection.
- **Verification:** [Native checks](../../tests/Atf.Governance.Checks/Atf.Governance.Checks.csproj) reject independent defects with repair hints and accept restored examples.

<a id="technology-stack"></a>

<details>
<summary><strong>Technology stack — runtime, reporting and verification</strong></summary>

Selections follow project declarations; `source` denotes a local reference. Scopes distinguish runtime, reporting and verification.

| Technology | Selection | Purpose | Declaration |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compile C# and host native checks | [Declaration](../../global.json) |
| Atf.Core | source | `runtime` — Configuration, comparisons and failure ownership | [Declaration](../Atf.Core/Atf.Core.csproj) |
| Atf.Rag | source | `runtime` — Retrieve exact source citations for local review | [Declaration](../Atf.Rag/Atf.Rag.csproj) |
| Microsoft.CodeAnalysis.CSharp | 4.13.0 | `runtime` — Parse C# declarations for ownership checks | [Declaration](Atf.Governance.csproj) |
| NUnit | 4.3.2 | `verification` — Invocation lifecycle and native verdicts | [Declaration](../../tests/Atf.Governance.Checks/Atf.Governance.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Discover NUnit checks in the native runner | [Declaration](../../tests/Atf.Governance.Checks/Atf.Governance.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Host native execution and TRX results | [Declaration](../../tests/Atf.Governance.Checks/Atf.Governance.Checks.csproj) |
| Java | 21 | `verification` — Run the selected Java bridge | [Declaration](../../bridge/governance/pom.xml) |
| Governance Kit | 1.0.0-g8 | `verification` — Validate Markdown routes through the shared library | [Declaration](../../lib/governance-provenance.json) |

</details>

## Flow and ownership

```mermaid
flowchart LR
    Source["Source + documents"] -->|inspect| Rules["Owned rules"] -->|explain| Findings["Repair hints"] -->|retest| Repair["Restored contract"]
```

<details>
<summary>Legend — relationships and limits</summary>

Rules turn source evidence into owned findings and repair directions. Rechecking a restored contract removes the finding; passing a static check does not prove every semantic or visual property.

</details>

These bounded checks complement semantic and visual review; they are not complete language or diagram proofs.

| Entry | Purpose |
|---|---|
| [Project](Atf.Governance.csproj) | Declared production dependencies |
| [Checks](../../tests/Atf.Governance.Checks/Atf.Governance.Checks.csproj) | Native contracts owned by the module |
| [Architecture](../../docs/Architecture.md) | Boundaries and lifecycle |
| [Testing](../../docs/Testing.md) | Selection and proof limits |

The documented visible test inventory is checked against source and script. Global name qualification and matching external project filenames must not bypass ownership. Every refusal includes a repair direction.

See the [documentation standard](../../docs/Documentation.md).
