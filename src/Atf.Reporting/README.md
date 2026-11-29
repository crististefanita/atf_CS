# Atf.Reporting

<a id="at-a-glance"></a>

## Pe scurt

Transportă observații .NET tipizate către publicația Java Reporting originală. Publicația generează și inspectează HTML-ul Extent.

- **Responsabilitate:** Protocolul serializat, identitatea JAR-ului încărcat, sesiunile și auditul rapoartelor candidate.
- **Graniță:** Core este singura referință de proiect din producție; Java deține randarea și inspecția artefactelor.
- **Verificare:** [Verificările native](../../tests/Atf.Reporting.Checks/Atf.Reporting.Checks.csproj) verifică JAR-ul real, refuzurile protocolului și păstrarea dovezilor terminale.

<a id="technology-stack"></a>

<details>
<summary><strong>Tehnologii — execuție, raportare și verificare</strong></summary>

Selecțiile urmează declarațiile proiectului; `source` indică o referință locală. Domeniile separă execuția, raportarea și verificarea.

| Tehnologie | Selecție | Rol | Declarație |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compilează C# și găzduiește verificările native | [Declarație](../../global.json) |
| Atf.Core | source | `runtime` — Configurație, comparații și păstrarea cauzelor | [Declarație](../Atf.Core/Atf.Core.csproj) |
| Transport.Probes | source | `verification` — Controale pentru erorile protocolului local | [Declarație](../../tests/Atf.Reporting.Checks/Atf.Reporting.Checks.csproj) |
| NUnit | 4.3.2 | `verification` — Ciclul invocării și verdicte native | [Declarație](../../tests/Atf.Reporting.Checks/Atf.Reporting.Checks.csproj) |
| NUnit3TestAdapter | 6.3.1 | `verification` — Descoperă verificările NUnit în runnerul nativ | [Declarație](../../tests/Atf.Reporting.Checks/Atf.Reporting.Checks.csproj) |
| Microsoft.NET.Test.Sdk | 17.13.0 | `verification` — Găzduiește execuția nativă și rezultatele TRX | [Declarație](../../tests/Atf.Reporting.Checks/Atf.Reporting.Checks.csproj) |
| Java | 21 | `reporting` — Găzduiește procesul original de raportare | [Declarație](../../bridge/pom.xml) |
| Reporting | 1.0.0-j26 | `reporting` — API publicat pentru dovezi și inspecția HTML | [Declarație](../../lib/atf-reporting-1.0.0-j26.pom) |
| ExtentReports | 5.1.2 | `reporting` — HTML în publicația Java originală | [Declarație](../../lib/atf-reporting-1.0.0-j26.pom) |

</details>

## Flux și responsabilitate

```mermaid
flowchart LR
    Evidence["Typed observations"] -->|serializes| Protocol["JSON-lines"] -->|calls| Publication["Original Java JAR"] -->|renders| HTML["Extent HTML"]
```

<details>
<summary>Legendă — relații și limite</summary>

Serializarea transportă observații deținute de apelant. Publicația Java originală generează HTML; confirmarea transportului nu demonstrează un verdict de business.

</details>

Publicația deține CSS-ul original și interacțiunea. Un profil al consumatorului, legat prin hash, ajustează geometria compactă; nu este selectat un renderer .NET.

| Intrare | Scop |
|---|---|
| [Proiect](Atf.Reporting.csproj) | Dependențe de producție declarate |
| [Verificări](../../tests/Atf.Reporting.Checks/Atf.Reporting.Checks.csproj) | Contracte native deținute de modul |
| [Arhitectură](../../docs/Architecture.md) | Granițe și ciclu de viață |
| [Testare](../../docs/Testing.md) | Selecție și limitele dovezilor |

## Transport și dovezi terminale

- EOF, răspunsul corupt sau anularea după trimitere fac sesiunea inutilizabilă; refuzul corelat al operației rămâne recuperabil.
- Eliberarea concurentă așteaptă aceeași operație; candidații se rezolvă față de rădăcina capturată.
- extent-report.html este numele publicat; [auditul randării](../../tests/Report.RenderChecks/README.md) verifică artefactul salvat.
- Mecanicile în așteptare rămân cu eroarea sau omiterea; [contractul raportării](../../docs/Reporting.md) respinge PASS fără validare.

Vezi [standardul documentației](../../docs/Documentation.md).
