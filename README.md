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
    Test["Same NUnit test"] --> UI["Neutral UI contract"]
    UI --> Engine{"ui.engine"}
    Engine --> PW["Playwright .NET"]
    Engine --> SE["Selenium .NET"]
    UI --> Evidence["Owned comparisons + full PNG"]
    Evidence --> Bridge["JSON-lines → Java"]
    Bridge --> Report["Original Reporting JAR → Extent"]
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

Deschide capturile calificate și versionate: [Playwright](artifacts/reports/accepted/playwright/extent-report.html) și [Selenium](artifacts/reports/accepted/selenium/extent-report.html). Fiecare reprezintă revizia testată din manifest, cu dovezi native și de randare alăturate. [Catalogul](artifacts/reports/README.md) explică selecția și actualizarea.

La 1100 px, raportul păstrează un navigator compact și un panou mai lat pentru dovezi. [Verificările de randare offline](tests/Report.RenderChecks/README.md) guvernează tabelele lizibile, pașii proprii și extinderile funcționale.

Pașii auditabili păstrează mecanicile finalizate când o observație eșuează sau o invocare este sărită. [Responsabilitatea raportării](docs/Reporting.md) și [guvernanța semantică](docs/Governance.md) explică de ce simpla finalizare nu demonstrează acceptanța business.

[Standardul documentației](docs/Documentation.md) explică orientarea vizibilă, inventarele colapsate și verificarea afirmațiilor.
