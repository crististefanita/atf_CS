# ATF — automatizare C#, dovezi Java originale

<a id="at-a-glance"></a>

## Pe scurt

ATF rulează aceeași suită Shop prin Playwright sau Selenium. Observațiile UI și HTTP alimentează comparații denumite, iar Extent asociază rezultatul cu acțiunile originale și dovezile aferente.

- **Responsabilitate:** Zece module .NET acoperă configurația, UI, API, ciclul de viață, Shop, raportarea, regăsirea și guvernanța.
- **Graniță:** Furnizorul controlează browserul. JAR-ul Java Reporting randează Extent printr-un proces local.
- **Verificare:** [Strategia de testare](docs/Testing.md) acoperă contractele de componentă, cele șase cazuri Shop opționale și auditul rapoartelor istorice.

<a id="technology-stack"></a>

<details>
<summary><strong>Tehnologii — execuție, raportare și verificare</strong></summary>

Selecțiile urmează declarațiile proiectului; `source` indică o referință locală. Domeniile separă execuția, raportarea și verificarea.

| Tehnologie | Selecție | Rol | Declarație |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compilează C# și găzduiește verificările native | [Declarație](global.json) |
| NUnit | 4.3.2 | `runtime / verification` — Ciclul invocării și verdicte native | [Declarație](Directory.Packages.props) |
| Playwright | 1.65.1 | `runtime` — Furnizor Chromium asincron | [Declarație](Directory.Packages.props) |
| Selenium | 4.54.0 | `runtime` — Furnizor Chromium WebDriver | [Declarație](Directory.Packages.props) |
| Java | 21 | `reporting / verification` — Găzduiește cele două biblioteci Java publicate | [Declarație](bridge/pom.xml) |
| Reporting | 1.0.0-j31 | `reporting` — API publicat pentru dovezi și inspecția HTML | [Declarație](lib/atf-reporting-1.0.0-j31.pom) |
| ExtentReports | 5.1.2 | `reporting` — HTML în publicația Java originală | [Declarație](lib/atf-reporting-1.0.0-j31.pom) |
| Governance Kit | 1.0.0-g8 | `verification` — Reguli comune de navigare Markdown | [Declarație](lib/governance-provenance.json) |
| Mermaid | Markdown | `documentation` — Diagrame de arhitectură și dovezi | [Declarație](docs/Architecture.md) |

</details>

## De la așteptare la dovadă

```mermaid
flowchart LR
    Test["Shop case"] -->|calls| UI["Neutral UI"]
    UI -->|selects| Engine{"Engine"}
    Engine -->|runs| PW["Playwright"]
    Engine -->|runs| SE["Selenium"]
    PW -->|observes| Evidence["UI + HTTP evidence"]
    SE -->|observes| Evidence
    UI -->|compares| Evidence
    Evidence -->|sends| Bridge["Java bridge"]
    Bridge -->|publishes| Report["Extent HTML"]
```

<details>
<summary>Legendă — execuție și responsabilitatea dovezilor</summary>

- Suita Shop declară rezultatele așteptate și selectează furnizorul o singură dată.
- Interfața UI și nivelul API culeg observațiile. Comparațiile consemnează ce s-a potrivit.
- Puntea Java publică valorile și dovezile originale în Extent.

</details>

## Responsabilitatea modulelor

| Modul | Responsabilitate | Detalii |
|---|---|---|
| Atf.Core | Configurație imuabilă, comparații și păstrarea cauzelor | [Core](src/Atf.Core/README.md) |
| Atf.Api | Client cu limite, date HTTP anonimizate și captură pasivă | [API](src/Atf.Api/README.md) |
| Atf.UI | Contract neutru pentru motoare și operații auditabile | [UI](src/Atf.UI/README.md) |
| Atf.Playwright | Alocarea și eliberarea browserului Playwright | [Playwright](src/Atf.Playwright/README.md) |
| Atf.Selenium | Alocarea și eliberarea browserului WebDriver | [Selenium](src/Atf.Selenium/README.md) |
| Atf.Reporting | Transportul dovezilor C# către rendererul Java original | [Reporting](src/Atf.Reporting/README.md) |
| Atf.NUnit | Rezultate native ale invocărilor și responsabilitatea eliberării | [NUnit](src/Atf.NUnit/README.md) |
| Atf.Shop | Pagini, servicii și cele șase scenarii comune | [Shop](src/Atf.Shop/README.md) |
| Atf.Rag | Regăsire cu acces de citire și citări din sursă | [RAG](src/Atf.Rag/README.md) |
| Atf.Governance | Contracte pentru cod, documente și publicație | [Governance](src/Atf.Governance/README.md) |

## Rulare și înțelegere

Cazul de catalog citește produsul după nume și compară identitatea și starea de cumpărare.
Cazurile de cont și comandă folosesc datele proprii de test și verifică starea rezultată.

<details>
<summary>Compilare, verificări implicite și aceeași suită Shop pe fiecare motor</summary>

```powershell
./build.ps1 -Locked
./test.ps1
./test.ps1 -Engine playwright -IncludeUi
./test.ps1 -Engine selenium -IncludeUi
```

</details>

Citește [arhitectura](docs/Architecture.md), [configurația](docs/Configuration.md),
[strategia de testare](docs/Testing.md) și [contractul de raportare](docs/Reporting.md).
[Feedbackul activ](docs/feedback/README.md) consemnează lucrările cu responsabil și criteriu observabil de închidere.

## Responsabilități la eșec

Adaptorul NUnit încearcă eliberarea resurselor după eșecul configurării, al testului sau al raportării. [Contractul ciclului de viață](docs/Architecture.md) explică păstrarea cauzei primare.

## Rapoarte Extent acceptate

Instantaneele de catalog păstrează revizia originală, rezultatul nativ și dovada randării.
Calificarea curentă pornește de la o rulare nouă a selecției.

| Motor | Raport calificat | Detalii |
|---|---|---|
| Playwright | [Extent HTML](artifacts/reports/accepted/playwright/extent-report.html) | [Catalog și actualizare](artifacts/reports/README.md) |
| Selenium | [Extent HTML](artifacts/reports/accepted/selenium/extent-report.html) | Același contract de dovezi |

- La 1100 px, navigatorul compact lasă spațiu dovezilor; [verificările offline](tests/Report.RenderChecks/README.md) inspectează tabelele și interacțiunea.
- [Raportarea](docs/Reporting.md) și [guvernanța semantică](docs/Governance.md) păstrează contextul erorilor/omiterii fără succes de business inventat.
- [Standardul documentației](docs/Documentation.md) deține orientarea vizibilă, inventarele închise și afirmațiile verificabile.
