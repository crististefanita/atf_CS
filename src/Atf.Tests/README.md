# Atf.Tests

<a id="at-a-glance"></a>

## At a glance

Keep application vocabulary in CatalogPage and ProductPage. The checks project composes both providers around one retained catalog scenario.

- **Owns:** Application pages, selectors and four explicit catalog/detail expectations.
- **Boundary:** The business body has no provider branch; it only reads the configured public demo.
- **Verification:** [Native checks](../../tests/Atf.Tests.Checks/Atf.Tests.Checks.csproj) run the same existing method through either explicitly selected real provider.

<a id="technology-stack"></a>

<details>
<summary><strong>Technology stack — runtime, reporting and verification</strong></summary>

Selections follow project declarations; `source` denotes a local reference. Scopes distinguish runtime, reporting and verification.

| Technology | Selection | Purpose | Declaration |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compile C# and host native checks | [Declaration](../../global.json) |
| Atf.UI | source | `runtime` — Neutral browser and expectation contracts | [Declaration](../Atf.UI/Atf.UI.csproj) |
| Atf.NUnit | source | `verification` — Compose native invocation ownership | [Declaration](../../tests/Atf.Tests.Checks/Atf.Tests.Checks.csproj) |
| Atf.Playwright | source | `verification` — Compose the real Playwright provider | [Declaration](../../tests/Atf.Tests.Checks/Atf.Tests.Checks.csproj) |
| Atf.Selenium | source | `verification` — Compose the real Selenium provider | [Declaration](../../tests/Atf.Tests.Checks/Atf.Tests.Checks.csproj) |
| NUnit | 4.3.2 | `verification` — Invocation lifecycle and native verdicts | [Declaration](../../tests/Atf.Tests.Checks/Atf.Tests.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Discover NUnit checks in the native runner | [Declaration](../../tests/Atf.Tests.Checks/Atf.Tests.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Host native execution and TRX results | [Declaration](../../tests/Atf.Tests.Checks/Atf.Tests.Checks.csproj) |

</details>

## Flow and ownership

```mermaid
flowchart LR
    Catalog["Observe first named product"] --> Detail["Open selected product"] --> Identity["Check route and name"] --> Action["Check purchase-action text"]
```

<details>
<summary>Legend — ownership and arrow meaning</summary>

Arrows show this module’s responsibility and observation order. They do not independently prove application acceptance.

</details>

Helpers and component checks belong to their responsible modules.

| Entry | Purpose |
|---|---|
| [Project](Atf.Tests.csproj) | Declared production dependencies |
| [Checks](../../tests/Atf.Tests.Checks/Atf.Tests.Checks.csproj) | Native contracts owned by the module |
| [Architecture](../../docs/Architecture.md) | Boundaries and lifecycle |
| [Testing](../../docs/Testing.md) | Selection and proof limits |

See the [documentation standard](../../docs/Documentation.md).
