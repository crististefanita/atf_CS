# Original Java reporting, auditable .NET observations

The consumer computes business comparisons and retains complete expected/actual
values. The pinned Java JAR owns evidence HTML, original styles, interaction and redaction.
One explicit consumer CSS profile adjusts compact geometry; C# has no parallel Extent renderer. [Provenance](../lib/README.md) binds the bytes.

```mermaid
flowchart LR
    Actions["Completed mechanics"] --> Checkpoint["Next UI checkpoint"]
    Observation["Captured state"] --> Comparison["Independent expected / actual"]
    Comparison --> Checkpoint
    Checkpoint --> Transport["Strict JSON-lines"]
    Transport --> Java["Original Java Reporting"]
    Java --> HTML["Extent + artifact inspection"]
```

<details>
<summary>Legend — comparison and presentation owners</summary>

Mechanics attach once to the next validation and are cleared. Comparison verdicts come from C# observations. The Java adapter maps them to published API values and authors the phase inventory used by the original artifact inspector.

</details>

## Read the report

| Surface | Meaning | Acceptance boundary |
|---|---|---|
| SETUP | Browser acquisition | Failure prevents the body |
| TEST BODY | Operations and business checkpoints | Four independent comparisons in the retained example |
| Actions | Completed mechanics preceding this checkpoint | Collapsed; attached once |
| Assert | Name, expected, actual and result | A failed comparison cannot become PASS |
| Screenshot | Complete configured viewport PNG | Context, not an independent verdict |
| TEARDOWN | Resource release | Failure cannot hide the body result |

The published 240-character preview remains unchanged. Neutral C# values and
transport retain complete text. Java phase timing includes process publication;
per-action elapsed time is observed in C#. Cross-runtime wall-clock timings are
not claimed identical to the Java source framework.

## Transport and failure ownership

One owned Java process serves one report run. Versioned request IDs, serialized
operations and acknowledgements protect ordering. Startup checks the actually
loaded publication hash against the original manifest. Each request has a 120-second
deadline; disposal closes stdin and bounds process release.

Malformed operations and out-of-order calls are rejected. Missing comparisons,
unfinished invocations and cleanup-only failures reject success. A transport failure
fails the native invocation. UI steps never manufacture HTTP evidence.

JVM classpath arguments are relative to the captured working directory. Full paths and Unicode values travel through UTF-8 JSON; the component control starts the publication from a relocated Unicode root.

IReportCase is the publication boundary consumed by the NUnit adapter. Its failure is retained without preventing browser release. Component controls decorate the actual Java report to reject a diagnostic or cleanup-phase transition; they do not introduce another renderer.

## Cross-process session integrity

The default 120-second budget starts before waiting for channel ownership and covers admission plus I/O. Cancellation before dispatch consumes no frame. Cancellation after dispatch, EOF or a malformed acknowledgement faults the session; later calls receive the original cause and require a new run. A correlated operation refusal remains recoverable.

Disposal blocks new requests and cancels in-flight I/O. Concurrent disposal callers await the same release. The owned process has 15 seconds for graceful release, followed by at most 5 seconds to confirm forced termination. These budgets cover admission and I/O, not serialization CPU time.

The [ReadLineAsync contract](https://learn.microsoft.com/en-us/dotnet/api/system.io.streamreader.readlineasync?view=net-10.0) allows partial buffered data to be lost on cancellation; an interrupted dispatched request therefore makes the channel unusable. [Process termination](https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.process.kill?view=net-10.0) is explicitly awaited because Kill is asynchronous.

## Compact reports and inspection

The output is named extent-report.html. At 993–1200 px the consumer profile
reserves a 220 px navigator and gives the remaining space to evidence. Original
fonts, colors, scripts, observations and verdicts remain unchanged. At 1440 px the
published layout is preserved. The profile is embedded once before artifact inspection.

| Boundary | Evidence | Failure response |
|---|---|---|
| Published HTML | Original bytes recoverable by removing the single profile; SHA-256 retained | Reject any additional mutation |
| Compact geometry | Visible navigator, no table overflow or clipped cells | RENDER-READABILITY with a repair hint |
| Business ownership | Three mechanics, two checkpoint owners, four explicit comparisons | Reject missing, reordered or promoted evidence |
| Inspection paths | Relative to the captured project root | Working-directory changes cannot redirect an audit |
| Concurrent release | Every caller awaits the same completion | Preserve the original close failure |

The [offline rendering checks](../tests/Report.RenderChecks/README.md) open actual
HTML at 1440 and 1100 px, exercise disclosures and save each comparison view.
They never navigate to the tested application. Screenshots support review;
native outcomes and independently observed expected/actual values remain decisive.

## Interrupted steps retain their evidence

Completed mechanics attach once to the following comparison. If observation fails,
the same mechanics accompany its original cause. If cleanup starts before a later
comparison, the invocation cannot report PASS. An intentional SKIP retains the
mechanics without inventing a business verdict.
Skipped mechanics use the original renderer's non-verdict observation surface;
they are not represented as business assertions.

```mermaid
flowchart LR
    Mechanics["Completed mechanics"] --> Next{"Next evidence owner"}
    Next -->|comparison| Check["Expected / actual + PNG"]
    Next -->|failure| Cause["Original cause + mechanics"]
    Next -->|intentional skip| Skip["Mechanics retained · no business PASS"]
```

<details>
<summary>Legend — completion is separate from acceptance</summary>

Arrows assign the next evidence owner. Completed mechanics remain technical observations; only an independent expected/actual comparison supplies business acceptance. Failure and skip retain context without manufacturing a successful comparison.

</details>

| Evidence | Required meaning | Refusal |
|---|---|---|
| ACTION | Completed mechanism, no exception or comparison rows | Reject contradictory admission |
| VALIDATION | Independent expected/actual rows | A badge cannot replace the observed value |
| FAILURE | Original cause, no business comparison rows | Retain pending mechanics and the actual target |
| URL observation | Same failure boundary as text observation | Publish once and preserve the primary cause |

REPORT-EVIDENCE checks the retained catalog's actual values, route, selected identity,
purchase-action text and ordered mechanic fields. It complements geometry checks;
it is a source-specific example contract, not a universal product oracle.
