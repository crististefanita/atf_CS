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
    Evidence["C# comparisons + PNG"] --> Protocol["Versioned JSON-lines"] --> Publication["Original Java JAR"] --> HTML["Inspected Extent HTML"]
```

<details>
<summary>Legendă — responsabilitate și sensul săgeților</summary>

Săgețile arată responsabilitatea și ordinea observațiilor acestui modul. Ele nu demonstrează singure acceptanța aplicației.

</details>

Publicația deține CSS-ul original și interacțiunea. Un profil al consumatorului, legat prin hash, ajustează geometria compactă; nu este selectat un renderer .NET.

| Intrare | Scop |
|---|---|
| [Proiect](Atf.Reporting.csproj) | Dependențe de producție declarate |
| [Verificări](../../tests/Atf.Reporting.Checks/Atf.Reporting.Checks.csproj) | Contracte native deținute de modul |
| [Arhitectură](../../docs/Architecture.md) | Granițe și ciclu de viață |
| [Testare](../../docs/Testing.md) | Selecție și limitele dovezilor |

O sesiune cu EOF, răspuns corupt sau cerere trimisă și anulată nu este reutilizată. Respingerea corelată a unei operații permite în continuare cereri valide. Oprirea și accesul la canal au un singur responsabil; testele de componentă verifică și eliberarea concurentă.

Eliberarea raportului este comună apelanților concurenți. Căile candidaților sunt rezolvate față de rădăcina proiectului capturată. Fișierul publicat este extent-report.html. Vezi [auditul de randare](../../tests/Report.RenderChecks/README.md).

Observațiile întrerupte păstrează mecanicile finalizate sub dovada erorii. O acțiune finală nevalidată respinge PASS; saltul intenționat își păstrează contextul și rămâne SKIP. Vezi [contractul raportării](../../docs/Reporting.md).

Vezi [standardul documentației](../../docs/Documentation.md).
