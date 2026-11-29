# Atf.Core

Capture configuration before allocating resources. Direct construction and file loading share URL, timeout, viewport and path admission. Comparisons keep full caller values; failure preservation closes every resource and retains the first cause.

```mermaid
flowchart LR
    Input["Declared settings"] --> Admission["Validate all boundaries"] --> Snapshot["Immutable configuration"]
```

<details>
<summary>Legend — ownership and arrow meaning</summary>

Arrows show this module’s responsibility and observation order. They do not independently prove application acceptance.

</details>

No browser SDK, reporting process or test runner belongs here.

| Entry | Purpose |
|---|---|
| [Project](Atf.Core.csproj) | Declared production dependencies |
| [Checks](../../tests/Atf.Core.Checks/Atf.Core.Checks.csproj) | Native contracts owned by the module |
| [Architecture](../../docs/Architecture.md) | Boundaries and lifecycle |
| [Testing](../../docs/Testing.md) | Selection and proof limits |

ReleaseAsync attempts every release action and preserves the first cause. SuppressReleaseAsync attaches release failures to an existing cause. The same contract covers asynchronous Playwright owners and the synchronous Selenium service.

Null comparison rows are rejected when the audit event is constructed, before publication. This matches immutable-list admission in the Java implementation.

ACTION cannot carry a failure. FAILURE requires its original cause and cannot contain comparison rows. Both runtime boundaries enforce the same admission contract.
