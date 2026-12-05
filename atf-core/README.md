# Atf.Core

<a id="at-a-glance"></a>

## At a glance

Validate settings before allocating resources. Keep configuration, comparison values and primary failures independent of execution providers.

- **Owns:** Configuration admission, immutable comparisons and ordered resource release.
- **Boundary:** Production references no browser SDK, reporting process or test runner.
- **Verification:** [Native checks](src/test/Atf.Core.Checks.csproj) reject invalid settings and preserve the first cleanup cause.

<a id="technology-stack"></a>

<details>
<summary><strong>Technology stack — runtime, reporting and verification</strong></summary>

Selections follow project declarations; `source` denotes a local reference. Scopes distinguish runtime, reporting and verification.

| Technology | Selection | Purpose | Declaration |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compile C# and host native checks | [Declaration](../global.json) |
| NUnit | 4.3.2 | `verification` — Invocation lifecycle and native verdicts | [Declaration](src/test/Atf.Core.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Discover NUnit checks in the native runner | [Declaration](src/test/Atf.Core.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Host native execution and TRX results | [Declaration](src/test/Atf.Core.Checks.csproj) |

</details>

## Flow and ownership

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Input["Declared settings"] -->|validates| Admission["Admission"] -->|captures| Snapshot["Immutable values"]
```

<details>
<summary><strong>Legend — relationships and limits</strong></summary>

- Admission validates caller settings before creating immutable values.
- Consumers allocate resources. Core preserves comparisons and primary causes.

</details>

<details>
<summary>References</summary>

- [Configuration](../docs/Configuration.md)
- [Architecture](../docs/Architecture.md)

</details>

| Entry | Purpose |
|---|---|
| [Project](src/main/Atf.Core.csproj) | Declared production dependencies |
| [Checks](src/test/Atf.Core.Checks.csproj) | Native contracts owned by the module |
| [Architecture](../docs/Architecture.md) | Boundaries and lifecycle |
| [Testing](../docs/Testing.md) | Selection and proof limits |

## Failure preservation and evidence admission

- ReleaseAsync attempts every release and keeps the first cause; SuppressReleaseAsync attaches later failures to an existing cause.
- Null comparison rows are rejected before publication, when the audit event is constructed.
- ACTION carries no exception; FAILURE requires the original cause and contains no business comparison rows.

See the [documentation standard](../docs/governance/Documentation.md).
