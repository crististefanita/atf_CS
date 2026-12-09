# Atf.Rag

<a id="at-a-glance"></a>

## At a glance

Retrieve original source excerpts for a local review. Every citation records the path, line range and SHA-256.

- **Owns:** Public source inventory, lexical matching and stable citation order.
- **Boundary:** The query selects excerpts from public source. Private settings, links and generated outputs are excluded.
- **Verification:** [Native checks](src/test/Atf.Rag.Checks.csproj) cover inventory admission, Unicode terms and byte-bound citations.

<a id="technology-stack"></a>

<details>
<summary><strong>Technology stack — runtime, reporting and verification</strong></summary>

Selections follow the project declarations. `source` identifies a local project reference.

| Technology | Selection | Purpose | Declaration |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compile C# and host native checks | [Declaration](../global.json) |
| NUnit | 4.3.2 | `verification` — Run the native checks | [Declaration](src/test/Atf.Rag.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Discover checks in the native runner | [Declaration](src/test/Atf.Rag.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Host execution and emit TRX results | [Declaration](src/test/Atf.Rag.Checks.csproj) |

</details>

## Flow and ownership

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    A["Public source"] -->|bounds| B["Source inventory"] -->|matches| C["Focused terms"] -->|cites| D["Exact excerpt"]
```

<details>
<summary><strong>Legend — relationships and limits</strong></summary>

- The inventory includes each module README and the sources under its `src` directory.
- Search matches whole words and identifier segments.
- Results retain original UTF-8 text and the digest of the bytes read.

</details>

<details>
<summary>References</summary>
- [RAG and evidence review](../docs/governance/RAG.md)

- [Governance](../docs/governance/Governance.md)
- [atf-governance](../atf-governance/README.md)

</details>

[Governance](../docs/governance/Governance.md) defines what outside evidence is needed for a verdict.

<details>
<summary><strong>Retrieve citations for a local review</strong></summary>

```powershell
dotnet run --project atf-governance/src/main -c Release --no-build -- --retrieve "order evidence"
```

The command returns at most 12 citations and an advisory status.

</details>
