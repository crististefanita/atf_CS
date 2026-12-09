# Atf.NUnit

<a id="at-a-glance"></a>

## Pe scurt

Conectează rezultatele NUnit native la un browser și un caz de raportare deținute de fiecare invocare. Configurarea, corpul și eliberarea păstrează cauzele originale.

[Sesiunea Shop](../atf-shop/src/test/ShopReportSession.cs) deschide un raport Extent la prima clasă de teste UI. Îl închide după ultima clasă și atașează auditul și măsurătorile.

Alte ansambluri pot folosi [UiReportSession](src/main/UiReportSession.cs) sau pot publica un raport pe clasă.

Măsurătorile consemnează achiziția, pregătirea și eliberarea browserului per invocare și timpul de deschidere și închidere a raportului.

NUnit tratează omiterea cerută în setup ca eșec și păstrează cauza originală.

- **Responsabilitate:** Rapoartele sesiunii și ale claselor de test, admiterea secvențială, resursele invocării și reconcilierea verdictului.
- **Graniță:** Furnizorii oferă mecanica; omiterea intenționată rămâne distinctă de succes și eșec.
- **Verificare:** [Verificările native](src/test/Atf.NUnit.Checks.csproj) inspectează XML NUnit intern real pentru configurare, eliberare, omitere și erori de raportare.

<a id="technology-stack"></a>

<details>
<summary><strong>Tehnologii — execuție, raportare și verificare</strong></summary>

Selecțiile urmează declarațiile proiectului; `source` indică o referință locală. Domeniile separă execuția, raportarea și verificarea.

| Tehnologie | Selecție | Rol | Declarație |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compilează C# și găzduiește verificările native | [Declarație](../global.json) |
| Atf.Core | source | `runtime` — Configurație, comparații și păstrarea cauzelor | [Declarație](../atf-core/src/main/Atf.Core.csproj) |
| Atf.UI | source | `runtime / verification` — Contracte neutre pentru browser și așteptări | [Declarație](../atf-ui/src/main/Atf.UI.csproj) |
| Atf.Reporting | source | `runtime / verification` — Sesiuni de raportare și transport către JAR-ul original | [Declarație](../atf-reporting/src/main/Atf.Reporting.csproj) |
| Lifecycle.Probes | source | `verification` — Controale native pentru erorile ciclului de viață | [Declarație](src/test/Atf.NUnit.Checks.csproj) |
| NUnit | 4.3.2 | `runtime / verification` — Ciclul invocării și verdicte native | [Declarație](src/main/Atf.NUnit.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Descoperă verificările NUnit în runnerul nativ | [Declarație](src/test/Atf.NUnit.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Găzduiește execuția nativă și rezultatele TRX | [Declarație](src/test/Atf.NUnit.Checks.csproj) |

</details>

## Flux și responsabilitate

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Setup["Setup"] -->|admits| Body["Test body"]
    Setup -->|on failure| Cleanup["Cleanup"]
    Body -->|always| Cleanup
    Cleanup -->|reconciles| Verdict["Native verdict"]
```

<details>
<summary><strong>Legendă — relații și limite</strong></summary>

- Configurarea reușită admite corpul testului. Configurarea eșuată încearcă eliberarea.
- Runnerul nativ decide rezultatul testului. Acceptanța raportului folosește propriile dovezi.

</details>

<details>
<summary>Referințe</summary>

- [Strategia de testare](../docs/Testing.md)
- [Arhitectură](../docs/Architecture.md)

</details>

NUnit păstrează problemele corpului și teardown-ului. Probele interne sunt executate separat, iar XML-ul lor original este inspectat.

| Intrare | Scop |
|---|---|
| [Proiect](src/main/Atf.NUnit.csproj) | Dependențe de producție declarate |
| [Verificări](src/test/Atf.NUnit.Checks.csproj) | Contracte native deținute de modul |
| [Arhitectură](../docs/Architecture.md) | Granițe și ciclu de viață |
| [Testare](../docs/Testing.md) | Selecție și limitele dovezilor |

IReportCase separă publicarea invocării de responsabilitatea browserului. Controalele native verifică erori de diagnostic și de început al fazei de eliberare peste publicația Java reală.

În ambele situații runnerul respinge succesul, iar portul resursei se închide o singură dată.

Vezi [standardul documentației](../docs/governance/Documentation.md).
