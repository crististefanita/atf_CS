# Atf.ShopContracts

<a id="at-a-glance"></a>

## At a glance

The rules evaluate captured HTTP evidence and calculate independent order expectations.

- **Owns:** Shop API comparisons, independent totals and invoice identifiers.
- **Boundary:** The library depends on Core and receives exchanges as data.
- **Verification:** [Native checks](src/test/Atf.ShopContracts.Checks.csproj) exercise the rules with locally constructed exchanges.

<a id="technology-stack"></a>

<details>
<summary><strong>Technology stack — runtime, reporting and verification</strong></summary>

| Technology | Selection | Purpose | Declaration |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compile C# and host native checks | [Declaration](../global.json) |
| Atf.Core | source | `runtime` — Supply the reusable module contract | [Declaration](../atf-core/src/main/Atf.Core.csproj) |
| NUnit | 4.3.2 | `verification` — Run the native checks | [Declaration](src/test/Atf.ShopContracts.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Discover checks in the native runner | [Declaration](src/test/Atf.ShopContracts.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Host execution and emit TRX results | [Declaration](src/test/Atf.ShopContracts.Checks.csproj) |

</details>

## Component checks

| Component | Verification |
|---|---|
| Shop API rules | [API checks](src/test/ShopApiRulesTests.cs) for accounts, products, cart, payment and invoice |
| Order expectations | [Domain checks](src/test/OrderExpectationTests.cs) for totals and invoice identifiers |

[Shop scenarios](../atf-shop/README.md) use the rules alongside browser observations.
