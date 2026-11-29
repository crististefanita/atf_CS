# Atf.Playwright

<a id="at-a-glance"></a>

## Pe scurt

Adaptează contractul UI neutru la operații Playwright asincrone. O invocare deține runtime-ul Chromium, browserul, contextul și pagina.

- **Responsabilitate:** Achiziția browserului, limitele de timp, limba, viewport-ul și eliberarea ordonată.
- **Graniță:** Paginile aplicației folosesc operații neutre și nu referă SDK-ul Playwright.
- **Verificare:** [Verificările native](../../tests/Atf.Playwright.Checks/Atf.Playwright.Checks.csproj) resping motorul incompatibil și verifică ordinea eliberării fără deschiderea unui browser.

<a id="technology-stack"></a>

<details>
<summary><strong>Tehnologii — execuție, raportare și verificare</strong></summary>

Selecțiile urmează declarațiile proiectului; `source` indică o referință locală. Domeniile separă execuția, raportarea și verificarea.

| Tehnologie | Selecție | Rol | Declarație |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compilează C# și găzduiește verificările native | [Declarație](../../global.json) |
| Atf.Core | source | `runtime` — Configurație, comparații și păstrarea cauzelor | [Declarație](../Atf.Core/Atf.Core.csproj) |
| Atf.UI | source | `runtime` — Contracte neutre pentru browser și așteptări | [Declarație](../Atf.UI/Atf.UI.csproj) |
| Microsoft.Playwright | 1.53.0 | `runtime` — Runtime Chromium și operații asupra paginii | [Declarație](Atf.Playwright.csproj) |
| NUnit | 4.3.2 | `verification` — Ciclul invocării și verdicte native | [Declarație](../../tests/Atf.Playwright.Checks/Atf.Playwright.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Descoperă verificările NUnit în runnerul nativ | [Declarație](../../tests/Atf.Playwright.Checks/Atf.Playwright.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Găzduiește execuția nativă și rezultatele TRX | [Declarație](../../tests/Atf.Playwright.Checks/Atf.Playwright.Checks.csproj) |

</details>

## Flux și responsabilitate

```mermaid
flowchart LR
    Config["Captured settings"] -->|starts| Runtime["Playwright runtime"] -->|launches| Browser["Chromium"] -->|creates| Context["Browser context"] -->|exposes| Page["Neutral page"]
```

<details>
<summary>Legendă — relații și limite</summary>

Furnizorul achiziționează runtime-ul, browserul și contextul înaintea paginii neutre. Încearcă fiecare eliberare în ordinea inversă a responsabilității și păstrează prima cauză.

</details>

| Intrare | Scop |
|---|---|
| [Proiect](Atf.Playwright.csproj) | Dependențe de producție declarate |
| [Verificări](../../tests/Atf.Playwright.Checks/Atf.Playwright.Checks.csproj) | Contracte native deținute de modul |
| [Arhitectură](../../docs/Architecture.md) | Granițe și ciclu de viață |
| [Testare](../../docs/Testing.md) | Selecție și limitele dovezilor |

Contextul, browserul și runtime-ul sunt eliberate în ordine, chiar dacă o etapă eșuează. Eșecul runtime-ului nu înlocuiește prima cauză. Controalele interfețelor SDK verifică ordinea și idempotenta fără alocarea unui browser.

Vezi [standardul documentației](../../docs/Documentation.md).
