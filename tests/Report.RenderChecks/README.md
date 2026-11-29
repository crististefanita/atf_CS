# Acceptanța offline a componentei raportului

Instrumentul randează raportul de catalog existent; nu execută interfața aplicației.
Folosește SDK-ul Playwright .NET selectat și un proces Chromium desktop real.
Rezultatele sale rămân separate de inventarul testelor NUnit native.

```mermaid
flowchart LR
    HTML["Saved Extent report"] --> Browser["Real local browser"]
    Browser --> Ownership["Phases · actions · comparisons"]
    Ownership --> Geometry["1440 / 1100 px geometry"]
    Geometry --> Receipt["Receipt + checkpoint images"]
```

<details>
<summary>Legendă — dovadă independentă a artefactului</summary>

Săgețile arată fluxul inspecției. Execuția nativă furnizează verdictul business; instrumentul verifică dacă raportul salvat expune aceleași dovezi lizibil și interactiv. Cererile HTTP sunt blocate și resping acceptanța.

</details>

| Contract | Dovadă necesară | Direcție de remediere |
|---|---|---|
| Responsabilitate | Trei acțiuni, două grupuri, patru comparații, faze ordonate | Restaurăm dovezile definite de sursă |
| Interacțiune | Acțiunile încep închise și se redeschid corect | Restaurăm funcționarea originală |
| Geometrie | Navigator vizibil; fără depășiri sau celule tăiate | Corectăm profilul compact propriu |
| Portabilitate | Argumente de fișier explicite și comenzi relative | Folosim directoare unice pentru dovezi |
| Publicare | PNG-uri inline complete, fără erori de pagină sau cereri externe | Restaurăm JAR-ul original și artefactul complet |

<details>
<summary>Rulare după buildul cu dependențe fixate</summary>

```powershell
dotnet run --project tests/Report.RenderChecks --no-build -c Release -- artifacts/reports/accepted/playwright/extent-report.html artifacts/test-results/render-playwright
dotnet run --project tests/Report.RenderChecks --no-build -c Release -- artifacts/reports/accepted/selenium/extent-report.html artifacts/test-results/render-selenium
```

</details>

Configurăm browserul instalat prin ATF_UI_BROWSER_BINARY sau instalăm Chromium
pentru SDK-ul selectat. Fiecare director rezultat trebuie să fie gol. Un cod nenul
și recomandarea de remediere resping acceptanța; acceptance.json și imaginile reale
ale comparațiilor păstrează rezultatul observat. Vezi [strategia de testare](../../docs/Testing.md) și
[responsabilitatea raportării](../../docs/Reporting.md).

Instrumentul consumă regulile pure REPORT-EVIDENCE din modulul de guvernanță. Verifică exemplul de catalog existent, inclusiv ruta și identitatea observate; patru insigne verzi nu sunt suficiente. Captura prezentării generale revine la începutul paginii; numerele tabelelor sunt observate din DOM-ul randat.
