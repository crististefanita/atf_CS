# Original Java reporting, auditable observations

C# owns the observed values and business comparisons. The original Java Reporting
publication owns Extent HTML, redaction and interaction; the process bridge transports
and composes caller evidence.

## How does an observation become evidence?

```mermaid
flowchart LR
    UI["UI observations"] -->|compares| Checkpoint["Owned checkpoint"] -->|transports| Bridge["Java bridge"] -->|renders| HTML["Extent evidence"]
```

<details>
<summary>Legend — observation, verdict and presentation</summary>

UI observes once and computes the comparison before transport. The bridge maps caller values into the original reporting API. A screenshot gives context; acknowledgement and HTML appearance cannot independently prove acceptance.

</details>

| Report surface | Meaning | Acceptance boundary |
|---|---|---|
| SETUP | Browser acquisition | Failure prevents the body |
| TEST BODY | Observations and business checkpoints | Four independent comparisons in the retained example |
| Actions | Completed mechanics before a checkpoint | Attached once; initially collapsed |
| Assert | Name, expected, actual, result | Failed values cannot be promoted to PASS |
| Screenshot | Full configured viewport PNG | Context, not a verdict |
| TEARDOWN | Release and terminal reconciliation | Cannot hide a body failure |

The [NUnit adapter](../src/Atf.NUnit/BaseUiTest.cs) keeps native outcomes authoritative.
[IReportCase](../src/Atf.Reporting/IReportCase.cs) isolates publication so a diagnostic
or phase error cannot prevent browser release from being attempted.

## What happens when a step is interrupted?

```mermaid
flowchart LR
    Mechanics["Completed mechanics"] -->|next step| Owner{"Evidence owner"}
    Owner -->|compared| Check["Expected / actual"]
    Owner -->|interrupted| Context["Failure / skip context"]
```

<details>
<summary>Legend — context survives interruption</summary>

Completed mechanics move to their next evidence owner. Comparison supplies a business verdict; failure retains its original cause, while intentional skip retains context without inventing a successful comparison. Failure and skip remain distinct outcomes.

</details>

- ACTION contains completed mechanics, without exceptions or business comparison rows.
- VALIDATION carries independently computed expected/actual values.
- FAILURE retains the original cause, pending mechanics and actual target.
- An unvalidated trailing action rejects PASS; intentional SKIP uses non-verdict observations.

[Semantic rules](../src/Atf.Governance/ReportEvidenceRules.cs) check the retained catalog's
route, identity, purchase-action text and mechanic order. They are an example-specific
contract, rather than a universal business oracle.

## Readable, recoverable HTML

| Boundary | Preserved contract | Protection |
|---|---|---|
| Original publication | Exact JAR/POM and original styles/scripts | [Library provenance](../lib/README.md) |
| Compact view | 220 px navigator at 993–1200 px | Owned geometry profile; no changed observations |
| Preview | 240-character assertion preview; full caller values retained | Publication configuration and typed transport |
| Accepted artifact | extent-report.html with complete inline PNGs | Native result, artifact inspection and render receipt |

Removing the single consumer profile recovers the original HTML and its recorded hash.
At 1440 px the published layout is preserved; [offline checks](../tests/Report.RenderChecks/README.md)
inspect 1440/1100 px interaction, comparison meaning and geometry.

<details>
<summary>Transport admission, cancellation and release</summary>

One Java process serves a report run through correlated, serialized JSON-lines.
Startup verifies the actually loaded publication. The [transport](../src/Atf.Reporting/JavaReportTransport.cs)
and [bridge](../bridge/README.md) own these operational limits:

| Event | Rule | Consequence |
|---|---|---|
| Request admission | Default 120 seconds starts before channel ownership | Cancellation bounds awaited I/O; synchronous serialization is not preempted |
| Cancellation before dispatch | No frame sent | Channel can remain usable |
| Cancellation after dispatch, EOF or corrupt acknowledgement | Retain the first terminal cause | New calls require a new run |
| Correlated operation refusal | Owned diagnostic received | Valid later operations remain possible |
| Concurrent disposal | Every caller awaits one release task | No early return before its owner completes |
| Shutdown | 15 seconds graceful; up to 5 seconds confirming abort | Stop new work and await the owned process |

Relative classpath arguments preserve relocated Unicode roots. Candidate paths
resolve against the captured root; a later working-directory change cannot redirect
inspection. Native component controls exercise these boundaries against the real JAR.

</details>
