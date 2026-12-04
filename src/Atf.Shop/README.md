# Atf.Shop

<a id="at-a-glance"></a>

## At a glance

Shop supplies the pages, workflows and services for one practice-store suite. Both providers use the same named cases and expectations.

- **Owns:** Catalog, accounts, cart, checkout and service evidence.
- **Boundary:** The application module depends on the neutral UI and API contracts. Checks select and compose the provider.
- **Verification:** [Native checks](../../tests/Atf.Shop.Checks/Atf.Shop.Checks.csproj) qualify the components and the six opt-in application scenarios.

<a id="technology-stack"></a>

<details>
<summary><strong>Technology stack — runtime, reporting and verification</strong></summary>

Selections follow the project declarations. `source` identifies a local project reference.

| Technology | Selection | Purpose | Declaration |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compile C# and host native checks | [Declaration](../../global.json) |
| Atf.Core | source | `runtime` — Supply the reusable module contract | [Declaration](../Atf.Core/Atf.Core.csproj) |
| Atf.UI | source | `runtime` — Supply the reusable module contract | [Declaration](../Atf.UI/Atf.UI.csproj) |
| Atf.Api | source | `runtime` — Supply the reusable module contract | [Declaration](../Atf.Api/Atf.Api.csproj) |
| Atf.NUnit | source | `verification` — Compose the native application run | [Declaration](../../tests/Atf.Shop.Checks/Atf.Shop.Checks.csproj) |
| Atf.Playwright | source | `verification` — Compose the native application run | [Declaration](../../tests/Atf.Shop.Checks/Atf.Shop.Checks.csproj) |
| Atf.Selenium | source | `verification` — Compose the native application run | [Declaration](../../tests/Atf.Shop.Checks/Atf.Shop.Checks.csproj) |
| NUnit | 4.3.2 | `verification` — Run the native checks | [Declaration](../../tests/Atf.Shop.Checks/Atf.Shop.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Discover checks in the native runner | [Declaration](../../tests/Atf.Shop.Checks/Atf.Shop.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Host execution and emit TRX results | [Declaration](../../tests/Atf.Shop.Checks/Atf.Shop.Checks.csproj) |

</details>

## Flow and ownership

```mermaid
flowchart LR
    A["Catalog"] -->|selects| B["Account and cart"] -->|proceeds to| C["Checkout"] -->|reports| D["Order evidence"]
```

<details>
<summary>Legend — relationships and limits</summary>

- The selected case declares its own entry point, observations and expected result.
- Checkout scenarios distinguish UI-only observations from those with API evidence.

</details>

[Testing](../../docs/Testing.md) lists the cases and the data required to run them.
