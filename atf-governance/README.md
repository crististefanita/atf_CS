# Atf.Governance

<a id="at-a-glance"></a>

## At a glance

Inspect live source, project declarations, documentation and publication evidence. Findings name the responsible contract and a repair direction.

- **Owns:** Roslyn boundary analysis, document contracts, selected inventories and paired-edition audit.
- **Boundary:** Bounded static checks complement semantic review and visual report inspection.
- **Verification:** [Native checks](src/test/Atf.Governance.Checks.csproj) reject independent defects with repair hints and accept restored examples.

<a id="technology-stack"></a>

<details>
<summary><strong>Technology stack — runtime, reporting and verification</strong></summary>

Selections follow project declarations; `source` denotes a local reference. Scopes distinguish runtime, reporting and verification.

| Technology | Selection | Purpose | Declaration |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compile C# and host native checks | [Declaration](../global.json) |
| Atf.Core | source | `runtime` — Configuration, comparisons and failure ownership | [Declaration](../atf-core/src/main/Atf.Core.csproj) |
| Atf.Rag | source | `runtime` — Retrieve exact source citations for local review | [Declaration](../atf-rag/src/main/Atf.Rag.csproj) |
| Atf.UI | source | `verification` — Compile documented examples against the UI API | [Declaration](src/test/Atf.Governance.Checks.csproj) |
| Microsoft.CodeAnalysis.CSharp | 4.13.0 | `runtime` — Parse C# declarations for ownership checks | [Declaration](src/main/Atf.Governance.csproj) |
| NUnit | 4.3.2 | `verification` — Invocation lifecycle and native verdicts | [Declaration](src/test/Atf.Governance.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Discover NUnit checks in the native runner | [Declaration](src/test/Atf.Governance.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Host native execution and TRX results | [Declaration](src/test/Atf.Governance.Checks.csproj) |
| Java | 21 | `verification` — Run the selected Java bridge | [Declaration](bridge/pom.xml) |
| Governance Kit | 1.0.0-g19 | `verification` — Validate Markdown structure, diagrams and recorded test changes | [Declaration](../lib/governance-provenance.json) |

</details>

## Flow and ownership

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Source["Source + documents"] -->|inspect| Rules["Owned rules"] -->|explain| Findings["Repair hints"] -->|retest| Repair["Restored contract"]
```

<details>
<summary><strong>Legend — relationships and limits</strong></summary>

- Rules turn source evidence into owned findings and repair directions.
- Recheck a restored contract to clear its finding. Semantic and visual review have their own acceptance.

</details>

<details>
<summary>References</summary>

- [Governance](../docs/governance/Governance.md)
- [Documentation policy](../docs/governance/Documentation.md)

</details>

These bounded checks complement semantic and visual review; they are not complete language or diagram proofs.

| Entry | Purpose |
|---|---|
| [Project](src/main/Atf.Governance.csproj) | Declared production dependencies |
| [Checks](src/test/Atf.Governance.Checks.csproj) | Native contracts owned by the module |
| [Architecture](../docs/Architecture.md) | Boundaries and lifecycle |
| [Testing](../docs/Testing.md) | Selection and proof limits |

The documented visible test inventory is checked against source and script. Global name qualification and matching external project filenames must not bypass ownership.

Every refusal includes a repair direction.

See the [documentation standard](../docs/governance/Documentation.md) and [test-change register](../docs/governance/ATF_Test_Changes_Baseline.md).

Keep the original TRX under [test artifacts](../artifacts/README.md). The edition audit uses the shared library for language, structure and diagram identity.
