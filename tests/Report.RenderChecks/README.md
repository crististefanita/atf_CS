# Offline report component acceptance

This tool renders the existing catalog report; it never executes application UI.
It uses the selected Playwright .NET SDK with a real desktop Chromium process.
Its results remain separate from the native NUnit test inventory.

```mermaid
flowchart LR
    HTML["Saved Extent report"] --> Browser["Real local browser"]
    Browser --> Ownership["Phases · actions · comparisons"]
    Ownership --> Geometry["1440 / 1100 px geometry"]
    Geometry --> Receipt["Receipt + checkpoint images"]
```

<details>
<summary>Legend — independent artifact evidence</summary>

Arrows show inspection flow. Native execution supplies the business verdict; this tool checks whether the saved report exposes the same evidence in a readable, interactive form. HTTP requests are blocked and reject acceptance.

</details>

| Contract | Required evidence | Repair direction |
|---|---|---|
| Ownership | Three mechanics, two action groups, four comparisons, ordered phases | Restore source-authored evidence |
| Interaction | Actions start collapsed and reopen correctly | Restore the original runtime |
| Geometry | Visible navigator; no table overflow or clipped cells | Correct the owned compact profile |
| Portability | Explicit file arguments and relative project commands | Use unique evidence directories |
| Publication | Full inline PNGs, no page errors or external requests | Restore the original JAR and complete artifact |

<details>
<summary>Run after the locked project build</summary>

```powershell
dotnet run --project tests/Report.RenderChecks --no-build -c Release -- artifacts/reports/accepted/playwright/extent-report.html artifacts/test-results/render-playwright
dotnet run --project tests/Report.RenderChecks --no-build -c Release -- artifacts/reports/accepted/selenium/extent-report.html artifacts/test-results/render-selenium
```

</details>

Configure an installed browser with ATF_UI_BROWSER_BINARY, or install Chromium
for the selected SDK. Each output directory must be empty. A nonzero exit and
repair hint reject acceptance; acceptance.json and actual checkpoint views retain
the observed result. See [testing strategy](../../docs/Testing.md) and
[reporting ownership](../../docs/Reporting.md).

The tool consumes pure REPORT-EVIDENCE rules from the governance module. They check the existing catalog contract, including actual route and identity, rather than treating four green badges as sufficient proof. Overview capture returns to the top before saving; table counts are observed from the rendered DOM.
