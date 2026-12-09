# Atf.NUnit

<a id="at-a-glance"></a>

## At a glance

Connect native NUnit outcomes to one owned browser and report case per invocation. Setup, body and cleanup retain their original causes.

The [Shop session](../atf-shop/src/test/ShopReportSession.cs) opens one Extent report when the first UI fixture runs. It closes the report after the last fixture and attaches the audit and lifecycle measurements.

Other assemblies can opt in with [UiReportSession](src/main/UiReportSession.cs) or use fixture reports.

The lifecycle measures browser acquisition, preparation and release per invocation, plus the time to open and close the report.

NUnit treats an ignore requested during setup as a failure and keeps the original cause.

- **Owns:** Session and fixture reports, sequential admission, invocation resources and verdict reconciliation.
- **Boundary:** Providers supply mechanics; intentional skip stays distinct from pass and failure.
- **Verification:** [Native checks](src/test/Atf.NUnit.Checks.csproj) inspect real nested NUnit XML for setup, cleanup, skip and reporting failures.

<a id="technology-stack"></a>

<details>
<summary><strong>Technology stack — runtime, reporting and verification</strong></summary>

Selections follow project declarations; `source` denotes a local reference. Scopes distinguish runtime, reporting and verification.

| Technology | Selection | Purpose | Declaration |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compile C# and host native checks | [Declaration](../global.json) |
| Atf.Core | source | `runtime` — Configuration, comparisons and failure ownership | [Declaration](../atf-core/src/main/Atf.Core.csproj) |
| Atf.UI | source | `runtime / verification` — Neutral browser and expectation contracts | [Declaration](../atf-ui/src/main/Atf.UI.csproj) |
| Atf.Reporting | source | `runtime / verification` — Report sessions and original-JAR transport | [Declaration](../atf-reporting/src/main/Atf.Reporting.csproj) |
| Lifecycle.Probes | source | `verification` — Native lifecycle fault controls | [Declaration](src/test/Atf.NUnit.Checks.csproj) |
| NUnit | 4.3.2 | `runtime / verification` — Invocation lifecycle and native verdicts | [Declaration](src/main/Atf.NUnit.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Discover NUnit checks in the native runner | [Declaration](src/test/Atf.NUnit.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Host native execution and TRX results | [Declaration](src/test/Atf.NUnit.Checks.csproj) |

</details>

## Flow and ownership

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Setup["Setup"] -->|admits| Body["Test body"]
    Setup -->|on failure| Cleanup["Cleanup"]
    Body -->|always| Cleanup
    Cleanup -->|reconciles| Verdict["Native verdict"]
```

<details>
<summary><strong>Legend — relationships and limits</strong></summary>

- Successful setup admits the test body. A failed setup still attempts cleanup.
- The native runner owns the test outcome. Report acceptance uses its own evidence.

</details>

<details>
<summary>References</summary>

- [Test strategy](../docs/Testing.md)
- [Architecture](../docs/Architecture.md)

</details>

Native NUnit preserves body and teardown issues. Inner component probes are separately executed and their original XML is inspected.

| Entry | Purpose |
|---|---|
| [Project](src/main/Atf.NUnit.csproj) | Declared production dependencies |
| [Checks](src/test/Atf.NUnit.Checks.csproj) | Native contracts owned by the module |
| [Architecture](../docs/Architecture.md) | Boundaries and lifecycle |
| [Testing](../docs/Testing.md) | Selection and proof limits |

IReportCase separates invocation publication from browser ownership. Native controls exercise diagnostic and cleanup-transition errors around the actual Java publication.

In both cases the runner rejects success and the resource port closes exactly once.

See the [documentation standard](../docs/governance/Documentation.md).
