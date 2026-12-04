# Atf.UI

<a id="at-a-glance"></a>

## Pe scurt

Paginile apelează un singur contract asincron neutru. Fiecare așteptare observă starea o dată și publică un verdict calculat independent.

- **Responsabilitate:** Selectarea motorului, operații auditabile și comparații între așteptări și observații.
- **Graniță:** Furnizorii dețin mecanica browserului; acțiunile finalizate nu demonstrează singure acceptanța.
- **Verificare:** [Verificările native](../../tests/Atf.UI.Checks/Atf.UI.Checks.csproj) verifică observația unică, respingerea și păstrarea cauzei originale.

<a id="technology-stack"></a>

<details>
<summary><strong>Tehnologii — execuție, raportare și verificare</strong></summary>

Selecțiile urmează declarațiile proiectului; `source` indică o referință locală. Domeniile separă execuția, raportarea și verificarea.

| Tehnologie | Selecție | Rol | Declarație |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compilează C# și găzduiește verificările native | [Declarație](../../global.json) |
| Atf.Core | source | `runtime` — Configurație, comparații și păstrarea cauzelor | [Declarație](../Atf.Core/Atf.Core.csproj) |
| Atf.Api | source | `runtime` — Folosește API-urile HTTP limitate și dovezile pasive | [Declarație](../Atf.Api/Atf.Api.csproj) |
| NUnit | 4.3.2 | `verification` — Ciclul invocării și verdicte native | [Declarație](../../tests/Atf.UI.Checks/Atf.UI.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Descoperă verificările NUnit în runnerul nativ | [Declarație](../../tests/Atf.UI.Checks/Atf.UI.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Găzduiește execuția nativă și rezultatele TRX | [Declarație](../../tests/Atf.UI.Checks/Atf.UI.Checks.csproj) |

</details>

## Flux și responsabilitate

```mermaid
flowchart LR
    Operation["UI operation"] -->|observes| State["State"] -->|compares| Verdict["Verdict"] -->|publishes| Sink["Evidence sink"]
```

<details>
<summary>Legendă — relații și limite</summary>

Etichetele separă observarea, comparația și publicarea. Furnizorii execută mecanica; doar comparația independentă decide acceptanța de business.

</details>

Exact un furnizor trebuie să corespundă motorului cerut înainte de deschiderea browserului.

| Intrare | Scop |
|---|---|
| [Proiect](Atf.UI.csproj) | Dependențe de producție declarate |
| [Verificări](../../tests/Atf.UI.Checks/Atf.UI.Checks.csproj) | Contracte native deținute de modul |
| [Arhitectură](../../docs/Architecture.md) | Granițe și ciclu de viață |
| [Testare](../../docs/Testing.md) | Selecție și limitele dovezilor |

Observațiile URL eșuate sunt publicate o singură dată prin aceeași graniță de eroare ca observațiile text. Cauzele originale supraviețuiesc problemelor de captură și publicare.

Vezi [standardul documentației](../../docs/Documentation.md).
