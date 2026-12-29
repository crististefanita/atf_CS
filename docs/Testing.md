# Strategia de testare și granițele acceptanței

[Strategia de testare](testing/ATF_TestingStrategy.md) stabilește selecția și limitele dovezii. Ghidul păstrează selecțiile disponibile, comenzile și pașii de audit.

Selecția implicită verifică contractele locale. Rularea în browser local testează operațiile furnizorului pe o pagină controlată. Rularea aplicației cere browser, cont de test și serviciu demonstrativ pregătite.

## Ce demonstrează fiecare nivel?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Run["Test selection"] -->|default| Components["Local contracts"]
    Run -->|provider opt-in| Browser["Local browser"]
    Run -->|UI opt-in| UI["Shop cases"]
    Components -->|records| Native["Native TRX"]
    Browser -->|records| Native
    UI -->|records| Native
    UI -->|publishes| HTML["Extent HTML"]
    HTML -->|inspect| Render["Render receipt"]
```

<details>
<summary><strong>Legendă — selecție și dovezi</strong></summary>

- Selecția implicită rulează probe unitare, de componentă, de integrare locală și de guvernanță.
- Selecția furnizorului rulează un contract comun pe o pagină locală în browserul ales.
- Selecția aplicației rulează aceleași șase metode prin furnizorul ales.
- TRX stabilește rezultatele execuției. Extent păstrează observațiile și comparațiile denumite.

</details>

<details>
<summary>Referințe</summary>

- [Module și niveluri de testare](testing/ATF_TestingStrategy.md#module-test-matrix)
- [Catalogul dovezilor](../artifacts/reports/README.md)

</details>

## Harta verificărilor

[Matricea modulelor](testing/ATF_TestingStrategy.md#module-test-matrix) arată nivelurile, selecția și granița verificată pentru fiecare modul.

## Selecții native

| Nivel | Selecție |
|---|---|
| Core | 11 verificări |
| Api | 12 verificări |
| UI | 16 verificări |
| Playwright | 5 verificări |
| Selenium | 3 verificări |
| Reporting | 12 verificări |
| NUnit | 10 verificări |
| ShopContracts | 8 verificări |
| Shop | 12 verificări |
| Rag | 4 verificări |
| Governance | 28 verificări |
| Browser local | 1 contract pe motor |
| Aplicație | 6 cazuri |

Selecția locală de browser rulează contractul comun. Diagnosticul Selenium pentru termenul de navigare are o selecție nativă proprie și dovadă păstrată.

## Ce cazuri Shop rulează?

| Caz | Rezultat așteptat | Dovadă |
|---|---|---|
| Catalog | Produsul selectat își păstrează numele și ruta pe pagina de detalii | Starea UI |
| Cont existent | Clientul pregătit se autentifică și finalizează comanda | UI și schimburi HTTP pentru autentificare, coș și comandă |
| Cont nou | Un client se înregistrează, se autentifică și finalizează comanda | UI și schimburi HTTP pentru înregistrare, autentificare și comandă |
| Comandă configurată cu vizitator | Cantitatea și plata cerute duc la o comandă | UI și dovezi de serviciu |
| Vizitator, exclusiv UI | Fluxul ajunge la confirmarea așteptată | Verificări UI pe etape |
| Vizitator, flux unic | Parcursul UI continuu ajunge la confirmarea așteptată | Acțiune compusă și comparație UI |

- **API.** Căutarea preia termenul din URL când câmpul JSON lipsește sau este null. Comanda cere un ID textual nevid. [Comparațiile Shop](../atf-shop-contracts/src/main/ShopApiRules.cs)
- **Cumpărare.** Setează `ATF_SHOP_PRODUCT_NAME` la numele exact al unui produs în stoc. Folosește același produs și aceeași cantitate pe ambele motoare și păstrează identitatea în dovada rulării.
- **Catalog.** Citește separat titlul produsului și eticheta ECO. Verifică numele exact, ruta și identitatea din API.

## Separă nivelurile de dovadă

- Fiecare modul își păstrează verificările de componentă în `src/test`. Probele NUnit imbricate exercită eșecuri așteptate.
- [Selecția runnerului](../test.ps1) verifică totalurile exacte și rezultatele TRX originale.
- [Contractul raportării](Reporting.md) leagă dovezile de cazul observat.
- [Registrul de modificări ale testelor](governance/ATF_Test_Changes_Baseline.md) descrie revizia cu bază exactă și dovada nativă pentru căile protejate.
- [Guvernanța](governance/Governance.md) verifică responsabilitățile, tipurile de dovezi obligatorii și paritatea dintre motoare.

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
