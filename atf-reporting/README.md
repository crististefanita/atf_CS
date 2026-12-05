# Atf.Reporting

<a id="at-a-glance"></a>

## Pe scurt

Transportă observații .NET tipizate către publicația Java Reporting originală. Publicația generează și inspectează HTML-ul Extent.

- **Responsabilitate:** Protocolul serializat, identitatea JAR-ului încărcat, sesiunile și auditul rapoartelor candidate.
- **Graniță:** Core este singura referință de proiect din producție; Java deține randarea și inspecția artefactelor.
- **Verificare:** [Verificările native](src/test/Atf.Reporting.Checks.csproj) verifică JAR-ul real, refuzurile protocolului și păstrarea dovezilor terminale.

<a id="technology-stack"></a>

<details>
<summary><strong>Tehnologii — execuție, raportare și verificare</strong></summary>

Selecțiile urmează declarațiile proiectului; `source` indică o referință locală. Domeniile separă execuția, raportarea și verificarea.

| Tehnologie | Selecție | Rol | Declarație |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compilează C# și găzduiește verificările native | [Declarație](../global.json) |
| Atf.Core | source | `runtime` — Configurație, comparații și păstrarea cauzelor | [Declarație](../atf-core/src/main/Atf.Core.csproj) |
| Transport.Probes | source | `verification` — Controale pentru erorile protocolului local | [Declarație](src/test/Atf.Reporting.Checks.csproj) |
| NUnit | 4.3.2 | `verification` — Ciclul invocării și verdicte native | [Declarație](src/test/Atf.Reporting.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Descoperă verificările NUnit în runnerul nativ | [Declarație](src/test/Atf.Reporting.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Găzduiește execuția nativă și rezultatele TRX | [Declarație](src/test/Atf.Reporting.Checks.csproj) |
| Java | 21 | `reporting` — Găzduiește procesul original de raportare | [Declarație](bridge/pom.xml) |
| Reporting | 1.0.0-j31 | `reporting` — API publicat pentru dovezi și inspecția HTML | [Declarație](../lib/atf-reporting-1.0.0-j31.pom) |
| ExtentReports | 5.1.2 | `reporting` — HTML în publicația Java originală | [Declarație](../lib/atf-reporting-1.0.0-j31.pom) |

</details>

## Flux și responsabilitate

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Evidence["Typed observations"] -->|serializes| Protocol["JSON-lines"] -->|calls| Publication["Original Java JAR"] -->|renders| HTML["Extent HTML"]
```

<details>
<summary><strong>Legendă — relații și limite</strong></summary>

- Serializarea transmite observațiile apelantului către generatorul Java original.
- Confirmarea transportului atestă primirea. Comparația păstrează dovada de business.

</details>

<details>
<summary>Referințe</summary>

- [Raportare](../docs/Reporting.md)
- [Catalogul dovezilor](../artifacts/reports/README.md)

</details>

Publicația deține CSS-ul și interacțiunea. Fiecare rulare leagă HTML-ul original și dovezile pe metode de hash-ul lor.

| Intrare | Scop |
|---|---|
| [Proiect](src/main/Atf.Reporting.csproj) | Dependențe de producție declarate |
| [Verificări](src/test/Atf.Reporting.Checks.csproj) | Contracte native deținute de modul |
| [Arhitectură](../docs/Architecture.md) | Granițe și ciclu de viață |
| [Testare](../docs/Testing.md) | Selecție și limitele dovezilor |

## Transport și dovezi terminale

- EOF, răspunsul corupt sau anularea după trimitere fac sesiunea inutilizabilă; refuzul corelat al operației rămâne recuperabil.
- Eliberarea concurentă așteaptă aceeași operație; candidații se rezolvă față de rădăcina capturată.
- extent-report.html este numele publicat; [auditul randării](src/test/Report.RenderChecks/README.md) verifică artefactul salvat.
- Mecanicile în așteptare rămân cu eroarea sau omiterea; [contractul raportării](../docs/Reporting.md) respinge PASS fără validare.

Vezi [standardul documentației](../docs/governance/Documentation.md).
