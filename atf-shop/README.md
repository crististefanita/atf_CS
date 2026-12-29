# Atf.Shop

<a id="at-a-glance"></a>

## At a glance

Shop supplies the pages, workflows and services for one practice-store suite. Both providers use the same named cases and expectations.

- **Owns:** Catalog, accounts, cart, checkout and service evidence.
- **Boundary:** The application module depends on the neutral UI and API contracts. Checks select and compose the provider.
- **Verification:** [Native checks](src/test/Atf.Shop.Checks.csproj) qualify the components and the six opt-in application scenarios.

<a id="technology-stack"></a>

<details>
<summary><strong>Technology stack — runtime, reporting and verification</strong></summary>

Selections follow the project declarations. `source` identifies a local project reference.

| Technology | Selection | Purpose | Declaration |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compile C# and host native checks | [Declaration](../global.json) |
| Atf.Core | source | `runtime` — Supply the reusable module contract | [Declaration](../atf-core/src/main/Atf.Core.csproj) |
| Atf.UI | source | `runtime` — Supply the reusable module contract | [Declaration](../atf-ui/src/main/Atf.UI.csproj) |
| Atf.Api | source | `runtime` — Supply the reusable module contract | [Declaration](../atf-api/src/main/Atf.Api.csproj) |
| Atf.ShopContracts | source | `runtime` — Supply the application contracts | [Declaration](../atf-shop-contracts/src/main/Atf.ShopContracts.csproj) |
| Atf.NUnit | source | `verification` — Compose the native application run | [Declaration](src/test/Atf.Shop.Checks.csproj) |
| Atf.Playwright | source | `verification` — Compose the native application run | [Declaration](src/test/Atf.Shop.Checks.csproj) |
| Atf.Selenium | source | `verification` — Compose the native application run | [Declaration](src/test/Atf.Shop.Checks.csproj) |
| NUnit | 4.3.2 | `verification` — Run the native checks | [Declaration](src/test/Atf.Shop.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Discover checks in the native runner | [Declaration](src/test/Atf.Shop.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Host execution and emit TRX results | [Declaration](src/test/Atf.Shop.Checks.csproj) |

</details>

## Flow and ownership

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    A["Catalog"] -->|selects| B["Account and cart"] -->|proceeds to| C["Checkout"] -->|reports| D["Order evidence"]
```

<details>
<summary><strong>Legend — relationships and limits</strong></summary>

- The selected case declares its own entry point, observations and expected result.
- Checkout scenarios distinguish UI-only observations from those with API evidence.
- [Checkout](src/main/Flows/CheckoutStage.cs#L121-L181) records the positive rendered area beside each message. The consolidated flow keeps both checks in one checkpoint.

</details>

<details>
<summary>References</summary>

- [Test strategy](../docs/Testing.md)
- [atf-shop-contracts](../atf-shop-contracts/README.md)

</details>

## Source and test ownership

| Area | Responsibility |
|---|---|
| `src/main/Configuration` | Read Shop settings and synthetic account inputs |
| `src/main/Pages` | Keep catalog and product locators |
| `src/main/Flows` | Compose account, cart and checkout stages |
| `src/main/Services` | Prepares the fixture. The [UI adapter](../atf-ui/README.md) selects observed exchanges |
| `src/main/Validation` | Attaches comparisons to evidence. [Shop contracts](../atf-shop-contracts/README.md) define the rules |
| Flow checks | [Account](src/test/Flows/AccountStageTests.cs), [checkout](src/test/Flows/CheckoutStageTests.cs) and [journey lifecycle](src/test/Flows/ShopJourneyTests.cs) |
| Test fixtures | [Local observation port](src/test/Fixtures/ShopFlowFixture.cs) and [synthetic HTTP exchanges](src/test/Fixtures/ShopTrafficFixture.cs) |
| `src/test/UI` | Run the same NUnit scenario fixture with either provider |

### Account and checkout component evidence

| Case | Verified evidence |
|---|---|
| Accepted login and ready account | Confirmed heading from the settled read, linked to the accepted login |
| Accepted login and unresolved account | Original UI readiness failure and the accepted exchange in a separate checkpoint |
| Rejected login, HTTP 401 | Expected 200, observed 401, and one credential submission |
| Rejected order, HTTP 409 | Expected HTTP 2xx, observed 409, missing confirmation and one captured mutation |

Checks inspect typed audit events through the local UI port. Failure cases preserve the primary cause and attach the checkpoint failure as a secondary diagnostic.

[Testing](../docs/Testing.md) lists the cases and the data required to run them.
