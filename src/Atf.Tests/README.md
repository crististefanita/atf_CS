# Atf.Tests

<a id="at-a-glance"></a>

## Pe scurt

Păstrează vocabularul aplicației în CatalogPage și ProductPage. Proiectul de verificări compune ambii furnizori în jurul unui singur scenariu de catalog păstrat.

- **Responsabilitate:** Paginile aplicației, selectorii și patru așteptări explicite pentru catalog și detalii.
- **Graniță:** Corpul de business nu ramifică după furnizor; doar citește demonstrația publică configurată.
- **Verificare:** [Verificările native](../../tests/Atf.Tests.Checks/Atf.Tests.Checks.csproj) rulează aceeași metodă existentă prin oricare furnizor real selectat explicit.

<a id="technology-stack"></a>

<details>
<summary><strong>Tehnologii — execuție, raportare și verificare</strong></summary>

Selecțiile urmează declarațiile proiectului; `source` indică o referință locală. Domeniile separă execuția, raportarea și verificarea.

| Tehnologie | Selecție | Rol | Declarație |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compilează C# și găzduiește verificările native | [Declarație](../../global.json) |
| Atf.UI | source | `runtime` — Contracte neutre pentru browser și așteptări | [Declarație](../Atf.UI/Atf.UI.csproj) |
| Atf.NUnit | source | `verification` — Compune responsabilitatea invocării native | [Declarație](../../tests/Atf.Tests.Checks/Atf.Tests.Checks.csproj) |
| Atf.Playwright | source | `verification` — Compune furnizorul real Playwright | [Declarație](../../tests/Atf.Tests.Checks/Atf.Tests.Checks.csproj) |
| Atf.Selenium | source | `verification` — Compune furnizorul real Selenium | [Declarație](../../tests/Atf.Tests.Checks/Atf.Tests.Checks.csproj) |
| NUnit | 4.3.2 | `verification` — Ciclul invocării și verdicte native | [Declarație](../../tests/Atf.Tests.Checks/Atf.Tests.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Descoperă verificările NUnit în runnerul nativ | [Declarație](../../tests/Atf.Tests.Checks/Atf.Tests.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Găzduiește execuția nativă și rezultatele TRX | [Declarație](../../tests/Atf.Tests.Checks/Atf.Tests.Checks.csproj) |

</details>

## Flux și responsabilitate

```mermaid
flowchart LR
    Catalog["Named product"] -->|selects| Detail["Product detail"] -->|compares| Identity["Route + name"] -->|checks| Action["Purchase action"]
```

<details>
<summary>Legendă — relații și limite</summary>

Săgețile urmăresc selecția unică de catalog, doar pentru citire. Ruta, identitatea și textul acțiunii sunt comparații observate, nu modificări de produs sau cumpărări.

</details>

Helperele și verificările componentelor aparțin modulelor responsabile.

| Intrare | Scop |
|---|---|
| [Proiect](Atf.Tests.csproj) | Dependențe de producție declarate |
| [Verificări](../../tests/Atf.Tests.Checks/Atf.Tests.Checks.csproj) | Contracte native deținute de modul |
| [Arhitectură](../../docs/Architecture.md) | Granițe și ciclu de viață |
| [Testare](../../docs/Testing.md) | Selecție și limitele dovezilor |

Vezi [standardul documentației](../../docs/Documentation.md).
