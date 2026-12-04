# Arhitectură și responsabilități

Fiecare invocare NUnit folosește un flux Shop și un singur furnizor de browser.
Testul stabilește rezultatul așteptat. Interfața UI și nivelul API livrează valorile observate,
iar rendererul publică dovezile rezultate.

## Când poate rula corpul testului?

```mermaid
flowchart LR
    Setup["Setup"] -->|admits| Body["Business body"]
    Setup -->|on failure| Release["Release resources"]
    Body -->|always| Release
    Release -->|reconciles| Outcome["Native + report"]
```

<details>
<summary>Legendă — admitere și eliberare</summary>

- Configurarea fixează setările, deschide browserul ales și admite corpul testului.
- Eșecurile configurării și ale corpului ajung pe aceeași cale de eliberare.
- NUnit înregistrează rezultatul nativ. Raportul păstrează eroarea și contextul original.

</details>

## Cine deține fiecare graniță?

| Responsabil | Dependențe de producție | Responsabilitate |
|---|---|---|
| [Core](../src/Atf.Core/README.md) | Biblioteca .NET de bază | Setări, comparații, observații de rețea și cauze originale |
| [API](../src/Atf.Api/README.md) | Core | HTTP cu limite explicite și dovezi din trafic pasiv |
| [UI](../src/Atf.UI/README.md) | Core, API | Operații neutre, observații și comparații independente |
| [Playwright](../src/Atf.Playwright/README.md) / [Selenium](../src/Atf.Selenium/README.md) | Core, API, UI, SDK propriu | Achiziția, observarea și eliberarea browserului |
| [Reporting](../src/Atf.Reporting/README.md) | Core | Dovezi tipizate și transport prin proces propriu |
| [NUnit](../src/Atf.NUnit/README.md) | Core, UI, Reporting, NUnit | Configurare, rezultat nativ și eliberare |
| [Shop](../src/Atf.Shop/README.md) | Core, API, UI | Pagini și servicii ale aplicației. Compunerea nativă rămâne în verificări |
| [RAG](../src/Atf.Rag/README.md) | Biblioteca .NET de bază | Regăsire limitată, cu acces de citire |
| [Governance](../src/Atf.Governance/README.md) | Core, RAG, Roslyn, instrument publicat | Contracte pentru sursă, documente și dovezi |

## Cum ajunge o așteptare Shop în Extent?

```mermaid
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
<summary>Legendă — așteptări și observații</summary>

- Scenariul definește așteptări independente pentru rezultatele UI și API.
- Traficul aparține furnizorului și invocării observate.
- Raportarea păstrează numele, valoarea așteptată și valoarea observată ale fiecărei comparații.

</details>

## Eșec și publicare

- Setările invalide și suprascrierile de paralelism eșuează înaintea alocării resurselor.
- Configurarea eșuată oprește corpul de business și încearcă eliberarea resurselor achiziționate.
- Eșecul corpului rămâne primar; problemele eliberării și raportării sunt observabile separat.
- Respingerea raportului poate invalida succesul nativ; mecanica finalizată nu creează PASS de business.

[Adaptorul ciclului de viață](../src/Atf.NUnit/BaseUiTest.cs) deține orchestrarea.
[Raportarea](Reporting.md) explică separat dovezile și transportul;
[testarea](Testing.md) identifică verificările acestor granițe.

<details>
<summary>Compunerea Java și granița publicării</summary>

[Puntea](../bridge/README.md) transportă dovezile către JAR-ul Reporting.
Publicația deține randarea, resursele, anonimizarea datelor și inspecția artefactelor.
Puntea de guvernanță încarcă un JAR separat pentru verificările Markdown comune.

Un profil CSS al consumatorului schimbă geometria compactă. Octeții originali rămân
recuperabili; execuția nativă și randarea offline au confirmări separate.

</details>
