# Arhitectură și responsabilități

NUnit orchestrează fiecare invocare Shop cu un singur adaptor de browser. Scenariul stabilește așteptarea, iar UI și API furnizează valorile observate.

[Module](#architecture-modules) · [Ciclul de viață](#architecture-lifecycle) · [Revizia LangGraph](RAG.md#langgraph-review)

<a id="architecture-lifecycle"></a>

## Când poate rula corpul testului?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Setup["Configurare"] -->|admite| Body["Corp de business"]
    Setup -->|la eșec| Release["Eliberare resurse"]
    Body -->|întotdeauna| Release
    Release -->|reconciliază| Outcome["Nativ și raport"]
```

<details>
<summary><strong>Legendă — admitere și eliberare</strong></summary>

- Configurarea fixează setările, deschide browserul ales și admite corpul testului.
- Eșecurile configurării și ale corpului ajung pe aceeași cale de eliberare.
- NUnit înregistrează rezultatul nativ. Raportul păstrează eroarea și contextul original.
- Dacă o citire expirată rămâne activă, ciclul de viață consemnează eliberarea amânată și închide browserul după citire.

</details>

<details>
<summary>Referințe</summary>

- [atf-nunit](../atf-nunit/README.md)
- [Raportare](Reporting.md)

</details>

<a id="architecture-modules"></a>

## Cine deține fiecare graniță?

| Responsabil | Dependențe de producție | Responsabilitate |
|---|---|---|
| [Core](../atf-core/README.md) | Biblioteca .NET de bază | Setări, comparații, observații de rețea și cauze originale |
| [API](../atf-api/README.md) | Core | HTTP cu limite explicite și dovezi din trafic pasiv |
| [UI](../atf-ui/README.md) | Core, API | Operații neutre, observații și comparații independente |
| [Playwright](../atf-playwright/README.md) / [Selenium](../atf-selenium/README.md) | Core, API, UI, SDK propriu | Achiziția, observarea și eliberarea browserului |
| [Reporting](../atf-reporting/README.md) | Core | Dovezi tipizate și transport prin proces propriu |
| [NUnit](../atf-nunit/README.md) | Core, UI, Reporting, NUnit | Configurare, rezultat nativ și eliberare |
| [Contracte Shop](../atf-shop-contracts/README.md) | Core | Comparații API și așteptări pentru comandă |
| [Shop](../atf-shop/README.md) | Core, API, UI, ShopContracts | Pagini și servicii ale aplicației. Compunerea nativă rămâne în verificări |
| [RAG](../atf-rag/README.md) | Biblioteca .NET de bază | Regăsire limitată, cu acces de citire |
| [Governance](../atf-governance/README.md) | Core, RAG, Roslyn, instrument publicat | Contracte pentru sursă, documente și dovezi |

## Structura repository-ului

Soluția grupează modulele de la rădăcină. Fiecare modul are aceeași structură pentru surse și teste.

```text
atf-<module>/
├── README.md
└── src/
    ├── main/
    │   └── Atf.<Module>.csproj
    └── test/
        └── Atf.<Module>.Checks.csproj
```

Punțile Java se află în modulele responsabile, la `atf-reporting/bridge` și `atf-governance/bridge`.

## Cum ajunge o așteptare Shop în Extent?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Scenario["Scenariu Shop"] -->|folosește| Port["Port UI"]
    Port -->|conduce| Browser["Browser"]
    Browser -->|observă| Traffic["HTTP pasiv"]
    Scenario -->|interoghează| Api["API propriu"]
    Traffic -->|susține| Check["Comparații"]
    Api -->|susține| Check
    Port -->|susține| Check
    Check -->|salvează| Report["Dovezi Extent"]
```

<details>
<summary><strong>Legendă — așteptări și observații</strong></summary>

- Scenariul definește așteptări independente pentru rezultatele UI și API.
- Traficul aparține furnizorului și invocării observate.
- Raportarea păstrează numele, valoarea așteptată și valoarea observată ale fiecărei comparații.

</details>

<details>
<summary>Referințe</summary>

- [atf-ui](../atf-ui/README.md)
- [atf-shop](../atf-shop/README.md)

</details>

## Eșec și publicare

- Setările invalide și suprascrierile de paralelism eșuează înaintea alocării resurselor.
- Configurarea eșuată oprește corpul de business și încearcă eliberarea resurselor achiziționate.
- Eșecul corpului rămâne primar; problemele eliberării și raportării sunt observabile separat.
- Respingerea raportului poate invalida succesul nativ; mecanica finalizată nu creează PASS de business.

| Graniță | Responsabil |
|---|---|
| Configurare și eliberare | [Adaptorul NUnit](../atf-nunit/src/main/BaseUiTest.cs) coordonează invocarea |
| Publicare | [Puntea Reporting](../atf-reporting/bridge/README.md) transportă observațiile. JAR-ul deține randarea, resursele, anonimizarea și inspecția |
| Guvernanța documentației | Puntea de guvernanță încarcă JAR-ul separat pentru verificările Markdown |
| Rapoarte originale și revizie | [Reporting](Reporting.md) explică transportul și catalogul. [RAG](RAG.md#langgraph-review) revizuiește un rezultat existent |

Catalogul istoric păstrează octeții originali și profilul CSS. [Ghidul de testare](Testing.md) separă rezultatul nativ de verificarea randării.
