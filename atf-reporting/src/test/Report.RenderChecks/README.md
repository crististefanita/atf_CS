# Acceptanța de componentă offline a raportului

## Pe scurt

Inspectează HTML Extent salvat folosind SDK-ul Playwright .NET selectat și un proces
Chromium desktop real. Instrumentul auditează artefactul, fără execuție UI a aplicației.

## Ce inspectează auditorul?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    HTML["Saved Extent HTML"] -->|opens offline| Browser["Desktop Chromium"] -->|inspects| Audit["Meaning + geometry"] -->|records| Receipt["Receipt + views"]
```

<details>
<summary><strong>Legendă — dovadă independentă a artefactului</strong></summary>

- Browserul deschide HTML salvat și blochează cererile externe.
- Auditorul verifică dovezile autorului sursei, secțiunile colapsate și geometria, apoi salvează vederile reale.
- Confirmarea sa este separată de rezultatul aplicației native și inventarul NUnit.

</details>

<details>
<summary>Referințe</summary>

- [Raportare](../../../../docs/Reporting.md)
- [Catalogul dovezilor](../../../../artifacts/reports/README.md)

</details>

| Contract | Observație necesară | Direcție de remediere |
|---|---|---|
| Responsabilitate | Trei mecanici, două grupuri, patru comparații și faze ordonate | Restabilește dovezile autorului sursei |
| Interacțiune | Acțiuni inițial colapsate, cu redeschidere corectă | Restabilește comportamentul original al secțiunilor |
| Geometrie | Navigator vizibil, fără tabele depășite sau celule tăiate | Corectează profilul compact propriu |
| Portabilitate | Intrări explicite și director de ieșire gol | Folosește comenzi relative la proiect și căi unice |
| Publicare | PNG-uri inline; fără erori de pagină sau cereri externe | Restabilește artefactul original complet |

Instrumentul consumă [reguli semantice pure](../../../../atf-governance/src/main/Evidence/ReportEvidenceRules.cs)
pentru ruta, identitatea și acțiunile ordonate ale catalogului existent. Patru insigne
verzi nu înlocuiesc valorile așteptate/observate reale.

<details>
<summary><strong>Rulează după un build blocat, cu browser instalat</strong></summary>

```powershell
dotnet run --project atf-reporting/src/test/Report.RenderChecks --no-build -c Release -- artifacts/reports/accepted/playwright/extent-report.html artifacts/test-results/render-playwright
dotnet run --project atf-reporting/src/test/Report.RenderChecks --no-build -c Release -- artifacts/reports/accepted/selenium/extent-report.html artifacts/test-results/render-selenium
```

Setează ATF_UI_BROWSER_BINARY către un browser instalat local sau instalează Chromium
pentru SDK-ul selectat. Fiecare director de ieșire trebuie să fie gol înaintea invocării.

</details>

## Interpretează rezultatul

- Codul de ieșire nenul și indicația de remediere resping acceptanța artefactului.
- acceptance.json păstrează dovezile observate și imaginile verificărilor randate real.
- Artefactul acceptat nu creează o rulare nouă de aplicație și nu extinde acoperirea de business.

Vezi [testarea](../../../../docs/Testing.md) și [raportarea](../../../../docs/Reporting.md) pentru
responsabilii separați ai execuției, observației și publicării.
