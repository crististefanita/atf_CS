# Arhitectură și responsabilități

Fiecare invocare NUnit folosește un flux Shop și un singur furnizor de browser.
Testul stabilește rezultatul așteptat. Interfața UI și nivelul API livrează valorile observate,
iar rendererul publică dovezile rezultate.

## Când poate rula corpul testului?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Setup["Setup"] -->|admits| Body["Business body"]
    Setup -->|on failure| Release["Release resources"]
    Body -->|always| Release
    Release -->|reconciles| Outcome["Native + report"]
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
    Scenario["Shop scenario"] -->|acts through| Port["UI port"]
    Port -->|opens| Browser["Selected browser"]
    Browser -->|observes| Traffic["Passive HTTP traffic"]
    Scenario -->|queries| Api["Owned HTTP API"]
    Traffic -->|supplies| Check["Named comparisons"]
    Api -->|supplies| Check
    Port -->|supplies| Check
    Check -->|records| Report["Extent evidence"]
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

[Adaptorul ciclului de viață](../atf-nunit/src/main/BaseUiTest.cs) deține orchestrarea.
[Raportarea](Reporting.md) explică separat dovezile și transportul;
[testarea](Testing.md) identifică verificările acestor granițe.

<details>
<summary><strong>Compunerea Java și granița publicării</strong></summary>

[Puntea](../atf-reporting/bridge/README.md) transportă dovezile către JAR-ul Reporting.
Publicația deține randarea, resursele, anonimizarea datelor și inspecția artefactelor.
Puntea de guvernanță încarcă un JAR separat pentru verificările Markdown comune.

Catalogul istoric păstrează profilul CSS compact și octeții originali.
Execuția nativă și randarea offline au confirmări separate.

</details>
