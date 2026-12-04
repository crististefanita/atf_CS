# Atf.UI

<a id="at-a-glance"></a>

## At a glance

Pages call one neutral asynchronous contract. Each expectation observes state once and publishes an independently computed verdict.

- **Owns:** Engine selection, audited operations and expected/actual comparisons.
- **Boundary:** Providers own browser mechanics; completed actions alone cannot prove acceptance.
- **Verification:** [Native checks](../../tests/Atf.UI.Checks/Atf.UI.Checks.csproj) check single observation, rejection and original-cause preservation.

<a id="technology-stack"></a>

<details>
<summary><strong>Technology stack — runtime, reporting and verification</strong></summary>

Selections follow project declarations; `source` denotes a local reference. Scopes distinguish runtime, reporting and verification.

| Technology | Selection | Purpose | Declaration |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compile C# and host native checks | [Declaration](../../global.json) |
| Atf.Core | source | `runtime` — Configuration, comparisons and failure ownership | [Declaration](../Atf.Core/Atf.Core.csproj) |
| Atf.Api | source | `runtime` — Use the bounded HTTP and passive evidence APIs | [Declaration](../Atf.Api/Atf.Api.csproj) |
| NUnit | 4.3.2 | `verification` — Invocation lifecycle and native verdicts | [Declaration](../../tests/Atf.UI.Checks/Atf.UI.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Discover NUnit checks in the native runner | [Declaration](../../tests/Atf.UI.Checks/Atf.UI.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Host native execution and TRX results | [Declaration](../../tests/Atf.UI.Checks/Atf.UI.Checks.csproj) |

</details>

## Flow and ownership

```mermaid
flowchart LR
    Operation["UI operation"] -->|observes| State["State"] -->|compares| Verdict["Verdict"] -->|publishes| Sink["Evidence sink"]
```

<details>
<summary>Legend — relationships and limits</summary>

Labels distinguish observation, comparison and publication. Providers supply mechanics; only the independent comparison decides business acceptance.

</details>

Exactly one provider must match the requested engine before any browser opens.

| Entry | Purpose |
|---|---|
| [Project](Atf.UI.csproj) | Declared production dependencies |
| [Checks](../../tests/Atf.UI.Checks/Atf.UI.Checks.csproj) | Native contracts owned by the module |
| [Architecture](../../docs/Architecture.md) | Boundaries and lifecycle |
| [Testing](../../docs/Testing.md) | Selection and proof limits |

Failed URL observations publish exactly once through the same failure boundary as text observations. Original causes survive capture and publication issues.

See the [documentation standard](../../docs/Documentation.md).
