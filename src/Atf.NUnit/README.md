# Atf.NUnit

<a id="at-a-glance"></a>

## At a glance

Connect native NUnit outcomes to one owned browser and report case per invocation. Setup, body and cleanup retain their original causes.

- **Owns:** Fixture reports, sequential admission, invocation resources and verdict reconciliation.
- **Boundary:** Providers supply mechanics; intentional skip stays distinct from pass and failure.
- **Verification:** [Native checks](../../tests/Atf.NUnit.Checks/Atf.NUnit.Checks.csproj) inspect real nested NUnit XML for setup, cleanup, skip and reporting failures.

<a id="technology-stack"></a>

<details>
<summary><strong>Technology stack — runtime, reporting and verification</strong></summary>

Selections follow project declarations; `source` denotes a local reference. Scopes distinguish runtime, reporting and verification.

| Technology | Selection | Purpose | Declaration |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compile C# and host native checks | [Declaration](../../global.json) |
| Atf.Core | source | `runtime` — Configuration, comparisons and failure ownership | [Declaration](../Atf.Core/Atf.Core.csproj) |
| Atf.UI | source | `runtime / verification` — Neutral browser and expectation contracts | [Declaration](../Atf.UI/Atf.UI.csproj) |
| Atf.Reporting | source | `runtime / verification` — Report sessions and original-JAR transport | [Declaration](../Atf.Reporting/Atf.Reporting.csproj) |
| Lifecycle.Probes | source | `verification` — Native lifecycle fault controls | [Declaration](../../tests/Atf.NUnit.Checks/Atf.NUnit.Checks.csproj) |
| NUnit | 4.3.2 | `runtime / verification` — Invocation lifecycle and native verdicts | [Declaration](Atf.NUnit.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Discover NUnit checks in the native runner | [Declaration](../../tests/Atf.NUnit.Checks/Atf.NUnit.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Host native execution and TRX results | [Declaration](../../tests/Atf.NUnit.Checks/Atf.NUnit.Checks.csproj) |

</details>

## Flow and ownership

```mermaid
flowchart LR
    Setup["Setup"] -->|admits| Body["Test body"]
    Setup -->|on failure| Cleanup["Cleanup"]
    Body -->|always| Cleanup
    Cleanup -->|reconciles| Verdict["Native verdict"]
```

<details>
<summary>Legend — relationships and limits</summary>

Only successful setup admits the body. Both normal execution and setup failure attempt cleanup; native outcome and report acceptance remain separate authorities.

</details>

Native NUnit preserves body and teardown issues. Inner component probes are separately executed and their original XML is inspected.

| Entry | Purpose |
|---|---|
| [Project](Atf.NUnit.csproj) | Declared production dependencies |
| [Checks](../../tests/Atf.NUnit.Checks/Atf.NUnit.Checks.csproj) | Native contracts owned by the module |
| [Architecture](../../docs/Architecture.md) | Boundaries and lifecycle |
| [Testing](../../docs/Testing.md) | Selection and proof limits |

IReportCase separates invocation publication from browser ownership. Native controls exercise diagnostic and cleanup-transition errors around the actual Java publication. In both cases the runner rejects success and the resource port closes exactly once.

See the [documentation standard](../../docs/Documentation.md).
