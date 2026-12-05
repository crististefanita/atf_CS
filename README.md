# ATF — automatizare C#, dovezi Java originale

<a id="at-a-glance"></a>

## Pe scurt

ATF rulează aceeași suită Shop prin Playwright sau Selenium. Observațiile UI și HTTP alimentează comparații denumite, iar Extent asociază rezultatul cu acțiunile originale și dovezile aferente.

- **Responsabilitate:** Unsprezece module .NET acoperă configurația, UI, API, ciclul de viață, Shop, raportarea, regăsirea și guvernanța.
- **Graniță:** Furnizorul controlează browserul. JAR-ul Java Reporting randează Extent printr-un proces local.
- **Verificare:** [Strategia de testare](docs/Testing.md) acoperă contractele de componentă, cele șase cazuri Shop opționale și auditul rapoartelor istorice.

<a id="technology-stack"></a>

<details>
<summary><strong>Tehnologii — execuție, raportare și verificare</strong></summary>

Selecțiile urmează declarațiile proiectului; `source` indică o referință locală. Domeniile separă execuția, raportarea și verificarea.

| Tehnologie | Selecție | Rol | Declarație |
|---|---|---|---|
| .NET SDK | 10.0.404 | `build` — Compilează C# și găzduiește verificările native | [Declarație](global.json) |
| NUnit | 4.3.2 | `runtime / verification` — Ciclul invocării și verdicte native | [Declarație](config/dotnet/Packages.props) |
| Playwright | 1.65.1 | `runtime` — Furnizor Chromium asincron | [Declarație](config/dotnet/Packages.props) |
| Selenium | 4.54.0 | `runtime` — Furnizor Chromium WebDriver | [Declarație](config/dotnet/Packages.props) |
| Java | 21 | `reporting / verification` — Găzduiește cele două biblioteci Java publicate | [Declarație](atf-reporting/bridge/pom.xml) |
| Reporting | 1.0.0-j31 | `reporting` — API publicat pentru dovezi și inspecția HTML | [Declarație](lib/atf-reporting-1.0.0-j31.pom) |
| ExtentReports | 5.1.2 | `reporting` — HTML în publicația Java originală | [Declarație](lib/atf-reporting-1.0.0-j31.pom) |
| Governance Kit | 1.0.0-g12 | `verification` — Legături Markdown și guvernanța modificării testelor | [Declarație](lib/governance-provenance.json) |
| Mermaid | Markdown | `documentation` — Diagrame de arhitectură și dovezi | [Declarație](docs/Architecture.md) |

</details>

## De la așteptare la dovadă

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Runner["NUnit"] -->|rulează| Case["Caz Shop"]
    Runner -->|selectează| Engine["Motor UI"]
    Case -->|folosește| Engine
    Engine -->|observă| State["Stare UI"]
    Case -->|când e cerut| Api["Dovadă API"]
    State -->|alimentează| Compare["Comparație"]
    Api -->|completează| Compare
    Compare -->|susține| Native["Rezultat nativ"]
    Compare -->|explică| Extent["Extent HTML"]
```

<details>
<summary><strong>Legendă — execuție și responsabilitatea dovezilor</strong></summary>

- NUnit pornește motorul Playwright sau Selenium din configurație. Cazul Shop folosește contractul UI comun.
- Cazul Shop deține valorile așteptate și adaugă dovezi API doar când scenariul le cere.
- Rezultatul nativ consemnează verdictul. Identificatorul rulării leagă auditul și HTML-ul Extent de aceeași selecție.

</details>

<details>
<summary>Referințe</summary>

- [Arhitectură](docs/Architecture.md)
- [Strategia de testare](docs/Testing.md)

</details>

## Responsabilitatea modulelor

Fiecare folder se află la rădăcina repository-ului și include documentația, sursele și verificările modulului.

| Folder | Responsabilitate | Detalii |
|---|---|---|
| `atf-core` | Configurație imuabilă, comparații și păstrarea cauzelor | [Core](atf-core/README.md) |
| `atf-api` | Client cu limite, date HTTP anonimizate și captură pasivă | [API](atf-api/README.md) |
| `atf-ui` | Contract neutru pentru motoare și operații auditabile | [UI](atf-ui/README.md) |
| `atf-playwright` | Alocarea și eliberarea browserului Playwright | [Playwright](atf-playwright/README.md) |
| `atf-selenium` | Alocarea și eliberarea browserului WebDriver | [Selenium](atf-selenium/README.md) |
| `atf-reporting` | Transportul dovezilor C# către rendererul Java original | [Reporting](atf-reporting/README.md) |
| `atf-nunit` | Rezultate native ale invocărilor și responsabilitatea eliberării | [NUnit](atf-nunit/README.md) |
| `atf-shop-contracts` | Reguli API și așteptări independente pentru comenzi | [Contracte](atf-shop-contracts/README.md) |
| `atf-shop` | Pagini, servicii și cele șase scenarii comune | [Shop](atf-shop/README.md) |
| `atf-rag` | Regăsire cu acces de citire și citări din sursă | [RAG](atf-rag/README.md) |
| `atf-governance` | Contracte pentru cod, documente și publicație | [Governance](atf-governance/README.md) |

## Rulare și înțelegere

Cazul de catalog citește produsul după nume și compară identitatea și starea de cumpărare.
Cazurile de cont și comandă folosesc datele proprii de test și verifică starea rezultată.

<details>
<summary><strong>Compilare, verificări implicite și aceeași suită Shop pe fiecare motor</strong></summary>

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

- La 1100 px, navigatorul compact lasă spațiu dovezilor; [verificările offline](atf-reporting/src/test/Report.RenderChecks/README.md) inspectează tabelele și interacțiunea.
- [Raportarea](docs/Reporting.md) și [guvernanța semantică](docs/Governance.md) păstrează contextul erorilor/omiterii fără succes de business inventat.
- [Standardul documentației](docs/governance/Documentation.md) deține orientarea vizibilă, inventarele închise și afirmațiile verificabile.
