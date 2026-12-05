# Atf.Api

<a id="at-a-glance"></a>

## At a glance

Admit HTTP operations and preserve bounded request, response and observation evidence.

- **Owns:** HTTP client, JSON comparisons, traffic journal and passive capture.
- **Boundary:** Dependencies stop at Core. Provider adapters supply the original observed traffic.
- **Verification:** [Native checks](src/test/Atf.Api.Checks.csproj) reject unsafe input and verify evidence ownership.

<a id="technology-stack"></a>

<details>
<summary><strong>Technology stack — runtime, reporting and verification</strong></summary>

Selections follow the project declarations. `source` identifies a local project reference.

| Technology | Selection | Purpose | Declaration |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compile C# and host native checks | [Declaration](../global.json) |
| Atf.Core | source | `runtime` — Supply the reusable module contract | [Declaration](../atf-core/src/main/Atf.Core.csproj) |
| NUnit | 4.3.2 | `verification` — Run the native checks | [Declaration](src/test/Atf.Api.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Discover checks in the native runner | [Declaration](src/test/Atf.Api.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Host execution and emit TRX results | [Declaration](src/test/Atf.Api.Checks.csproj) |

</details>

## Flow and ownership

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    A["Request"] -->|admit| B["HTTP operation"] -->|observes| C["Response"] -->|records| D["HTTP evidence"]
```

<details>
<summary><strong>Legend — relationships and limits</strong></summary>

- Keep the operation, source and outcome attached to their original invocation.
- HTTP evidence feeds an independently declared comparison.

</details>

<details>
<summary>References</summary>

- [Architecture](../docs/Architecture.md)
- [Test strategy](../docs/Testing.md)

</details>

[Testing](../docs/Testing.md) identifies the component acceptance lane.
