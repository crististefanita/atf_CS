# Arhitectură și responsabilități

O invocare NUnit conectează pagini neutre ale aplicației, furnizorul de browser selectat
și dovezi auditabile. Modulele separă mecanica, verdictele de business și publicarea HTML.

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

Configurarea reușită admite corpul testului. Configurarea eșuată ajunge direct la eliberare; corpurile reușite sau eșuate urmează aceeași graniță. Erorile de raportare nu împiedică încercarea eliberării browserului.

</details>

## Cine deține fiecare graniță?

| Responsabil | Dependențe de producție | Responsabilitate |
|---|---|---|
| [Core](../src/Atf.Core/README.md) | Biblioteca .NET de bază | Setări imuabile, comparații și cauze originale |
| [UI](../src/Atf.UI/README.md) | Core | Operații neutre și comparații independente |
| [Playwright](../src/Atf.Playwright/README.md) / [Selenium](../src/Atf.Selenium/README.md) | Core, UI, SDK propriu | Achiziția, observarea și eliberarea browserului |
| [Reporting](../src/Atf.Reporting/README.md) | Core | Dovezi tipizate și transport prin proces propriu |
| [NUnit](../src/Atf.NUnit/README.md) | Core, UI, Reporting, NUnit | Configurare, rezultat nativ și eliberare |
| [Tests](../src/Atf.Tests/README.md) | UI | Pagini de aplicație; compunerea rămâne în verificări |
| [Governance](../src/Atf.Governance/README.md) | Core, Roslyn | Contracte pentru sursă, documente și dovezi |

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

[Puntea](../bridge/README.md) este un build Java separat. Transportă și compune dovezile
apelantului, fără execuție UI a aplicației. Publicația originală deține randarea,
resursele, redactarea datelor și inspecția artefactelor.

Un profil CSS al consumatorului schimbă geometria compactă. Octeții originali rămân
recuperabili; execuția nativă și randarea offline au confirmări separate.

</details>
