# Atf.UI

<a id="at-a-glance"></a>

## Pe scurt

Paginile apelează un singur contract asincron neutru. Fiecare comparație publică un verdict calculat independent.

- **Responsabilitate:** Selectarea motorului, operații auditabile și comparații între așteptări și observații.
- **Graniță:** Furnizorii dețin mecanica browserului; acțiunile finalizate nu demonstrează singure acceptanța.
- **Verificare:** [Verificările native](src/test/Atf.UI.Checks.csproj) verifică observația unică, respingerea și păstrarea cauzei originale.

<a id="technology-stack"></a>

<details>
<summary><strong>Tehnologii — execuție, raportare și verificare</strong></summary>

Selecțiile urmează declarațiile proiectului; `source` indică o referință locală. Domeniile separă execuția, raportarea și verificarea.

| Tehnologie | Selecție | Rol | Declarație |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compilează C# și găzduiește verificările native | [Declarație](../global.json) |
| Atf.Core | source | `runtime` — Configurație, comparații și păstrarea cauzelor | [Declarație](../atf-core/src/main/Atf.Core.csproj) |
| Atf.Api | source | `runtime` — Folosește API-urile HTTP limitate și dovezile pasive | [Declarație](../atf-api/src/main/Atf.Api.csproj) |
| NUnit | 4.3.2 | `verification` — Ciclul invocării și verdicte native | [Declarație](src/test/Atf.UI.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Descoperă verificările NUnit în runnerul nativ | [Declarație](src/test/Atf.UI.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Găzduiește execuția nativă și rezultatele TRX | [Declarație](src/test/Atf.UI.Checks.csproj) |

</details>

## Flux și responsabilitate

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Operation["UI operation"] -->|observes| State["State"] -->|compares| Verdict["Verdict"] -->|publishes| Sink["Evidence sink"]
```

<details>
<summary><strong>Legendă — relații și limite</strong></summary>

- Etichetele separă observarea, comparația și publicarea.
- Furnizorii execută operațiile. Comparația independentă decide acceptanța de business.

</details>

<details>
<summary>Referințe</summary>

- [Arhitectură](../docs/Architecture.md)
- [Raportare](../docs/Reporting.md)

</details>

Exact un furnizor trebuie să corespundă motorului cerut înainte de deschiderea browserului.

| Intrare | Scop |
|---|---|
| [Proiect](src/main/Atf.UI.csproj) | Dependențe de producție declarate |
| [Verificări](src/test/Atf.UI.Checks.csproj) | Contracte native deținute de modul |
| [Observare API din browser](src/main/Api/BrowserApi.cs) | Selectează schimburile capturate și păstrează cauza eșecului. [Probe de componentă](src/test/Api/BrowserApiTests.cs) |
| [Arhitectură](../docs/Architecture.md) | Granițe și ciclu de viață |
| [Testare](../docs/Testing.md) | Selecție și limitele dovezilor |

Observațiile URL eșuate sunt publicate o singură dată prin aceeași graniță de eroare ca observațiile text. Cauzele originale supraviețuiesc problemelor de captură și publicare.

## Termenul așteptării

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Wait["Readiness wait"] -->|shares| Deadline["One deadline"]
    Deadline -->|admits| Ready["Timely result"]
    Deadline -->|rejects| Failure["Failure evidence"]
    Failure -->|active read| Release["Deferred release"]
```

<details>
<summary><strong>Legendă — termen și eliberare</strong></summary>

- Același termen, calculat cu un ceas monoton, acoperă verificările, citirile și decizia de acceptare.
- Expirarea înregistrează un singur eșec. O observație întârziată nu poate valida așteptarea.
- Citirea activă păstrează sesiunea până la încheiere. Invocarea respinge operațiile noi în browser.

</details>

<details>
<summary><strong>Referințe — implementare și verificarea componentei</strong></summary>

[Implementarea așteptării](src/main/UiActions.cs) · [Verificări de componentă](src/test/UiContractTests.cs)

</details>

Vezi [standardul documentației](../docs/governance/Documentation.md).
