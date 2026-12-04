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

- Selecția implicită rulează probe unitare, de componentă, de integrare locală și de guvernanță.
- Selecția furnizorului rulează un contract comun pe o pagină locală în browserul ales.
- Selecția aplicației rulează aceleași șase metode prin furnizorul ales.
- TRX stabilește rezultatele execuției. Extent păstrează observațiile și comparațiile denumite.

</details>

## Matrice detaliată module × niveluri de testare

Rândurile trimit la modulele declarate în [soluția .NET](../Atf.slnx). [Versiunea HTML](testing/ATF_TestingGuide.html) are o coloană pentru fiecare nivel.

| Modul | Niveluri implicite | Niveluri la cerere | Granița verificată |
|---|---|---|---|
| [atf-core](../atf-core/README.md) | Unitar, Componentă | — | Configurație, căi relative la rădăcină și păstrarea cauzelor |
| [atf-api](../atf-api/README.md) | Unitar, Componentă | — | Validarea cererilor HTTP, anonimizare și dovezi pasive |
| [atf-ui](../atf-ui/README.md) | Componentă | — | Observări, validare și diagnosticarea traficului pasiv |
| [atf-playwright](../atf-playwright/README.md) | Componentă | Integrare · browser local | Captură Playwright, eliberarea resurselor și operații în browser |
| [atf-selenium](../atf-selenium/README.md) | Componentă | Integrare · browser local | Captură Selenium, responsabilitatea driverului și operații în browser |
| [atf-reporting](../atf-reporting/README.md) | Componentă, Integrare | — | Publicare Extent, valori de audit și rezultate terminale |
| [atf-nunit](../atf-nunit/README.md) | Unitar, Componentă, Integrare | — | Runner nativ, pregătire, omitere și eliberare amânată |
| [atf-shop-contracts](../atf-shop-contracts/README.md) | Unitar | — | Așteptări pentru comandă, totaluri și reguli pentru dovezi API |
| [atf-shop](../atf-shop/README.md) | Componentă | E2E · Shop | Componente de cont și checkout, parcursuri de cumpărare în aplicație |
| [atf-rag](../atf-rag/README.md) | Componentă | — | Domeniul surselor, identitatea octeților și intervalele citărilor |
| [atf-governance](../atf-governance/README.md) | Unitar, Componentă, Integrare | — | Responsabilități, documentație și admiterea dovezilor păstrate |

<details>
<summary>Legendă — niveluri și selecții</summary>

- `—` — modulul nu declară o verificare pentru acea selecție.
- Unitar — o regulă izolată. Componentă — granița publică a modulului cu date și colaboratori controlați.
- Integrare — colaborare reală, cum ar fi runnerul nativ, biblioteca de raportare sau browserul. Probele în browserul local se selectează explicit.
- `Shop` — selecție E2E explicită pe aplicația demonstrativă. Aceleași metode rulează cu Playwright sau Selenium.

</details>

Catalogul precizează metoda păstrată și revizia ei. Rezultatele native și dovezile de randare sunt legate prin manifest. [Catalogul dovezilor](../artifacts/reports/README.md).

## Selecții native

| Nivel | Selecție |
|---|---|
| Core | 11 verificări |
| Api | 12 verificări |
| UI | 16 verificări |
| Playwright | 5 verificări |
| Selenium | 3 verificări |
| Reporting | 12 verificări |
| NUnit | 9 verificări |
| ShopContracts | 7 verificări |
| Shop | 6 verificări |
| Rag | 4 verificări |
| Governance | 30 verificări |
| Browser local | 1 contract pe motor |
| Aplicație | 6 cazuri |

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
