# ATF — automatizare C#, dovezi Java originale

ATF separă așteptările de business de mecanica browserului. Același scenariu NUnit
rulează prin Playwright sau Selenium, selectat înaintea configurării browserului.
Fiecare invocare deține resursele și înregistrează comparații explicite între așteptări și observații.

JAR-ul Java Reporting publicat inițial generează HTML Extent. O punte locală între
procese transportă observațiile; aceasta nu reproduce rendererul în C#.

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

<a id="technology-stack"></a>

## Tehnologii folosite

Selecțiile urmează fișierul SDK, versiunile NuGet centrale și POM-ul original.
Java 21 și Maven sunt cerințe de compilare pentru puntea de raportare.

| Tehnologie | Selecție implicită | Rol | Responsabil |
|---|---|---|---|
| .NET SDK | 10.0.404 | Compilare C# și găzduirea testelor native | [SDK](global.json) |
| NUnit | 4.3.2 | Ciclul invocării și verdictele native | [Ciclu de viață](src/Atf.NUnit/README.md) |
| Playwright | 1.53.0 | Furnizor Chromium asincron | [Furnizor](src/Atf.Playwright/README.md) |
| Selenium | 4.54.0 | Furnizor Chromium prin WebDriver | [Furnizor](src/Atf.Selenium/README.md) |
| Java | 21 | Procesul care găzduiește rendererul original | [Punte](bridge/README.md) |
| Reporting | 1.0.0-j26 | API publicat de dovezi și inspecție HTML | [Adaptor](src/Atf.Reporting/README.md) |
| ExtentReports | 5.1.2 | HTML în publicația Java selectată | [POM publicat](lib/atf-reporting-1.0.0-j26.pom) |
| Mermaid | Markdown | Diagrame de arhitectură și dovezi | [Arhitectură](docs/Architecture.md) |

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
