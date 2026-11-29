# Atf.Core

<a id="at-a-glance"></a>

## At a glance

Validate settings before allocating resources. Keep configuration, comparison values and primary failures independent of execution providers.

- **Owns:** Configuration admission, immutable comparisons and ordered resource release.
- **Boundary:** Production references no browser SDK, reporting process or test runner.
- **Verification:** [Native checks](../../tests/Atf.Core.Checks/Atf.Core.Checks.csproj) reject invalid settings and preserve the first cleanup cause.

<a id="technology-stack"></a>

<details>
<summary><strong>Technology stack — runtime, reporting and verification</strong></summary>

Selections follow project declarations; `source` denotes a local reference. Scopes distinguish runtime, reporting and verification.

| Technology | Selection | Purpose | Declaration |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compile C# and host native checks | [Declaration](../../global.json) |
| NUnit | 4.3.2 | `verification` — Invocation lifecycle and native verdicts | [Declaration](../../tests/Atf.Core.Checks/Atf.Core.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Discover NUnit checks in the native runner | [Declaration](../../tests/Atf.Core.Checks/Atf.Core.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Host native execution and TRX results | [Declaration](../../tests/Atf.Core.Checks/Atf.Core.Checks.csproj) |

</details>

## Flow and ownership

```mermaid
flowchart LR
    Input["Declared settings"] --> Admission["Validate all boundaries"] --> Snapshot["Immutable configuration"]
```

<details>
<summary>Legend — ownership and arrow meaning</summary>

Arrows show this module’s responsibility and observation order. They do not independently prove application acceptance.

</details>

| Entry | Purpose |
|---|---|
| [Project](Atf.Core.csproj) | Declared production dependencies |
| [Checks](../../tests/Atf.Core.Checks/Atf.Core.Checks.csproj) | Native contracts owned by the module |
| [Architecture](../../docs/Architecture.md) | Boundaries and lifecycle |
| [Testing](../../docs/Testing.md) | Selection and proof limits |

ReleaseAsync attempts every release action and preserves the first cause. SuppressReleaseAsync attaches release failures to an existing cause. The same contract covers asynchronous Playwright owners and the synchronous Selenium service.

Null comparison rows are rejected when the audit event is constructed, before publication. This matches immutable-list admission in the Java implementation.

ACTION cannot carry a failure. FAILURE requires its original cause and cannot contain comparison rows. Both runtime boundaries enforce the same admission contract.

See the [documentation standard](../../docs/Documentation.md).
