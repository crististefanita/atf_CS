# Strategia de testare și granițele acceptanței

Selecția implicită verifică contractele locale. Rularea în browser local testează operațiile furnizorului pe o pagină controlată. Rularea aplicației cere browser, cont de test și serviciu demonstrativ pregătite.

## Ce demonstrează fiecare nivel?

```mermaid
flowchart LR
    Run["Explicit selection"] -->|default| Components["Component checks"]
    Run -->|provider opt-in| Browser["Local browser"]
    Run -->|UI opt-in| UI["Six Shop cases"]
    Components -->|record| Native["Native outcomes"]
    Browser -->|records| Native
    UI -->|records| Native
    UI -->|publishes| HTML["Extent HTML"]
    HTML -->|inspect offline| Render["Render receipt"]
```

<details>
<summary><strong>Legendă — selecție și dovezi</strong></summary>

- Selecția implicită rulează verificări de componentă și guvernanță.
- Selecția furnizorului rulează un contract comun pe o pagină locală în browserul ales.
- Selecția aplicației rulează aceleași șase metode prin furnizorul ales.
- TRX stabilește rezultatele execuției. Extent păstrează observațiile și comparațiile denumite.

</details>

| Nivel | Selecție | Dovadă |
|---|---|---|
| Core | 11 verificări | Validare, căi relative și păstrarea cauzelor |
| Api | 12 verificări | Limite HTTP, anonimizare și dovezi pasive |
| UI | 16 verificări | Observări, termene și diagnosticarea traficului pasiv |
| Playwright | 5 verificări | Configurare, captură pasivă și eliberare ordonată |
| Selenium | 3 verificări | Eliberarea driverului și responsabilitatea capturii |
| Reporting | 12 verificări | JAR încărcat, transport și dovezi terminale |
| NUnit | 9 verificări | Configurare, eliberare amânată, omitere și rezultate native |
| ShopContracts | 7 verificări | Reguli API, totaluri și identificatori de factură |
| Shop | 6 verificări | Fluxuri de cont și checkout, pregătirea și compunerea observațiilor |
| Rag | 4 verificări | Domeniul surselor, octeți UTF-8 și intervalele citărilor |
| Governance | 30 verificări | Responsabilități, căi portabile și integrarea controlului modificării testelor |
| Browser local | 1 contract pe motor | Completare, refuz și remediere, etichetă, primul element și eliberare |
| Aplicație | 6 cazuri | Aceleași așteptări Shop pe oricare furnizor |

## Ce cazuri Shop rulează?

| Caz | Rezultat așteptat | Dovadă |
|---|---|---|
| Catalog | Produsul selectat își păstrează numele și ruta pe pagina de detalii | Starea UI |
| Cont existent | Clientul pregătit se autentifică și finalizează comanda | UI și schimburi HTTP pentru autentificare, coș și comandă |
| Cont nou | Un client se înregistrează, se autentifică și finalizează comanda | UI și schimburi HTTP pentru înregistrare, autentificare și comandă |
| Comandă configurată cu vizitator | Cantitatea și plata cerute duc la o comandă | UI și dovezi de serviciu |
| Vizitator, exclusiv UI | Fluxul ajunge la confirmarea așteptată | Verificări UI pe etape |
| Vizitator, flux unic | Parcursul UI continuu ajunge la confirmarea așteptată | Acțiune compusă și comparație UI |

## Separă nivelurile de dovadă

- Fiecare modul își păstrează verificările de componentă în `src/test`. Probele NUnit imbricate exercită eșecuri așteptate.
- [Selecția runnerului](../test.ps1) verifică totalurile exacte și rezultatele TRX originale.
- [Contractul raportării](Reporting.md) leagă dovezile de cazul observat.
- [Registrul de modificări ale testelor](governance/ATF_Test_Changes_Baseline.md) descrie revizia cu bază exactă și dovada nativă pentru căile protejate.
- [Guvernanța](Governance.md) verifică responsabilitățile, tipurile de dovezi obligatorii și paritatea dintre motoare.

<details>
<summary><strong>Prerechizite și comenzi reproductibile</strong></summary>

Folosește SDK-ul din global.json, Java 21 și Maven. Perechile JAR/POM și fișierele NuGet lock sunt versionate.

```powershell
./build.ps1 -Locked
./test.ps1
./test.ps1 -Engine playwright -ProviderBrowser
./test.ps1 -Engine selenium -ProviderBrowser
dotnet run --project atf-shop/src/main -c Release --no-build -- --prepare-fixture
./test.ps1 -Engine playwright -IncludeUi
./test.ps1 -Engine selenium -IncludeUi
```

Pregătește executabilele potrivite pentru rularea locală. Browserul deschide aceeași pagină HTML din memorie, în mod headless, și înregistrează un rezultat TRX nativ.

Pregătește o singură dată contul sintetic înaintea rulării explicite a aplicației. Vezi [configurația](Configuration.md) pentru fișierul contului și prerechizitele browserului.

</details>

## Acceptă și păstrează domeniul executat

| Dovadă | Interpretare necesară | Responsabil |
|---|---|---|
| TRX de modul | Selecția exactă și rezultatul nativ | Runner |
| XML al probei interne | Eroarea așteptată într-o verificare exterioară trecută | Componentă |
| Rezultatul aplicației | Șase metode denumite și valorile observate | Rulare UI nativă |
| Confirmarea randării | HTML salvat, interacțiuni și geometrie | [Auditorul offline](../atf-reporting/src/test/Report.RenderChecks/README.md) |
| Instantaneu acceptat | Octeți exacți și revizie testată | [Catalogul rapoartelor](../artifacts/reports/README.md) |

[Artefactele istorice de catalog](../artifacts/README.md) păstrează domeniul original de un singur caz.
Dovezile Shop curente aparțin execuției noi și rezultatelor ei native.
