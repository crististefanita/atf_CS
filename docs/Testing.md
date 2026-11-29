# Strategia de testare și granițele acceptanței

Rularea implicită protejează contractele reutilizabile fără să contacteze aplicația.
Rularea UI explicită adaugă aceeași metodă de catalog păstrată, prin fiecare motor.
Porturile de înregistrare sunt controale deterministe de contract, nu o aplicație emulată.

```mermaid
flowchart LR
    Source["Source and declared contracts"] --> Component["38 component / governance checks"]
    Component --> Native["Native NUnit outcomes"]
    Native --> Shared["One retained catalog scenario"]
    Shared --> PW["Playwright execution"]
    Shared --> SE["Selenium execution"]
    PW --> Evidence["Original Extent + full PNGs"]
    SE --> Evidence
```

<details>
<summary>Legendă — niveluri de dovadă separate</summary>

Săgețile arată validarea și circulația dovezilor. Succesul componentelor nu demonstrează acceptanța aplicației externe. Fiecare motor real deține XML nativ și un raport Extent inspectat separat.

</details>

## Ce demonstrează fiecare nivel

| Nivel | Selecție | Dovadă |
|---|---|---|
| Core | 7 verificări | Validare, căi relative, dovezi imuabile și cauze primare |
| UI | 4 verificări | O singură observație, mecanică eșuată, verdict și selectarea furnizorului |
| Furnizori | 1 pentru fiecare motor | Identitatea furnizorului neutru fără alocare |
| Reporting | 4 verificări | JAR original real, eșec persistent, rezultate terminale și acțiuni |
| NUnit | 6 verificări | Runner intern real, configurare/eliberare/skip și respingerea paralelismului |
| Governance | 15 verificări | Responsabilitatea codului/proiectelor, proveniență, documente și controale negative |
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
