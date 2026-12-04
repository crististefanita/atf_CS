# Atf.ShopContracts

<a id="at-a-glance"></a>

## Pe scurt

Regulile evaluează dovezi HTTP capturate și calculează așteptările pentru comandă.

- **Responsabilitate:** Comparații API, totaluri independente și identificatori de factură.
- **Graniță:** Biblioteca depinde de Core și primește schimburile ca date.
- **Verificare:** [Probele native](src/test/Atf.ShopContracts.Checks.csproj) verifică regulile cu schimburi construite local.

<a id="technology-stack"></a>

<details>
<summary><strong>Tehnologii — execuție, raportare și verificare</strong></summary>

| Tehnologie | Selecție | Rol | Declarație |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compilează C# și găzduiește verificările native | [Declarație](../global.json) |
| Atf.Core | source | `runtime` — Furnizează contractul reutilizabil al modulului | [Declarație](../atf-core/src/main/Atf.Core.csproj) |
| NUnit | 4.3.2 | `verification` — Rulează verificările native | [Declarație](src/test/Atf.ShopContracts.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Descoperă verificările în runnerul nativ | [Declarație](src/test/Atf.ShopContracts.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Găzduiește rularea și emite rezultate TRX | [Declarație](src/test/Atf.ShopContracts.Checks.csproj) |

</details>

## Verificări de componentă

| Componentă | Verificare |
|---|---|
| Reguli API Shop | [Probe API](src/test/ShopApiRulesTests.cs) pentru cont, produs, coș, plată și factură |
| Așteptări pentru comandă | [Probe de domeniu](src/test/OrderExpectationTests.cs) pentru total și identificatorul facturii |

[Scenariile Shop](../atf-shop/README.md) folosesc regulile împreună cu observațiile browserului.
