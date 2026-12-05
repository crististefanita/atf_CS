# Atf.Playwright

<a id="at-a-glance"></a>

## Pe scurt

Adaptează contractul UI neutru la operații Playwright asincrone. O invocare deține runtime-ul Chromium, browserul, contextul și pagina.

- **Responsabilitate:** Achiziția browserului, limitele de timp, limba, viewport-ul și eliberarea ordonată.
- **Graniță:** Paginile aplicației folosesc operații neutre și nu referă SDK-ul Playwright.
- **Verificare:** [Verificările native](src/test/Atf.Playwright.Checks.csproj) verifică admiterea și ordinea eliberării. [Contractul în browser local](src/test/BrowserComponentTests.cs) califică operațiile Chromium pe o pagină controlată.

<a id="technology-stack"></a>

<details>
<summary><strong>Tehnologii — execuție, raportare și verificare</strong></summary>

Selecțiile urmează declarațiile proiectului; `source` indică o referință locală. Domeniile separă execuția, raportarea și verificarea.

| Tehnologie | Selecție | Rol | Declarație |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compilează C# și găzduiește verificările native | [Declarație](../global.json) |
| Atf.Api | source | `runtime` — Folosește API-urile HTTP limitate și dovezile pasive | [Declarație](../atf-api/src/main/Atf.Api.csproj) |
| Atf.Core | source | `runtime` — Configurație, comparații și păstrarea cauzelor | [Declarație](../atf-core/src/main/Atf.Core.csproj) |
| Atf.UI | source | `runtime` — Contracte neutre pentru browser și așteptări | [Declarație](../atf-ui/src/main/Atf.UI.csproj) |
| Microsoft.Playwright | 1.65.1 | `runtime` — Runtime Chromium și operații asupra paginii | [Declarație](src/main/Atf.Playwright.csproj) |
| NUnit | 4.3.2 | `verification` — Ciclul invocării și verdicte native | [Declarație](src/test/Atf.Playwright.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Descoperă verificările NUnit în runnerul nativ | [Declarație](src/test/Atf.Playwright.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Găzduiește execuția nativă și rezultatele TRX | [Declarație](src/test/Atf.Playwright.Checks.csproj) |

</details>

## Flux și responsabilitate

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Action["Click sau scriere"] -->|localizează| Match["Prima potrivire CSS"]
    Match -->|verifică| Ready["Pregătire prin SDK"]
    Ready -->|execută în| Browser["Chromium"]
```

<details>
<summary><strong>Legendă — relații și limite</strong></summary>

- Playwright folosește prima potrivire CSS. SDK-ul așteaptă condițiile cerute de click sau de completarea câmpului.
- Adaptorul pregătește și eliberează runtime-ul, browserul, contextul și pagina.
- După acțiune, scenariul așteaptă starea aplicației și face comparația.

</details>

<details>
<summary>Referințe</summary>

- [atf-ui](../atf-ui/README.md)
- [Configurare](../docs/Configuration.md)

</details>

<a id="ui-provider-behavior"></a>

## Comportamentul adaptorului UI

Pornește din [catalogul comun](../atf-ui/README.md#ui-interactions). Urmărește [căutarea unui produs](../atf-ui/README.md#ui-catalog-example) pentru click și verificarea rezultatului sau [selecția nativă](../atf-ui/README.md#ui-select-example) pentru alegerea după etichetă.

| Operație | Comportament în browser |
|---|---|
| Navigare | Așteaptă `DOMContentLoaded`. Folosește o observație DOM ca să verifici când aplicația este pregătită. |
| Click și scriere | Playwright așteaptă ca prima potrivire CSS să permită acțiunea cerută. |
| Citire și selecție | Citirea textului așteaptă vizibilitatea. Selecția folosește eticheta opțiunii. O observație DOM poate indica lipsa primei potriviri. |

Când acțiunea a reușit, dar interfața încă se actualizează, așteaptă o observație de stare. Pentru identificare ambiguă, verifică numărul de potriviri și restrânge selectorul.

[Implementarea adaptorului](src/main/PlaywrightEngine.cs).

| Intrare | Scop |
|---|---|
| [Proiect](src/main/Atf.Playwright.csproj) | Dependențe de producție declarate |
| [Verificări](src/test/Atf.Playwright.Checks.csproj) | Contracte native deținute de modul |
| [Arhitectură](../docs/Architecture.md) | Granițe și ciclu de viață |
| [Testare](../docs/Testing.md) | Selecție și limitele dovezilor |

Contextul, browserul și runtime-ul sunt eliberate în ordine, chiar dacă o etapă eșuează. Eșecul runtime-ului nu înlocuiește prima cauză.

Controalele interfețelor SDK verifică ordinea și idempotenta fără alocarea unui browser.

- Mutațiile HTTP finalizate declanșează citirea imediată a răspunsului original.
- Captura păstrează identitatea cererii și semnalează pierderea dovezii când corpul original lipsește.

Vezi [standardul documentației](../docs/governance/Documentation.md).
