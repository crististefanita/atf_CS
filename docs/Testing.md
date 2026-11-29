# Strategia de testare și granițele acceptanței

Rularea implicită protejează contractele reutilizabile fără să contacteze aplicația.
Rularea UI explicită adaugă aceeași metodă de catalog păstrată, prin fiecare motor.
Porturile de înregistrare sunt controale deterministe de contract, nu o aplicație emulată.

```mermaid
flowchart LR
    Source["Source and declared contracts"] --> Component["56 component / governance checks"]
    Component --> Native["Native NUnit outcomes"]
    Native --> Shared["One retained catalog scenario"]
    Shared --> PW["Playwright execution"]
    Shared --> SE["Selenium execution"]
    PW --> Evidence["Original Extent + full PNGs"]
    SE --> Evidence
    Evidence --> Render["Offline HTML audit · 1440 / 1100"]
```

<details>
<summary>Legendă — niveluri de dovadă separate</summary>

Săgețile arată validarea și circulația dovezilor. Succesul componentelor nu demonstrează acceptanța aplicației externe. Fiecare motor real deține XML nativ și un raport Extent inspectat separat.

</details>

## Ce demonstrează fiecare nivel

| Nivel | Selecție | Dovadă |
|---|---|---|
| Core | 11 verificări | Validare, căi relative, dovezi imuabile și cauze primare |
| UI | 5 verificări | O singură observație, mecanică eșuată, verdict și selectarea furnizorului |
| Playwright | 2 verificări | Identitate și eliberarea tuturor responsabililor cu păstrarea cauzei |
| Selenium | 2 verificări | Identitate, eliberarea driverului și serviciului fără dublare |
| Reporting | 11 verificări | JAR original real, eșec persistent, rezultate terminale și acțiuni |
| NUnit | 8 verificări | Runner intern real, configurare/eliberare/skip și respingerea paralelismului |
| Governance | 17 verificări | Responsabilitatea codului/proiectelor, proveniență, documente și controale negative |
| Aplicație | 1 metodă existentă | Aceleași patru așteptări de catalog pe fiecare furnizor real |

Probele NUnit de componentă execută intenționat cazuri interne reușite, omise și eșuate.
XML-ul lor nativ este inspectat de teste exterioare care trebuie să treacă. Eșecurile
interne așteptate nu se confundă cu eșecul suitei exterioare de acceptanță.

## Reproducerea acceptanței

Folosește SDK-ul .NET din global.json, Java 21 și Maven în PATH. Fișierele NuGet lock
și perechea JAR/POM originală sunt versionate. Compilează înaintea testării; rezultatele
generate rămân în directoare ignorate. Testele nu necesită acreditări.

<details>
<summary>Rulare implicită și rulări explicite cu browsere reale</summary>

```powershell
./build.ps1 -Locked
./test.ps1
./test.ps1 -Engine playwright -IncludeUi
./test.ps1 -Engine selenium -IncludeUi
```

</details>

Matricea de calificare include Windows, .NET 10, Java 21 și perechea Chrome/ChromeDriver
selectată local. Configurează binarele instalate prin variabile de mediu; căile locale
nu sunt versionate. O matrice finită trecută nu demonstrează toate platformele.

Vezi [raportarea](Reporting.md), [configurația](Configuration.md) și
[păstrarea artefactelor](../artifacts/README.md). [Harta conversiei](Conversion.md)
păstrează explicite granițele acceptanței sursei și țintei.

Inventarul vizibil este verificat față de adnotările sursei și selecția din test.ps1. Cele 56 de verificări implicite devin 57 doar prin adăugarea metodei UI existente. Probele native injectează erori în publicare peste raportarea Java reală și verifică separat rezultatul nativ și eliberarea resursei.

Procesele Transport.Probes verifică exclusiv conductele locale și controlul erorilor: identificator greșit, JSON invalid, EOF, anulare, așteptare la coadă și închidere. Nu execută o aplicație și nu produc rapoarte. Controalele existente de raportare pornesc separat JAR-ul Java original.

[Instrumentul de componentă Report.RenderChecks](../tests/Report.RenderChecks/README.md) randează numai HTML salvat; acceptanța sa este înregistrată separat de totalurile NUnit native.
