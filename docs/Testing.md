# Test strategy and acceptance boundaries

The default lane protects reusable contracts without contacting the application.
The explicit UI lane adds the same retained catalog method through either engine.
Component recording ports are deterministic contract controls, not an emulated application.

```mermaid
flowchart LR
    Source["Source and declared contracts"] --> Component["58 component / governance checks"]
    Component --> Native["Native NUnit outcomes"]
    Native --> Shared["One retained catalog scenario"]
    Shared --> PW["Playwright execution"]
    Shared --> SE["Selenium execution"]
    PW --> Evidence["Original Extent + full PNGs"]
    SE --> Evidence
    Evidence --> Render["Offline HTML audit · 1440 / 1100"]
```

<details>
<summary>Legend — separate proof layers</summary>

Arrows show admission and evidence flow. Component success is not remote application acceptance. Each real engine run owns native XML and a separately inspected Extent report.

</details>

## What each lane proves

| Lane | Selection | Proof |
|---|---|---|
| Core | 11 checks | Admission, root-relative paths, immutable evidence and primary causes |
| UI | 5 checks | One observation, failed mechanics, verdict ownership and provider selection |
| Playwright | 2 checks | Identity and complete release with original-cause preservation |
| Selenium | 2 checks | Identity, driver/service release and no repeated disposal |
| Reporting | 11 checks | Actual original JAR, sticky failures, terminal outcomes and action ownership |
| NUnit | 8 checks | Actual nested runner outcomes, setup/cleanup/skip and parallel rejection |
| Governance | 19 checks | Source/project ownership, provenance, documentation and negative controls |
| Application | 1 existing method | Same four catalog expectations on either real provider |

NUnit component probes deliberately execute inner success, skip and failure cases.
Their native XML is inspected by passing outer tests. Expected inner failures must
never be confused with a failing outer acceptance suite.

## Reproduce the acceptance

Use .NET SDK from global.json, Java 21 and Maven on PATH. NuGet lock files and the
original JAR/POM are committed. Build before testing; generated output stays under
ignored artifacts or build folders. Tests require no credentials.

<details>
<summary>Default and explicit real-browser lanes</summary>

```powershell
./build.ps1 -Locked
./test.ps1
./test.ps1 -Engine playwright -IncludeUi
./test.ps1 -Engine selenium -IncludeUi
```

</details>

The qualification matrix is Windows, .NET 10, Java 21 and the locally selected
Chrome/ChromeDriver pair. Configure installed binaries through environment overrides;
no machine path is tracked. A finite passing matrix does not establish every platform.

See [reporting](Reporting.md), [configuration](Configuration.md) and
[artifact retention](../artifacts/README.md). The [conversion map](Conversion.md)
keeps source and target acceptance scopes explicit.

The visible inventory is checked against source annotations and test.ps1 selection. The 58 default checks become 59 only when the existing UI method is selected. Native probes inject publication faults around the actual Java report and independently verify native failure and resource release.

Transport.Probes processes exercise local pipes and failure control only: wrong IDs, invalid JSON, EOF, cancellation, queue admission and shutdown. They execute no application and render no reports. Existing reporting controls separately start the actual original Java JAR.

The separate [Report.RenderChecks component tool](../tests/Report.RenderChecks/README.md) renders saved HTML only; its acceptance is recorded separately from native NUnit totals.
