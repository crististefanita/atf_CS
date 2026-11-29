# Strategia de testare și granițele acceptanței

Alege dovada necesară schimbării. Rularea implicită de componentă este separată de
rularea explicită a aplicației; auditul offline inspectează un artefact salvat.

## Ce demonstrează fiecare nivel?

```mermaid
flowchart LR
    Run["Explicit selection"] -->|default| Components["Component checks"]
    Run -->|UI opt-in| UI["Retained UI case"]
    Components -->|record| Native["Native outcomes"]
    UI -->|records| Native
    UI -->|publishes| HTML["Extent HTML"]
    HTML -->|inspect offline| Render["Render receipt"]
```

<details>
<summary>Legendă — selecție, nu un lanț automat</summary>

Selecția implicită rulează verificări de componentă și guvernanță. UI se activează separat, explicit, cu aceeași metodă păstrată prin Playwright sau Selenium. XML-ul nativ stabilește rezultatul execuției; Extent și confirmarea offline adaugă dovezi verificate independent.

</details>

| Nivel | Selecție | Dovadă |
|---|---|---|
| Core | 11 verificări | Validare, căi relative și păstrarea cauzelor |
| UI | 5 verificări | Observație unică și comparații independente |
| Playwright | 2 verificări | Identitate și eliberare ordonată fără alocarea browserului |
| Selenium | 2 verificări | Eliberarea driverului/serviciului fără dublare |
| Reporting | 11 verificări | JAR original, integritatea protocolului și dovezi terminale |
| NUnit | 8 verificări | Configurare nativă, eliberare, omitere și admitere secvențială |
| Governance | 22 verificări | Sursă, documente, controale negative și indicații de remediere |
| Aplicație | 1 metodă existentă | Aceleași patru comparații de catalog prin oricare furnizor real |

Selecția implicită guvernată are 61 de verificări. Admiterea UI explicită adaugă metoda
păstrată, rezultând 62 pentru motorul respectiv; nu adaugă alt scenariu de business.

## Separă nivelurile de dovadă

- Verificările de componentă protejează contractele modulelor, fără a demonstra aplicația externă.
- Probele NUnit interne produc intenționat XML eșuat/omis; verificările exterioare trecute îl inspectează.
- Probele locale de proces verifică erorile protocolului și oprirea, fără execuție de aplicație.
- Rezultatul UI nativ și patru comparații observate califică selecția de aplicație păstrată.
- Inspecția offline verifică sensul, interacțiunea și geometria raportului la 1440/1100 px.

Numerele urmează adnotările sursei și [selecția explicită a runnerului](../test.ps1).
[Guvernanța](Governance.md) respinge abaterea; [raportarea](Reporting.md) explică de ce
o insignă verde sau un clic finalizat nu demonstrează singure acceptanța.

<details>
<summary>Prerechizite de build și comenzi reproductibile pentru selecții</summary>

Folosește SDK-ul din global.json, Java 21 și Maven în PATH. Restaurează în mod blocat;
JAR-ul/POM-ul original și fișierele NuGet lock sunt versionate.

Controlul închiderii concurente are o limită exterioară de 150 de secunde pentru publicare
și eliberarea procesului. Verifică identitatea operației comune înaintea așteptării;
bugetul de 15 secunde al opririi normale nu este bugetul întregii închideri.

```powershell
./build.ps1 -Locked
./test.ps1
./test.ps1 -Engine playwright -IncludeUi
./test.ps1 -Engine selenium -IncludeUi
```

Comenzile UI explicite necesită browserul și driverul instalate și configurate local.
Vezi [configurația](Configuration.md); fișierele versionate nu conțin căi ale stației.

</details>

## Acceptă și păstrează doar domeniul executat

| Dovadă | Interpretare necesară | Responsabil |
|---|---|---|
| TRX de modul | Total selectat exact, fără eșec sau omitere neașteptată | Runnerul nativ |
| XML al probei interne | Eroare așteptată observată de verificarea exterioară trecută | Verificarea de componentă |
| Rezultatul aplicației | Aceeași metodă numită și valori observate | Rularea UI nativă |
| Confirmarea randării | HTML salvat, interacțiuni, comparații și geometrie | [Auditorul offline](../tests/Report.RenderChecks/README.md) |
| Snapshot acceptat | Octeți exacți și revizie testată | [Catalogul rapoartelor](../artifacts/reports/README.md) |

Calificarea păstrată acoperă Windows, .NET 10, Java 21 și browsere desktop selectate.
Alte platforme și stabilitatea de durată necesită dovezi separate. [Păstrarea artefactelor](../artifacts/README.md)
și [harta conversiei](Conversion.md) separă dovada istorică a producătorului de o rulare nouă.
