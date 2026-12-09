# Offline report component acceptance

## At a glance

Inspect saved Extent HTML using the selected Playwright .NET SDK and a real desktop
Chromium process. This tool audits the artifact, without executing application UI.

## What does the auditor inspect?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    HTML["Saved Extent HTML"] -->|opens offline| Browser["Desktop Chromium"] -->|inspects| Audit["Meaning + geometry"] -->|records| Receipt["Receipt + views"]
```

<details>
<summary><strong>Legend — independent artifact proof</strong></summary>

- The browser opens saved HTML and blocks external requests.
- The auditor checks the retained source-authored evidence, disclosures and geometry, then records actual views.
- Its receipt is separate from the native application result and NUnit inventory.

</details>

<details>
<summary>References</summary>

- [Reporting](../../../../docs/Reporting.md)
- [Evidence catalog](../../../../artifacts/reports/README.md)

</details>

| Contract | Required observation | Repair direction |
|---|---|---|
| Ownership | Three mechanics, two groups, four comparisons and ordered phases | Restore source-authored evidence |
| Interaction | Actions initially collapsed and reopen correctly | Restore original disclosure behavior |
| Geometry | Visible navigator, no table overflow or clipped cells | Correct the owned compact profile |
| Portability | Explicit inputs and an empty output directory | Use project-relative commands and unique result paths |
| Publication | Inline PNGs; no page errors or external requests | Restore the complete original artifact |

The tool consumes [pure semantic rules](../../../../atf-governance/src/main/Evidence/ReportEvidenceRules.cs)
for the existing catalog route, selected identity and ordered actions. Four green
badges do not replace the actual expected/observed values.

<details>
<summary><strong>Run after a locked build, with an installed browser</strong></summary>

```powershell
dotnet run --project atf-reporting/src/test/Report.RenderChecks --no-build -c Release -- artifacts/reports/accepted/playwright/extent-report.html artifacts/test-results/render-playwright
dotnet run --project atf-reporting/src/test/Report.RenderChecks --no-build -c Release -- artifacts/reports/accepted/selenium/extent-report.html artifacts/test-results/render-selenium
```

Set ATF_UI_BROWSER_BINARY to a local installed browser, or install Chromium for
the selected SDK. Every output directory must be empty before invocation.

</details>

## Interpret the result

- A nonzero exit and repair hint reject artifact acceptance.
- acceptance.json records observed evidence and actual rendered checkpoint views.
- An accepted artifact does not create a new application run or expand business coverage.

See [testing](../../../../docs/Testing.md) and [reporting](../../../../docs/Reporting.md) for the
separate execution, observation and publication owners.
