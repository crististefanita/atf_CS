# Original Java reporting, auditable observations

C# owns the observed values and business comparisons. The original Java Reporting
publication owns Extent HTML, redaction and interaction; the process bridge transports
and composes caller evidence.

## How does an observation become evidence?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    UI["UI observations"] -->|compares| Checkpoint["Owned checkpoint"] -->|transports| Bridge["Java bridge"] -->|renders| HTML["Extent evidence"]
```

<details>
<summary><strong>Legend — observation, verdict and presentation</strong></summary>

- UI observes once and computes the comparison before transport.
- The bridge maps caller values into the original reporting API.
- A screenshot gives context; acknowledgement and HTML appearance cannot independently prove acceptance.

</details>

<details>
<summary>References</summary>

- [atf-reporting](../atf-reporting/README.md)
- [Architecture](Architecture.md)

</details>

| Report surface | Meaning | Acceptance boundary |
|---|---|---|
| SETUP | Browser acquisition | Failure prevents the body |
| TEST BODY | Observations and business checkpoints | Independent expected and actual values per named case |
| Actions | Completed mechanics before a checkpoint | Attached once; initially collapsed |
| Assert | Name, expected, actual, result | Failed values cannot be promoted to PASS |
| API evidence | Operation, method, status, duration and bounded HTTP bodies | Belongs to the original invocation and carries its own comparisons |
| Screenshot | Full configured viewport PNG | Context, not a verdict |
| TEARDOWN | Release and terminal reconciliation | Cannot hide a body failure |

The [NUnit adapter](../atf-nunit/src/main/BaseUiTest.cs) keeps native outcomes authoritative.
[IReportCase](../atf-reporting/src/main/IReportCase.cs) isolates publication so a diagnostic
or phase error cannot prevent browser release from being attempted.

## What happens when a step is interrupted?

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"15px"},"flowchart":{"curve":"linear","nodeSpacing":24,"rankSpacing":20,"padding":8}}}%%
flowchart LR
    Mechanics["Completed mechanics"] -->|next step| Owner{"Evidence owner"}
    Owner -->|compared| Check["Expected / actual"]
    Owner -->|interrupted| Context["Failure / skip context"]
```

<details>
<summary><strong>Legend — context survives interruption</strong></summary>

- Completed mechanics move to their next evidence owner.
- Comparison supplies a business verdict; failure retains its original cause, while intentional skip retains context without inventing a successful comparison.
- Failure and skip remain distinct outcomes.

</details>

<details>
<summary>References</summary>

- [atf-ui](../atf-ui/README.md)
- [atf-nunit](../atf-nunit/README.md)

</details>

- ACTION contains completed mechanics, without exceptions or business comparison rows.
- VALIDATION carries independently computed expected/actual values.
- FAILURE retains the original cause, pending mechanics and actual target.
- An unvalidated trailing action rejects PASS; intentional SKIP uses non-verdict observations.

[Semantic rules](../atf-governance/src/main/Evidence/ReportEvidenceRules.cs) check the historical catalog snapshot
against its own published contract. Check each current scenario against its named observations.

## Readable, recoverable HTML

| Boundary | Preserved contract | Protection |
|---|---|---|
| Original publication | Exact JAR/POM and original styles/scripts | [Library provenance](../lib/README.md) |
| Compact view | Layout delivered by the selected Reporting JAR | Current HTML and its publisher digest |
| Preview | 240-character assertion preview; full caller values retained | Publication configuration and typed transport |
| Accepted artifact | extent-report.html with complete inline PNGs | Native result, artifact inspection and render receipt |

- Current runs retain the original HTML and a separate audit JSON keyed by method.
- Shop publishes one Extent report for the NUnit selection, per engine. Extent groups the cases by fixture and TRX records each native verdict. [NUnit session ownership](../atf-nunit/README.md#at-a-glance)
- The [offline checks](../atf-reporting/src/test/Report.RenderChecks/README.md) inspect meaning, interaction and geometry.
- The historical catalog keeps its compact profile and native and render receipts.

<details>
<summary><strong>Transport admission, cancellation and release</strong></summary>

One Java process serves a report run through correlated, serialized JSON-lines.
Startup verifies the actually loaded publication. The [transport](../atf-reporting/src/main/JavaReportTransport.cs)
and [bridge](../atf-reporting/bridge/README.md) own these operational limits:

| Event | Rule | Consequence |
|---|---|---|
| Request admission | Default 120 seconds starts before channel ownership | Cancellation bounds awaited I/O; synchronous serialization is not preempted |
| Cancellation before dispatch | No frame sent | Channel can remain usable |
| Cancellation after dispatch, EOF or corrupt acknowledgement | Retain the first terminal cause | New calls require a new run |
| Correlated operation refusal | Owned diagnostic received | Valid later operations remain possible |
| Concurrent disposal | Every caller awaits one release task | No early return before its owner completes |
| Shutdown | 15 seconds graceful; up to 5 seconds confirming abort | Stop new work and await the owned process |

Relative classpath arguments preserve relocated Unicode roots. Candidate paths resolve against the captured root; a later working-directory change cannot redirect inspection.

Native component controls exercise these boundaries against the real JAR.

</details>

## Shop run admission

For a mixed UI/API report, the bridge checks Extent values, verdicts and screenshots against the source audit at each checkpoint. [Component probes](../atf-reporting/src/test/ReportAdapterTests.cs)

The audit retains the session identity and SHA-256 of the original HTML. Each NUnit case writes that identity to TRX.

Admission rejects a TRX from another session and contradictory product names even when the reported verdict passes.

With `-IncludeUi`, the runner resolves the report from the TRX and checks its audit before saving acceptance and `reportRunId` in `execution.json`.

Compare the admitted selections across engines with `--compare-runs`.

Run both Shop providers on the same committed source and compiled runtime. Capture the build inputs once and use the same snapshot to admit each original TRX and report.

| Stage | Source proof |
|---|---|
| Before and after the build | `test.ps1 -IncludeUi` verifies committed owners and records the DLLs, dependency manifest and reporting bridge. [Owner profile](../config/execution-owners.json) |
| Native result | Each NUnit result carries the SHA-256 of the pre-run snapshot. |
| Admission | `source-inputs.json` and `source-receipt.json` bind the snapshot to the TRX, HTML, audit and lifecycle. |

Add `--current-source` to `--verify-run` or `--compare-runs` to recheck the complete inventory with GovernanceKit. The original commands also verify historical reports.

`--catalog <cohort-directory>` verifies the manifest of a retained Shop cohort. The check matches the original TRX, audit and HTML to the recorded source and run identity on each engine.

### Isolated Toolshop

Use `ATF_APP_BASE_URL`, `ATF_SHOP_API_URL` and `ATF_SHOP_ACCOUNT_FILE` for isolated Toolshop. Give each run its own `config/*.local.properties` account file.

To verify an archived run against its source, use the producing commit from the manifest and materialize the runtime inputs declared by its receipt. Keep the archived report under the recorded run ID.

### Published Shop evidence

The NUnit governance suite admits the published Shop cohort. It checks the closed file inventory, SHA-256 digests, producing revision, lifecycle and the original TRX against Extent.

An invocation with deferred browser release reports a native failure if its body passed or skipped.

[Test selections](testing/ATF_TestingStrategy.md#module-test-matrix) · [Historical catalog](../artifacts/reports/README.md).
