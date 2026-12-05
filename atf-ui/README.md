# Atf.UI

<a id="at-a-glance"></a>

## At a glance

Pages call one neutral asynchronous contract. Each comparison publishes an independently computed verdict.

- **Owns:** Engine selection, audited operations and expected/actual comparisons.
- **Boundary:** Providers own browser mechanics; completed actions alone cannot prove acceptance.
- **Verification:** [Native checks](src/test/Atf.UI.Checks.csproj) check single observation, rejection and original-cause preservation.

<a id="technology-stack"></a>

<details>
<summary><strong>Technology stack — runtime, reporting and verification</strong></summary>

Selections follow project declarations; `source` denotes a local reference. Scopes distinguish runtime, reporting and verification.

| Technology | Selection | Purpose | Declaration |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compile C# and host native checks | [Declaration](../global.json) |
| Atf.Core | source | `runtime` — Configuration, comparisons and failure ownership | [Declaration](../atf-core/src/main/Atf.Core.csproj) |
| Atf.Api | source | `runtime` — Use the bounded HTTP and passive evidence APIs | [Declaration](../atf-api/src/main/Atf.Api.csproj) |
| NUnit | 4.3.2 | `verification` — Invocation lifecycle and native verdicts | [Declaration](src/test/Atf.UI.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Discover NUnit checks in the native runner | [Declaration](src/test/Atf.UI.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Host native execution and TRX results | [Declaration](src/test/Atf.UI.Checks.csproj) |

</details>

## Flow and ownership

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Operation["UI operation"] -->|observes| State["State"] -->|compares| Verdict["Verdict"] -->|publishes| Sink["Evidence sink"]
```

<details>
<summary><strong>Legend — relationships and limits</strong></summary>

- Labels distinguish observation, comparison and publication.
- Providers supply mechanics. The independent comparison decides business acceptance.

</details>

<details>
<summary>References</summary>

- [Architecture](../docs/Architecture.md)
- [Reporting](../docs/Reporting.md)

</details>

Exactly one provider must match the requested engine before any browser opens.

| Entry | Purpose |
|---|---|
| [Project](src/main/Atf.UI.csproj) | Declared production dependencies |
| [Checks](src/test/Atf.UI.Checks.csproj) | Native contracts owned by the module |
| [Browser API observation](src/main/Api/BrowserApi.cs) | Selects captured exchanges and preserves the failure cause. [Component checks](src/test/Api/BrowserApiTests.cs) |
| [Architecture](../docs/Architecture.md) | Boundaries and lifecycle |
| [Testing](../docs/Testing.md) | Selection and proof limits |

Failed URL observations publish exactly once through the same failure boundary as text observations. Original causes survive capture and publication issues.

## Readiness deadline

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Wait["Readiness wait"] -->|shares| Deadline["One deadline"]
    Deadline -->|admits| Ready["Timely result"]
    Deadline -->|rejects| Failure["Failure evidence"]
    Failure -->|active read| Release["Deferred release"]
```

<details>
<summary><strong>Legend — deadline and release</strong></summary>

- One monotonic deadline covers polling, each read and the readiness decision.
- Expiry records one failure. A late observation cannot satisfy the wait.
- An active read keeps browser ownership until it exits. The invocation rejects further browser work.

</details>

<details>
<summary><strong>References — implementation and component proof</strong></summary>

[Wait implementation](src/main/UiActions.cs) · [Component checks](src/test/UiContractTests.cs)

</details>

See the [documentation standard](../docs/governance/Documentation.md).
