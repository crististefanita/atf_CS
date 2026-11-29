# Test strategy and acceptance boundaries

Choose the evidence needed for the change. The default component lane stays separate
from the opt-in application lane; an offline render audit examines a saved artifact.

## Which lane proves what?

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
<summary>Legend — selection, not an automatic pipeline</summary>

Default selection runs component and governance checks. UI is a separate explicit opt-in using the same retained method through Playwright or Selenium. Native XML establishes execution outcomes; Extent and its offline receipt add independently checked evidence.

</details>

| Lane | Selection | Proof |
|---|---|---|
| Core | 11 checks | Admission, root-relative paths and preserved failures |
| UI | 5 checks | Single observation and independent comparisons |
| Playwright | 2 checks | Identity and ordered release without browser allocation |
| Selenium | 2 checks | Driver/service release without duplicate disposal |
| Reporting | 11 checks | Original JAR, protocol integrity and terminal evidence |
| NUnit | 8 checks | Native setup, cleanup, skip and sequential admission |
| Governance | 22 checks | Source, documents, negative controls and repair hints |
| Application | 1 existing method | Same four catalog comparisons through either real provider |

The governed default selection is 61 checks. Explicit UI admission adds the retained
method, making 62 for that engine; it does not add another business scenario.

## Keep proof levels distinct

- Component checks protect module contracts; they do not prove the remote application.
- Nested NUnit probes intentionally produce failure/skip XML; passing outer checks inspect it.
- Local process probes test protocol faults and shutdown, without executing an application.
- Native UI outcomes and four observed comparisons qualify the retained application selection.
- Offline inspection checks report meaning, interaction and geometry at 1440/1100 px.

Counts follow source annotations and the explicit [runner selection](../test.ps1).
[Governance](Governance.md) rejects drift; [reporting](Reporting.md) explains why a
green badge or a completed click alone cannot prove acceptance.

<details>
<summary>Build prerequisites and reproducible lane commands</summary>

Use the SDK from global.json, Java 21 and Maven on PATH. Restore in locked mode;
the original JAR/POM and NuGet lock files are versioned.

The concurrent run-close control has a 150-second outer guard covering publication
and process release. It asserts shared-task identity before waiting; the 15-second
graceful process budget is not the complete run-close budget.

```powershell
./build.ps1 -Locked
./test.ps1
./test.ps1 -Engine playwright -IncludeUi
./test.ps1 -Engine selenium -IncludeUi
```

The explicit UI commands need the locally installed, configured browser and driver.
See [configuration](Configuration.md); tracked files contain no workstation paths.

</details>

## Accept and retain only the executed scope

| Evidence | Required interpretation | Owner |
|---|---|---|
| Module TRX | Exact selected total, no unexpected fail or skip | Native runner |
| Inner probe XML | Expected fault observed by a passing outer check | Module component check |
| Application result | Same named method and observed values | Native UI run |
| Render receipt | Saved HTML, interactions, comparisons and geometry | [Offline auditor](../tests/Report.RenderChecks/README.md) |
| Accepted snapshot | Exact bytes and tested revision | [Report catalog](../artifacts/reports/README.md) |

Retained qualification covers Windows, .NET 10, Java 21 and selected desktop browsers.
Other platforms and long-run timing need separate evidence. [Artifact retention](../artifacts/README.md)
and the [conversion map](Conversion.md) keep historical producer proof distinct from a new run.
