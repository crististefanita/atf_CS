# ATF — automatizare C#, dovezi Java originale

<a id="at-a-glance"></a>

## Pe scurt

ATF rulează același scenariu NUnit de business printr-un furnizor Playwright sau Selenium configurat. Comparațiile dintre așteptări și observații rămân independente de mecanica browserului și produc dovezi Extent auditabile.

- **Responsabilitate:** Modulele .NET dețin configurația, UI-ul neutru și ciclul de viață; JAR-ul Java Reporting original deține HTML-ul.
- **Graniță:** Un singur scenariu de catalog păstrat; furnizorii sunt interschimbabili, iar raportarea traversează o graniță de proces.
- **Verificare:** [Strategia de testare](docs/Testing.md) separă contractele de componentă, cazul de browser păstrat și auditul offline al rapoartelor.

<a id="technology-stack"></a>

<details>
<summary><strong>Tehnologii — execuție, raportare și verificare</strong></summary>

Selecțiile urmează declarațiile proiectului; `source` indică o referință locală. Domeniile separă execuția, raportarea și verificarea.

| Tehnologie | Selecție | Rol | Declarație |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compilează C# și găzduiește verificările native | [Declarație](global.json) |
| NUnit | 4.3.2 | `runtime / verification` — Ciclul invocării și verdicte native | [Declarație](Directory.Packages.props) |
| Playwright | 1.53.0 | `runtime` — Furnizor Chromium asincron | [Declarație](Directory.Packages.props) |
| Selenium | 4.54.0 | `runtime` — Furnizor Chromium WebDriver | [Declarație](Directory.Packages.props) |
| Java | 21 | `reporting` — Găzduiește procesul original de raportare | [Declarație](bridge/pom.xml) |
| Reporting | 1.0.0-j26 | `reporting` — API publicat pentru dovezi și inspecția HTML | [Declarație](lib/atf-reporting-1.0.0-j26.pom) |
| ExtentReports | 5.1.2 | `reporting` — HTML în publicația Java originală | [Declarație](lib/atf-reporting-1.0.0-j26.pom) |
| Mermaid | Markdown | `documentation` — Diagrame de arhitectură și dovezi | [Declarație](docs/Architecture.md) |

</details>

## De la așteptare la dovadă

```mermaid
flowchart LR
    Test["NUnit case"] -->|calls| UI["Neutral UI"]
    UI -->|selects| Engine{"Engine"}
    Engine -->|runs| PW["Playwright"]
    Engine -->|runs| SE["Selenium"]
    UI -->|records| Evidence["Comparisons + PNG"]
    Evidence -->|sends| Bridge["Java bridge"]
    Bridge -->|publishes| Report["Extent HTML"]
```

<details>
<summary>Legendă — execuție și responsabilitatea dovezilor</summary>

Săgețile arată apeluri sau transportul dovezilor. Furnizorii execută mecanica; comparațiile decid acceptanța. Publicația Java deține HTML-ul și inspecția artefactului. Un click finalizat nu demonstrează singur o cerință de business.

</details>

## Responsabilitatea modulelor

| Modul | Responsabilitate | Detalii |
|---|---|---|
| Atf.Core | Configurație imuabilă, comparații și păstrarea cauzelor | [Core](src/Atf.Core/README.md) |
| Atf.UI | Contract neutru pentru motoare și operații auditabile | [UI](src/Atf.UI/README.md) |
| Atf.Playwright | Alocarea și eliberarea browserului Playwright | [Playwright](src/Atf.Playwright/README.md) |
| Atf.Selenium | Alocarea și eliberarea browserului WebDriver | [Selenium](src/Atf.Selenium/README.md) |
| Atf.Reporting | Transportul dovezilor C# către rendererul Java original | [Reporting](src/Atf.Reporting/README.md) |
| Atf.NUnit | Rezultate native ale invocărilor și responsabilitatea eliberării | [NUnit](src/Atf.NUnit/README.md) |
| Atf.Tests | Pagini ale aplicației și scenariul comun de catalog | [Tests](src/Atf.Tests/README.md) |
| Atf.Governance | Contracte pentru cod, documente și publicație | [Governance](src/Atf.Governance/README.md) |

## Rulare și înțelegere

Exemplul de catalog păstrat observă primul produs, deschide detaliile și verifică
identitatea, ruta și textul acțiunii de cumpărare. Citește demonstrația publică
configurată fără să creeze conturi sau să modifice produse.

<details>
<summary>Compilare, verificări implicite și același scenariu pe fiecare motor</summary>

```powershell
./build.ps1 -Locked
./test.ps1
./test.ps1 -Engine playwright -IncludeUi
./test.ps1 -Engine selenium -IncludeUi
```

</details>

Citește [arhitectura](docs/Architecture.md), [configurația](docs/Configuration.md),
[strategia de testare](docs/Testing.md) și [contractul de raportare](docs/Reporting.md).
[Harta conversiei](docs/Conversion.md) precizează echivalența și diferențele platformei;
[feedback-ul](docs/feedback/README.md) urmărește lucrările acceptate.

## Responsabilități la eșec

Publicarea dovezilor și eliberarea browserului au responsabilități distincte. O eroare a raportării nu poate împiedica încercarea de cleanup. [Comparația Java/.NET](docs/Comparison.md) explică echivalența și limitele platformei.

## Rapoarte Extent acceptate

Snapshot-urile păstrează revizia testată și dovezile native/de randare alăturate.
Selecția calificată nu acoperă automat modificările ulterioare ale sursei.

| Motor | Raport calificat | Detalii |
|---|---|---|
| Playwright | [Extent HTML](artifacts/reports/accepted/playwright/extent-report.html) | [Catalog și actualizare](artifacts/reports/README.md) |
| Selenium | [Extent HTML](artifacts/reports/accepted/selenium/extent-report.html) | Același contract de dovezi |

- La 1100 px, navigatorul compact lasă spațiu dovezilor; [verificările offline](tests/Report.RenderChecks/README.md) inspectează tabelele și interacțiunea.
- [Raportarea](docs/Reporting.md) și [guvernanța semantică](docs/Governance.md) păstrează contextul erorilor/omiterii fără succes de business inventat.
- [Standardul documentației](docs/Documentation.md) deține orientarea vizibilă, inventarele închise și afirmațiile verificabile.
