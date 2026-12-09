# Arhitectură și responsabilități

NUnit orchestrează fiecare invocare Shop cu un singur adaptor de browser. Scenariul stabilește așteptarea, iar UI și API furnizează valorile observate.

[Module](#architecture-modules) · [Ciclul de viață](#architecture-lifecycle) · [Comparații](#architecture-evidence) · [Revizia LangGraph](governance/RAG.md#langgraph-review)

<a id="architecture-modules"></a>

## Cine deține fiecare graniță?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Checks["Verificări Shop"] -.->|compun| Shop["Modul Shop"]
    Checks -.->|selectează| Providers["Adaptoare UI"]
    Checks -.->|folosesc| Runtime["Adaptor NUnit"]
    Shop -->|folosește| Port["Contract UI"]
    Providers -->|implementează| Port
    Runtime -->|publică prin| Reporting["Reporting"]
    Port -->|folosește| Api["Dovezi HTTP"]
```

<details>
<summary><strong>Legendă — dependențe și compunerea verificărilor</strong></summary>

- Săgețile punctate arată compunerea verificărilor. Scenariul alege adaptorul configurat.
- Săgețile continue arată dependențe de producție. Ambii furnizori implementează același contract UI.
- Harta urmărește modulele folosite de cazurile Shop. Inventarul descrie și responsabilitățile auxiliare.

</details>

<details>
<summary><strong>Referințe — declarații de proiect</strong></summary>

- [Verificări Shop](../atf-shop/src/test/Atf.Shop.Checks.csproj)
- [Contractul UI](../atf-ui/src/main/Atf.UI.csproj) · [Ciclul NUnit](../atf-nunit/src/main/Atf.NUnit.csproj) · [Adaptorul Playwright](../atf-playwright/src/main/Atf.Playwright.csproj) · [Adaptorul Selenium](../atf-selenium/src/main/Atf.Selenium.csproj)

</details>

<details>
<summary><strong>Inventar complet al modulelor</strong></summary>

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

</details>

<a id="architecture-lifecycle"></a>

## Când poate rula corpul testului?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Setup["Configurare"] -->|admite| Body["Scenariu Shop"]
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

<a id="architecture-evidence"></a>

## Ce ajunge la comparație?

| Intrare | Responsabil | Ce furnizează |
|---|---|---|
| Așteptare | [Shop](../atf-shop/README.md) | Valoare stabilită independent de observație |
| Stare UI | [Contract UI](../atf-ui/README.md) | Valoare observată în browserul invocării |
| Dovadă HTTP | [Contract API](../atf-api/README.md) | Răspuns direct sau trafic pasiv corelat, când scenariul îl cere |

[Raportarea](Reporting.md) păstrează numele comparației și valorile așteptată și observată.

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
| Rapoarte originale și revizie | [Reporting](Reporting.md) explică transportul și catalogul. [RAG](governance/RAG.md#langgraph-review) revizuiește un rezultat existent |

Catalogul istoric păstrează octeții originali și profilul CSS. [Ghidul de testare](Testing.md) separă rezultatul nativ de verificarea randării.
