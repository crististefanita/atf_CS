# Atf.Shop

<a id="at-a-glance"></a>

## Pe scurt

Shop furnizează paginile, fluxurile și serviciile suitei magazinului demonstrativ. Ambii furnizori folosesc aceleași cazuri și așteptări.

- **Responsabilitate:** Catalogul, conturile, coșul, finalizarea comenzii și dovezile de serviciu.
- **Graniță:** Modulul aplicației folosește contractele neutre UI și API. Verificările selectează și compun furnizorul.
- **Verificare:** [Verificările native](../../tests/Atf.Shop.Checks/Atf.Shop.Checks.csproj) califică componentele și cele șase scenarii opționale de aplicație.

<a id="technology-stack"></a>

<details>
<summary><strong>Tehnologii — execuție, raportare și verificare</strong></summary>

Selecțiile urmează declarațiile proiectului. `source` indică o referință locală.

| Tehnologie | Selecție | Rol | Declarație |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compilează C# și găzduiește verificările native | [Declarație](../../global.json) |
| Atf.Core | source | `runtime` — Furnizează contractul reutilizabil al modulului | [Declarație](../Atf.Core/Atf.Core.csproj) |
| Atf.UI | source | `runtime` — Furnizează contractul reutilizabil al modulului | [Declarație](../Atf.UI/Atf.UI.csproj) |
| Atf.Api | source | `runtime` — Furnizează contractul reutilizabil al modulului | [Declarație](../Atf.Api/Atf.Api.csproj) |
| Atf.NUnit | source | `verification` — Compune rularea nativă a aplicației | [Declarație](../../tests/Atf.Shop.Checks/Atf.Shop.Checks.csproj) |
| Atf.Playwright | source | `verification` — Compune rularea nativă a aplicației | [Declarație](../../tests/Atf.Shop.Checks/Atf.Shop.Checks.csproj) |
| Atf.Selenium | source | `verification` — Compune rularea nativă a aplicației | [Declarație](../../tests/Atf.Shop.Checks/Atf.Shop.Checks.csproj) |
| NUnit | 4.3.2 | `verification` — Rulează verificările native | [Declarație](../../tests/Atf.Shop.Checks/Atf.Shop.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Descoperă verificările în runnerul nativ | [Declarație](../../tests/Atf.Shop.Checks/Atf.Shop.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Găzduiește rularea și emite rezultate TRX | [Declarație](../../tests/Atf.Shop.Checks/Atf.Shop.Checks.csproj) |

</details>

## Flux și responsabilități

```mermaid
flowchart LR
    A["Catalog"] -->|selects| B["Account and cart"] -->|proceeds to| C["Checkout"] -->|reports| D["Order evidence"]
```

<details>
<summary>Legendă — relații și limite</summary>

- Cazul selectat declară punctul de intrare, observațiile și rezultatul așteptat.
- Scenariile de comandă disting observațiile din UI de cele susținute și prin API.

</details>

[Testarea](../../docs/Testing.md) listează cazurile și datele necesare rulării.
